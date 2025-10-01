using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Git;
using GodApi.Domain.Repositories.Git;
using GodApi.Domain.Services.Git;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Services.Git;

/// <summary>
/// Git认证应用服务
/// </summary>
/// <remarks>
/// 提供Git认证的高级编排功能，包括提供商选择、回退机制和访问控制集成
/// </remarks>
public class GitAuthApplicationService
{
    private readonly IEnumerable<IGitAuthProvider> _authProviders;
    private readonly IGitCredentialRepository _credentialRepository;
    private readonly ILogger<GitAuthApplicationService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="authProviders">Git认证提供商集合</param>
    /// <param name="credentialRepository">Git凭据仓储</param>
    /// <param name="logger">日志记录器</param>
    public GitAuthApplicationService(
        IEnumerable<IGitAuthProvider> authProviders,
        IGitCredentialRepository credentialRepository,
        ILogger<GitAuthApplicationService> logger)
    {
        _authProviders = authProviders ?? throw new ArgumentNullException(nameof(authProviders));
        _credentialRepository = credentialRepository ?? throw new ArgumentNullException(nameof(credentialRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 对用户进行Git操作认证
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="operation">Git操作类型</param>
    /// <param name="preferredAuthType">首选认证类型（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>认证结果</returns>
    public async Task<GitAuthResult> AuthenticateAsync(
        Guid userId,
        string repositoryUrl,
        GitOperation operation,
        GitAuthType? preferredAuthType = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始Git认证: UserId={UserId}, Repository={Repository}, Operation={Operation}",
                userId, repositoryUrl, operation);

            // 获取用户的活跃凭据
            var credentials = await _credentialRepository.GetActiveCredentialsByUserIdAsync(userId, cancellationToken);
            if (!credentials.Any())
            {
                _logger.LogWarning("用户 {UserId} 没有活跃的Git凭据", userId);
                return GitAuthResult.Failure("没有可用的Git凭据");
            }

            // 确定认证优先级
            var authPriorities = DetermineAuthPriorities(credentials, preferredAuthType, repositoryUrl);

            // 按优先级尝试认证
            GitAuthResult? lastResult = null;
            foreach (var (authType, credential) in authPriorities)
            {
                var provider = GetAuthProvider(authType);
                if (provider == null)
                {
                    _logger.LogWarning("找不到认证类型 {AuthType} 的提供商", authType);
                    continue;
                }

                try
                {
                    _logger.LogDebug("尝试使用 {AuthType} 进行认证", authType);

                    var result = await provider.AuthenticateAsync(
                        credential.EncryptedCredentialData,
                        repositoryUrl,
                        operation,
                        cancellationToken);

                    if (result.IsSuccess)
                    {
                        // 更新凭据使用统计
                        await _credentialRepository.UpdateUsageAsync(credential.Id, cancellationToken);

                        _logger.LogInformation("Git认证成功: UserId={UserId}, AuthType={AuthType}",
                            userId, authType);
                        return result;
                    }

                    lastResult = result;
                    _logger.LogWarning("认证失败: AuthType={AuthType}, Error={Error}",
                        authType, result.ErrorMessage);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "认证过程中发生异常: AuthType={AuthType}", authType);
                    lastResult = GitAuthResult.Failure($"认证异常: {ex.Message}");
                }
            }

            _logger.LogError("所有认证方法都失败了: UserId={UserId}", userId);
            return lastResult ?? GitAuthResult.Failure("认证失败，已尝试所有可用的认证方法");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Git认证过程中发生异常: UserId={UserId}", userId);
            return GitAuthResult.Failure($"认证服务异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 验证Git凭据
    /// </summary>
    /// <param name="credentialId">凭据ID</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    public async Task<GitAuthResult> ValidateCredentialAsync(
        Guid credentialId,
        string? repositoryUrl = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var credential = await _credentialRepository.GetByIdAsync(credentialId, cancellationToken);
            if (credential == null)
            {
                return GitAuthResult.Failure("凭据不存在");
            }

            var provider = GetAuthProvider(credential.AuthType);
            if (provider == null)
            {
                return GitAuthResult.Failure($"找不到认证类型 {credential.AuthType} 的提供商");
            }

            return await provider.ValidateCredentialsAsync(
                credential.EncryptedCredentialData,
                repositoryUrl ?? credential.RepositoryUrl ?? "",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证凭据时发生异常: CredentialId={CredentialId}", credentialId);
            return GitAuthResult.Failure($"验证异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 测试仓库访问权限
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="requiredPermissions">所需权限</param>
    /// <param name="authType">指定认证类型（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>权限测试结果</returns>
    public async Task<GitPermissionResult> TestRepositoryAccessAsync(
        Guid userId,
        string repositoryUrl,
        GitPermission requiredPermissions,
        GitAuthType? authType = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            GitCredential? credential;

            if (authType.HasValue)
            {
                credential = await _credentialRepository.GetBestMatchCredentialAsync(
                    userId, repositoryUrl, authType.Value, cancellationToken);
            }
            else
            {
                var credentials = await _credentialRepository.GetActiveCredentialsByUserIdAsync(userId, cancellationToken);
                credential = credentials.FirstOrDefault();
            }

            if (credential == null)
            {
                return GitPermissionResult.Failure("没有找到合适的凭据");
            }

            var provider = GetAuthProvider(credential.AuthType);
            if (provider == null)
            {
                return GitPermissionResult.Failure($"找不到认证类型 {credential.AuthType} 的提供商");
            }

            return await provider.TestRepositoryAccessAsync(
                credential.EncryptedCredentialData,
                repositoryUrl,
                requiredPermissions,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "测试仓库访问权限时发生异常: UserId={UserId}, Repository={Repository}",
                userId, repositoryUrl);
            return GitPermissionResult.Failure($"权限测试异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 刷新凭据令牌
    /// </summary>
    /// <param name="credentialId">凭据ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>刷新是否成功</returns>
    public async Task<bool> RefreshCredentialTokenAsync(
        Guid credentialId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var credential = await _credentialRepository.GetByIdAsync(credentialId, cancellationToken);
            if (credential == null)
            {
                _logger.LogWarning("刷新令牌失败：凭据不存在 {CredentialId}", credentialId);
                return false;
            }

            var provider = GetAuthProvider(credential.AuthType);
            if (provider == null)
            {
                _logger.LogWarning("刷新令牌失败：找不到提供商 {AuthType}", credential.AuthType);
                return false;
            }

            var newCredentialData = await provider.RefreshTokenAsync(
                credential.EncryptedCredentialData, cancellationToken);

            if (!string.IsNullOrEmpty(newCredentialData) && newCredentialData != credential.EncryptedCredentialData)
            {
                credential.UpdateCredential(newCredentialData);
                await _credentialRepository.UpdateAsync(credential, cancellationToken);

                _logger.LogInformation("凭据令牌刷新成功: CredentialId={CredentialId}", credentialId);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新凭据令牌时发生异常: CredentialId={CredentialId}", credentialId);
            return false;
        }
    }

    /// <summary>
    /// 获取用户的Git凭据统计信息
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>统计信息</returns>
    public async Task<GitCredentialStatistics> GetCredentialStatisticsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _credentialRepository.GetCredentialStatisticsAsync(userId, cancellationToken);
    }

    /// <summary>
    /// 清理过期的凭据
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理的凭据数量</returns>
    public async Task<int> CleanupExpiredCredentialsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var cleanedCount = await _credentialRepository.CleanupExpiredCredentialsAsync(cancellationToken);
            _logger.LogInformation("清理了 {Count} 个过期凭据", cleanedCount);
            return cleanedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期凭据时发生异常");
            return 0;
        }
    }

    /// <summary>
    /// 确定认证优先级
    /// </summary>
    private List<(GitAuthType AuthType, GitCredential Credential)> DetermineAuthPriorities(
        List<GitCredential> credentials,
        GitAuthType? preferredAuthType,
        string repositoryUrl)
    {
        var priorities = new List<(GitAuthType, GitCredential)>();

        // 首选认证类型优先
        if (preferredAuthType.HasValue)
        {
            var preferredCredentials = credentials
                .Where(c => c.AuthType == preferredAuthType.Value)
                .OrderByDescending(c => GetCredentialPriority(c, repositoryUrl))
                .ToList();

            priorities.AddRange(preferredCredentials.Select(c => (c.AuthType, c)));
        }

        // 其他认证类型按优先级排序
        var otherCredentials = credentials
            .Where(c => !preferredAuthType.HasValue || c.AuthType != preferredAuthType.Value)
            .OrderByDescending(c => GetCredentialPriority(c, repositoryUrl))
            .ThenByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .ToList();

        priorities.AddRange(otherCredentials.Select(c => (c.AuthType, c)));

        return priorities;
    }

    /// <summary>
    /// 获取凭据优先级分数
    /// </summary>
    private static int GetCredentialPriority(GitCredential credential, string repositoryUrl)
    {
        var priority = 0;

        // 特定仓库匹配优先级最高
        if (!string.IsNullOrEmpty(credential.RepositoryUrl) && credential.RepositoryUrl == repositoryUrl)
        {
            priority += 100;
        }
        // 全局凭据优先级较低
        else if (string.IsNullOrEmpty(credential.RepositoryUrl))
        {
            priority += 10;
        }

        // 最近使用的凭据优先级更高
        if (credential.LastUsedAt.HasValue)
        {
            var daysSinceLastUse = (DateTime.UtcNow - credential.LastUsedAt.Value).Days;
            priority += Math.Max(0, 30 - daysSinceLastUse);
        }

        // 使用频率高的凭据优先级更高
        priority += Math.Min(credential.UsageCount, 50);

        return priority;
    }

    /// <summary>
    /// 获取认证提供商
    /// </summary>
    private IGitAuthProvider? GetAuthProvider(GitAuthType authType)
    {
        return _authProviders.FirstOrDefault(p => p.AuthType == authType);
    }
}