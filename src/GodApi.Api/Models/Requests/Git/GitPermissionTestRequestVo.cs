using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Requests.Git;

/// <summary>
/// Git权限测试请求
/// </summary>
public class GitPermissionTestRequestVo
{
    /// <summary>
    /// 仓库URL
    /// </summary>
    [Required(ErrorMessage = "仓库URL不能为空")]
    [Url(ErrorMessage = "仓库URL格式不正确")]
    public string RepositoryUrl { get; set; } = "";

    /// <summary>
    /// 需要的权限
    /// </summary>
    [Required(ErrorMessage = "权限要求不能为空")]
    public GitPermission RequiredPermissions { get; set; }

    /// <summary>
    /// 指定的认证类型（可选）
    /// </summary>
    public GitAuthType? AuthType { get; set; }
}