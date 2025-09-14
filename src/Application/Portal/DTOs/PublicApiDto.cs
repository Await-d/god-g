using System.ComponentModel.DataAnnotations;

namespace GodApi.Application.Portal.DTOs
{
    /// <summary>
    /// 公开API数据传输对象
    /// </summary>
    public class PublicApiDto
    {
        /// <summary>
        /// API唯一标识
        /// </summary>
        [Required]
        public string Id { get; set; }

        /// <summary>
        /// API名称
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// API描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// API分类
        /// </summary>
        [Required]
        public string Category { get; set; }

        /// <summary>
        /// API状态
        /// </summary>
        [Required]
        public string Status { get; set; }

        /// <summary>
        /// 使用统计
        /// </summary>
        public ApiUsageDto Usage { get; set; }

        /// <summary>
        /// 受欢迎程度（1-5评分）
        /// </summary>
        public double Popularity { get; set; }

        /// <summary>
        /// 文档链接
        /// </summary>
        public string Documentation { get; set; }

        /// <summary>
        /// API端点列表
        /// </summary>
        public ApiEndpointDto[] Endpoints { get; set; }
    }

    /// <summary>
    /// API使用统计数据传输对象
    /// </summary>
    public class ApiUsageDto
    {
        /// <summary>
        /// 今日请求数
        /// </summary>
        public int RequestsToday { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 错误率（0-1之间的小数）
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// 速率限制描述
        /// </summary>
        public string RateLimit { get; set; }
    }

    /// <summary>
    /// API端点数据传输对象
    /// </summary>
    public class ApiEndpointDto
    {
        /// <summary>
        /// HTTP方法
        /// </summary>
        [Required]
        public string Method { get; set; }

        /// <summary>
        /// 端点路径
        /// </summary>
        [Required]
        public string Path { get; set; }

        /// <summary>
        /// 端点描述
        /// </summary>
        public string Description { get; set; }
    }
}