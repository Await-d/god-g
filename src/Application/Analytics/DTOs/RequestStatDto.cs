using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 请求统计数据传输对象
    /// </summary>
    public class RequestStatDto
    {
        /// <summary>
        /// 总请求数
        /// </summary>
        public int TotalRequests { get; set; }

        /// <summary>
        /// 成功请求数（2xx状态码）
        /// </summary>
        public int SuccessfulRequests { get; set; }

        /// <summary>
        /// 失败请求数（4xx和5xx状态码）
        /// </summary>
        public int FailedRequests { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 请求方法统计（GET, POST等）
        /// </summary>
        public Dictionary<string, int> RequestMethods { get; set; }

        /// <summary>
        /// 统计周期开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 统计周期结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
}