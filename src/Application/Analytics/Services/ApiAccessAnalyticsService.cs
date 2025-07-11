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
    private readonly IUserActivityRepository _userActivityRepository;

    // 缓存，减少重复计算
    private Dictionary<string, object> _cache = new Dictionary<string, object>();
    private Dictionary<string, DateTime> _cacheExpiration = new Dictionary<string, DateTime>();

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apiAccessLogRepository">API访问日志仓储</param>
    /// <param name="userActivityRepository">用户活动仓储</param>
    public ApiAccessAnalyticsService(
        IApiAccessLogRepository apiAccessLogRepository,
        IUserActivityRepository userActivityRepository)
    {
        _apiAccessLogRepository = apiAccessLogRepository ?? throw new ArgumentNullException(nameof(apiAccessLogRepository));
        _userActivityRepository = userActivityRepository ?? throw new ArgumentNullException(nameof(userActivityRepository));
    }

    /// <inheritdoc />
    public async Task<AccessStatisticsDto> GetApiAccessStatisticsAsync(DateTime startTime, DateTime endTime)
    {
        // 创建缓存键
        string cacheKey = $"api_stats_{startTime:yyyyMMddHHmm}_{endTime:yyyyMMddHHmm}";

        // 检查缓存
        if (_cache.TryGetValue(cacheKey, out var cachedData) &&
            _cacheExpiration.TryGetValue(cacheKey, out var expirationTime) &&
            DateTime.UtcNow < expirationTime)
        {
            return (AccessStatisticsDto)cachedData;
        }

        // 获取日志数据
        var logs = await _apiAccessLogRepository.GetLogsInTimeRangeAsync(startTime, endTime);
        var logsList = logs.ToList();

        // 获取唯一用户数
        int uniqueUsers = await _userActivityRepository.GetUniqueActiveUsersCountAsync(startTime, endTime);

        // 创建结果对象
        var result = new AccessStatisticsDto
        {
            StartTime = startTime,
            EndTime = endTime,
            TotalRequests = logsList.Count,
            UniqueUsers = uniqueUsers,
            ErrorCount = logsList.Count(l => l.StatusCode >= 400),
            AverageResponseTime = logsList.Any() ? logsList.Average(l => l.ResponseTimeMs) : 0
        };

        // 计算热门接口
        result.TopEndpoints = logsList
            .GroupBy(l => new { l.Path, l.Method })
            .Select(g => new ApiEndpointUsageDto
            {
                Path = g.Key.Path,
                Method = g.Key.Method,
                CallCount = g.Count(),
                AverageResponseTime = g.Average(l => l.ResponseTimeMs),
                ErrorCount = g.Count(l => l.StatusCode >= 400)
            })
            .OrderByDescending(e => e.CallCount)
            .Take(10)
            .ToList();

        // 计算每小时请求数
        result.RequestsPerHour = logsList
            .GroupBy(l => l.Timestamp.Hour)
            .ToDictionary(g => g.Key, g => g.Count());

        // 更新缓存
        _cache[cacheKey] = result;
        _cacheExpiration[cacheKey] = DateTime.UtcNow.AddMinutes(15); // 缓存15分钟

        return result;
    }

    /// <inheritdoc />
    public async Task<List<TimeValuePair>> GetResponseTimeHistoryAsync(DateTime startTime, DateTime endTime, string interval)
    {
        // 创建缓存键
        string cacheKey = $"response_time_{startTime:yyyyMMddHHmm}_{endTime:yyyyMMddHHmm}_{interval}";

        // 检查缓存
        if (_cache.TryGetValue(cacheKey, out var cachedData) &&
            _cacheExpiration.TryGetValue(cacheKey, out var expirationTime) &&
            DateTime.UtcNow < expirationTime)
        {
            return (List<TimeValuePair>)cachedData;
        }

        // 获取日志数据
        var logs = await _apiAccessLogRepository.GetLogsInTimeRangeAsync(startTime, endTime);
        var logsList = logs.ToList();

        // 确定时间间隔
        TimeSpan timeInterval = GetTimeInterval(interval);

        // 生成时间点
        var timePoints = GenerateTimePoints(startTime, endTime, timeInterval);

        // 计算每个时间点的平均响应时间
        var result = new List<TimeValuePair>();

        foreach (var timePoint in timePoints)
        {
            var nextTimePoint = timePoint.Add(timeInterval);
            var logsInInterval = logsList.Where(l => l.Timestamp >= timePoint && l.Timestamp < nextTimePoint).ToList();
            var avgResponseTime = logsInInterval.Any() ? logsInInterval.Average(l => l.ResponseTimeMs) : 0;

            result.Add(new TimeValuePair
            {
                Timestamp = timePoint,
                Value = avgResponseTime
            });
        }

        // 更新缓存
        _cache[cacheKey] = result;
        _cacheExpiration[cacheKey] = DateTime.UtcNow.AddMinutes(15); // 缓存15分钟

        return result;
    }

    /// <inheritdoc />
    public async Task<ApiErrorAnalysisDto> GetApiErrorAnalysisAsync(DateTime startTime, DateTime endTime, int limit)
    {
        // 创建缓存键
        string cacheKey = $"error_analysis_{startTime:yyyyMMddHHmm}_{endTime:yyyyMMddHHmm}_{limit}";

        // 检查缓存
        if (_cache.TryGetValue(cacheKey, out var cachedData) &&
            _cacheExpiration.TryGetValue(cacheKey, out var expirationTime) &&
            DateTime.UtcNow < expirationTime)
        {
            return (ApiErrorAnalysisDto)cachedData;
        }

        // 获取日志数据
        var logs = await _apiAccessLogRepository.GetLogsInTimeRangeAsync(startTime, endTime);
        var logsList = logs.ToList();

        // 找出错误请求
        var errorLogs = logsList.Where(l => l.StatusCode >= 400).ToList();

        // 创建结果对象
        var result = new ApiErrorAnalysisDto
        {
            TotalErrors = errorLogs.Count,
            ErrorRate = logsList.Count > 0 ? (double)errorLogs.Count / logsList.Count * 100 : 0
        };

        // 计算状态码统计
        result.StatusCodeCounts = errorLogs
            .GroupBy(l => l.StatusCode)
            .ToDictionary(g => g.Key, g => g.Count());

        // 计算每小时错误数
        result.ErrorsPerHour = errorLogs
            .GroupBy(l => l.Timestamp.Hour)
            .ToDictionary(g => g.Key, g => g.Count());

        // 计算错误最多的接口
        result.TopErrorEndpoints = errorLogs
            .GroupBy(l => new { l.Path, l.Method })
            .Select(g => new ApiEndpointErrorDto
            {
                Path = g.Key.Path,
                Method = g.Key.Method,
                ErrorCount = g.Count(),
                TotalCalls = logsList.Count(l => l.Path == g.Key.Path && l.Method == g.Key.Method),
                MostCommonStatusCode = g.GroupBy(l => l.StatusCode)
                    .OrderByDescending(sg => sg.Count())
                    .First().Key
            })
            .OrderByDescending(e => e.ErrorCount)
            .Take(limit)
            .ToList();

        // 获取系统错误记录
        var systemErrors = await _userActivityRepository.GetRecentErrorsAsync(limit);

        // 计算常见错误类型
        result.CommonErrorTypes = systemErrors
            .Where(e => e.ErrorType != null)
            .GroupBy(e => e.ErrorType)
            .Select(g => new ErrorTypeStatDto
            {
                Type = g.Key,
                Count = g.Count(),
                Percentage = systemErrors.Count > 0 ? (double)g.Count() / systemErrors.Count * 100 : 0
            })
            .OrderByDescending(e => e.Count)
            .Take(10)
            .ToList();

        // 最近错误列表
        result.RecentErrors = systemErrors
            .Select(e => new ApiErrorDetailDto
            {
                Id = e.Id.ToString(),
                Timestamp = e.Timestamp,
                Path = e.RequestPath ?? "",
                Method = e.RequestMethod ?? "",
                StatusCode = e.StatusCode,
                ErrorType = e.ErrorType ?? "",
                Message = e.Message ?? "",
                UserId = e.UserId.HasValue ? e.UserId.Value.ToString() : ""
            })
            .Take(limit)
            .ToList();

        // 更新缓存
        _cache[cacheKey] = result;
        _cacheExpiration[cacheKey] = DateTime.UtcNow.AddMinutes(15); // 缓存15分钟

        return result;
    }

    /// <inheritdoc />
    public async Task<ApiEndpointAnalysisDto> GetApiEndpointAnalysisAsync(string path, string method, DateTime startTime, DateTime endTime)
    {
        // 创建缓存键
        string cacheKey = $"endpoint_analysis_{path}_{method}_{startTime:yyyyMMddHHmm}_{endTime:yyyyMMddHHmm}";

        // 检查缓存
        if (_cache.TryGetValue(cacheKey, out var cachedData) &&
            _cacheExpiration.TryGetValue(cacheKey, out var expirationTime) &&
            DateTime.UtcNow < expirationTime)
        {
            return (ApiEndpointAnalysisDto)cachedData;
        }

        // 获取特定端点的日志
        var logs = await _apiAccessLogRepository.GetLogsByEndpointAsync(path, method, startTime, endTime);
        var logsList = logs.ToList();

        // 创建结果对象
        var result = new ApiEndpointAnalysisDto
        {
            Path = path,
            Method = method,
            TotalCalls = logsList.Count,
            UniqueUsers = logsList.Select(l => l.UserId).Distinct().Count()
        };

        // 响应时间分析
        if (logsList.Any())
        {
            result.AverageResponseTime = logsList.Average(l => l.ResponseTimeMs);
            result.MaxResponseTime = logsList.Max(l => l.ResponseTimeMs);
            result.MinResponseTime = logsList.Min(l => l.ResponseTimeMs);
        }

        // 错误分析
        result.ErrorCount = logsList.Count(l => l.StatusCode >= 400);

        // 每小时调用统计
        result.CallsPerHour = logsList
            .GroupBy(l => l.Timestamp.Hour)
            .ToDictionary(g => g.Key, g => g.Count());

        // 状态码统计
        result.StatusCodeCounts = logsList
            .GroupBy(l => l.StatusCode)
            .ToDictionary(g => g.Key, g => g.Count());

        // 更新缓存
        _cache[cacheKey] = result;
        _cacheExpiration[cacheKey] = DateTime.UtcNow.AddMinutes(15); // 缓存15分钟

        return result;
    }

    #region 辅助方法

    /// <summary>
    /// 根据间隔类型获取时间间隔
    /// </summary>
    private TimeSpan GetTimeInterval(string interval)
    {
        return interval.ToLower() switch
        {
            "minute" => TimeSpan.FromMinutes(1),
            "hour" => TimeSpan.FromHours(1),
            "day" => TimeSpan.FromDays(1),
            _ => TimeSpan.FromHours(1) // 默认为小时
        };
    }

    /// <summary>
    /// 生成时间点列表
    /// </summary>
    private List<DateTime> GenerateTimePoints(DateTime startTime, DateTime endTime, TimeSpan interval)
    {
        var result = new List<DateTime>();
        DateTime current = startTime;

        while (current <= endTime)
        {
            result.Add(current);
            current = current.Add(interval);
        }

        return result;
    }

    #endregion
}