using System;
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
        /// 获取指定时间范围内的API访问统计
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API访问统计数据</returns>
        Task<ApiAccessStatisticsDto> GetApiAccessStatisticsAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取指定端点的API访问统计
        /// </summary>
        /// <param name="path">API路径</param>
        /// <param name="method">HTTP方法</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API访问统计数据</returns>
        Task<ApiAccessStatisticsDto> GetEndpointStatisticsAsync(string path, string method, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取指定IP地址的API访问统计
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API访问统计数据</returns>
        Task<ApiAccessStatisticsDto> GetIpAddressStatisticsAsync(string ipAddress, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取最近一小时的实时统计数据
        /// </summary>
        /// <returns>API访问统计数据</returns>
        Task<ApiAccessStatisticsDto> GetRealTimeStatisticsAsync();

        /// <summary>
        /// 获取性能统计数据
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API性能统计数据</returns>
        Task<ApiAccessStatisticsDto> GetPerformanceStatisticsAsync(DateTime startTime, DateTime endTime);
    }
}