using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Requests.Git;

/// <summary>
/// Git认证请求
/// </summary>
public class GitAuthRequestVo
{
    /// <summary>
    /// 仓库URL
    /// </summary>
    [Required(ErrorMessage = "仓库URL不能为空")]
    [Url(ErrorMessage = "仓库URL格式不正确")]
    public string RepositoryUrl { get; set; } = "";

    /// <summary>
    /// Git操作类型
    /// </summary>
    [Required(ErrorMessage = "操作类型不能为空")]
    public GitOperation Operation { get; set; }

    /// <summary>
    /// 首选认证类型（可选）
    /// </summary>
    public GitAuthType? PreferredAuthType { get; set; }
}