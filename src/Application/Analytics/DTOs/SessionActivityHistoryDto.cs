using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 会话活动历史数据传输对象
    /// </summary>
    public class SessionActivityHistoryDto
    {
        /// <summary>
        /// 会话ID
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// 用户ID（如果已登录）
        /// </summary>
        public Guid? UserId { get; set; }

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
        /// 会话开始时间
        /// </summary>
        public DateTime? SessionStartTime { get; set; }

        /// <summary>
        /// 会话结束时间
        /// </summary>
        public DateTime? SessionEndTime { get; set; }

        /// <summary>
        /// 会话持续时间（秒）
        /// </summary>
        public int? SessionDuration { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 持续时间（秒）
        /// </summary>
        public int? Duration { get; set; }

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
        /// 访问页面数
        /// </summary>
        public int PageViews { get; set; }

        /// <summary>
        /// 页面访问数
        /// </summary>
        public int PageViewCount { get; set; }

        /// <summary>
        /// 活动频次统计（按活动类型分组）
        /// </summary>
        public Dictionary<string, int> ActivityTypeStats { get; set; }

        /// <summary>
        /// 活动类型计数
        /// </summary>
        public Dictionary<string, int> ActivityTypeCounts { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 访问路径（按时间顺序）
        /// </summary>
        public List<PageViewDto> PageViewSequence { get; set; }

        /// <summary>
        /// 入口页面
        /// </summary>
        public string EntryPage { get; set; }

        /// <summary>
        /// 退出页面
        /// </summary>
        public string ExitPage { get; set; }

        /// <summary>
        /// 引荐来源
        /// </summary>
        public string Referrer { get; set; }
    }
}