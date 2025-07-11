using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Application.Analytics.DTOs;

namespace GodApi.Application.Analytics.Interfaces
{
    /// <summary>
    /// API访问分析服务接口
    /// </summary>
    public interface IApiAccessAnalyticsService
    {
        /// <summary>
        /// 获取API访问统计数据
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API访问统计数据</returns>
        Task<AccessStatisticsDto> GetApiAccessStatisticsAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取响应时间历史数据
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="interval">采样间隔: minute, hour, day</param>
        /// <returns>响应时间历史数据</returns>
        Task<List<TimeValuePair>> GetResponseTimeHistoryAsync(DateTime startTime, DateTime endTime, string interval);

        /// <summary>
        /// 获取API错误分析数据
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="limit">返回错误最多的接口数量</param>
        /// <returns>API错误分析数据</returns>
        Task<ApiErrorAnalysisDto> GetApiErrorAnalysisAsync(DateTime startTime, DateTime endTime, int limit);

        /// <summary>
        /// 获取特定API的访问分析
        /// </summary>
        /// <param name="path">API路径</param>
        /// <param name="method">HTTP方法</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>特定API的访问分析数据</returns>
        Task<ApiEndpointAnalysisDto> GetApiEndpointAnalysisAsync(string path, string method, DateTime startTime, DateTime endTime);
    }

    /// <summary>
    /// API端点分析DTO
    /// </summary>
    public class ApiEndpointAnalysisDto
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
        /// 总调用次数
        /// </summary>
        public int TotalCalls { get; set; }

        /// <summary>
        /// 平均响应时间(毫秒)
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 最大响应时间(毫秒)
        /// </summary>
        public double MaxResponseTime { get; set; }

        /// <summary>
        /// 最小响应时间(毫秒)
        /// </summary>
        public double MinResponseTime { get; set; }

        /// <summary>
        /// 错误次数
        /// </summary>
        public int ErrorCount { get; set; }

        /// <summary>
        /// 错误率(%)
        /// </summary>
        public double ErrorRate => TotalCalls > 0 ? Math.Round((double)ErrorCount / TotalCalls * 100, 2) : 0;

        /// <summary>
        /// 访问用户数
        /// </summary>
        public int UniqueUsers { get; set; }

        /// <summary>
        /// 每小时调用次数统计
        /// </summary>
        public Dictionary<int, int> CallsPerHour { get; set; } = new Dictionary<int, int>();

        /// <summary>
        /// 常见状态码统计
        /// </summary>
        public Dictionary<int, int> StatusCodeCounts { get; set; } = new Dictionary<int, int>();
    }
}