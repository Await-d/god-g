using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 路由统计数据传输对象
    /// </summary>
    public class RouteStatDto
    {
        /// <summary>
        /// 路由路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public int HitCount { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 最大响应时间（毫秒）
        /// </summary>
        public double MaxResponseTime { get; set; }

        /// <summary>
        /// 最后访问时间
        /// </summary>
        public DateTime LastAccessed { get; set; }

        /// <summary>
        /// 错误率（百分比）
        /// </summary>
        public double ErrorRate { get; set; }
    }
}