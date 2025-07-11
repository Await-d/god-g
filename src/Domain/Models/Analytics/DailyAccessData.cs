using System;

namespace GodApi.Domain.Models.Analytics
{
    /// <summary>
    /// 每日访问数据
    /// </summary>
    public class DailyAccessData
    {
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 访问量
        /// </summary>
        public int VisitCount { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public int AverageResponseTime { get; set; }

        /// <summary>
        /// 错误率（百分比）
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// 独立访客数
        /// </summary>
        public int UniqueVisitors { get; set; }

        /// <summary>
        /// API调用总次数
        /// </summary>
        public int ApiCallCount { get; set; }
    }
}