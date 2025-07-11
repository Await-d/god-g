using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// API使用概览DTO
    /// </summary>
    public class ApiUsageOverviewDto
    {
        /// <summary>
        /// 时间范围: day, week, month
        /// </summary>
        public string Timespan { get; set; } = string.Empty;

        /// <summary>
        /// 总请求数
        /// </summary>
        public int TotalRequests { get; set; }

        /// <summary>
        /// 不同用户数
        /// </summary>
        public int UniqueUsers { get; set; }

        /// <summary>
        /// 平均响应时间(毫秒)
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 错误请求数
        /// </summary>
        public int ErrorCount { get; set; }

        /// <summary>
        /// 错误率(%)
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// 每小时请求数统计
        /// </summary>
        public Dictionary<int, int> RequestsPerHour { get; set; } = new Dictionary<int, int>();

        /// <summary>
        /// 热门接口列表
        /// </summary>
        public List<ApiEndpointUsageDto> TopEndpoints { get; set; } = new List<ApiEndpointUsageDto>();
    }

    /// <summary>
    /// API端点使用DTO
    /// </summary>
    public class ApiEndpointUsageDto
    {
        /// <summary>
        /// 端点路径
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// HTTP方法
        /// </summary>
        public string Method { get; set; } = string.Empty;

        /// <summary>
        /// 调用次数
        /// </summary>
        public int CallCount { get; set; }

        /// <summary>
        /// 平均响应时间(毫秒)
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 错误次数
        /// </summary>
        public int ErrorCount { get; set; }

        /// <summary>
        /// 错误率(%)
        /// </summary>
        public double ErrorRate => CallCount > 0 ? Math.Round((double)ErrorCount / CallCount * 100, 2) : 0;
    }

    /// <summary>
    /// 时间点值对
    /// </summary>
    public class TimeValuePair
    {
        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        public double Value { get; set; }
    }
}