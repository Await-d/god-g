using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Domain.Repositories;

/// <summary>
/// API访问日志仓储接口
/// </summary>
public interface IApiAccessLogRepository : IRepository<ApiAccessLog>
{
    /// <summary>
    /// 根据日期范围获取访问日志
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="routePath">路由路径(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问日志列表</returns>
    Task<List<ApiAccessLog>> GetByDateRangeAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定API令牌的访问日志
    /// </summary>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="startDate">开始日期(可选)</param>
    /// <param name="endDate">结束日期(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问日志列表</returns>
    Task<List<ApiAccessLog>> GetByApiTokenIdAsync(
        Guid apiTokenId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取API访问次数
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="groupBy">分组方式(day/hour)</param>
    /// <param name="routePath">路由路径(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>按时间分组的访问计数</returns>
    Task<Dictionary<DateTime, int>> GetAccessCountsAsync(
        DateTime startDate,
        DateTime endDate,
        string groupBy = "day",
        string routePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取API响应时间统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="routePath">路由路径(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>(平均响应时间, 最大响应时间, 最小响应时间)</returns>
    Task<(long Average, long Max, long Min)> GetResponseTimeStatsAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取API错误率
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="routePath">路由路径(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>(总请求数, 成功请求数, 失败请求数, 错误率)</returns>
    Task<(int Total, int Success, int Failed, double ErrorRate)> GetErrorRateAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取地理访问统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>按国家/地区的访问次数</returns>
    Task<Dictionary<string, int>> GetGeographicalStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取HTTP方法统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>按HTTP方法的访问次数</returns>
    Task<Dictionary<string, int>> GetHttpMethodStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取状态码统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>按状态码的访问次数</returns>
    Task<Dictionary<int, int>> GetStatusCodeStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);
}