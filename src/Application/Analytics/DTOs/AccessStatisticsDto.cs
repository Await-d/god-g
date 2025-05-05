using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs;

/// <summary>
/// API访问统计DTO
/// </summary>
public class AccessStatisticsDto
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
    /// 开始日期（与StartTime相同，用于兼容）
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束日期（与EndTime相同，用于兼容）
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 总请求数
    /// </summary>
    public int TotalRequests { get; set; }

    /// <summary>
    /// 总访问数（与TotalRequests相同，用于兼容）
    /// </summary>
    public int TotalAccess { get; set; }

    /// <summary>
    /// 不同用户数
    /// </summary>
    public int UniqueUsers { get; set; }

    /// <summary>
    /// 错误请求数
    /// </summary>
    public int ErrorCount { get; set; }

    /// <summary>
    /// 失败请求数（与ErrorCount相同，用于兼容）
    /// </summary>
    public int FailedRequests { get; set; }

    /// <summary>
    /// 成功请求数
    /// </summary>
    public int SuccessfulRequests { get; set; }

    /// <summary>
    /// 错误率
    /// </summary>
    public double ErrorRate { get; set; }

    /// <summary>
    /// 平均响应时间(毫秒)
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// 最大响应时间(毫秒)
    /// </summary>
    public double MaxResponseTime { get; set; }

    /// <summary>
    /// 最小响应时间(毫秒)
    /// </summary>
    public double MinResponseTime { get; set; }

    /// <summary>
    /// 按时间分组的访问计数
    /// </summary>
    public Dictionary<string, int> AccessCounts { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 地理位置统计
    /// </summary>
    public Dictionary<string, int> GeographicalStats { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 热门接口列表
    /// </summary>
    public List<ApiEndpointUsageDto> TopEndpoints { get; set; } = new List<ApiEndpointUsageDto>();

    /// <summary>
    /// 每小时请求数统计
    /// </summary>
    public Dictionary<int, int> RequestsPerHour { get; set; } = new Dictionary<int, int>();

    /// <summary>
    /// 端点统计信息
    /// </summary>
    public List<EndpointStatisticsDto> EndpointStatistics { get; set; } = new List<EndpointStatisticsDto>();
}