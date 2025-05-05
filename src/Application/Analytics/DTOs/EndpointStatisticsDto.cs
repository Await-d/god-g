using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 端点统计信息DTO
    /// </summary>
    public class EndpointStatisticsDto
    {
        /// <summary>
        /// 路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// HTTP方法
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 请求数
        /// </summary>
        public int RequestCount { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 成功率（百分比）
        /// </summary>
        public double SuccessRate { get; set; }

        /// <summary>
        /// 统计开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 统计结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 总请求数
        /// </summary>
        public int TotalRequests { get; set; }

        /// <summary>
        /// 成功请求数
        /// </summary>
        public int SuccessfulRequests { get; set; }

        /// <summary>
        /// 失败请求数
        /// </summary>
        public int FailedRequests { get; set; }

        /// <summary>
        /// 最大响应时间（毫秒）
        /// </summary>
        public double MaxResponseTime { get; set; }

        /// <summary>
        /// 最小响应时间（毫秒）
        /// </summary>
        public double MinResponseTime { get; set; }

        /// <summary>
        /// HTTP状态码统计
        /// </summary>
        public Dictionary<int, int> RequestsByStatusCode { get; set; } = new Dictionary<int, int>();

        /// <summary>
        /// 访问来源IP统计（前10个）
        /// </summary>
        public List<IpAddressStatDto> TopSourceIps { get; set; } = new List<IpAddressStatDto>();

        /// <summary>
        /// 按小时统计的访问量
        /// </summary>
        public Dictionary<DateTime, int> RequestsByHour { get; set; } = new Dictionary<DateTime, int>();

        /// <summary>
        /// 按天统计的访问量
        /// </summary>
        public Dictionary<DateTime, int> RequestsByDay { get; set; } = new Dictionary<DateTime, int>();
    }
}