using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Domain.Repositories.Analytics
{
    /// <summary>
    /// API访问日志仓储接口
    /// </summary>
    public interface IApiAccessLogRepository
    {
        /// <summary>
        /// 获取指定时间范围内的访问日志
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API访问日志列表</returns>
        Task<IEnumerable<ApiAccessLog>> GetLogsInTimeRangeAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取特定端点的访问日志
        /// </summary>
        /// <param name="path">API路径</param>
        /// <param name="method">HTTP方法</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API访问日志列表</returns>
        Task<IEnumerable<ApiAccessLog>> GetLogsByEndpointAsync(string path, string method, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取特定IP地址的访问日志
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>API访问日志列表</returns>
        Task<IEnumerable<ApiAccessLog>> GetLogsByIpAddressAsync(string ipAddress, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 添加API访问日志
        /// </summary>
        /// <param name="apiAccessLog">API访问日志</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>添加的访问日志ID</returns>
        Task<Guid> AddAsync(ApiAccessLog apiAccessLog, CancellationToken cancellationToken = default);

        /// <summary>
        /// 批量添加API访问日志
        /// </summary>
        /// <param name="apiAccessLogs">API访问日志列表</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>添加的记录数</returns>
        Task<int> AddRangeAsync(IEnumerable<ApiAccessLog> apiAccessLogs, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取指定日期范围内的API访问日志
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="routePath">路由路径</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>API访问日志列表</returns>
        Task<List<ApiAccessLog>> GetByDateRangeAsync(
            DateTime startDate,
            DateTime endDate,
            string routePath = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取指定API令牌的访问日志
        /// </summary>
        /// <param name="apiTokenId">API令牌ID</param>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>API访问日志列表</returns>
        Task<List<ApiAccessLog>> GetByApiTokenIdAsync(
            Guid apiTokenId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取指定日期范围内的访问统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="routePath">路由路径</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>访问统计数据元组(总访问量, 成功请求数, 失败请求数)</returns>
        Task<(int totalAccess, int successfulRequests, int failedRequests)> GetAccessCountsAsync(
            DateTime startDate,
            DateTime endDate,
            string routePath = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取指定日期范围内的响应时间统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="routePath">路由路径</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>响应时间统计数据元组(平均响应时间, 最大响应时间, 最小响应时间)</returns>
        Task<(double average, long max, long min)> GetResponseTimeStatsAsync(
            DateTime startDate,
            DateTime endDate,
            string routePath = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取指定日期范围内按地理位置分组的访问统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>地理位置统计字典 {国家 -> 访问次数}</returns>
        Task<Dictionary<string, int>> GetGeographicalStatsAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取指定日期范围内按时间分组的访问统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="groupBy">分组方式(day, hour, month)</param>
        /// <param name="routePath">路由路径</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>时间分组统计字典 {时间 -> 访问次数}</returns>
        Task<Dictionary<DateTime, int>> GetAccessCountsByTimeAsync(
            DateTime startDate,
            DateTime endDate,
            string groupBy = "day",
            string routePath = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取指定日期范围内独立用户数
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="routePath">路由路径</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>独立用户数</returns>
        Task<int> GetUniqueUserCountAsync(
            DateTime startDate,
            DateTime endDate,
            string routePath = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取IP访问统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>IP访问统计列表</returns>
        Task<List<IpAccessStatDto>> GetIpAccessStatsAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取按小时分组的访问统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>每小时访问统计列表</returns>
        Task<List<HourlyAccessStatDto>> GetHourlyAccessStatsAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取User-Agent统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>User-Agent统计列表</returns>
        Task<List<UserAgentStatDto>> GetUserAgentStatsAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取失败请求列表
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>失败请求列表</returns>
        Task<List<ApiAccessLog>> GetFailedRequestsAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// IP访问统计DTO
    /// </summary>
    public class IpAccessStatDto
    {
        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; } = string.Empty;

        /// <summary>
        /// 请求数量
        /// </summary>
        public int RequestCount { get; set; }
    }

    /// <summary>
    /// 每小时访问统计DTO
    /// </summary>
    public class HourlyAccessStatDto
    {
        /// <summary>
        /// 小时 (0-23)
        /// </summary>
        public int Hour { get; set; }

        /// <summary>
        /// 请求数量
        /// </summary>
        public int RequestCount { get; set; }
    }

    /// <summary>
    /// User-Agent统计DTO
    /// </summary>
    public class UserAgentStatDto
    {
        /// <summary>
        /// User-Agent字符串
        /// </summary>
        public string UserAgent { get; set; } = string.Empty;

        /// <summary>
        /// 请求数量
        /// </summary>
        public int RequestCount { get; set; }
    }

    /// <summary>
    /// 响应时间统计结果
    /// </summary>
    public class ResponseTimeStats
    {
        /// <summary>
        /// 平均响应时间
        /// </summary>
        public double Average { get; set; }

        /// <summary>
        /// 最大响应时间
        /// </summary>
        public double Max { get; set; }

        /// <summary>
        /// 最小响应时间
        /// </summary>
        public double Min { get; set; }
    }

    /// <summary>
    /// 错误率统计结果
    /// </summary>
    public class ErrorRateStats
    {
        /// <summary>
        /// 总请求数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 成功请求数
        /// </summary>
        public int Success { get; set; }

        /// <summary>
        /// 失败请求数
        /// </summary>
        public int Failed { get; set; }

        /// <summary>
        /// 错误率
        /// </summary>
        public double ErrorRate { get; set; }
    }
}