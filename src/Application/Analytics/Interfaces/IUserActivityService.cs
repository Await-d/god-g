// // ******************************************************************
// //       /\ /|       @file       IUserActivityService.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 15:37
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-20 13:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Application.Analytics.DTOs;

namespace GodApi.Application.Analytics.Interfaces;

/// <summary>
/// 用户活动服务接口
/// </summary>
public interface IUserActivityService
{
    /// <summary>
    /// 记录用户活动
    /// </summary>
    /// <param name="activityDto">活动数据</param>
    Task LogActivityAsync(UserActivityDto activityDto);

    /// <summary>
    /// 批量记录用户活动
    /// </summary>
    /// <param name="activityDtos">活动数据集合</param>
    Task LogActivitiesBatchAsync(IEnumerable<UserActivityDto> activityDtos);

    /// <summary>
    /// 获取仪表盘统计数据
    /// </summary>
    /// <returns>仪表盘统计数据</returns>
    Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();

    /// <summary>
    /// 获取访问趋势数据
    /// </summary>
    /// <param name="days">天数</param>
    /// <returns>访问趋势数据列表</returns>
    Task<List<AccessTrendDto>> GetAccessTrendsAsync(int days = 7);

    /// <summary>
    /// 获取受欢迎路线数据
    /// </summary>
    /// <param name="limit">限制数量</param>
    /// <returns>受欢迎路线数据列表</returns>
    Task<List<PopularRouteDto>> GetPopularRoutesAsync(int limit = 5);

    /// <summary>
    /// 获取系统状态数据
    /// </summary>
    /// <returns>系统状态数据</returns>
    Task<SystemStatusDto> GetSystemStatusAsync();

    /// <summary>
    /// 获取用户活动历史
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="activityType">活动类型（可选）</param>
    /// <param name="startDate">起始日期（可选）</param>
    /// <param name="endDate">结束日期（可选）</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页记录数</param>
    /// <returns>用户活动历史数据</returns>
    Task<UserActivityHistoryDto> GetUserActivityHistoryAsync(
        Guid userId,
        string? activityType = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 获取会话活动历史
    /// </summary>
    /// <param name="sessionId">会话ID</param>
    /// <param name="activityType">活动类型（可选）</param>
    /// <param name="startDate">起始日期（可选）</param>
    /// <param name="endDate">结束日期（可选）</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页记录数</param>
    /// <returns>会话活动历史数据</returns>
    Task<SessionActivityHistoryDto> GetSessionActivityHistoryAsync(
        string sessionId,
        string? activityType = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 获取资源活动历史
    /// </summary>
    /// <param name="resourceId">资源ID</param>
    /// <param name="resourceType">资源类型（可选）</param>
    /// <param name="startDate">起始日期（可选）</param>
    /// <param name="endDate">结束日期（可选）</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页记录数</param>
    /// <returns>资源活动历史数据</returns>
    Task<ResourceActivityHistoryDto> GetResourceActivityHistoryAsync(
        Guid resourceId,
        string? resourceType = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 20);

    /// <summary>
    /// 获取活动统计数据
    /// </summary>
    /// <param name="startDate">起始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <returns>活动统计数据</returns>
    Task<ActivityStatisticsDto> GetActivityStatisticsAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// 清理过期活动数据
    /// </summary>
    /// <param name="retentionDays">保留天数</param>
    /// <returns>清理的记录数</returns>
    Task<int> CleanupOldActivitiesAsync(int retentionDays);

    /// <summary>
    /// 获取平均响应时间
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>平均响应时间(毫秒)</returns>
    Task<double> GetAverageResponseTimeAsync(DateTime startTime, DateTime endTime);
}