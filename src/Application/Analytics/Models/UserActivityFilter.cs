using System;

namespace GodApi.Application.Analytics.Models
{
    /// <summary>
    /// 用户活动查询过滤条件
    /// </summary>
    public class UserActivityFilter
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// 资源ID
        /// </summary>
        public Guid? ResourceId { get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        public string ResourceType { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public string ActivityType { get; set; }

        /// <summary>
        /// 起始日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 页码（从1开始）
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// 获取跳过的记录数
        /// </summary>
        public int Skip => (Page - 1) * PageSize;

        /// <summary>
        /// 获取获取的记录数
        /// </summary>
        public int Take => PageSize;
    }
}