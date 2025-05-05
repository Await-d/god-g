// // ******************************************************************
// //       /\ /|       @file       AnalyticsService.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 19:23
// //    *(__\_\        @Copyright  Copyright (c) , 2025-03-29 14:03 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Analytics;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Analytics.Services;

/// <summary>
/// 分析服务实现
/// </summary>
public class AnalyticsService : IAnalyticsService
{
    private readonly IApiAccessLogRepository _apiAccessLogRepository;
    private readonly IMapper _mapper;
    private readonly ISystemMetricRepository _systemMetricRepository;
    private readonly ILogger<AnalyticsService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apiAccessLogRepository">API访问日志仓储</param>
    /// <param name="systemMetricRepository">系统指标仓储</param>
    /// <param name="mapper">AutoMapper映射器</param>
    /// <param name="logger">Logger</param>
    public AnalyticsService(
        IApiAccessLogRepository apiAccessLogRepository,
        ISystemMetricRepository systemMetricRepository,
        IMapper mapper,
        ILogger<AnalyticsService> logger)
    {
        _apiAccessLogRepository = apiAccessLogRepository ?? throw new ArgumentNullException(nameof(apiAccessLogRepository));
        _systemMetricRepository = systemMetricRepository ?? throw new ArgumentNullException(nameof(systemMetricRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<List<ApiAccessLogDto>> GetApiAccessLogsAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var logs = await _apiAccessLogRepository.GetByDateRangeAsync(
            startDate,
            endDate,
            routePath,
            cancellationToken);

        return _mapper.Map<List<ApiAccessLogDto>>(logs);
    }

    /// <inheritdoc />
    public async Task<List<ApiAccessLogDto>> GetApiTokenAccessLogsAsync(
        Guid apiTokenId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var logs = await _apiAccessLogRepository.GetByApiTokenIdAsync(
            apiTokenId,
            startDate,
            endDate,
            cancellationToken);

        return _mapper.Map<List<ApiAccessLogDto>>(logs);
    }

    /// <inheritdoc />
    public async Task<AccessStatisticsDto> GetApiAccessStatisticsAsync(
        DateTime startDate,
        DateTime endDate,
        string groupBy = "day",
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation($"Getting API access statistics from {startDate} to {endDate} grouped by {groupBy}");

        // 获取分组访问计数
        var accessCountsByDate = await _apiAccessLogRepository.GetAccessCountsByTimeAsync(
            startDate,
            endDate,
            groupBy,
            routePath,
            cancellationToken);

        // 转换为字符串键的字典
        var accessCounts = new Dictionary<string, int>();
        foreach (var kvp in accessCountsByDate)
        {
            string key = kvp.Key.ToString("yyyy-MM-dd");
            if (groupBy.Equals("hour", StringComparison.OrdinalIgnoreCase))
            {
                key = kvp.Key.ToString("yyyy-MM-dd HH:00");
            }
            else if (groupBy.Equals("month", StringComparison.OrdinalIgnoreCase))
            {
                key = kvp.Key.ToString("yyyy-MM");
            }
            accessCounts[key] = kvp.Value;
        }

        // 获取独立访问用户数
        var uniqueUsers = await _apiAccessLogRepository.GetUniqueUserCountAsync(
            startDate,
            endDate,
            routePath,
            cancellationToken);

        // 获取访问统计数据
        var accessStats = await _apiAccessLogRepository.GetAccessCountsAsync(
            startDate,
            endDate,
            routePath,
            cancellationToken);

        // 获取响应时间统计
        var responseTimeStats = await _apiAccessLogRepository.GetResponseTimeStatsAsync(
            startDate,
            endDate,
            routePath,
            cancellationToken);

        // 获取地理位置统计
        var geoStats = await _apiAccessLogRepository.GetGeographicalStatsAsync(
            startDate,
            endDate,
            cancellationToken);

        // 计算错误率
        double errorRate = 0;
        if (accessStats.totalAccess > 0) errorRate = (double)accessStats.failedRequests / accessStats.totalAccess * 100;

        return new AccessStatisticsDto
        {
            StartTime = startDate,
            EndTime = endDate,
            StartDate = startDate,
            EndDate = endDate,
            AccessCounts = accessCounts,
            AverageResponseTime = responseTimeStats.average,
            MaxResponseTime = responseTimeStats.max,
            MinResponseTime = responseTimeStats.min,
            TotalRequests = accessStats.totalAccess,
            TotalAccess = accessStats.totalAccess,
            UniqueUsers = uniqueUsers,
            ErrorCount = accessStats.failedRequests,
            SuccessfulRequests = accessStats.successfulRequests,
            FailedRequests = accessStats.failedRequests,
            ErrorRate = errorRate,
            GeographicalStats = geoStats
        };
    }

    /// <inheritdoc />
    public async Task<Guid> LogApiAccessAsync(
        Guid? apiTokenId,
        string routePath,
        string httpMethod,
        string ipAddress,
        string userAgent,
        string country,
        string city,
        int statusCode,
        long responseTime,
        CancellationToken cancellationToken = default)
    {
        // 创建新的API访问日志，根据更新后的构造函数
        var accessLog = new ApiAccessLog(
            routePath,    // 请求路径
            httpMethod,   // HTTP方法
            statusCode,   // 状态码
            responseTime, // 响应时间
            userAgent,    // 用户代理
            ipAddress,    // IP地址
            null,         // 用户ID
            apiTokenId,   // API令牌ID
            null,         // 请求体
            null,         // 响应体
            null,         // 错误信息
            country       // 国家代码
        );

        return await _apiAccessLogRepository.AddAsync(accessLog, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SystemMetricDto>> GetSystemMetricsAsync(
        DateTime startDate,
        DateTime endDate,
        string category = null,
        CancellationToken cancellationToken = default)
    {
        var metrics = await _systemMetricRepository.GetByDateRangeAsync(
            startDate,
            endDate,
            category,
            cancellationToken);

        return _mapper.Map<List<SystemMetricDto>>(metrics);
    }

    /// <inheritdoc />
    public async Task<SystemMetricDto> GetLatestSystemMetricAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var metric = await _systemMetricRepository.GetLatestByNameAsync(name, cancellationToken);
        return _mapper.Map<SystemMetricDto>(metric);
    }

    /// <inheritdoc />
    public async Task<List<SystemMetricDto>> GetLatestSystemMetricsByCategoryAsync(
        string category,
        CancellationToken cancellationToken = default)
    {
        var metrics = await _systemMetricRepository.GetLatestByCategoryAsync(category, cancellationToken);
        return _mapper.Map<List<SystemMetricDto>>(metrics);
    }

    /// <inheritdoc />
    public async Task<SystemMetricStatisticsDto> GetSystemMetricStatisticsAsync(
        string name,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        // 获取指标历史数据
        var metrics = await _systemMetricRepository.GetHistoryByNameAsync(
            name, startDate, endDate, cancellationToken);

        if (metrics == null || !metrics.Any()) return null;

        // 获取指标统计信息
        var metricStats = await _systemMetricRepository.GetMetricStatisticsAsync(
            name, startDate, endDate, cancellationToken);

        // 创建时间序列数据
        var timeSeriesList = new List<SystemMetricTimeSeriesDto>();
        foreach (var metric in metrics)
        {
            var timeSeriesDto = new SystemMetricTimeSeriesDto
            {
                Timestamp = metric.Timestamp,
                Value = double.TryParse(metric.Value, out double val) ? val : 0
            };
            timeSeriesList.Add(timeSeriesDto);
        }

        var statistics = new SystemMetricStatisticsDto
        {
            MetricName = name,
            Category = metrics.FirstOrDefault()?.Category,
            Unit = metrics.FirstOrDefault()?.Unit,
            AverageValue = Convert.ToDouble(metricStats.Average),
            MaxValue = Convert.ToDouble(metricStats.Max),
            MinValue = Convert.ToDouble(metricStats.Min),
            StartDate = startDate,
            EndDate = endDate,
            TimeSeries = timeSeriesList
        };

        return statistics;
    }

    /// <inheritdoc />
    public async Task<Guid> LogSystemMetricAsync(
        string name,
        string value,
        string unit,
        string category,
        CancellationToken cancellationToken = default)
    {
        var metric = new SystemMetric(name, value, unit, category);
        await _systemMetricRepository.AddAsync(metric, cancellationToken);
        return metric.Id;
    }

    /// <inheritdoc />
    public async Task<List<string>> GetAllSystemMetricCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _systemMetricRepository.GetAllCategoriesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<string>> GetAllSystemMetricNamesAsync(
        string category = null,
        CancellationToken cancellationToken = default)
    {
        return await _systemMetricRepository.GetAllMetricNamesAsync(category, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SystemMetricStatisticsDto> GetSystemMetricHistoryAsync(string metricName, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation($"Getting metric history for {metricName} from {startDate} to {endDate}");

        var metrics = await _systemMetricRepository.GetHistoryByNameAsync(metricName, startDate, endDate);
        if (metrics == null || !metrics.Any())
        {
            _logger.LogWarning($"No metrics found for {metricName} between {startDate} and {endDate}");
            return new SystemMetricStatisticsDto
            {
                MetricName = metricName,
                StartDate = startDate,
                EndDate = endDate,
                MinValue = 0,
                MaxValue = 0,
                AverageValue = 0,
                TimeSeries = new List<SystemMetricTimeSeriesDto>()
            };
        }

        // 计算统计数据
        double minValue = 0, maxValue = 0, avgValue = 0;

        try
        {
            // 尝试解析数值类型指标
            var numericMetrics = metrics.Where(m => double.TryParse(m.Value, out _)).ToList();
            if (numericMetrics.Any())
            {
                var numericValues = numericMetrics.Select(m => double.Parse(m.Value)).ToList();
                minValue = numericValues.Min();
                maxValue = numericValues.Max();
                avgValue = numericValues.Average();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error calculating statistics for metric {metricName}");
        }

        // 创建时间序列数据
        var timeSeriesList = new List<SystemMetricTimeSeriesDto>();
        foreach (var metric in metrics.OrderBy(m => m.Timestamp))
        {
            timeSeriesList.Add(new SystemMetricTimeSeriesDto
            {
                Timestamp = metric.Timestamp,
                Value = double.TryParse(metric.Value, out double val) ? val : 0
            });
        }

        return new SystemMetricStatisticsDto
        {
            MetricName = metricName,
            StartDate = startDate,
            EndDate = endDate,
            MinValue = minValue,
            MaxValue = maxValue,
            AverageValue = avgValue,
            TimeSeries = timeSeriesList
        };
    }
}