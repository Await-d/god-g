using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 路由模板请求模型
/// </summary>
public class RouteTemplateRequestVo
{
    /// <summary>
    /// 模板ID
    /// </summary>
    [Required(ErrorMessage = "模板ID不能为空")]
    public Guid TemplateId { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    [Required(ErrorMessage = "路由名称不能为空")]
    [MaxLength(100, ErrorMessage = "路由名称最多100个字符")]
    public string Name { get; set; }

    /// <summary>
    /// 路由描述
    /// </summary>
    [MaxLength(500, ErrorMessage = "路由描述最多500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 自定义参数值
    /// </summary>
    public System.Collections.Generic.Dictionary<string, string> ParameterValues { get; set; } = new System.Collections.Generic.Dictionary<string, string>();
}