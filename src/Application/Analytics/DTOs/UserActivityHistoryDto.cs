using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 用户活动历史数据传输对象
    /// </summary>
    public class UserActivityHistoryDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 活动列表
        /// </summary>
        public List<UserActivityDto> Activities { get; set; } = new List<UserActivityDto>();

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 是否有下一页
        /// </summary>
        public bool HasNextPage { get; set; }

        /// <summary>
        /// 是否有上一页
        /// </summary>
        public bool HasPreviousPage { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public string ActivityType { get; set; }

        /// <summary>
        /// 活动频次统计（按日期分组）
        /// </summary>
        public Dictionary<DateTime, int> ActivityFrequencyByDate { get; set; }

        /// <summary>
        /// 活动类型统计
        /// </summary>
        public Dictionary<string, int> ActivityTypeStats { get; set; }

        /// <summary>
        /// 最常访问资源
        /// </summary>
        public List<ResourceActivitySummaryDto> TopResources { get; set; }

        /// <summary>
        /// 活动类型计数
        /// </summary>
        public Dictionary<string, int> ActivityTypeCounts { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 首次活动时间
        /// </summary>
        public DateTime? FirstActivityTime { get; set; }

        /// <summary>
        /// 最后活动时间
        /// </summary>
        public DateTime? LastActivityTime { get; set; }
    }
}