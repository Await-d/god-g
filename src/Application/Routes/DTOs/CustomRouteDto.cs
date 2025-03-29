using System;
using System.Collections.Generic;

namespace GodApi.Application.Routes.DTOs;

/// <summary>
/// 自定义路由数据传输对象
/// </summary>
public class CustomRouteDto
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string Path { get; set; }

    /// <summary>
    /// 目标URL或处理程序
    /// </summary>
    public string Target { get; set; }

    /// <summary>
    /// 路由描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 路由参数列表
    /// </summary>
    public List<RouteParameterDto> Parameters { get; set; } = new List<RouteParameterDto>();

    /// <summary>
    /// 响应类型
    /// </summary>
    public string ResponseType { get; set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    public string ResponseTemplate { get; set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// 是否已审核通过
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// 审核状态
    /// </summary>
    public string ReviewStatus { get; set; }
}