using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Application.Portal.DTOs
{
    /// <summary>
    /// 门户统计数据传输对象
    /// </summary>
    public class PortalStatisticsDto
    {
        /// <summary>
        /// 系统健康数据
        /// </summary>
        public SystemHealthDto SystemHealth { get; set; }

        /// <summary>
        /// API统计数据
        /// </summary>
        public ApiStatisticsDto ApiStats { get; set; }

        /// <summary>
        /// 用户统计数据
        /// </summary>
        public UserStatisticsDto UserStats { get; set; }

        /// <summary>
        /// 服务统计数据
        /// </summary>
        public ServiceStatisticsDto ServiceStats { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime LastUpdated { get; set; }

        /// <summary>
        /// 数据新鲜度（秒）
        /// </summary>
        public int DataFreshnessSeconds { get; set; }
    }

    /// <summary>
    /// 系统健康数据传输对象
    /// </summary>
    public class SystemHealthDto
    {
        /// <summary>
        /// 系统状态
        /// </summary>
        [Required]
        public string Status { get; set; } = "healthy";

        /// <summary>
        /// 系统运行时间（秒）
        /// </summary>
        public long UptimeSeconds { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double ResponseTime { get; set; }

        /// <summary>
        /// 整体状态
        /// </summary>
        public string Overall { get; set; } = "healthy";

        /// <summary>
        /// 组件状态列表
        /// </summary>
        public ComponentStatusDto[] Components { get; set; }

        /// <summary>
        /// 性能数据
        /// </summary>
        public PerformanceDto Performance { get; set; }

        /// <summary>
        /// 运行时间数据
        /// </summary>
        public UptimeDto Uptime { get; set; }
    }

    /// <summary>
    /// 组件状态数据传输对象
    /// </summary>
    public class ComponentStatusDto
    {
        /// <summary>
        /// 组件名称
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// 组件状态
        /// </summary>
        [Required]
        public string Status { get; set; }

        /// <summary>
        /// 响应时间（可选）
        /// </summary>
        public double? ResponseTime { get; set; }

        /// <summary>
        /// 最后检查时间
        /// </summary>
        public DateTime LastCheck { get; set; }
    }

    /// <summary>
    /// 性能数据传输对象
    /// </summary>
    public class PerformanceDto
    {
        /// <summary>
        /// CPU使用率（可选，门户不公开详细信息）
        /// </summary>
        public double? CpuUsage { get; set; }

        /// <summary>
        /// 内存使用率（可选，门户不公开详细信息）
        /// </summary>
        public double? MemoryUsage { get; set; }

        /// <summary>
        /// 磁盘使用率（可选，门户不公开详细信息）
        /// </summary>
        public double? DiskUsage { get; set; }
    }

    /// <summary>
    /// 运行时间数据传输对象
    /// </summary>
    public class UptimeDto
    {
        /// <summary>
        /// 当前运行时间（秒）
        /// </summary>
        public long CurrentSeconds { get; set; }

        /// <summary>
        /// 可用性百分比
        /// </summary>
        public double PercentageAvailability { get; set; }
    }

    /// <summary>
    /// API统计数据传输对象
    /// </summary>
    public class ApiStatisticsDto
    {
        /// <summary>
        /// API总数
        /// </summary>
        public int TotalAPIs { get; set; }

        /// <summary>
        /// 活跃API数
        /// </summary>
        public int ActiveAPIs { get; set; }

        /// <summary>
        /// 每日请求数
        /// </summary>
        public int DailyRequests { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }
    }

    /// <summary>
    /// 用户统计数据传输对象
    /// </summary>
    public class UserStatisticsDto
    {
        /// <summary>
        /// 用户总数
        /// </summary>
        public int TotalUsers { get; set; }

        /// <summary>
        /// 活跃用户数
        /// </summary>
        public int ActiveUsers { get; set; }

        /// <summary>
        /// 今日新用户数
        /// </summary>
        public int NewUsersToday { get; set; }
    }

    /// <summary>
    /// 服务统计数据传输对象
    /// </summary>
    public class ServiceStatisticsDto
    {
        /// <summary>
        /// 服务可用性百分比
        /// </summary>
        public double Availability { get; set; }

        /// <summary>
        /// 媒体文件总数
        /// </summary>
        public int TotalMediaFiles { get; set; }

        /// <summary>
        /// 已使用存储空间（字符串形式，用于隐私保护）
        /// </summary>
        public string StorageUsed { get; set; }
    }
}