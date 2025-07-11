using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 会话统计DTO
    /// </summary>
    public class SessionStatisticsDto
    {
        /// <summary>
        /// 会话ID
        /// </summary>
        public Guid SessionId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 会话持续时间（秒）
        /// </summary>
        public double Duration { get; set; }

        /// <summary>
        /// 活动数量
        /// </summary>
        public int ActivityCount { get; set; }

        /// <summary>
        /// 页面浏览数
        /// </summary>
        public int PageViewCount { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// 用户代理
        /// </summary>
        public string UserAgent { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public string DeviceType { get; set; }

        /// <summary>
        /// 浏览器
        /// </summary>
        public string Browser { get; set; }

        /// <summary>
        /// 操作系统
        /// </summary>
        public string OperatingSystem { get; set; }

        /// <summary>
        /// 地理位置
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 会话活动时间轴
        /// </summary>
        public List<SessionActivityTimelineDto> Timeline { get; set; } = new List<SessionActivityTimelineDto>();

        /// <summary>
        /// 访问的页面
        /// </summary>
        public List<string> VisitedPages { get; set; } = new List<string>();

        /// <summary>
        /// 是否为活跃会话
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// 跳出率（仅访问一个页面就离开）
        /// </summary>
        public bool IsBounce => PageViewCount <= 1;

        /// <summary>
        /// 错误数量
        /// </summary>
        public int ErrorCount { get; set; }
    }

    /// <summary>
    /// 会话活动时间轴项DTO
    /// </summary>
    public class SessionActivityTimelineDto
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public Guid ActivityId { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public string ActivityType { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 页面/资源URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 持续时间（秒）
        /// </summary>
        public double? Duration { get; set; }
    }
}