using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 资源活动历史数据传输对象
    /// </summary>
    public class ResourceActivityHistoryDto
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
        /// 资源URL
        /// </summary>
        public string ResourceUrl { get; set; }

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
        /// 访问总数
        /// </summary>
        public int TotalVisits { get; set; }

        /// <summary>
        /// 独立访客数
        /// </summary>
        public int UniqueVisitorsCount { get; set; }

        /// <summary>
        /// 独立用户数
        /// </summary>
        public int UniqueUserCount { get; set; }

        /// <summary>
        /// 独立会话数
        /// </summary>
        public int UniqueSessionCount { get; set; }

        /// <summary>
        /// 首次访问时间
        /// </summary>
        public DateTime? FirstAccessTime { get; set; }

        /// <summary>
        /// 最后访问时间
        /// </summary>
        public DateTime? LastAccessTime { get; set; }

        /// <summary>
        /// 活动频次统计（按日期分组）
        /// </summary>
        public Dictionary<DateTime, int> ActivityFrequencyByDate { get; set; }

        /// <summary>
        /// 活动类型统计
        /// </summary>
        public Dictionary<string, int> ActivityTypeStats { get; set; }

        /// <summary>
        /// 活动类型计数
        /// </summary>
        public Dictionary<string, int> ActivityTypeCounts { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 地理分布统计
        /// </summary>
        public Dictionary<string, int> GeoDistribution { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 设备类型分布
        /// </summary>
        public Dictionary<string, int> DeviceDistribution { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 访问用户统计
        /// </summary>
        public List<UserActivitySummaryDto> TopVisitors { get; set; }

        /// <summary>
        /// 引荐来源统计
        /// </summary>
        public Dictionary<string, int> ReferrerStats { get; set; }
    }
}