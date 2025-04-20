namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// HTTP状态码统计数据传输对象
    /// </summary>
    public class StatusCodeStatDto
    {
        /// <summary>
        /// HTTP状态码
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// 状态码描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 出现次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 占总请求的百分比
        /// </summary>
        public double Percentage { get; set; }
    }
}