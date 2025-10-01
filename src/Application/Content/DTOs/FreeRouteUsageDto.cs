// // ******************************************************************
// //       /\ /|       @file       FreeRouteUsageDto.cs
// //       \ V/        @brief      免费路由使用记录DTO
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 免费路由使用记录DTO
/// </summary>
public class FreeRouteUsageDto
{
    /// <summary>
    /// 使用记录ID
    /// </summary>
    public Guid Id { get; set; }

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
    /// 访问IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 用户ID(可选，如果用户已认证)
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 访问时间
    /// </summary>
    public DateTime AccessTime { get; set; }

    /// <summary>
    /// 请求方法 (GET, POST, etc.)
    /// </summary>
    public string RequestMethod { get; set; } = string.Empty;

    /// <summary>
    /// 请求路径
    /// </summary>
    public string RequestPath { get; set; } = string.Empty;

    /// <summary>
    /// 响应状态码
    /// </summary>
    public int ResponseStatus { get; set; }

    /// <summary>
    /// 响应时间（毫秒）
    /// </summary>
    public long ResponseTime { get; set; }

    /// <summary>
    /// 用户代理字符串
    /// </summary>
    public string UserAgent { get; set; } = string.Empty;

    /// <summary>
    /// 是否是成功请求
    /// </summary>
    public bool IsSuccessful => ResponseStatus >= 200 && ResponseStatus < 300;

    /// <summary>
    /// 是否是客户端错误
    /// </summary>
    public bool IsClientError => ResponseStatus >= 400 && ResponseStatus < 500;

    /// <summary>
    /// 是否是服务器错误
    /// </summary>
    public bool IsServerError => ResponseStatus >= 500;

    /// <summary>
    /// 获取响应状态类别
    /// </summary>
    public string ResponseStatusCategory => ResponseStatus switch
    {
        >= 200 and < 300 => "Success",
        >= 300 and < 400 => "Redirection",
        >= 400 and < 500 => "ClientError",
        >= 500 => "ServerError",
        _ => "Unknown"
    };

    /// <summary>
    /// 是否是慢请求（超过1秒）
    /// </summary>
    public bool IsSlowRequest => ResponseTime > 1000;

    /// <summary>
    /// 获取访问时间的日期部分（用于按日统计）
    /// </summary>
    public DateTime AccessDate => AccessTime.Date;

    /// <summary>
    /// 获取访问时间的小时（用于按小时统计）
    /// </summary>
    public int AccessHour => AccessTime.Hour;

    /// <summary>
    /// 获取用户代理类型（简化版本）
    /// </summary>
    public string UserAgentType
    {
        get
        {
            var ua = UserAgent.ToLowerInvariant();
            if (ua.Contains("bot") || ua.Contains("spider") || ua.Contains("crawl"))
                return "Bot";
            if (ua.Contains("mobile") || ua.Contains("android") || ua.Contains("iphone"))
                return "Mobile";
            if (ua.Contains("tablet") || ua.Contains("ipad"))
                return "Tablet";
            return "Desktop";
        }
    }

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
/// 使用历史查询DTO
/// </summary>
public class FreeRouteUsageQueryDto
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    [Required(ErrorMessage = "开始时间不能为空")]
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    [Required(ErrorMessage = "结束时间不能为空")]
    public DateTime EndTime { get; set; }

    /// <summary>
    /// IP地址过滤（可选）
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 页号
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "页号必须大于0")]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// 每页大小
    /// </summary>
    [Range(1, 1000, ErrorMessage = "每页大小必须在1-1000之间")]
    public int PageSize { get; set; } = 100;
}

/// <summary>
/// 使用趋势数据DTO
/// </summary>
public class UsageTrendDataDto
{
    /// <summary>
    /// 时间点
    /// </summary>
    public DateTime TimePoint { get; set; }

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 唯一IP数
    /// </summary>
    public int UniqueIpCount { get; set; }

    /// <summary>
    /// 平均响应时间（毫秒）
    /// </summary>
    public double AverageResponseTime { get; set; }
}

/// <summary>
/// IP使用统计DTO
/// </summary>
public class IpUsageStatisticDto
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 最后访问时间
    /// </summary>
    public DateTime LastAccessTime { get; set; }

    /// <summary>
    /// 总响应时间
    /// </summary>
    public long TotalResponseTime { get; set; }

    /// <summary>
    /// 平均响应时间
    /// </summary>
    public double AverageResponseTime => UsageCount > 0 ? (double)TotalResponseTime / UsageCount : 0;
}

/// <summary>
/// 响应状态统计DTO
/// </summary>
public class ResponseStatusStatisticDto
{
    /// <summary>
    /// 响应状态码
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// 状态码类别
    /// </summary>
    public string StatusCategory { get; set; } = string.Empty;

    /// <summary>
    /// 出现次数
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 占比
    /// </summary>
    public double Percentage { get; set; }
}

/// <summary>
/// 分页结果DTO
/// </summary>
/// <typeparam name="T">数据类型</typeparam>
public class PagedResultDto<T>
{
    /// <summary>
    /// 数据项
    /// </summary>
    public IEnumerable<T> Items { get; set; } = new List<T>();

    /// <summary>
    /// 总数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 页号
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// 每页大小
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 总页数
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>
    /// 是否有下一页
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// 是否有上一页
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;
}

/// <summary>
/// 时间粒度DTO
/// </summary>
public enum TimeGranularityDto
{
    /// <summary>
    /// 小时
    /// </summary>
    Hour,

    /// <summary>
    /// 天
    /// </summary>
    Day,

    /// <summary>
    /// 周
    /// </summary>
    Week,

    /// <summary>
    /// 月
    /// </summary>
    Month
}

/// <summary>
/// 路由分析数据DTO
/// </summary>
public class RouteAnalyticsDto
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string RouteName { get; set; } = string.Empty;

    /// <summary>
    /// 总访问次数
    /// </summary>
    public long TotalRequests { get; set; }

    /// <summary>
    /// 唯一访问者数量
    /// </summary>
    public int UniqueVisitors { get; set; }

    /// <summary>
    /// 平均响应时间（毫秒）
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// 成功请求数量
    /// </summary>
    public long SuccessfulRequests { get; set; }

    /// <summary>
    /// 错误请求数量
    /// </summary>
    public long ErrorRequests { get; set; }

    /// <summary>
    /// 成功率百分比
    /// </summary>
    public double SuccessRate { get; set; }

    /// <summary>
    /// 时间序列数据
    /// </summary>
    public List<TimeSeriesDataPoint> TimeSeries { get; set; } = new();

    /// <summary>
    /// 热门IP地址
    /// </summary>
    public List<IpStatistic> TopIpAddresses { get; set; } = new();
}

/// <summary>
/// 时间序列数据点
/// </summary>
public class TimeSeriesDataPoint
{
    /// <summary>
    /// 时间点
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// 请求数量
    /// </summary>
    public long RequestCount { get; set; }

    /// <summary>
    /// 响应时间
    /// </summary>
    public double ResponseTime { get; set; }
}

/// <summary>
/// IP统计
/// </summary>
public class IpStatistic
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 请求次数
    /// </summary>
    public long RequestCount { get; set; }

    /// <summary>
    /// 最后访问时间
    /// </summary>
    public DateTime LastAccessTime { get; set; }
}

/// <summary>
/// 热门免费路由DTO
/// </summary>
public class PopularFreeRouteDto
{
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
    /// 访问次数
    /// </summary>
    public long AccessCount { get; set; }

    /// <summary>
    /// 唯一访问者数量
    /// </summary>
    public int UniqueVisitors { get; set; }

    /// <summary>
    /// 排名
    /// </summary>
    public int Rank { get; set; }

    /// <summary>
    /// 配额利用率百分比
    /// </summary>
    public double QuotaUtilizationRate { get; set; }
}

/// <summary>
/// 免费路由系统概览DTO
/// </summary>
public class FreeRouteOverviewDto
{
    /// <summary>
    /// 总免费路由数量
    /// </summary>
    public int TotalFreeRoutes { get; set; }

    /// <summary>
    /// 活跃免费路由数量
    /// </summary>
    public int ActiveFreeRoutes { get; set; }

    /// <summary>
    /// 今日总访问次数
    /// </summary>
    public long TodayTotalRequests { get; set; }

    /// <summary>
    /// 本周总访问次数
    /// </summary>
    public long WeekTotalRequests { get; set; }

    /// <summary>
    /// 本月总访问次数
    /// </summary>
    public long MonthTotalRequests { get; set; }

    /// <summary>
    /// 今日唯一访问者
    /// </summary>
    public int TodayUniqueVisitors { get; set; }

    /// <summary>
    /// 平均响应时间（毫秒）
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// 系统成功率百分比
    /// </summary>
    public double SystemSuccessRate { get; set; }

    /// <summary>
    /// 热门路由（前5）
    /// </summary>
    public List<PopularFreeRouteDto> TopRoutes { get; set; } = new();

    /// <summary>
    /// 最近24小时访问趋势
    /// </summary>
    public List<TimeSeriesDataPoint> HourlyTrend { get; set; } = new();
}

/// <summary>
/// 批量更新结果DTO
/// </summary>
public class BatchUpdateResultDto
{
    /// <summary>
    /// 总处理数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 成功处理数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 失败处理数量
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// 失败详情列表
    /// </summary>
    public List<BatchUpdateFailureDetail> FailureDetails { get; set; } = new();
}

/// <summary>
/// 批量更新失败详情
/// </summary>
public class BatchUpdateFailureDetail
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 失败原因
    /// </summary>
    public string Reason { get; set; } = string.Empty;
}