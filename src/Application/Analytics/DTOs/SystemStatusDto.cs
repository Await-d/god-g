using System;
using System.Collections.Generic;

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
        /// CPU使用率(%)
        /// </summary>
        public int CpuUsage { get; set; }

        /// <summary>
        /// 内存使用率(%)
        /// </summary>
        public int MemoryUsage { get; set; }

        /// <summary>
        /// 磁盘使用率(%)
        /// </summary>
        public int DiskUsage { get; set; }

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
        /// 最近错误记录
        /// </summary>
        public List<SystemErrorDto> RecentErrors { get; set; } = new List<SystemErrorDto>();

        /// <summary>
        /// 服务组件状态
        /// </summary>
        public List<ServiceStatusDto> Services { get; set; } = new List<ServiceStatusDto>();
    }

    /// <summary>
    /// 服务状态DTO
    /// </summary>
    public class ServiceStatusDto
    {
        /// <summary>
        /// 服务名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 服务状态: running, warning, stopped
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 运行时间(秒)
        /// </summary>
        public long Uptime { get; set; }
    }
}