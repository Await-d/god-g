using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Analytics;

/// <summary>
/// 分析领域服务接口
/// </summary>
public interface IAnalyticsService : IDomainService
{
    /// <summary>
    /// 记录用户活动
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="activityType">活动类型</param>
    /// <param name="data">活动数据</param>
    /// <param name="timestamp">时间戳</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task TrackActivityAsync(Guid userId, string activityType, IDictionary<string, object> data, DateTime timestamp, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取指定时间范围内的活动统计
    /// </summary>
    /// <param name="activityType">活动类型</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>活动统计数据</returns>
    Task<IDictionary<string, int>> GetActivityStatisticsAsync(string activityType, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取用户活动历史
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="activityTypes">活动类型列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户活动历史</returns>
    Task<IEnumerable<object>> GetUserActivityHistoryAsync(Guid userId, DateTime startDate, DateTime endDate, IEnumerable<string> activityTypes, CancellationToken cancellationToken = default);
} 