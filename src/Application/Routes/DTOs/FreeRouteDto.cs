using System;

namespace GodApi.Application.Routes.DTOs;

/// <summary>
/// 免费路由DTO
/// </summary>
public class FreeRouteDto
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string RouteName { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string RoutePath { get; set; }

    /// <summary>
    /// 每日访问限制
    /// </summary>
    public int DailyLimit { get; set; }

    /// <summary>
    /// 每周访问限制
    /// </summary>
    public int WeeklyLimit { get; set; }

    /// <summary>
    /// 每月访问限制
    /// </summary>
    public int MonthlyLimit { get; set; }

    /// <summary>
    /// 每个IP每日访问限制
    /// </summary>
    public int DailyLimitPerIp { get; set; }

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuthentication { get; set; }

    /// <summary>
    /// 是否启用白名单
    /// </summary>
    public bool EnableWhitelist { get; set; }

    /// <summary>
    /// 开始生效时间
    /// </summary>
    public DateTime? EffectiveFrom { get; set; }

    /// <summary>
    /// 结束生效时间
    /// </summary>
    public DateTime? EffectiveTo { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remarks { get; set; }

    /// <summary>
    /// 是否生效中
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 今日已使用次数
    /// </summary>
    public int TodayUsage { get; set; }

    /// <summary>
    /// 本周已使用次数
    /// </summary>
    public int ThisWeekUsage { get; set; }

    /// <summary>
    /// 本月已使用次数
    /// </summary>
    public int ThisMonthUsage { get; set; }
}