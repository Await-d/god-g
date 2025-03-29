using System;
using GodApi.Domain.Models.Route;

namespace GodApi.Application.Routes.DTOs;

/// <summary>
/// 路由审核数据传输对象
/// </summary>
public class RouteReviewDto
{
    /// <summary>
    /// 审核ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 申请用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 审核员ID
    /// </summary>
    public Guid? ReviewerId { get; set; }

    /// <summary>
    /// 审核状态
    /// </summary>
    public RouteReviewStatus Status { get; set; }

    /// <summary>
    /// 审核状态描述
    /// </summary>
    public string StatusDescription => Status.ToString();

    /// <summary>
    /// 申请说明
    /// </summary>
    public string RequestNote { get; set; }

    /// <summary>
    /// 审核意见
    /// </summary>
    public string ReviewComment { get; set; }

    /// <summary>
    /// 申请时间
    /// </summary>
    public DateTime RequestedAt { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string RouteName { get; set; }

    /// <summary>
    /// 申请用户名
    /// </summary>
    public string UserName { get; set; }
}