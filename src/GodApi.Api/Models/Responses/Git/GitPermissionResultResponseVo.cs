using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Responses.Git;

/// <summary>
/// Git权限测试结果响应
/// </summary>
public class GitPermissionResultResponseVo
{
    /// <summary>
    /// 是否有权限
    /// </summary>
    public bool HasPermission { get; set; }

    /// <summary>
    /// 实际拥有的权限
    /// </summary>
    public GitPermission ActualPermissions { get; set; }

    /// <summary>
    /// 实际权限描述
    /// </summary>
    public string ActualPermissionsDescription { get; set; } = "";

    /// <summary>
    /// 错误消息（如果权限检查失败）
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 测试时间
    /// </summary>
    public DateTime TestedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 使用的认证类型
    /// </summary>
    public GitAuthType? AuthType { get; set; }
}