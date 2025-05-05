using System;
using System.Collections.Generic;

namespace GodApi.Api.Models.Responses
{
    /// <summary>
    /// 性能历史数据DTO
    /// </summary>
    public class PerformanceHistoryDto
    {
        /// <summary>
        /// 指标类型
        /// </summary>
        public string Metric { get; set; } = string.Empty;

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// 时间范围
        /// </summary>
        public string Timespan { get; set; } = string.Empty;

        /// <summary>
        /// 采样间隔
        /// </summary>
        public string Interval { get; set; } = string.Empty;

        /// <summary>
        /// 时间戳列表
        /// </summary>
        public List<DateTime> Timestamps { get; set; } = new List<DateTime>();

        /// <summary>
        /// 值列表
        /// </summary>
        public List<double> Values { get; set; } = new List<double>();
    }
}