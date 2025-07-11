using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 审核路由请求模型
/// </summary>
public class ReviewRouteRequestVo
{
    /// <summary>
    /// 审核意见
    /// </summary>
    [MaxLength(500, ErrorMessage = "审核意见最多500个字符")]
    public string Comment { get; set; }
}