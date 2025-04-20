namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// IP地址统计数据传输对象
    /// </summary>
    public class IpAddressStatDto
    {
        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// 请求次数
        /// </summary>
        public int RequestCount { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 最后访问时间
        /// </summary>
        public System.DateTime LastAccessTime { get; set; }

        /// <summary>
        /// 地理位置信息（可选）
        /// </summary>
        public string GeoLocation { get; set; }
    }
}