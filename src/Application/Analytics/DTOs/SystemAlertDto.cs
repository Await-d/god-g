using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 系统告警DTO
    /// </summary>
    public class SystemAlertDto
    {
        /// <summary>
        /// 告警ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 告警时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 告警类别
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// 告警指标
        /// </summary>
        public string Metric { get; set; }

        /// <summary>
        /// 告警级别
        /// </summary>
        public string Severity { get; set; }

        /// <summary>
        /// 告警消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 告警详情
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// 告警状态
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 解决时间
        /// </summary>
        public DateTime? ResolvedAt { get; set; }
    }

    /// <summary>
    /// 分页结果
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// 数据项
        /// </summary>
        public List<T> Items { get; set; } = new List<T>();

        /// <summary>
        /// 总记录数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages { get; set; }
    }
}