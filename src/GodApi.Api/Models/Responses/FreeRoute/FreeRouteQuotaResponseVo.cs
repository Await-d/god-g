using System;
using GodApi.Domain.Models.Content;

namespace GodApi.Api.Models.Responses.FreeRoute;

/// <summary>
/// 免费路由配额响应模型
/// </summary>
public class FreeRouteQuotaResponseVo
{
    /// <summary>
    /// 配额ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string RouteName { get; set; } = string.Empty;

    /// <summary>
    /// 路由路径
    /// </summary>
    public string RoutePath { get; set; } = string.Empty;

    /// <summary>
    /// 每日限制
    /// </summary>
    public int DailyLimit { get; set; }

    /// <summary>
    /// 每周限制
    /// </summary>
    public int WeeklyLimit { get; set; }

    /// <summary>
    /// 每月限制
    /// </summary>
    public int MonthlyLimit { get; set; }

    /// <summary>
    /// 每IP每日限制
    /// </summary>
    public int IpDailyLimit { get; set; }

    /// <summary>
    /// 是否需要认证
    /// </summary>
    public bool RequireAuth { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// 当前使用统计
    /// </summary>
    public FreeRouteUsageStatsResponseVo? CurrentUsage { get; set; }
}

/// <summary>
/// 免费路由使用统计响应模型
/// </summary>
public class FreeRouteUsageStatsResponseVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 今日使用次数
    /// </summary>
    public int TodayUsageCount { get; set; }

    /// <summary>
    /// 本周使用次数
    /// </summary>
    public int WeekUsageCount { get; set; }

    /// <summary>
    /// 本月使用次数
    /// </summary>
    public int MonthUsageCount { get; set; }

    /// <summary>
    /// 总使用次数
    /// </summary>
    public int TotalUsageCount { get; set; }

    /// <summary>
    /// 唯一IP数量
    /// </summary>
    public int UniqueIpCount { get; set; }

    /// <summary>
    /// 最后访问时间
    /// </summary>
    public DateTime? LastAccessTime { get; set; }

    /// <summary>
    /// 今日剩余配额
    /// </summary>
    public int TodayRemainingQuota { get; set; }

    /// <summary>
    /// 本周剩余配额
    /// </summary>
    public int WeekRemainingQuota { get; set; }

    /// <summary>
    /// 本月剩余配额
    /// </summary>
    public int MonthRemainingQuota { get; set; }
}