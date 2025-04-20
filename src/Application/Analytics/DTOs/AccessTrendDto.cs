using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 访问趋势DTO
    /// </summary>
    public class AccessTrendDto
    {
        /// <summary>
        /// 时间点列表
        /// </summary>
        public List<string> Timestamps { get; set; } = new List<string>();

        /// <summary>
        /// 对应时间点的访问量
        /// </summary>
        public List<int> AccessCounts { get; set; } = new List<int>();

        /// <summary>
        /// 对应时间点的平均响应时间
        /// </summary>
        public List<int> ResponseTimes { get; set; } = new List<int>();

        /// <summary>
        /// 对应时间点的错误率
        /// </summary>
        public List<double> ErrorRates { get; set; } = new List<double>();
    }
}