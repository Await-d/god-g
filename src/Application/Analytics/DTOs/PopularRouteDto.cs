using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 热门路线DTO
    /// </summary>
    public class PopularRouteDto
    {
        /// <summary>
        /// 路线ID
        /// </summary>
        public Guid RouteId { get; set; }

        /// <summary>
        /// 路线名称
        /// </summary>
        public string RouteName { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public int AccessCount { get; set; }

        /// <summary>
        /// 平均评分
        /// </summary>
        public double AverageRating { get; set; }

        /// <summary>
        /// 平均完成时间（秒）
        /// </summary>
        public double AverageCompletionTime { get; set; }

        /// <summary>
        /// 完成率（百分比）
        /// </summary>
        public double CompletionRate { get; set; }

        /// <summary>
        /// 最近30天趋势（1: 上升, 0: 稳定, -1: 下降）
        /// </summary>
        public int Trend { get; set; }
    }
}