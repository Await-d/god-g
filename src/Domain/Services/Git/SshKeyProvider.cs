using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Services.Cache;

namespace GodApi.Domain.Services.Git;

/// <summary>
/// SSH密钥认证提供商
/// </summary>
/// <remarks>
/// 实现基于SSH密钥的Git认证，支持RSA和Ed25519密钥格式
/// 包含SSH代理集成、密钥验证和密码短语处理
/// </remarks>
public class SshKeyProvider : IGitAuthProvider
{
    private readonly ICacheService _cacheService;
    private const string CacheKeyPrefix = "git_ssh_";
    private const string KeyValidationCacheExpiry = "01:00:00"; // 1小时

    /// <summary>
    /// 认证类型
    /// </summary>
    public GitAuthType AuthType => GitAuthType.SshKey;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="cacheService">缓存服务</param>
    public SshKeyProvider(ICacheService cacheService)
    {
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
    }

    /// <summary>
    /// 验证凭据有效性
    /// </summary>
    /// <param name="credentialData">凭据数据（加密后的SSH密钥数据）</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    public async Task<GitAuthResult> ValidateCredentialsAsync(string credentialData, string repositoryUrl, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(credentialData))
                return GitAuthResult.Failure("SSH密钥凭据数据不能为空");

            // 解密SSH密钥数据
            var keyData = DecryptCredentialData(credentialData);
            if (string.IsNullOrWhiteSpace(keyData))
                return GitAuthResult.Failure("SSH密钥数据解密失败或为空");

            // 检查缓存的验证结果
            var cacheKey = $"{CacheKeyPrefix}validation_{GetKeyHash(keyData)}";
            var cachedResult = await _cacheService.GetAsync<GitAuthResult>(cacheKey, cancellationToken);
            if (cachedResult != null && cachedResult.IsSuccess)
                return cachedResult;

            // 解析SSH密钥数据
            var sshKeyInfo = ParseSshKeyData(keyData);
            if (sshKeyInfo == null)
                return GitAuthResult.Failure("SSH密钥数据格式无效");

            // 验证密钥格式
            var formatValidation = ValidateKeyFormat(sshKeyInfo);
            if (!formatValidation.IsValid)
                return GitAuthResult.Failure($"SSH密钥格式无效: {formatValidation.ErrorMessage}");

            // 测试SSH连接
            var connectionTest = await TestSshConnection(sshKeyInfo, repositoryUrl, cancellationToken);
            if (!connectionTest.IsSuccess)
                return connectionTest;

            // 缓存成功的验证结果
            await _cacheService.SetAsync(cacheKey, connectionTest,
                TimeSpan.Parse(KeyValidationCacheExpiry), cancellationToken);

            return connectionTest;
        }
        catch (Exception ex)
        {
            return GitAuthResult.Failure($"SSH密钥验证失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 执行Git认证
    /// </summary>
    /// <param name="credentialData">凭据数据</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="operation">Git操作类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>认证结果</returns>
    public async Task<GitAuthResult> AuthenticateAsync(string credentialData, string repositoryUrl, GitOperation operation, CancellationToken cancellationToken = default)
    {
        try
        {
            // 首先验证凭据
            var validationResult = await ValidateCredentialsAsync(credentialData, repositoryUrl, cancellationToken);
            if (!validationResult.IsSuccess)
                return validationResult;

            var keyData = DecryptCredentialData(credentialData);
            var sshKeyInfo = ParseSshKeyData(keyData);

            if (sshKeyInfo == null)
                return GitAuthResult.Failure("SSH密钥数据解析失败");

            // 检查SSH代理
            var agentAvailable = await CheckSshAgent(cancellationToken);

            // 如果SSH代理不可用且密钥有密码短语，需要特殊处理
            if (!agentAvailable && sshKeyInfo.IsEncrypted)
            {
                return GitAuthResult.Failure("SSH密钥已加密但SSH代理不可用，请启动SSH代理或使用无密码短语的密钥");
            }

            // 创建认证上下文
            var authContext = new GitAuthContext
            {
                AuthType = GitAuthType.SshKey,
                SshKeyPath = sshKeyInfo.KeyPath ?? "memory",
                UserIdentifier = sshKeyInfo.Comment ?? "ssh-user",
                AuthData = sshKeyInfo.KeyType,
                Scope = "git"
            };

            return GitAuthResult.Success(authContext, DateTime.UtcNow.AddHours(24));
        }
        catch (Exception ex)
        {
            return GitAuthResult.Failure($"SSH认证失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 刷新认证令牌
    /// </summary>
    /// <param name="credentialData">现有凭据数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>刷新后的凭据数据</returns>
    public Task<string> RefreshTokenAsync(string credentialData, CancellationToken cancellationToken = default)
    {
        // SSH密钥不需要刷新，直接返回原始数据
        return Task.FromResult(credentialData);
    }

    /// <summary>
    /// 测试仓库访问权限
    /// </summary>
    /// <param name="credentialData">凭据数据</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="requiredPermissions">所需权限</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>权限测试结果</returns>
    public async Task<GitPermissionResult> TestRepositoryAccessAsync(string credentialData, string repositoryUrl, GitPermission requiredPermissions, CancellationToken cancellationToken = default)
    {
        try
        {
            var keyData = DecryptCredentialData(credentialData);
            if (string.IsNullOrWhiteSpace(keyData))
                return GitPermissionResult.Failure("SSH密钥数据无效");

            var sshKeyInfo = ParseSshKeyData(keyData);
            if (sshKeyInfo == null)
                return GitPermissionResult.Failure("SSH密钥数据解析失败");

            // 测试SSH连接和权限
            var permissions = await TestSshRepositoryAccess(sshKeyInfo, repositoryUrl, cancellationToken);

            // 检查是否满足所需权限
            var hasRequiredPermissions = (permissions & requiredPermissions) == requiredPermissions;

            return hasRequiredPermissions
                ? GitPermissionResult.Success(permissions)
                : GitPermissionResult.Failure($"权限不足，需要: {requiredPermissions}, 实际拥有: {permissions}");
        }
        catch (Exception ex)
        {
            return GitPermissionResult.Failure($"SSH权限检查失败: {ex.Message}");
        }
    }

    /// <summary>
    /// SSH密钥信息
    /// </summary>
    private class SshKeyInfo
    {
        public string KeyType { get; set; } = "";
        public string KeyData { get; set; } = "";
        public string? Comment { get; set; }
        public string? KeyPath { get; set; }
        public bool IsEncrypted { get; set; }
    }

    /// <summary>
    /// 密钥验证结果
    /// </summary>
    private class KeyValidationResult
    {
        public bool IsValid { get; set; }
        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// 解析SSH密钥数据
    /// </summary>
    private static SshKeyInfo? ParseSshKeyData(string keyData)
    {
        try
        {
            var lines = keyData.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();

                // 检查是否是公钥格式
                if (trimmedLine.StartsWith("ssh-rsa") ||
                    trimmedLine.StartsWith("ssh-ed25519") ||
                    trimmedLine.StartsWith("ssh-dss") ||
                    trimmedLine.StartsWith("ecdsa-sha2"))
                {
                    var parts = trimmedLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        return new SshKeyInfo
                        {
                            KeyType = parts[0],
                            KeyData = parts[1],
                            Comment = parts.Length > 2 ? string.Join(" ", parts[2..]) : null,
                            IsEncrypted = false
                        };
                    }
                }

                // 检查是否是私钥格式
                if (trimmedLine.StartsWith("-----BEGIN") &&
                    (trimmedLine.Contains("PRIVATE KEY") || trimmedLine.Contains("RSA PRIVATE KEY") ||
                     trimmedLine.Contains("OPENSSH PRIVATE KEY")))
                {
                    var keyType = trimmedLine.Contains("RSA") ? "ssh-rsa" :
                                  trimmedLine.Contains("OPENSSH") ? "ssh-ed25519" : "unknown";

                    return new SshKeyInfo
                    {
                        KeyType = keyType,
                        KeyData = keyData,
                        IsEncrypted = keyData.Contains("Proc-Type: 4,ENCRYPTED") || keyData.Contains("DEK-Info:")
                    };
                }
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 验证密钥格式
    /// </summary>
    private static KeyValidationResult ValidateKeyFormat(SshKeyInfo keyInfo)
    {
        // 支持的密钥类型
        var supportedTypes = new[] { "ssh-rsa", "ssh-ed25519", "ssh-dss", "ecdsa-sha2-nistp256", "ecdsa-sha2-nistp384", "ecdsa-sha2-nistp521" };

        if (!Array.Exists(supportedTypes, type => keyInfo.KeyType.StartsWith(type)))
        {
            return new KeyValidationResult
            {
                IsValid = false,
                ErrorMessage = $"不支持的密钥类型: {keyInfo.KeyType}"
            };
        }

        // 验证密钥长度（对于RSA密钥）
        if (keyInfo.KeyType == "ssh-rsa")
        {
            try
            {
                var keyBytes = Convert.FromBase64String(keyInfo.KeyData);
                if (keyBytes.Length < 256) // RSA密钥最小2048位
                {
                    return new KeyValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "RSA密钥长度不足，建议使用2048位或更高"
                    };
                }
            }
            catch
            {
                return new KeyValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "RSA密钥数据格式无效"
                };
            }
        }

        return new KeyValidationResult { IsValid = true };
    }

    /// <summary>
    /// 测试SSH连接
    /// </summary>
    private static async Task<GitAuthResult> TestSshConnection(SshKeyInfo keyInfo, string repositoryUrl, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(repositoryUrl))
                return GitAuthResult.Success(new GitAuthContext { AuthType = GitAuthType.SshKey });

            var host = ExtractSshHost(repositoryUrl);
            if (string.IsNullOrWhiteSpace(host))
                return GitAuthResult.Failure("无法从仓库URL提取SSH主机");

            // 使用ssh命令测试连接
            var testResult = await RunSshTest(host, cancellationToken);

            if (testResult.IsSuccess)
            {
                var authContext = new GitAuthContext
                {
                    AuthType = GitAuthType.SshKey,
                    UserIdentifier = keyInfo.Comment ?? "ssh-user",
                    AuthData = keyInfo.KeyType
                };
                return GitAuthResult.Success(authContext);
            }

            return testResult;
        }
        catch (Exception ex)
        {
            return GitAuthResult.Failure($"SSH连接测试失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 检查SSH代理
    /// </summary>
    private static async Task<bool> CheckSshAgent(CancellationToken cancellationToken)
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ssh-add",
                    Arguments = "-l",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            await process.WaitForExitAsync(cancellationToken);

            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 测试SSH仓库访问权限
    /// </summary>
    private static async Task<GitPermission> TestSshRepositoryAccess(SshKeyInfo keyInfo, string repositoryUrl, CancellationToken cancellationToken)
    {
        try
        {
            var host = ExtractSshHost(repositoryUrl);
            if (string.IsNullOrWhiteSpace(host))
                return GitPermission.None;

            // GitHub的SSH权限检查
            if (host.Contains("github.com"))
            {
                var result = await RunSshTest("git@github.com", cancellationToken);
                if (result.IsSuccess)
                {
                    // GitHub SSH连接成功通常意味着有读写权限
                    return GitPermission.Read | GitPermission.Write;
                }
            }

            // 对于其他Git主机，假设有基本读权限
            return GitPermission.Read;
        }
        catch
        {
            return GitPermission.None;
        }
    }

    /// <summary>
    /// 运行SSH测试
    /// </summary>
    private static async Task<GitAuthResult> RunSshTest(string host, CancellationToken cancellationToken)
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ssh",
                    Arguments = $"-T -o BatchMode=yes -o ConnectTimeout=10 {host}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync(cancellationToken);

            var output = await outputTask;
            var error = await errorTask;

            // GitHub SSH测试的成功标志
            if (host.Contains("github.com") &&
                (output.Contains("successfully authenticated") || error.Contains("successfully authenticated")))
            {
                return GitAuthResult.Success(new GitAuthContext { AuthType = GitAuthType.SshKey });
            }

            // 其他主机的SSH测试
            if (process.ExitCode == 0 || process.ExitCode == 1) // SSH连接成功（退出码1通常也表示认证成功）
            {
                return GitAuthResult.Success(new GitAuthContext { AuthType = GitAuthType.SshKey });
            }

            return GitAuthResult.Failure($"SSH连接失败: {error}");
        }
        catch (Exception ex)
        {
            return GitAuthResult.Failure($"SSH测试执行失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 从仓库URL提取SSH主机
    /// </summary>
    private static string? ExtractSshHost(string repositoryUrl)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(repositoryUrl))
                return null;

            // 处理SSH URL格式: git@github.com:owner/repo.git
            var sshMatch = Regex.Match(repositoryUrl, @"git@([^:]+):");
            if (sshMatch.Success)
                return $"git@{sshMatch.Groups[1].Value}";

            // 处理完整SSH URL格式: ssh://git@github.com/owner/repo.git
            if (repositoryUrl.StartsWith("ssh://"))
            {
                var uri = new Uri(repositoryUrl);
                return $"git@{uri.Host}";
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 解密凭据数据（占位符实现）
    /// </summary>
    private static string DecryptCredentialData(string encryptedData)
    {
        // TODO: 实现实际的解密逻辑
        return encryptedData;
    }

    /// <summary>
    /// 获取密钥哈希（用于缓存键）
    /// </summary>
    private static string GetKeyHash(string keyData)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(keyData));
        return Convert.ToBase64String(hash)[..16];
    }
}