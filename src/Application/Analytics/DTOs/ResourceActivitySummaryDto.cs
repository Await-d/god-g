using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 资源活动摘要DTO
    /// </summary>
    public class ResourceActivitySummaryDto
    {
        /// <summary>
        /// 资源ID
        /// </summary>
        public Guid ResourceId { get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        public string ResourceType { get; set; }

        /// <summary>
        /// 资源名称/标题
        /// </summary>
        public string ResourceName { get; set; }

        /// <summary>
        /// 资源URL
        /// </summary>
        public string ResourceUrl { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public int VisitCount { get; set; }

        /// <summary>
        /// 独立访客数
        /// </summary>
        public int UniqueVisitors { get; set; }

        /// <summary>
        /// 平均停留时间（秒）
        /// </summary>
        public double AverageDuration { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 错误率（百分比）
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// 最后访问时间
        /// </summary>
        public DateTime? LastAccessed { get; set; }
    }
}