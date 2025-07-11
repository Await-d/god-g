using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Analytics.DTOs;

namespace GodApi.Application.Analytics.Interfaces;

/// <summary>
/// 分析服务接口
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// 获取API访问日志
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="routePath">路由路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>API访问日志列表</returns>
    Task<List<ApiAccessLogDto>> GetApiAccessLogsAsync(
        DateTime startDate,
        DateTime endDate,
        string? routePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取API令牌访问日志
    /// </summary>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>API访问日志列表</returns>
    Task<List<ApiAccessLogDto>> GetApiTokenAccessLogsAsync(
        Guid apiTokenId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取API访问统计数据
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="groupBy">分组方式（day, hour, month）</param>
    /// <param name="routePath">路由路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问统计数据</returns>
    Task<AccessStatisticsDto> GetApiAccessStatisticsAsync(
        DateTime startDate,
        DateTime endDate,
        string? groupBy = "day",
        string? routePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 记录API访问
    /// </summary>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="routePath">路由路径</param>
    /// <param name="httpMethod">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="country">国家</param>
    /// <param name="city">城市</param>
    /// <param name="statusCode">状态码</param>
    /// <param name="responseTime">响应时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问日志ID</returns>
    Task<Guid> LogApiAccessAsync(
        Guid? apiTokenId,
        string routePath,
        string httpMethod,
        string ipAddress,
        string userAgent,
        string country,
        string city,
        int statusCode,
        long responseTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取系统指标
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="category">指标类别</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标列表</returns>
    Task<List<SystemMetricDto>> GetSystemMetricsAsync(
        DateTime startDate,
        DateTime endDate,
        string? category = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取最新系统指标
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标</returns>
    Task<SystemMetricDto> GetLatestSystemMetricAsync(
        string name,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取某类别下的最新系统指标
    /// </summary>
    /// <param name="category">指标类别</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标列表</returns>
    Task<List<SystemMetricDto>> GetLatestSystemMetricsByCategoryAsync(
        string category,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取系统指标统计数据
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标统计数据</returns>
    Task<SystemMetricStatisticsDto> GetSystemMetricStatisticsAsync(
        string name,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 记录系统指标
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="value">指标值</param>
    /// <param name="unit">指标单位</param>
    /// <param name="category">指标类别</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标ID</returns>
    Task<Guid> LogSystemMetricAsync(
        string name,
        string value,
        string unit,
        string category,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有系统指标类别
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标类别列表</returns>
    Task<List<string>> GetAllSystemMetricCategoriesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有系统指标名称
    /// </summary>
    /// <param name="category">指标类别</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标名称列表</returns>
    Task<List<string>> GetAllSystemMetricNamesAsync(
        string? category = null,
        CancellationToken cancellationToken = default);
        
    /// <summary>
    /// 获取系统指标历史
    /// </summary>
    /// <param name="metricName">指标名称</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <returns>系统指标历史数据</returns>
    Task<SystemMetricStatisticsDto> GetSystemMetricHistoryAsync(
        string metricName, 
        DateTime startDate, 
        DateTime endDate);
}