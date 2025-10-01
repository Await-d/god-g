// // ******************************************************************
// //       /\ /|       @file       FreeRouteQuotaDto.cs
// //       \ V/        @brief      免费路由配额DTO
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 免费路由配额DTO
/// </summary>
public class FreeRouteQuotaDto
{
    /// <summary>
    /// 配额ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 关联路由ID
    /// </summary>
    [Required]
    public Guid RouteId { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string? RouteName { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string? RoutePath { get; set; }

    /// <summary>
    /// 每日请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每日限制必须大于0")]
    public int DailyLimit { get; set; }

    /// <summary>
    /// 每周请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每周限制必须大于0")]
    public int WeeklyLimit { get; set; }

    /// <summary>
    /// 每月请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每月限制必须大于0")]
    public int MonthlyLimit { get; set; }

    /// <summary>
    /// 每IP每日请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每IP每日限制必须大于0")]
    public int IpDailyLimit { get; set; }

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuth { get; set; }

    /// <summary>
    /// 配额配置是否启用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// 创建免费路由配额DTO
/// </summary>
public class CreateFreeRouteQuotaDto
{
    /// <summary>
    /// 关联路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// 每日请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每日限制必须大于0")]
    public int DailyLimit { get; set; } = 1000;

    /// <summary>
    /// 每周请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每周限制必须大于0")]
    public int WeeklyLimit { get; set; } = 5000;

    /// <summary>
    /// 每月请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每月限制必须大于0")]
    public int MonthlyLimit { get; set; } = 20000;

    /// <summary>
    /// 每IP每日请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每IP每日限制必须大于0")]
    public int IpDailyLimit { get; set; } = 100;

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuth { get; set; } = false;

    /// <summary>
    /// 配额配置是否启用
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// 更新免费路由配额DTO
/// </summary>
public class UpdateFreeRouteQuotaDto
{
    /// <summary>
    /// 每日请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每日限制必须大于0")]
    public int DailyLimit { get; set; }

    /// <summary>
    /// 每周请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每周限制必须大于0")]
    public int WeeklyLimit { get; set; }

    /// <summary>
    /// 每月请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每月限制必须大于0")]
    public int MonthlyLimit { get; set; }

    /// <summary>
    /// 每IP每日请求限制
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "每IP每日限制必须大于0")]
    public int IpDailyLimit { get; set; }

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuth { get; set; }

    /// <summary>
    /// 配额配置是否启用
    /// </summary>
    public bool IsActive { get; set; }
}

/// <summary>
/// 配额检查结果DTO
/// </summary>
public class QuotaCheckResultDto
{
    /// <summary>
    /// 是否允许访问
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 拒绝原因
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// 当前使用计数
    /// </summary>
    public int CurrentUsageCount { get; set; }

    /// <summary>
    /// 配额限制
    /// </summary>
    public int QuotaLimit { get; set; }

    /// <summary>
    /// 重置时间
    /// </summary>
    public DateTime? ResetTime { get; set; }

    /// <summary>
    /// 剩余配额
    /// </summary>
    public int RemainingQuota => Math.Max(0, QuotaLimit - CurrentUsageCount);
}

/// <summary>
/// 路由使用统计DTO
/// </summary>
public class RouteUsageStatisticsDto
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string? RouteName { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string? RoutePath { get; set; }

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
}