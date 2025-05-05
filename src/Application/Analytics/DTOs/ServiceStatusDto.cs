using System;

namespace GodApi.Application.Analytics.DTOs
{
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
        /// 服务状态
        /// </summary>
        /// <remarks>可能的值: running, stopped, degraded, restarting</remarks>
        public string Status { get; set; }

        /// <summary>
        /// 运行时间（秒）
        /// </summary>
        public long Uptime { get; set; }

        /// <summary>
        /// 格式化后的运行时间
        /// </summary>
        public string FormattedUptime
        {
            get
            {
                var timeSpan = TimeSpan.FromSeconds(Uptime);
                if (timeSpan.TotalDays >= 1)
                {
                    return $"{(int)timeSpan.TotalDays}天 {timeSpan.Hours}小时";
                }
                else if (timeSpan.TotalHours >= 1)
                {
                    return $"{(int)timeSpan.TotalHours}小时 {timeSpan.Minutes}分钟";
                }
                else
                {
                    return $"{timeSpan.Minutes}分钟 {timeSpan.Seconds}秒";
                }
            }
        }

        /// <summary>
        /// 响应时间（毫秒）
        /// </summary>
        public double ResponseTime { get; set; }

        /// <summary>
        /// 最后检查时间
        /// </summary>
        public DateTime LastChecked { get; set; } = DateTime.UtcNow;
    }
}