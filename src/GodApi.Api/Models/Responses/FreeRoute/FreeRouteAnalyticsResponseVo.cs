using System;
using System.Collections.Generic;

namespace GodApi.Api.Models.Responses.FreeRoute;

/// <summary>
/// 免费路由分析数据响应模型
/// </summary>
public class FreeRouteAnalyticsResponseVo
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
    /// 分析时间范围
    /// </summary>
    public AnalyticsTimeRangeVo TimeRange { get; set; } = new();

    /// <summary>
    /// 总体统计
    /// </summary>
    public OverallStatsVo OverallStats { get; set; } = new();

    /// <summary>
    /// 时间序列数据
    /// </summary>
    public List<TimeSeriesDataVo> TimeSeriesData { get; set; } = new();

    /// <summary>
    /// Top IP统计
    /// </summary>
    public List<IpStatsVo> TopIpStats { get; set; } = new();

    /// <summary>
    /// 响应状态统计
    /// </summary>
    public List<StatusCodeStatsVo> StatusCodeStats { get; set; } = new();

    /// <summary>
    /// 用户代理统计
    /// </summary>
    public List<UserAgentStatsVo> UserAgentStats { get; set; } = new();
}

/// <summary>
/// 分析时间范围模型
/// </summary>
public class AnalyticsTimeRangeVo
{
    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 时间跨度（天数）
    /// </summary>
    public int DaysSpan => (int)(EndTime - StartTime).TotalDays;
}

/// <summary>
/// 总体统计模型
/// </summary>
public class OverallStatsVo
{
    /// <summary>
    /// 总请求数
    /// </summary>
    public int TotalRequests { get; set; }

    /// <summary>
    /// 唯一IP数
    /// </summary>
    public int UniqueIps { get; set; }

    /// <summary>
    /// 平均响应时间（毫秒）
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// 成功率（%）
    /// </summary>
    public double SuccessRate { get; set; }

    /// <summary>
    /// 错误率（%）
    /// </summary>
    public double ErrorRate { get; set; }

    /// <summary>
    /// 峰值请求量（单位时间）
    /// </summary>
    public int PeakRequestVolume { get; set; }

    /// <summary>
    /// 峰值时间
    /// </summary>
    public DateTime? PeakTime { get; set; }
}

/// <summary>
/// 时间序列数据模型
/// </summary>
public class TimeSeriesDataVo
{
    /// <summary>
    /// 时间点
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// 请求数量
    /// </summary>
    public int RequestCount { get; set; }

    /// <summary>
    /// 唯一IP数
    /// </summary>
    public int UniqueIpCount { get; set; }

    /// <summary>
    /// 平均响应时间
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// 错误数量
    /// </summary>
    public int ErrorCount { get; set; }
}

/// <summary>
/// IP统计模型
/// </summary>
public class IpStatsVo
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 请求数量
    /// </summary>
    public int RequestCount { get; set; }

    /// <summary>
    /// 错误数量
    /// </summary>
    public int ErrorCount { get; set; }

    /// <summary>
    /// 最后访问时间
    /// </summary>
    public DateTime LastAccessTime { get; set; }

    /// <summary>
    /// 访问百分比
    /// </summary>
    public double Percentage { get; set; }
}

/// <summary>
/// 状态码统计模型
/// </summary>
public class StatusCodeStatsVo
{
    /// <summary>
    /// 状态码
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// 状态码名称
    /// </summary>
    public string StatusCodeName { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 百分比
    /// </summary>
    public double Percentage { get; set; }
}

/// <summary>
/// 用户代理统计模型
/// </summary>
public class UserAgentStatsVo
{
    /// <summary>
    /// 用户代理
    /// </summary>
    public string UserAgent { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 百分比
    /// </summary>
    public double Percentage { get; set; }

    /// <summary>
    /// 浏览器名称（解析后）
    /// </summary>
    public string? BrowserName { get; set; }

    /// <summary>
    /// 操作系统（解析后）
    /// </summary>
    public string? OperatingSystem { get; set; }
}