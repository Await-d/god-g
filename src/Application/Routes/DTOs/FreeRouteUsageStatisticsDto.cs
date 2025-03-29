using System;

namespace GodApi.Application.Routes.DTOs;

/// <summary>
/// 免费路由使用统计DTO
/// </summary>
public class FreeRouteUsageStatisticsDto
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

    /// <summary>
    /// 今日剩余次数
    /// </summary>
    public int TodayRemaining => Math.Max(0, DailyLimit - TodayUsage);

    /// <summary>
    /// 本周剩余次数
    /// </summary>
    public int ThisWeekRemaining => Math.Max(0, WeeklyLimit - ThisWeekUsage);

    /// <summary>
    /// 本月剩余次数
    /// </summary>
    public int ThisMonthRemaining => Math.Max(0, MonthlyLimit - ThisMonthUsage);

    /// <summary>
    /// 今日使用百分比
    /// </summary>
    public double TodayUsagePercentage => DailyLimit > 0 ? Math.Min(100, (double)TodayUsage / DailyLimit * 100) : 0;

    /// <summary>
    /// 本周使用百分比
    /// </summary>
    public double ThisWeekUsagePercentage => WeeklyLimit > 0 ? Math.Min(100, (double)ThisWeekUsage / WeeklyLimit * 100) : 0;

    /// <summary>
    /// 本月使用百分比
    /// </summary>
    public double ThisMonthUsagePercentage => MonthlyLimit > 0 ? Math.Min(100, (double)ThisMonthUsage / MonthlyLimit * 100) : 0;

    /// <summary>
    /// 统计时间
    /// </summary>
    public DateTime StatisticsTime { get; set; } = DateTime.Now;
}