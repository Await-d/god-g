using System;
using System.Collections.Generic;

namespace GodApi.Application.Routes.DTOs;

/// <summary>
/// 路由模板数据传输对象
/// </summary>
public class RouteTemplateDto
{
    /// <summary>
    /// 模板ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 模板名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 模板描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 路径模式
    /// </summary>
    public string PathPattern { get; set; }

    /// <summary>
    /// 目标类型
    /// </summary>
    public string TargetType { get; set; }

    /// <summary>
    /// 默认响应类型
    /// </summary>
    public string DefaultResponseType { get; set; }

    /// <summary>
    /// 默认响应模板
    /// </summary>
    public string DefaultResponseTemplate { get; set; }

    /// <summary>
    /// 参数模板列表
    /// </summary>
    public List<RouteParameterDto> Parameters { get; set; } = new List<RouteParameterDto>();

    /// <summary>
    /// 是否需要审核
    /// </summary>
    public bool RequiresReview { get; set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}