using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 系统指标仓储接口
/// </summary>
public interface ISystemMetricRepository : IRepository<SystemMetric>
{
    /// <summary>
    /// 获取指定日期范围内的系统指标
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="category">指标类别(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标列表</returns>
    Task<List<SystemMetric>> GetByDateRangeAsync(
        DateTime startDate,
        DateTime endDate,
        string category = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定名称的最新系统指标
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最新系统指标</returns>
    Task<SystemMetric> GetLatestByNameAsync(
        string name,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定类别的所有最新系统指标
    /// </summary>
    /// <param name="category">指标类别</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最新系统指标列表</returns>
    Task<List<SystemMetric>> GetLatestByCategoryAsync(
        string category,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定名称和时间范围的系统指标历史记录
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标历史列表</returns>
    Task<List<SystemMetric>> GetHistoryByNameAsync(
        string name,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取系统指标统计信息
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>统计信息(平均值、最大值、最小值)</returns>
    Task<(string Average, string Max, string Min)> GetMetricStatisticsAsync(
        string name,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有指标类别
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>指标类别列表</returns>
    Task<List<string>> GetAllCategoriesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有指标名称
    /// </summary>
    /// <param name="category">指标类别(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>指标名称列表</returns>
    Task<List<string>> GetAllMetricNamesAsync(
        string category = null,
        CancellationToken cancellationToken = default);
}