using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 仪表盘统计数据DTO
    /// </summary>
    public class DashboardStatisticsDto
    {
        /// <summary>
        /// 活跃用户数
        /// </summary>
        public int ActiveUsers { get; set; }

        /// <summary>
        /// 系统运行时间（天）
        /// </summary>
        public double SystemUptime { get; set; }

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
        /// 总访问量
        /// </summary>
        public int TotalVisits { get; set; }

        /// <summary>
        /// 今日访问量
        /// </summary>
        public int TodayVisits { get; set; }

        /// <summary>
        /// 错误率（百分比）
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// 总API调用次数
        /// </summary>
        public int TotalApiCalls { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }
}