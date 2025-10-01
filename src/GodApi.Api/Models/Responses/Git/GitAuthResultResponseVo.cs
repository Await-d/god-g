using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Responses.Git;

/// <summary>
/// Git认证结果响应
/// </summary>
public class GitAuthResultResponseVo
{
    /// <summary>
    /// 认证是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 错误消息
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 用户标识符
    /// </summary>
    public string? UserIdentifier { get; set; }

    /// <summary>
    /// 实际使用的认证类型
    /// </summary>
    public GitAuthType? AuthType { get; set; }

    /// <summary>
    /// 认证类型显示名称
    /// </summary>
    public string? AuthTypeName { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    public string? Scope { get; set; }

    /// <summary>
    /// 凭据过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 是否需要刷新
    /// </summary>
    public bool RequiresRefresh { get; set; }

    /// <summary>
    /// 认证时间
    /// </summary>
    public DateTime AuthenticatedAt { get; set; } = DateTime.UtcNow;
}