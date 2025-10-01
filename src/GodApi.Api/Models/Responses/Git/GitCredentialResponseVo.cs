using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Responses.Git;

/// <summary>
/// Git凭据响应
/// </summary>
public class GitCredentialResponseVo
{
    /// <summary>
    /// 凭据ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 仓库URL（可选，为空表示全局凭据）
    /// </summary>
    public string? RepositoryUrl { get; set; }

    /// <summary>
    /// 认证类型
    /// </summary>
    public GitAuthType AuthType { get; set; }

    /// <summary>
    /// 认证类型显示名称
    /// </summary>
    public string AuthTypeName { get; set; } = "";

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; } = "";

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    public string? Scope { get; set; }

    /// <summary>
    /// 是否即将过期（7天内）
    /// </summary>
    public bool IsExpiringSoon { get; set; }

    /// <summary>
    /// 剩余天数
    /// </summary>
    public int? RemainingDays { get; set; }
}