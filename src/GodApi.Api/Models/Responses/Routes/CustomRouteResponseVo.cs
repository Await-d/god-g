using System;
using System.Collections.Generic;

namespace GodApi.Api.Models.Responses.Routes;

/// <summary>
/// 自定义路由响应模型
/// </summary>
public class CustomRouteResponseVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid CreatedById { get; set; }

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
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 响应类型
    /// </summary>
    public string ResponseType { get; set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    public string ResponseTemplate { get; set; }

    /// <summary>
    /// 路由参数列表
    /// </summary>
    public List<RouteParameterResponseVo> Parameters { get; set; } = new List<RouteParameterResponseVo>();

    /// <summary>
    /// 是否需要审核
    /// </summary>
    public bool RequiresReview { get; set; }

    /// <summary>
    /// 审核状态
    /// </summary>
    public string ReviewStatus { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime LastModifiedDate { get; set; }
}