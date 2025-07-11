using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 创建路由模板请求模型
/// </summary>
public class CreateRouteTemplateRequestVo
{
    /// <summary>
    /// 模板名称
    /// </summary>
    [Required(ErrorMessage = "模板名称不能为空")]
    [MaxLength(100, ErrorMessage = "模板名称最多100个字符")]
    public string Name { get; set; }

    /// <summary>
    /// 模板描述
    /// </summary>
    [MaxLength(500, ErrorMessage = "模板描述最多500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 路径模式
    /// </summary>
    [Required(ErrorMessage = "路径模式不能为空")]
    [MaxLength(200, ErrorMessage = "路径模式最多200个字符")]
    public string PathPattern { get; set; }

    /// <summary>
    /// 目标类型
    /// </summary>
    [Required(ErrorMessage = "目标类型不能为空")]
    [MaxLength(50, ErrorMessage = "目标类型最多50个字符")]
    public string TargetType { get; set; }

    /// <summary>
    /// 默认响应类型
    /// </summary>
    [Required(ErrorMessage = "默认响应类型不能为空")]
    [MaxLength(50, ErrorMessage = "默认响应类型最多50个字符")]
    public string DefaultResponseType { get; set; }

    /// <summary>
    /// 默认响应模板
    /// </summary>
    [Required(ErrorMessage = "默认响应模板不能为空")]
    public string DefaultResponseTemplate { get; set; }

    /// <summary>
    /// 参数列表
    /// </summary>
    public List<RouteParameterVo> Parameters { get; set; } = new List<RouteParameterVo>();
}