using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// API错误分析DTO
    /// </summary>
    public class ApiErrorAnalysisDto
    {
        /// <summary>
        /// 总错误数
        /// </summary>
        public int TotalErrors { get; set; }

        /// <summary>
        /// 错误率(%)
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// 按状态码统计
        /// </summary>
        public Dictionary<int, int> StatusCodeCounts { get; set; } = new Dictionary<int, int>();

        /// <summary>
        /// 每小时错误数统计
        /// </summary>
        public Dictionary<int, int> ErrorsPerHour { get; set; } = new Dictionary<int, int>();

        /// <summary>
        /// 错误最多的接口列表
        /// </summary>
        public List<ApiEndpointErrorDto> TopErrorEndpoints { get; set; } = new List<ApiEndpointErrorDto>();

        /// <summary>
        /// 常见错误类型统计
        /// </summary>
        public List<ErrorTypeStatDto> CommonErrorTypes { get; set; } = new List<ErrorTypeStatDto>();

        /// <summary>
        /// 最近错误列表
        /// </summary>
        public List<ApiErrorDetailDto> RecentErrors { get; set; } = new List<ApiErrorDetailDto>();
    }

    /// <summary>
    /// API端点错误DTO
    /// </summary>
    public class ApiEndpointErrorDto
    {
        /// <summary>
        /// 端点路径
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// HTTP方法
        /// </summary>
        public string Method { get; set; } = string.Empty;

        /// <summary>
        /// 错误次数
        /// </summary>
        public int ErrorCount { get; set; }

        /// <summary>
        /// 总调用次数
        /// </summary>
        public int TotalCalls { get; set; }

        /// <summary>
        /// 错误率(%)
        /// </summary>
        public double ErrorRate => TotalCalls > 0 ? Math.Round((double)ErrorCount / TotalCalls * 100, 2) : 0;

        /// <summary>
        /// 最常见的状态码
        /// </summary>
        public int MostCommonStatusCode { get; set; }
    }

    /// <summary>
    /// 错误类型统计DTO
    /// </summary>
    public class ErrorTypeStatDto
    {
        /// <summary>
        /// 错误类型
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// 出现次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 占比(%)
        /// </summary>
        public double Percentage { get; set; }
    }

    /// <summary>
    /// API错误详情DTO
    /// </summary>
    public class ApiErrorDetailDto
    {
        /// <summary>
        /// 错误ID
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 端点路径
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// HTTP方法
        /// </summary>
        public string Method { get; set; } = string.Empty;

        /// <summary>
        /// 状态码
        /// </summary>
        public int? StatusCode { get; set; }

        /// <summary>
        /// 错误类型
        /// </summary>
        public string ErrorType { get; set; } = string.Empty;

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 用户ID
        /// </summary>
        public string UserId { get; set; } = string.Empty;
    }
}