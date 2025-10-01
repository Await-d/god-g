using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Services.Git;

namespace GodApi.Domain.Models.Git;

/// <summary>
/// Git凭据实体
/// </summary>
/// <remarks>
/// 存储用户的Git认证凭据，支持多种认证方式包括PAT、SSH密钥和GitHub App认证
/// 敏感数据经过加密存储，确保安全性
/// </remarks>
public class GitCredential : ValidationEntity, IAuditableEntity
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
    /// 仓库URL（可选，用于特定仓库的凭据）
    /// </summary>
    public string? RepositoryUrl { get; private set; }

    /// <summary>
    /// Git认证类型
    /// </summary>
    public GitAuthType AuthType { get; private set; }

    /// <summary>
    /// 加密的凭据数据
    /// </summary>
    /// <remarks>
    /// 存储格式因认证类型而异：
    /// - PAT: 加密的Personal Access Token
    /// - SSH: 加密的私钥内容或密钥文件路径
    /// - GitHub App: 加密的私钥和相关配置
    /// </remarks>
    public string EncryptedCredentialData { get; private set; }

    /// <summary>
    /// 凭据描述/名称
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 凭据过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// 凭据是否激活
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 使用次数统计
    /// </summary>
    public int UsageCount { get; private set; }

    /// <summary>
    /// 凭据范围/权限（JSON格式存储）
    /// </summary>
    public string? Scope { get; private set; }

    /// <summary>
    /// 创建Git凭据（供EF使用）
    /// </summary>
    private GitCredential() { }

    /// <summary>
    /// 创建Git凭据
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="authType">认证类型</param>
    /// <param name="encryptedCredentialData">加密的凭据数据</param>
    /// <param name="description">凭据描述</param>
    /// <param name="repositoryUrl">仓库URL（可选）</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="scope">权限范围（可选）</param>
    public GitCredential(
        Guid userId,
        GitAuthType authType,
        string encryptedCredentialData,
        string description,
        string? repositoryUrl = null,
        DateTime? expiresAt = null,
        string? scope = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("用户ID不能为空", nameof(userId));

        if (string.IsNullOrWhiteSpace(encryptedCredentialData))
            throw new ArgumentException("凭据数据不能为空", nameof(encryptedCredentialData));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("凭据描述不能为空", nameof(description));

        UserId = userId;
        AuthType = authType;
        EncryptedCredentialData = encryptedCredentialData;
        Description = description;
        RepositoryUrl = repositoryUrl;
        ExpiresAt = expiresAt;
        Scope = scope;
        IsActive = true;
        UsageCount = 0;
        CreatedAt = DateTime.UtcNow;

        ValidateAndThrow("创建Git凭据失败，请检查输入数据");
    }

    /// <summary>
    /// 更新凭据数据
    /// </summary>
    /// <param name="encryptedCredentialData">新的加密凭据数据</param>
    /// <param name="description">新的描述</param>
    /// <param name="expiresAt">新的过期时间</param>
    /// <param name="scope">新的权限范围</param>
    public void UpdateCredential(
        string encryptedCredentialData,
        string? description = null,
        DateTime? expiresAt = null,
        string? scope = null)
    {
        if (string.IsNullOrWhiteSpace(encryptedCredentialData))
            throw new ArgumentException("凭据数据不能为空", nameof(encryptedCredentialData));

        EncryptedCredentialData = encryptedCredentialData;

        if (!string.IsNullOrWhiteSpace(description))
            Description = description;

        ExpiresAt = expiresAt;
        Scope = scope;
        UpdatedAt = DateTime.UtcNow;

        ValidateAndThrow("更新Git凭据失败，请检查输入数据");
    }

    /// <summary>
    /// 激活凭据
    /// </summary>
    public void Activate()
    {
        if (IsExpired)
            throw new InvalidOperationException("已过期的凭据无法激活");

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 停用凭据
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 记录凭据使用
    /// </summary>
    public void RecordUsage()
    {
        if (!IsActive)
            throw new InvalidOperationException("非活跃凭据无法使用");

        if (IsExpired)
            throw new InvalidOperationException("已过期的凭据无法使用");

        UsageCount++;
        LastUsedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新仓库URL
    /// </summary>
    /// <param name="repositoryUrl">仓库URL</param>
    public void UpdateRepositoryUrl(string? repositoryUrl)
    {
        RepositoryUrl = repositoryUrl;
        UpdatedAt = DateTime.UtcNow;

        ValidateAndThrow("更新仓库URL失败，请检查输入数据");
    }

    /// <summary>
    /// 检查凭据是否过期
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;

    /// <summary>
    /// 检查凭据是否可用
    /// </summary>
    public bool IsAvailable => IsActive && !IsExpired;

    /// <summary>
    /// 检查凭据是否即将过期（7天内）
    /// </summary>
    public bool IsExpiringSoon => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow.AddDays(7);

    /// <summary>
    /// 获取凭据剩余有效天数
    /// </summary>
    public int? RemainingDays
    {
        get
        {
            if (!ExpiresAt.HasValue) return null;
            var remaining = (ExpiresAt.Value - DateTime.UtcNow).Days;
            return Math.Max(0, remaining);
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

        // 验证认证类型
        if (!Enum.IsDefined(typeof(GitAuthType), AuthType))
            result.AddError(nameof(AuthType), "认证类型无效");

        // 验证凭据数据
        if (string.IsNullOrWhiteSpace(EncryptedCredentialData))
            result.AddError(nameof(EncryptedCredentialData), "凭据数据不能为空");

        // 验证描述
        if (string.IsNullOrWhiteSpace(Description))
            result.AddError(nameof(Description), "凭据描述不能为空");
        else if (Description.Length > 200)
            result.AddError(nameof(Description), "凭据描述不能超过200个字符");

        // 验证仓库URL格式（如果提供）
        if (!string.IsNullOrWhiteSpace(RepositoryUrl))
        {
            if (RepositoryUrl.Length > 500)
                result.AddError(nameof(RepositoryUrl), "仓库URL不能超过500个字符");

            // 基本URL格式验证
            if (!IsValidRepositoryUrl(RepositoryUrl))
                result.AddError(nameof(RepositoryUrl), "仓库URL格式无效");
        }

        // 验证过期时间
        if (ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow.AddMinutes(-5))
            result.AddError(nameof(ExpiresAt), "过期时间不能早于当前时间");

        // 验证使用次数
        if (UsageCount < 0)
            result.AddError(nameof(UsageCount), "使用次数不能为负数");

        return result;
    }

    /// <summary>
    /// 验证仓库URL格式
    /// </summary>
    /// <param name="url">URL</param>
    /// <returns>是否有效</returns>
    private static bool IsValidRepositoryUrl(string url)
    {
        try
        {
            var uri = new Uri(url);
            return uri.Scheme is "http" or "https" or "git" or "ssh";
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 创建用于特定仓库的凭据
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="authType">认证类型</param>
    /// <param name="encryptedCredentialData">加密的凭据数据</param>
    /// <param name="description">凭据描述</param>
    /// <param name="expiresAt">过期时间</param>
    /// <param name="scope">权限范围</param>
    /// <returns>Git凭据实例</returns>
    public static GitCredential CreateForRepository(
        Guid userId,
        string repositoryUrl,
        GitAuthType authType,
        string encryptedCredentialData,
        string description,
        DateTime? expiresAt = null,
        string? scope = null)
    {
        if (string.IsNullOrWhiteSpace(repositoryUrl))
            throw new ArgumentException("仓库URL不能为空", nameof(repositoryUrl));

        return new GitCredential(
            userId,
            authType,
            encryptedCredentialData,
            description,
            repositoryUrl,
            expiresAt,
            scope);
    }

    /// <summary>
    /// 创建全局凭据（适用于所有仓库）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="authType">认证类型</param>
    /// <param name="encryptedCredentialData">加密的凭据数据</param>
    /// <param name="description">凭据描述</param>
    /// <param name="expiresAt">过期时间</param>
    /// <param name="scope">权限范围</param>
    /// <returns>Git凭据实例</returns>
    public static GitCredential CreateGlobal(
        Guid userId,
        GitAuthType authType,
        string encryptedCredentialData,
        string description,
        DateTime? expiresAt = null,
        string? scope = null)
    {
        return new GitCredential(
            userId,
            authType,
            encryptedCredentialData,
            description,
            null,
            expiresAt,
            scope);
    }

    /// <summary>
    /// 创建Git凭据（通用方法）
    /// </summary>
    public static GitCredential Create(
        Guid userId,
        string? repositoryUrl,
        GitAuthType authType,
        string credentialData,
        string description,
        DateTime? expiresAt = null,
        string? scope = null)
    {
        // 加密凭据数据
        var encryptedData = EncryptCredentialData(credentialData);

        return new GitCredential(
            userId,
            authType,
            encryptedData,
            description,
            repositoryUrl,
            expiresAt,
            scope);
    }

    /// <summary>
    /// 更新凭据数据
    /// </summary>
    public void UpdateCredentialData(string credentialData)
    {
        EncryptedCredentialData = EncryptCredentialData(credentialData);
        UpdatedAt = DateTime.UtcNow;
        ValidateAndThrow("更新凭据数据失败，请检查输入数据");
    }

    /// <summary>
    /// 更新描述
    /// </summary>
    public void UpdateDescription(string description)
    {
        Description = description ?? throw new ArgumentNullException(nameof(description));
        UpdatedAt = DateTime.UtcNow;
        ValidateAndThrow("更新描述失败，请检查输入数据");
    }

    /// <summary>
    /// 设置过期时间
    /// </summary>
    public void SetExpirationTime(DateTime expiresAt)
    {
        ExpiresAt = expiresAt;
        UpdatedAt = DateTime.UtcNow;
        ValidateAndThrow("设置过期时间失败，请检查输入数据");
    }

    /// <summary>
    /// 更新权限范围
    /// </summary>
    public void UpdateScope(string scope)
    {
        Scope = scope;
        UpdatedAt = DateTime.UtcNow;
        ValidateAndThrow("更新权限范围失败，请检查输入数据");
    }

    /// <summary>
    /// 简单的加密方法（生产环境应使用更安全的加密）
    /// </summary>
    private static string EncryptCredentialData(string data)
    {
        if (string.IsNullOrEmpty(data))
            return data;

        // 这里应该实现真正的加密逻辑
        // 为了演示，我们只是用Base64编码
        var bytes = System.Text.Encoding.UTF8.GetBytes(data);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// 解密凭据数据
    /// </summary>
    public string DecryptCredentialData()
    {
        if (string.IsNullOrEmpty(EncryptedCredentialData))
            return "";

        try
        {
            // 这里应该实现真正的解密逻辑
            var bytes = Convert.FromBase64String(EncryptedCredentialData);
            return System.Text.Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return "";
        }
    }
}