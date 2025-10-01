using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Git;

/// <summary>
/// 测试凭据请求
/// </summary>
public class TestCredentialRequestVo
{
    /// <summary>
    /// 仓库URL（可选，为空表示测试全局凭据）
    /// </summary>
    [Url(ErrorMessage = "仓库URL格式不正确")]
    public string? RepositoryUrl { get; set; }
}