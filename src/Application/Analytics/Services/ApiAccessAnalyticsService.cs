// // ******************************************************************
// //       /\ /|       @file       ApiAccessAnalyticsService.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 15:37
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-20 15:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Analytics;

namespace GodApi.Application.Analytics.Services;

/// <summary>
/// API访问分析服务实现
/// </summary>
public class ApiAccessAnalyticsService : IApiAccessAnalyticsService
{
    private readonly IApiAccessLogRepository _apiAccessLogRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apiAccessLogRepository">API访问日志仓储</param>
    public ApiAccessAnalyticsService(IApiAccessLogRepository apiAccessLogRepository)
    {
        _apiAccessLogRepository = apiAccessLogRepository ?? throw new ArgumentNullException(nameof(apiAccessLogRepository));
    }

    /// <inheritdoc />
    public async Task<ApiAccessStatisticsDto> GetApiAccessStatisticsAsync(DateTime startTime, DateTime endTime)
    {
        var logs = await _apiAccessLogRepository.GetLogsInTimeRangeAsync(startTime, endTime);

        return CreateStatisticsFromLogs(logs, startTime, endTime);
    }

    /// <inheritdoc />
    public async Task<ApiAccessStatisticsDto> GetEndpointStatisticsAsync(string path, string method, DateTime startTime, DateTime endTime)
    {
        var logs = await _apiAccessLogRepository.GetLogsByEndpointAsync(path, method, startTime, endTime);

        return CreateStatisticsFromLogs(logs, startTime, endTime);
    }

    /// <inheritdoc />
    public async Task<ApiAccessStatisticsDto> GetIpAddressStatisticsAsync(string ipAddress, DateTime startTime, DateTime endTime)
    {
        var logs = await _apiAccessLogRepository.GetLogsByIpAddressAsync(ipAddress, startTime, endTime);

        return CreateStatisticsFromLogs(logs, startTime, endTime);
    }

    /// <inheritdoc />
    public async Task<ApiAccessStatisticsDto> GetRealTimeStatisticsAsync()
    {
        var endTime = DateTime.UtcNow;
        var startTime = endTime.AddHours(-1);

        return await GetApiAccessStatisticsAsync(startTime, endTime);
    }

    /// <inheritdoc />
    public async Task<ApiAccessStatisticsDto> GetPerformanceStatisticsAsync(DateTime startTime, DateTime endTime)
    {
        var logs = await _apiAccessLogRepository.GetLogsInTimeRangeAsync(startTime, endTime);

        var statistics = CreateStatisticsFromLogs(logs, startTime, endTime);

        // 可以在这里添加更详细的性能指标计算

        return statistics;
    }

    /// <summary>
    /// 从日志列表创建统计数据
    /// </summary>
    private ApiAccessStatisticsDto CreateStatisticsFromLogs(IEnumerable<Domain.Models.Analytics.ApiAccessLog> logs, DateTime startTime, DateTime endTime)
    {
        var logsList = logs.ToList();

        var result = new ApiAccessStatisticsDto
        {
            StartTime = startTime,
            EndTime = endTime,
            TotalRequests = logsList.Count,
            SuccessfulRequests = logsList.Count(l => l.StatusCode >= 200 && l.StatusCode < 400),
            FailedRequests = logsList.Count(l => l.StatusCode >= 400),
            AverageResponseTime = logsList.Any() ? logsList.Average(l => l.ResponseTimeMs) : 0,
            MaxResponseTime = logsList.Any() ? logsList.Max(l => l.ResponseTimeMs) : 0,
            RequestsByMethod = logsList.GroupBy(l => l.Method)
                .ToDictionary(g => g.Key, g => g.Count()),
            RequestsByStatusCode = logsList.GroupBy(l => l.StatusCode)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        // 计算端点统计
        result.EndpointStatistics = logsList.GroupBy(l => new { l.Path, l.Method })
            .Select(g => new EndpointStat
            {
                Path = g.Key.Path,
                Method = g.Key.Method,
                RequestCount = g.Count(),
                AverageResponseTime = g.Average(l => l.ResponseTimeMs),
                SuccessRate = (double)g.Count(l => l.StatusCode >= 200 && l.StatusCode < 400) / g.Count() * 100
            })
            .OrderByDescending(s => s.RequestCount)
            .ToList();

        // 计算源IP统计
        result.SourceStatistics = logsList.GroupBy(l => l.IpAddress)
            .Select(g => new SourceStat
            {
                IpAddress = g.Key,
                RequestCount = g.Count(),
                LastAccessTime = g.Max(l => l.Timestamp)
            })
            .OrderByDescending(s => s.RequestCount)
            .ToList();

        return result;
    }
}