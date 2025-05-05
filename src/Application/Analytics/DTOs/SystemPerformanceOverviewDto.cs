using System;

namespace GodApi.Api.Models.Responses
{
    /// <summary>
    /// 系统性能概览DTO
    /// </summary>
    public class SystemPerformanceOverviewDto
    {
        /// <summary>
        /// CPU信息
        /// </summary>
        public CpuInfoDto Cpu { get; set; } = new CpuInfoDto();

        /// <summary>
        /// 内存信息
        /// </summary>
        public MemoryInfoDto Memory { get; set; } = new MemoryInfoDto();

        /// <summary>
        /// 磁盘信息
        /// </summary>
        public DiskInfoDto Disk { get; set; } = new DiskInfoDto();

        /// <summary>
        /// 网络信息
        /// </summary>
        public NetworkInfoDto Network { get; set; } = new NetworkInfoDto();

        /// <summary>
        /// 系统运行时间(秒)
        /// </summary>
        public long Uptime { get; set; }

        /// <summary>
        /// 数据更新时间
        /// </summary>
        public DateTime LastUpdateTime { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// CPU信息DTO
    /// </summary>
    public class CpuInfoDto
    {
        /// <summary>
        /// CPU使用率(%)
        /// </summary>
        public double Usage { get; set; }

        /// <summary>
        /// CPU核心数
        /// </summary>
        public int CoreCount { get; set; }

        /// <summary>
        /// CPU温度(℃)
        /// </summary>
        public double? Temperature { get; set; }
    }

    /// <summary>
    /// 内存信息DTO
    /// </summary>
    public class MemoryInfoDto
    {
        /// <summary>
        /// 总内存(MB)
        /// </summary>
        public long Total { get; set; }

        /// <summary>
        /// 已用内存(MB)
        /// </summary>
        public long Used { get; set; }

        /// <summary>
        /// 内存使用率(%)
        /// </summary>
        public double Usage { get; set; }

        /// <summary>
        /// 交换空间信息
        /// </summary>
        public SwapInfoDto Swap { get; set; } = new SwapInfoDto();
    }

    /// <summary>
    /// 交换空间信息DTO
    /// </summary>
    public class SwapInfoDto
    {
        /// <summary>
        /// 交换空间总量(MB)
        /// </summary>
        public long Total { get; set; }

        /// <summary>
        /// 已用交换空间(MB)
        /// </summary>
        public long Used { get; set; }

        /// <summary>
        /// 交换空间使用率(%)
        /// </summary>
        public double Usage { get; set; }
    }

    /// <summary>
    /// 磁盘信息DTO
    /// </summary>
    public class DiskInfoDto
    {
        /// <summary>
        /// 总磁盘空间(MB)
        /// </summary>
        public long Total { get; set; }

        /// <summary>
        /// 已用磁盘空间(MB)
        /// </summary>
        public long Used { get; set; }

        /// <summary>
        /// 磁盘使用率(%)
        /// </summary>
        public double Usage { get; set; }

        /// <summary>
        /// 每秒IO操作数
        /// </summary>
        public int Iops { get; set; }

        /// <summary>
        /// 读取速度(MB/s)
        /// </summary>
        public double ReadSpeed { get; set; }

        /// <summary>
        /// 写入速度(MB/s)
        /// </summary>
        public double WriteSpeed { get; set; }
    }

    /// <summary>
    /// 网络信息DTO
    /// </summary>
    public class NetworkInfoDto
    {
        /// <summary>
        /// 入站流量(MB/s)
        /// </summary>
        public double Inbound { get; set; }

        /// <summary>
        /// 出站流量(MB/s)
        /// </summary>
        public double Outbound { get; set; }

        /// <summary>
        /// 当前连接数
        /// </summary>
        public int Connections { get; set; }
    }
}