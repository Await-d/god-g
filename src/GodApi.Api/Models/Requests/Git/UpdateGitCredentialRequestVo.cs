using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Git;

/// <summary>
/// 更新Git凭据请求
/// </summary>
public class UpdateGitCredentialRequestVo
{
    /// <summary>
    /// 凭据数据（根据认证类型存储不同内容）
    /// </summary>
    [StringLength(4000, ErrorMessage = "凭据数据不能超过4000个字符")]
    public string? CredentialData { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    [StringLength(200, ErrorMessage = "描述不能超过200个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    [StringLength(500, ErrorMessage = "权限范围不能超过500个字符")]
    public string? Scope { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool? IsActive { get; set; }
}