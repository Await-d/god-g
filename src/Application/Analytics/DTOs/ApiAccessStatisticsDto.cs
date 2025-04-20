// // ******************************************************************
// //       /\ /|       @file       ApiAccessStatisticsDto.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 15:37
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-20 15:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// API访问统计数据传输对象
    /// </summary>
    public class ApiAccessStatisticsDto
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
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 最大响应时间（毫秒）
        /// </summary>
        public double MaxResponseTime { get; set; }

        /// <summary>
        /// 按HTTP方法统计的请求数
        /// </summary>
        public Dictionary<string, int> RequestsByMethod { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 按状态码统计的请求数
        /// </summary>
        public Dictionary<int, int> RequestsByStatusCode { get; set; } = new Dictionary<int, int>();

        /// <summary>
        /// 端点统计信息列表
        /// </summary>
        public List<EndpointStat> EndpointStatistics { get; set; } = new List<EndpointStat>();

        /// <summary>
        /// 源IP统计信息列表
        /// </summary>
        public List<SourceStat> SourceStatistics { get; set; } = new List<SourceStat>();
    }

    /// <summary>
    /// 端点统计信息
    /// </summary>
    public class EndpointStat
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
    }

    /// <summary>
    /// 源IP统计信息
    /// </summary>
    public class SourceStat
    {
        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// 请求数
        /// </summary>
        public int RequestCount { get; set; }

        /// <summary>
        /// 最后访问时间
        /// </summary>
        public DateTime LastAccessTime { get; set; }
    }
}