using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Git;
using GodApi.Domain.Repositories.Git;
using Microsoft.Extensions.Logging;

namespace GodApi.Domain.Services.Git;

/// <summary>
/// Git认证服务接口
/// </summary>
public interface IGitAuthService : IDomainService
{
    /// <summary>
    /// 创建Git凭据
    /// </summary>
    Task<GitCredential> CreateCredentialAsync(
        Guid userId,
        GitAuthType authType,
        string credentialData,
        string description,
        string? repositoryUrl = null,
        DateTime? expiresAt = null,
        string? scope = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新Git凭据
    /// </summary>
    Task<bool> UpdateCredentialAsync(
        Guid credentialId,
        string? credentialData = null,
        string? description = null,
        DateTime? expiresAt = null,
        string? scope = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除Git凭据
    /// </summary>
    Task<bool> DeleteCredentialAsync(Guid credentialId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户的Git凭据列表
    /// </summary>
    Task<List<GitCredential>> GetUserCredentialsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据ID获取Git凭据
    /// </summary>
    Task<GitCredential?> GetCredentialByIdAsync(Guid credentialId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 创建或更新Git认证配置
    /// </summary>
    Task<GitAuthConfiguration> CreateOrUpdateConfigurationAsync(
        Guid userId,
        GitAuthType primaryAuthType,
        string description,
        bool enableAutoFallback = true,
        List<GitAuthType>? fallbackAuthTypes = null,
        int maxRetryAttempts = 3,
        int retryIntervalSeconds = 2,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Git认证服务实现
/// </summary>
public class GitAuthService : IGitAuthService
{
    private readonly IGitCredentialRepository _credentialRepository;
    private readonly IGitAuthConfigurationRepository _configurationRepository;
    private readonly ILogger<GitAuthService> _logger;

    public GitAuthService(
        IGitCredentialRepository credentialRepository,
        IGitAuthConfigurationRepository configurationRepository,
        ILogger<GitAuthService> logger)
    {
        _credentialRepository = credentialRepository ?? throw new ArgumentNullException(nameof(credentialRepository));
        _configurationRepository = configurationRepository ?? throw new ArgumentNullException(nameof(configurationRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 创建Git凭据
    /// </summary>
    public async Task<GitCredential> CreateCredentialAsync(
        Guid userId,
        GitAuthType authType,
        string credentialData,
        string description,
        string? repositoryUrl = null,
        DateTime? expiresAt = null,
        string? scope = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("创建Git凭据: UserId={UserId}, AuthType={AuthType}", userId, authType);

            // 检查是否已存在相同配置的凭据
            var existingCredential = await _credentialRepository.GetByUserIdAndRepositoryAsync(
                userId, repositoryUrl ?? "", cancellationToken);

            if (existingCredential != null && existingCredential.AuthType == authType)
            {
                _logger.LogWarning("用户已存在相同配置的凭据: UserId={UserId}, AuthType={AuthType}", userId, authType);
                throw new InvalidOperationException("已存在相同认证类型和仓库的凭据");
            }

            // 创建新凭据
            var credential = GitCredential.Create(
                userId,
                repositoryUrl,
                authType,
                credentialData,
                description,
                expiresAt,
                scope);

            // 验证凭据
            var validationResult = credential.Validate();
            if (validationResult.HasErrors)
            {
                var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new ArgumentException($"凭据验证失败: {errorMessages}");
            }

            // 保存凭据
            await _credentialRepository.AddAsync(credential, cancellationToken);

            _logger.LogInformation("Git凭据创建成功: CredentialId={CredentialId}", credential.Id);
            return credential;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建Git凭据时发生异常: UserId={UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 更新Git凭据
    /// </summary>
    public async Task<bool> UpdateCredentialAsync(
        Guid credentialId,
        string? credentialData = null,
        string? description = null,
        DateTime? expiresAt = null,
        string? scope = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var credential = await _credentialRepository.GetByIdAsync(credentialId, cancellationToken);
            if (credential == null)
            {
                _logger.LogWarning("尝试更新不存在的凭据: CredentialId={CredentialId}", credentialId);
                return false;
            }

            // 更新凭据数据
            if (!string.IsNullOrEmpty(credentialData))
            {
                credential.UpdateCredentialData(credentialData);
            }

            if (!string.IsNullOrEmpty(description))
            {
                credential.UpdateDescription(description);
            }

            if (expiresAt.HasValue)
            {
                credential.SetExpirationTime(expiresAt.Value);
            }

            if (!string.IsNullOrEmpty(scope))
            {
                credential.UpdateScope(scope);
            }

            // 验证更新后的凭据
            var validationResult = credential.Validate();
            if (validationResult.HasErrors)
            {
                var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                _logger.LogError("凭据验证失败: {Errors}", errorMessages);
                return false;
            }

            await _credentialRepository.UpdateAsync(credential, cancellationToken);

            _logger.LogInformation("Git凭据更新成功: CredentialId={CredentialId}", credentialId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新Git凭据时发生异常: CredentialId={CredentialId}", credentialId);
            return false;
        }
    }

    /// <summary>
    /// 删除Git凭据
    /// </summary>
    public async Task<bool> DeleteCredentialAsync(Guid credentialId, CancellationToken cancellationToken = default)
    {
        try
        {
            var credential = await _credentialRepository.GetByIdAsync(credentialId, cancellationToken);
            if (credential == null)
            {
                _logger.LogWarning("尝试删除不存在的凭据: CredentialId={CredentialId}", credentialId);
                return false;
            }

            // 软删除 - 停用凭据而不是物理删除
            credential.Deactivate();
            await _credentialRepository.UpdateAsync(credential, cancellationToken);

            _logger.LogInformation("Git凭据删除成功: CredentialId={CredentialId}", credentialId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除Git凭据时发生异常: CredentialId={CredentialId}", credentialId);
            return false;
        }
    }

    /// <summary>
    /// 获取用户的Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetUserCredentialsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _credentialRepository.GetByUserIdAsync(userId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取用户Git凭据时发生异常: UserId={UserId}", userId);
            return new List<GitCredential>();
        }
    }

    /// <summary>
    /// 根据ID获取Git凭据
    /// </summary>
    public async Task<GitCredential?> GetCredentialByIdAsync(Guid credentialId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _credentialRepository.GetByIdAsync(credentialId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "根据ID获取Git凭据时发生异常: CredentialId={CredentialId}", credentialId);
            return null;
        }
    }

    /// <summary>
    /// 创建或更新Git认证配置
    /// </summary>
    public async Task<GitAuthConfiguration> CreateOrUpdateConfigurationAsync(
        Guid userId,
        GitAuthType primaryAuthType,
        string description,
        bool enableAutoFallback = true,
        List<GitAuthType>? fallbackAuthTypes = null,
        int maxRetryAttempts = 3,
        int retryIntervalSeconds = 2,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("创建或更新Git认证配置: UserId={UserId}, PrimaryAuthType={PrimaryAuthType}",
                userId, primaryAuthType);

            // 检查是否已存在活跃配置
            var existingConfig = await _configurationRepository.GetActiveConfigurationByUserIdAsync(userId, cancellationToken);

            if (existingConfig != null)
            {
                // 更新现有配置
                existingConfig.UpdateConfiguration(
                    primaryAuthType,
                    description,
                    enableAutoFallback,
                    maxRetryAttempts,
                    retryIntervalSeconds);

                if (fallbackAuthTypes != null)
                {
                    existingConfig.SetFallbackAuthTypes(fallbackAuthTypes);
                }

                // 验证配置
                var validationResult = existingConfig.Validate();
                if (validationResult.HasErrors)
                {
                    var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    throw new ArgumentException($"配置验证失败: {errorMessages}");
                }

                await _configurationRepository.UpdateAsync(existingConfig, cancellationToken);

                _logger.LogInformation("Git认证配置更新成功: ConfigurationId={ConfigurationId}", existingConfig.Id);
                return existingConfig;
            }
            else
            {
                // 创建新配置
                var config = new GitAuthConfiguration(
                    userId,
                    primaryAuthType,
                    description,
                    enableAutoFallback,
                    maxRetryAttempts,
                    retryIntervalSeconds);

                if (fallbackAuthTypes != null)
                {
                    config.SetFallbackAuthTypes(fallbackAuthTypes);
                }

                // 验证配置
                var validationResult = config.Validate();
                if (validationResult.HasErrors)
                {
                    var errorMessages = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    throw new ArgumentException($"配置验证失败: {errorMessages}");
                }

                await _configurationRepository.AddAsync(config, cancellationToken);

                _logger.LogInformation("Git认证配置创建成功: ConfigurationId={ConfigurationId}", config.Id);
                return config;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建或更新Git认证配置时发生异常: UserId={UserId}", userId);
            throw;
        }
    }
}