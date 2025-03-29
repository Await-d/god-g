using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 创建路由审核请求模型
/// </summary>
public class CreateRouteReviewRequestVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// 审核说明
    /// </summary>
    [Required(ErrorMessage = "审核说明不能为空")]
    [MaxLength(500, ErrorMessage = "审核说明最多500个字符")]
    public string Note { get; set; }
}