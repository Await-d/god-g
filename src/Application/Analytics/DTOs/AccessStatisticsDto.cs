using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs;

/// <summary>
/// 访问统计DTO
/// </summary>
public class AccessStatisticsDto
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
    /// 访问计数（按时间分组）
    /// </summary>
    public Dictionary<DateTime, int> AccessCounts { get; set; } = new Dictionary<DateTime, int>();

    /// <summary>
    /// 平均响应时间（毫秒）
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// 最大响应时间（毫秒）
    /// </summary>
    public double MaxResponseTime { get; set; }

    /// <summary>
    /// 最小响应时间（毫秒）
    /// </summary>
    public double MinResponseTime { get; set; }

    /// <summary>
    /// 总访问次数
    /// </summary>
    public int TotalAccess { get; set; }

    /// <summary>
    /// 成功请求数
    /// </summary>
    public int SuccessfulRequests { get; set; }

    /// <summary>
    /// 失败请求数
    /// </summary>
    public int FailedRequests { get; set; }

    /// <summary>
    /// 错误率（百分比）
    /// </summary>
    public double ErrorRate { get; set; }

    /// <summary>
    /// 地理位置统计（国家 -> 访问次数）
    /// </summary>
    public Dictionary<string, int> GeographicalStats { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 按HTTP方法的访问次数
    /// </summary>
    public Dictionary<string, int> HttpMethodStats { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 按状态码的访问次数
    /// </summary>
    public Dictionary<int, int> StatusCodeStats { get; set; } = new Dictionary<int, int>();
}