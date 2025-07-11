using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 用户活动摘要DTO
    /// </summary>
    public class UserActivitySummaryDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 活动次数
        /// </summary>
        public int ActivityCount { get; set; }

        /// <summary>
        /// 会话数
        /// </summary>
        public int SessionCount { get; set; }

        /// <summary>
        /// 页面浏览数
        /// </summary>
        public int PageViewCount { get; set; }

        /// <summary>
        /// 平均会话时长（秒）
        /// </summary>
        public double AverageSessionDuration { get; set; }

        /// <summary>
        /// 最后活动时间
        /// </summary>
        public DateTime? LastActivityTime { get; set; }

        /// <summary>
        /// 最常访问的资源类型
        /// </summary>
        public string MostVisitedResourceType { get; set; }

        /// <summary>
        /// 最常使用的设备类型
        /// </summary>
        public string MostUsedDeviceType { get; set; }

        /// <summary>
        /// 最常使用的浏览器
        /// </summary>
        public string MostUsedBrowser { get; set; }

        /// <summary>
        /// 登录次数
        /// </summary>
        public int LoginCount { get; set; }
    }
}