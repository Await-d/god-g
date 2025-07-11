using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 系统指标时间序列DTO
    /// </summary>
    public class SystemMetricTimeSeriesDto
    {
        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 指标值
        /// </summary>
        public double Value { get; set; }
    }
}