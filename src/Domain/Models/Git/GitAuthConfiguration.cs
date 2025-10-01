using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Services.Git;

namespace GodApi.Domain.Models.Git;

/// <summary>
/// Git认证配置实体
/// </summary>
/// <remarks>
/// 管理用户的Git认证配置，包括优先级、回退机制和全局设置
/// 支持多种认证方法的组合和自动切换
/// </remarks>
public class GitAuthConfiguration : ValidationEntity, IAuditableEntity
{
    /// <summary>
    /// 所属用户ID
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 所属用户（导航属性）
    /// </summary>
    public User User { get; private set; }

    /// <summary>
    /// 主要认证类型
    /// </summary>
    public GitAuthType PrimaryAuthType { get; private set; }

    /// <summary>
    /// 回退认证类型（JSON数组格式存储）
    /// </summary>
    /// <remarks>
    /// 存储格式: ["SshKey", "PersonalAccessToken"]
    /// 按优先级顺序排列
    /// </remarks>
    public string FallbackAuthTypesJson { get; private set; }

    /// <summary>
    /// 是否启用自动回退
    /// </summary>
    public bool EnableAutoFallback { get; private set; }

    /// <summary>
    /// 最大重试次数
    /// </summary>
    public int MaxRetryAttempts { get; private set; }

    /// <summary>
    /// 重试间隔（秒）
    /// </summary>
    public int RetryIntervalSeconds { get; private set; }

    /// <summary>
    /// 默认仓库URL模式（用于匹配特定仓库配置）
    /// </summary>
    /// <remarks>
    /// 支持通配符模式，如：
    /// - "github.com/*" 匹配所有GitHub仓库
    /// - "*.company.com/*" 匹配公司内部仓库
    /// </remarks>
    public string? DefaultRepositoryPattern { get; private set; }

    /// <summary>
    /// 是否启用凭据缓存
    /// </summary>
    public bool EnableCredentialCaching { get; private set; }

    /// <summary>
    /// 凭据缓存过期时间（分钟）
    /// </summary>
    public int CredentialCacheExpiryMinutes { get; private set; }

    /// <summary>
    /// 配置是否激活
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 配置描述
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; private set; }

    /// <summary>
    /// 高级配置选项（JSON格式存储）
    /// </summary>
    /// <remarks>
    /// 存储特定认证类型的高级配置，如SSH代理设置、GitHub App配置等
    /// </remarks>
    public string? AdvancedOptionsJson { get; private set; }

    /// <summary>
    /// 创建Git认证配置（供EF使用）
    /// </summary>
    private GitAuthConfiguration() { }

    /// <summary>
    /// 创建Git认证配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="primaryAuthType">主要认证类型</param>
    /// <param name="description">配置描述</param>
    /// <param name="enableAutoFallback">是否启用自动回退</param>
    /// <param name="maxRetryAttempts">最大重试次数</param>
    /// <param name="retryIntervalSeconds">重试间隔（秒）</param>
    public GitAuthConfiguration(
        Guid userId,
        GitAuthType primaryAuthType,
        string description,
        bool enableAutoFallback = true,
        int maxRetryAttempts = 3,
        int retryIntervalSeconds = 2)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("用户ID不能为空", nameof(userId));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("配置描述不能为空", nameof(description));

        if (maxRetryAttempts < 0)
            throw new ArgumentException("最大重试次数不能为负数", nameof(maxRetryAttempts));

        if (retryIntervalSeconds < 0)
            throw new ArgumentException("重试间隔不能为负数", nameof(retryIntervalSeconds));

        UserId = userId;
        PrimaryAuthType = primaryAuthType;
        Description = description;
        EnableAutoFallback = enableAutoFallback;
        MaxRetryAttempts = maxRetryAttempts;
        RetryIntervalSeconds = retryIntervalSeconds;
        FallbackAuthTypesJson = "[]"; // 空的JSON数组
        EnableCredentialCaching = true;
        CredentialCacheExpiryMinutes = 30;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;

        ValidateAndThrow("创建Git认证配置失败，请检查输入数据");
    }

    /// <summary>
    /// 获取回退认证类型列表
    /// </summary>
    public List<GitAuthType> FallbackAuthTypes
    {
        get
        {
            try
            {
                if (string.IsNullOrWhiteSpace(FallbackAuthTypesJson))
                    return new List<GitAuthType>();

                var authTypeNames = JsonSerializer.Deserialize<List<string>>(FallbackAuthTypesJson) ?? new List<string>();
                return authTypeNames
                    .Select(name => Enum.TryParse<GitAuthType>(name, out var authType) ? authType : (GitAuthType?)null)
                    .Where(authType => authType.HasValue)
                    .Select(authType => authType.Value)
                    .ToList();
            }
            catch
            {
                return new List<GitAuthType>();
            }
        }
    }

    /// <summary>
    /// 设置回退认证类型
    /// </summary>
    /// <param name="fallbackTypes">回退认证类型列表（按优先级排序）</param>
    public void SetFallbackAuthTypes(IEnumerable<GitAuthType> fallbackTypes)
    {
        var fallbackList = fallbackTypes?.ToList() ?? new List<GitAuthType>();

        // 移除与主要认证类型相同的项
        fallbackList = fallbackList.Where(type => type != PrimaryAuthType).ToList();

        var authTypeNames = fallbackList.Select(type => type.ToString()).ToList();
        FallbackAuthTypesJson = JsonSerializer.Serialize(authTypeNames);
        UpdatedAt = DateTime.UtcNow;

        ValidateAndThrow("设置回退认证类型失败");
    }

    /// <summary>
    /// 获取认证类型优先级列表（主要类型 + 回退类型）
    /// </summary>
    public List<GitAuthType> GetAuthTypePriorities()
    {
        var priorities = new List<GitAuthType> { PrimaryAuthType };
        if (EnableAutoFallback)
        {
            priorities.AddRange(FallbackAuthTypes);
        }
        return priorities;
    }

    /// <summary>
    /// 更新主要认证类型
    /// </summary>
    /// <param name="authType">新的主要认证类型</param>
    public void UpdatePrimaryAuthType(GitAuthType authType)
    {
        if (PrimaryAuthType != authType)
        {
            PrimaryAuthType = authType;
            UpdatedAt = DateTime.UtcNow;

            // 从回退列表中移除新的主要类型
            var currentFallbacks = FallbackAuthTypes.Where(type => type != authType).ToList();
            SetFallbackAuthTypes(currentFallbacks);

            ValidateAndThrow("更新主要认证类型失败");
        }
    }

    /// <summary>
    /// 更新重试配置
    /// </summary>
    /// <param name="maxRetryAttempts">最大重试次数</param>
    /// <param name="retryIntervalSeconds">重试间隔（秒）</param>
    public void UpdateRetryConfiguration(int maxRetryAttempts, int retryIntervalSeconds)
    {
        if (maxRetryAttempts < 0)
            throw new ArgumentException("最大重试次数不能为负数", nameof(maxRetryAttempts));

        if (retryIntervalSeconds < 0)
            throw new ArgumentException("重试间隔不能为负数", nameof(retryIntervalSeconds));

        MaxRetryAttempts = maxRetryAttempts;
        RetryIntervalSeconds = retryIntervalSeconds;
        UpdatedAt = DateTime.UtcNow;

        ValidateAndThrow("更新重试配置失败");
    }

    /// <summary>
    /// 更新缓存配置
    /// </summary>
    /// <param name="enableCaching">是否启用缓存</param>
    /// <param name="cacheExpiryMinutes">缓存过期时间（分钟）</param>
    public void UpdateCacheConfiguration(bool enableCaching, int cacheExpiryMinutes = 30)
    {
        if (cacheExpiryMinutes <= 0)
            throw new ArgumentException("缓存过期时间必须大于0", nameof(cacheExpiryMinutes));

        EnableCredentialCaching = enableCaching;
        CredentialCacheExpiryMinutes = cacheExpiryMinutes;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置默认仓库模式
    /// </summary>
    /// <param name="pattern">仓库URL模式</param>
    public void SetDefaultRepositoryPattern(string? pattern)
    {
        DefaultRepositoryPattern = pattern;
        UpdatedAt = DateTime.UtcNow;

        ValidateAndThrow("设置默认仓库模式失败");
    }

    /// <summary>
    /// 更新高级选项
    /// </summary>
    /// <param name="advancedOptions">高级选项对象</param>
    public void UpdateAdvancedOptions(object? advancedOptions)
    {
        try
        {
            AdvancedOptionsJson = advancedOptions != null
                ? JsonSerializer.Serialize(advancedOptions)
                : null;
            UpdatedAt = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"序列化高级选项失败: {ex.Message}", nameof(advancedOptions));
        }
    }

    /// <summary>
    /// 获取高级选项
    /// </summary>
    /// <typeparam name="T">选项类型</typeparam>
    /// <returns>高级选项对象</returns>
    public T? GetAdvancedOptions<T>() where T : class
    {
        try
        {
            if (string.IsNullOrWhiteSpace(AdvancedOptionsJson))
                return null;

            return JsonSerializer.Deserialize<T>(AdvancedOptionsJson);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 启用配置
    /// </summary>
    public void Enable()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用配置
    /// </summary>
    public void Disable()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 启用自动回退
    /// </summary>
    public void EnableAutoFallbackMechanism()
    {
        EnableAutoFallback = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用自动回退
    /// </summary>
    public void DisableAutoFallbackMechanism()
    {
        EnableAutoFallback = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 记录配置使用
    /// </summary>
    public void RecordUsage()
    {
        if (!IsActive)
            throw new InvalidOperationException("非活跃配置无法使用");

        LastUsedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新描述
    /// </summary>
    /// <param name="description">新的描述</param>
    public void UpdateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("配置描述不能为空", nameof(description));

        Description = description;
        UpdatedAt = DateTime.UtcNow;

        ValidateAndThrow("更新配置描述失败");
    }

    /// <summary>
    /// 检查仓库URL是否匹配默认模式
    /// </summary>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <returns>是否匹配</returns>
    public bool MatchesRepositoryPattern(string repositoryUrl)
    {
        if (string.IsNullOrWhiteSpace(DefaultRepositoryPattern))
            return true; // 无模式限制，匹配所有

        if (string.IsNullOrWhiteSpace(repositoryUrl))
            return false;

        try
        {
            // 简单的通配符匹配
            var pattern = DefaultRepositoryPattern.Replace("*", ".*");
            return System.Text.RegularExpressions.Regex.IsMatch(repositoryUrl, pattern,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    public override Technical.Validation.ValidationResult Validate()
    {
        var result = new Technical.Validation.ValidationResult();

        // 验证用户ID
        if (UserId == Guid.Empty)
            result.AddError(nameof(UserId), "用户ID不能为空");

        // 验证主要认证类型
        if (!Enum.IsDefined(typeof(GitAuthType), PrimaryAuthType))
            result.AddError(nameof(PrimaryAuthType), "主要认证类型无效");

        // 验证描述
        if (string.IsNullOrWhiteSpace(Description))
            result.AddError(nameof(Description), "配置描述不能为空");
        else if (Description.Length > 200)
            result.AddError(nameof(Description), "配置描述不能超过200个字符");

        // 验证重试配置
        if (MaxRetryAttempts < 0)
            result.AddError(nameof(MaxRetryAttempts), "最大重试次数不能为负数");
        else if (MaxRetryAttempts > 10)
            result.AddError(nameof(MaxRetryAttempts), "最大重试次数不能超过10");

        if (RetryIntervalSeconds < 0)
            result.AddError(nameof(RetryIntervalSeconds), "重试间隔不能为负数");
        else if (RetryIntervalSeconds > 300)
            result.AddError(nameof(RetryIntervalSeconds), "重试间隔不能超过300秒");

        // 验证缓存配置
        if (CredentialCacheExpiryMinutes <= 0)
            result.AddError(nameof(CredentialCacheExpiryMinutes), "缓存过期时间必须大于0");
        else if (CredentialCacheExpiryMinutes > 1440) // 24小时
            result.AddError(nameof(CredentialCacheExpiryMinutes), "缓存过期时间不能超过1440分钟（24小时）");

        // 验证回退认证类型JSON格式
        try
        {
            if (!string.IsNullOrWhiteSpace(FallbackAuthTypesJson))
            {
                JsonSerializer.Deserialize<List<string>>(FallbackAuthTypesJson);
            }
        }
        catch
        {
            result.AddError(nameof(FallbackAuthTypesJson), "回退认证类型JSON格式无效");
        }

        // 验证高级选项JSON格式
        if (!string.IsNullOrWhiteSpace(AdvancedOptionsJson))
        {
            try
            {
                JsonSerializer.Deserialize<Dictionary<string, object>>(AdvancedOptionsJson);
            }
            catch
            {
                result.AddError(nameof(AdvancedOptionsJson), "高级选项JSON格式无效");
            }
        }

        return result;
    }

    /// <summary>
    /// 创建默认配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="primaryAuthType">主要认证类型</param>
    /// <returns>默认配置实例</returns>
    public static GitAuthConfiguration CreateDefault(Guid userId, GitAuthType primaryAuthType)
    {
        var config = new GitAuthConfiguration(
            userId,
            primaryAuthType,
            $"默认{primaryAuthType}配置",
            enableAutoFallback: true,
            maxRetryAttempts: 3,
            retryIntervalSeconds: 2);

        // 设置默认回退类型（除了主要类型之外的其他类型）
        var allAuthTypes = Enum.GetValues<GitAuthType>().ToList();
        var fallbackTypes = allAuthTypes.Where(type => type != primaryAuthType).ToList();
        config.SetFallbackAuthTypes(fallbackTypes);

        return config;
    }

    /// <summary>
    /// 停用配置
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 激活配置
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新最后使用时间
    /// </summary>
    public void UpdateLastUsed()
    {
        LastUsedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新配置
    /// </summary>
    public void UpdateConfiguration(
        GitAuthType primaryAuthType,
        string description,
        bool enableAutoFallback,
        int maxRetryAttempts,
        int retryIntervalSeconds)
    {
        PrimaryAuthType = primaryAuthType;
        Description = description ?? throw new ArgumentNullException(nameof(description));
        EnableAutoFallback = enableAutoFallback;
        MaxRetryAttempts = maxRetryAttempts;
        RetryIntervalSeconds = retryIntervalSeconds;
        UpdatedAt = DateTime.UtcNow;
    }
}