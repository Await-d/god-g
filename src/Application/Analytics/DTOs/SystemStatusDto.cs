using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 系统状态DTO
    /// </summary>
    public class SystemStatusDto
    {
        /// <summary>
        /// 当前在线用户数
        /// </summary>
        public int OnlineUsers { get; set; }

        /// <summary>
        /// 今日API请求总数
        /// </summary>
        public int TodayRequests { get; set; }

        /// <summary>
        /// 错误率(%)
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// CPU使用率
        /// </summary>
        public double CpuUsage { get; set; }

        /// <summary>
        /// 内存使用率
        /// </summary>
        public double MemoryUsage { get; set; }

        /// <summary>
        /// 磁盘使用率
        /// </summary>
        public double DiskUsage { get; set; }

        /// <summary>
        /// 活跃连接数
        /// </summary>
        public int ActiveConnections { get; set; }

        /// <summary>
        /// 排队请求数
        /// </summary>
        public int QueuedRequests { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime LastUpdated { get; set; }

        /// <summary>
        /// 最近错误列表
        /// </summary>
        public List<SystemError> RecentErrors { get; set; } = new List<SystemError>();

        /// <summary>
        /// 服务组件状态
        /// </summary>
        public List<ServiceStatusDto> Services { get; set; } = new List<ServiceStatusDto>();
    }
}