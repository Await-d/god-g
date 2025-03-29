using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 更新自定义路由请求模型
/// </summary>
public class UpdateCustomRouteRequestVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid Id { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    [Required(ErrorMessage = "路由名称不能为空")]
    [StringLength(100, ErrorMessage = "路由名称不能超过100个字符")]
    public string Name { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    [Required(ErrorMessage = "路由路径不能为空")]
    [StringLength(200, ErrorMessage = "路由路径不能超过200个字符")]
    [RegularExpression(@"^[a-zA-Z0-9\-_/]+$", ErrorMessage = "路由路径只能包含字母、数字、连字符、下划线和斜杠")]
    public string Path { get; set; }

    /// <summary>
    /// 目标URL或处理程序
    /// </summary>
    [Required(ErrorMessage = "目标URL或处理程序不能为空")]
    [StringLength(500, ErrorMessage = "目标URL或处理程序不能超过500个字符")]
    public string Target { get; set; }

    /// <summary>
    /// 路由描述
    /// </summary>
    [StringLength(500, ErrorMessage = "路由描述不能超过500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 响应类型
    /// </summary>
    [Required(ErrorMessage = "响应类型不能为空")]
    [StringLength(20, ErrorMessage = "响应类型不能超过20个字符")]
    public string ResponseType { get; set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    [Required(ErrorMessage = "响应模板不能为空")]
    [StringLength(10000, ErrorMessage = "响应模板不能超过10000个字符")]
    public string ResponseTemplate { get; set; }

    /// <summary>
    /// 路由参数列表
    /// </summary>
    public List<RouteParameterVo> Parameters { get; set; } = new List<RouteParameterVo>();
}