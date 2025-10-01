using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Requests.Git;

/// <summary>
/// 创建Git凭据请求
/// </summary>
public class CreateGitCredentialRequestVo
{
    /// <summary>
    /// 仓库URL（可选，为空表示全局凭据）
    /// </summary>
    [Url(ErrorMessage = "仓库URL格式不正确")]
    public string? RepositoryUrl { get; set; }

    /// <summary>
    /// 认证类型
    /// </summary>
    [Required(ErrorMessage = "认证类型不能为空")]
    public GitAuthType AuthType { get; set; }

    /// <summary>
    /// 凭据数据（根据认证类型存储不同内容）
    /// </summary>
    [Required(ErrorMessage = "凭据数据不能为空")]
    [StringLength(4000, ErrorMessage = "凭据数据不能超过4000个字符")]
    public string CredentialData { get; set; } = "";

    /// <summary>
    /// 描述
    /// </summary>
    [StringLength(200, ErrorMessage = "描述不能超过200个字符")]
    public string Description { get; set; } = "";

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    [StringLength(500, ErrorMessage = "权限范围不能超过500个字符")]
    public string? Scope { get; set; }
}