using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Domain.Repositories.Analytics;

/// <summary>
/// 性能日志仓储接口
/// </summary>
public interface IPerformanceLogRepository
{
    /// <summary>
    /// 添加性能日志
    /// </summary>
    /// <param name="performanceLog">性能日志实体</param>
    /// <returns>操作结果</returns>
    Task<PerformanceLog> AddAsync(PerformanceLog performanceLog);

    /// <summary>
    /// 批量添加性能日志
    /// </summary>
    /// <param name="performanceLogs">性能日志集合</param>
    /// <returns>操作结果</returns>
    Task<bool> AddBatchAsync(IEnumerable<PerformanceLog> performanceLogs);

    /// <summary>
    /// 获取特定组件的性能日志
    /// </summary>
    /// <param name="componentName">组件名称</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <returns>性能日志集合</returns>
    Task<(List<PerformanceLog> Items, int TotalCount)> GetByComponentAsync(
        string componentName,
        DateTime startTime,
        DateTime endTime,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 获取特定操作的性能日志
    /// </summary>
    /// <param name="operationName">操作名称</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <returns>性能日志集合</returns>
    Task<(List<PerformanceLog> Items, int TotalCount)> GetByOperationAsync(
        string operationName,
        DateTime startTime,
        DateTime endTime,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 获取超过指定持续时间的慢操作日志
    /// </summary>
    /// <param name="thresholdMs">阈值（毫秒）</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="componentName">组件名称</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <returns>性能日志集合</returns>
    Task<(List<PerformanceLog> Items, int TotalCount)> GetSlowOperationsAsync(
        long thresholdMs,
        DateTime startTime,
        DateTime endTime,
        string componentName = null,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 获取特定API路径的性能日志
    /// </summary>
    /// <param name="requestPath">请求路径</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <returns>性能日志集合</returns>
    Task<(List<PerformanceLog> Items, int TotalCount)> GetByRequestPathAsync(
        string requestPath,
        DateTime startTime,
        DateTime endTime,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 获取特定实例的性能日志
    /// </summary>
    /// <param name="instanceId">实例ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <returns>性能日志集合</returns>
    Task<(List<PerformanceLog> Items, int TotalCount)> GetByInstanceIdAsync(
        string instanceId,
        DateTime startTime,
        DateTime endTime,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 计算特定组件的性能统计数据
    /// </summary>
    /// <param name="componentName">组件名称</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>性能统计结果</returns>
    Task<(double AverageDuration, long MaxDuration, long MinDuration, int Count)> GetPerformanceStatisticsAsync(
        string componentName,
        DateTime startTime,
        DateTime endTime);

    /// <summary>
    /// 获取时间段内按组件分组的平均响应时间
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>按组件分组的平均响应时间</returns>
    Task<Dictionary<string, double>> GetAverageResponseTimeByComponentAsync(
        DateTime startTime,
        DateTime endTime);

    /// <summary>
    /// 删除指定日期之前的性能日志
    /// </summary>
    /// <param name="cutoffDate">截止日期</param>
    /// <returns>删除的记录数</returns>
    Task<int> DeleteOlderThanAsync(DateTime cutoffDate);
}