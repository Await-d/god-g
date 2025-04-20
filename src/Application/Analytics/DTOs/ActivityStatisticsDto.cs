// // ******************************************************************
// //       /\ /|       @file       ActivityStatisticsDto.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 15:40
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-20 13:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs;

/// <summary>
/// 活动统计数据传输对象
/// </summary>
public class ActivityStatisticsDto
{
    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 总活动数
    /// </summary>
    public int TotalActivities { get; set; }

    /// <summary>
    /// 活跃用户数
    /// </summary>
    public int ActiveUserCount { get; set; }

    /// <summary>
    /// 总会话数
    /// </summary>
    public int TotalSessions { get; set; }

    /// <summary>
    /// 平均会话时长（秒）
    /// </summary>
    public double AverageSessionDuration { get; set; }

    /// <summary>
    /// 平均响应时间（毫秒）
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// 错误率（百分比）
    /// </summary>
    public double ErrorRate { get; set; }

    /// <summary>
    /// 每日活动数量
    /// </summary>
    public Dictionary<DateTime, int> DailyActivityCounts { get; set; } = new Dictionary<DateTime, int>();

    /// <summary>
    /// 活动类型统计
    /// </summary>
    public Dictionary<string, int> ActivityTypeCounts { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 页面访问统计
    /// </summary>
    public Dictionary<string, int> PageViewCounts { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 浏览器分布
    /// </summary>
    public Dictionary<string, int> BrowserDistribution { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 操作系统分布
    /// </summary>
    public Dictionary<string, int> OsDistribution { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 设备类型分布
    /// </summary>
    public Dictionary<string, int> DeviceDistribution { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 地理位置分布
    /// </summary>
    public Dictionary<string, int> GeoDistribution { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 每小时活动分布
    /// </summary>
    public Dictionary<int, int> HourlyDistribution { get; set; } = new Dictionary<int, int>();

    /// <summary>
    /// 热门资源
    /// </summary>
    public List<ResourceActivitySummaryDto> TopResources { get; set; } = new List<ResourceActivitySummaryDto>();

    /// <summary>
    /// 活跃用户
    /// </summary>
    public List<UserActivitySummaryDto> TopUsers { get; set; } = new List<UserActivitySummaryDto>();

    /// <summary>
    /// 错误状态码统计
    /// </summary>
    public Dictionary<string, int> ErrorStatusCodes { get; set; } = new Dictionary<string, int>();
}