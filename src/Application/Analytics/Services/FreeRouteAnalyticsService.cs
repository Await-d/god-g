// // ******************************************************************
// //       /\ /|       @file       FreeRouteAnalyticsService.cs
// //       \ V/        @brief      免费路由分析服务
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Content.DTOs;
using GodApi.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Analytics.Services;

/// <summary>
/// 免费路由分析服务接口
/// </summary>
public interface IFreeRouteAnalyticsService
{
    /// <summary>
    /// 获取免费路由使用趋势分析
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="granularity">时间粒度</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用趋势数据</returns>
    Task<IEnumerable<UsageTrendDataDto>> GetUsageTrendAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        TimeGranularityDto granularity = TimeGranularityDto.Day,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取免费路由热门IP分析
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="topCount">返回前N个</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP使用统计</returns>
    Task<IEnumerable<IpUsageStatisticDto>> GetTopIpAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        int topCount = 10,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取免费路由响应状态分析
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应状态统计</returns>
    Task<IEnumerable<ResponseStatusStatisticDto>> GetResponseStatusAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取免费路由性能分析
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>性能分析数据</returns>
    Task<FreeRoutePerformanceAnalysisDto> GetPerformanceAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取免费路由配额使用率分析
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额使用率分析</returns>
    Task<QuotaUsageAnalysisDto> GetQuotaUsageAnalysisAsync(
        Guid routeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有免费路由的概览分析
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>免费路由概览分析</returns>
    Task<FreeRoutesOverviewAnalysisDto> GetFreeRoutesOverviewAsync(
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户代理类型分析
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户代理类型统计</returns>
    Task<IEnumerable<UserAgentTypeStatisticDto>> GetUserAgentAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成免费路由使用报表
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="includeDetails">是否包含详细信息</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用报表</returns>
    Task<FreeRouteUsageReportDto> GenerateUsageReportAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        bool includeDetails = false,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 免费路由分析服务实现
/// </summary>
/// <remarks>
/// 提供免费路由的统计分析功能，包括使用趋势、性能分析、配额使用率等。
/// 集成现有的分析基础设施，确保数据准确性和查询性能。
/// </remarks>
public class FreeRouteAnalyticsService : IFreeRouteAnalyticsService
{
    private readonly IFreeRouteRepository _freeRouteRepository;
    private readonly ICustomRouteRepository _customRouteRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<FreeRouteAnalyticsService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="freeRouteRepository">免费路由仓储</param>
    /// <param name="customRouteRepository">自定义路由仓储</param>
    /// <param name="mapper">对象映射器</param>
    /// <param name="logger">日志记录器</param>
    public FreeRouteAnalyticsService(
        IFreeRouteRepository freeRouteRepository,
        ICustomRouteRepository customRouteRepository,
        IMapper mapper,
        ILogger<FreeRouteAnalyticsService> logger)
    {
        _freeRouteRepository = freeRouteRepository ?? throw new ArgumentNullException(nameof(freeRouteRepository));
        _customRouteRepository = customRouteRepository ?? throw new ArgumentNullException(nameof(customRouteRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UsageTrendDataDto>> GetUsageTrendAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        TimeGranularityDto granularity = TimeGranularityDto.Day,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ValidateDateRange(startTime, endTime);

            var domainGranularity = _mapper.Map<TimeGranularity>(granularity);
            var trendData = await _freeRouteRepository.GetUsageTrendAsync(
                routeId,
                startTime,
                endTime,
                domainGranularity,
                cancellationToken);

            return _mapper.Map<IEnumerable<UsageTrendDataDto>>(trendData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由使用趋势分析失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<IpUsageStatisticDto>> GetTopIpAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        int topCount = 10,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ValidateDateRange(startTime, endTime);
            ValidateTopCount(topCount);

            var ipStatistics = await _freeRouteRepository.GetTopIpStatisticsAsync(
                routeId,
                startTime,
                endTime,
                topCount,
                cancellationToken);

            return _mapper.Map<IEnumerable<IpUsageStatisticDto>>(ipStatistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由热门IP分析失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ResponseStatusStatisticDto>> GetResponseStatusAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ValidateDateRange(startTime, endTime);

            var statusStatistics = await _freeRouteRepository.GetResponseStatusStatisticsAsync(
                routeId,
                startTime,
                endTime,
                cancellationToken);

            return _mapper.Map<IEnumerable<ResponseStatusStatisticDto>>(statusStatistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由响应状态分析失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<FreeRoutePerformanceAnalysisDto> GetPerformanceAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ValidateDateRange(startTime, endTime);

            // 获取基本统计信息
            var totalRequests = await _freeRouteRepository.GetUsageCountAsync(routeId, startTime, endTime, cancellationToken);
            var averageResponseTime = await _freeRouteRepository.GetAverageResponseTimeAsync(routeId, startTime, endTime, cancellationToken);
            var uniqueIpCount = await _freeRouteRepository.GetUniqueIpCountAsync(routeId, startTime, endTime, cancellationToken);

            // 获取响应状态统计
            var statusStatistics = await _freeRouteRepository.GetResponseStatusStatisticsAsync(routeId, startTime, endTime, cancellationToken);
            var errorCount = statusStatistics.Where(s => s.StatusCode >= 400).Sum(s => s.Count);
            var successCount = statusStatistics.Where(s => s.StatusCode >= 200 && s.StatusCode < 300).Sum(s => s.Count);

            // 计算性能指标
            var errorRate = totalRequests > 0 ? (double)errorCount / totalRequests * 100 : 0;
            var successRate = totalRequests > 0 ? (double)successCount / totalRequests * 100 : 0;

            return new FreeRoutePerformanceAnalysisDto
            {
                RouteId = routeId,
                AnalysisPeriod = new AnalysisPeriodDto { StartTime = startTime, EndTime = endTime },
                TotalRequests = totalRequests,
                AverageResponseTime = averageResponseTime,
                UniqueIpCount = uniqueIpCount,
                SuccessRate = successRate,
                ErrorRate = errorRate,
                SuccessCount = successCount,
                ErrorCount = errorCount
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由性能分析失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<QuotaUsageAnalysisDto> GetQuotaUsageAnalysisAsync(
        Guid routeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取配额配置
            var quota = await _freeRouteRepository.GetQuotaByRouteIdAsync(routeId, cancellationToken);
            if (quota == null)
            {
                throw new InvalidOperationException($"路由 {routeId} 没有配置免费路由配额");
            }

            var now = DateTime.UtcNow;
            var today = now.Date;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            // 获取使用情况
            var dailyUsage = await _freeRouteRepository.GetUsageCountAsync(routeId, today, today.AddDays(1), cancellationToken);
            var weeklyUsage = await _freeRouteRepository.GetUsageCountAsync(routeId, startOfWeek, startOfWeek.AddDays(7), cancellationToken);
            var monthlyUsage = await _freeRouteRepository.GetUsageCountAsync(routeId, startOfMonth, startOfMonth.AddMonths(1), cancellationToken);

            return new QuotaUsageAnalysisDto
            {
                RouteId = routeId,
                DailyQuota = new QuotaPeriodUsageDto
                {
                    Limit = quota.DailyLimit,
                    Used = dailyUsage,
                    Remaining = Math.Max(0, quota.DailyLimit - dailyUsage),
                    UsagePercentage = quota.DailyLimit > 0 ? (double)dailyUsage / quota.DailyLimit * 100 : 0
                },
                WeeklyQuota = new QuotaPeriodUsageDto
                {
                    Limit = quota.WeeklyLimit,
                    Used = weeklyUsage,
                    Remaining = Math.Max(0, quota.WeeklyLimit - weeklyUsage),
                    UsagePercentage = quota.WeeklyLimit > 0 ? (double)weeklyUsage / quota.WeeklyLimit * 100 : 0
                },
                MonthlyQuota = new QuotaPeriodUsageDto
                {
                    Limit = quota.MonthlyLimit,
                    Used = monthlyUsage,
                    Remaining = Math.Max(0, quota.MonthlyLimit - monthlyUsage),
                    UsagePercentage = quota.MonthlyLimit > 0 ? (double)monthlyUsage / quota.MonthlyLimit * 100 : 0
                },
                IpDailyLimit = quota.IpDailyLimit,
                RequireAuth = quota.RequireAuth,
                IsActive = quota.IsActive
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由配额使用分析失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<FreeRoutesOverviewAnalysisDto> GetFreeRoutesOverviewAsync(
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ValidateDateRange(startTime, endTime);

            // 获取所有免费路由配额
            var allQuotas = await _freeRouteRepository.GetAllQuotasAsync(true, cancellationToken);
            var routeOverviews = new List<RouteOverviewDto>();
            
            int totalRequests = 0;
            int activeRoutes = 0;

            foreach (var quota in allQuotas)
            {
                var usageCount = await _freeRouteRepository.GetUsageCountAsync(quota.RouteId, startTime, endTime, cancellationToken);
                var averageResponseTime = await _freeRouteRepository.GetAverageResponseTimeAsync(quota.RouteId, startTime, endTime, cancellationToken);
                
                var route = await _customRouteRepository.GetByIdAsync(quota.RouteId, cancellationToken);
                
                routeOverviews.Add(new RouteOverviewDto
                {
                    RouteId = quota.RouteId,
                    RouteName = route?.Name ?? "未知",
                    RoutePath = route?.Path ?? "未知",
                    RequestCount = usageCount,
                    AverageResponseTime = averageResponseTime
                });

                totalRequests += usageCount;
                if (quota.IsActive)
                {
                    activeRoutes++;
                }
            }

            return new FreeRoutesOverviewAnalysisDto
            {
                AnalysisPeriod = new AnalysisPeriodDto { StartTime = startTime, EndTime = endTime },
                TotalFreeRoutes = allQuotas.Count(),
                ActiveRoutes = activeRoutes,
                TotalRequests = totalRequests,
                RouteOverviews = routeOverviews.OrderByDescending(r => r.RequestCount).ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由概览分析失败");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UserAgentTypeStatisticDto>> GetUserAgentAnalysisAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ValidateDateRange(startTime, endTime);

            // 获取使用记录
            var usageHistory = await _freeRouteRepository.GetUsageHistoryAsync(
                routeId, startTime, endTime, null, 0, int.MaxValue, cancellationToken);

            // 按用户代理类型分组统计
            var userAgentStats = usageHistory
                .GroupBy(u => GetUserAgentType(u.UserAgent))
                .Select(g => new UserAgentTypeStatisticDto
                {
                    UserAgentType = g.Key,
                    Count = g.Count(),
                    Percentage = 0 // 将在后面计算
                })
                .OrderByDescending(s => s.Count)
                .ToList();

            // 计算百分比
            var totalCount = userAgentStats.Sum(s => s.Count);
            if (totalCount > 0)
            {
                foreach (var stat in userAgentStats)
                {
                    stat.Percentage = (double)stat.Count / totalCount * 100;
                }
            }

            return userAgentStats;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由用户代理分析失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<FreeRouteUsageReportDto> GenerateUsageReportAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        bool includeDetails = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ValidateDateRange(startTime, endTime);

            // 获取路由基本信息
            var route = await _customRouteRepository.GetByIdAsync(routeId, cancellationToken);
            var quota = await _freeRouteRepository.GetQuotaByRouteIdAsync(routeId, cancellationToken);

            // 获取各种分析数据
            var performanceAnalysis = await GetPerformanceAnalysisAsync(routeId, startTime, endTime, cancellationToken);
            var quotaAnalysis = await GetQuotaUsageAnalysisAsync(routeId, cancellationToken);
            var trendData = await GetUsageTrendAnalysisAsync(routeId, startTime, endTime, TimeGranularityDto.Day, cancellationToken);
            var topIps = await GetTopIpAnalysisAsync(routeId, startTime, endTime, 10, cancellationToken);
            var responseStatusStats = await GetResponseStatusAnalysisAsync(routeId, startTime, endTime, cancellationToken);
            var userAgentStats = await GetUserAgentAnalysisAsync(routeId, startTime, endTime, cancellationToken);

            var report = new FreeRouteUsageReportDto
            {
                RouteId = routeId,
                RouteName = route?.Name ?? "未知",
                RoutePath = route?.Path ?? "未知",
                ReportGeneratedAt = DateTime.UtcNow,
                AnalysisPeriod = new AnalysisPeriodDto { StartTime = startTime, EndTime = endTime },
                PerformanceAnalysis = performanceAnalysis,
                QuotaAnalysis = quotaAnalysis,
                TrendData = trendData.ToList(),
                TopIps = topIps.ToList(),
                ResponseStatusStatistics = responseStatusStats.ToList(),
                UserAgentStatistics = userAgentStats.ToList()
            };

            // 如果需要详细信息，添加使用历史记录
            if (includeDetails)
            {
                var usageHistory = await _freeRouteRepository.GetUsageHistoryAsync(
                    routeId, startTime, endTime, null, 0, 1000, cancellationToken);
                report.DetailedUsageHistory = _mapper.Map<List<FreeRouteUsageDto>>(usageHistory);
            }

            _logger.LogInformation("成功生成免费路由使用报表 - RouteId: {RouteId}, Period: {StartTime} - {EndTime}", 
                routeId, startTime, endTime);

            return report;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成免费路由使用报表失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    #region 私有辅助方法

    /// <summary>
    /// 验证日期范围
    /// </summary>
    private static void ValidateDateRange(DateTime startTime, DateTime endTime)
    {
        if (startTime >= endTime)
        {
            throw new ArgumentException("开始时间必须小于结束时间");
        }

        if (endTime > DateTime.UtcNow)
        {
            throw new ArgumentException("结束时间不能大于当前时间");
        }

        if ((endTime - startTime).TotalDays > 365)
        {
            throw new ArgumentException("查询时间范围不能超过365天");
        }
    }

    /// <summary>
    /// 验证Top数量
    /// </summary>
    private static void ValidateTopCount(int topCount)
    {
        if (topCount < 1 || topCount > 100)
        {
            throw new ArgumentException("topCount必须在1-100之间");
        }
    }

    /// <summary>
    /// 获取用户代理类型
    /// </summary>
    private static string GetUserAgentType(string userAgent)
    {
        if (string.IsNullOrEmpty(userAgent))
        {
            return "Unknown";
        }

        var ua = userAgent.ToLowerInvariant();
        if (ua.Contains("bot") || ua.Contains("spider") || ua.Contains("crawl"))
            return "Bot";
        if (ua.Contains("mobile") || ua.Contains("android") || ua.Contains("iphone"))
            return "Mobile";
        if (ua.Contains("tablet") || ua.Contains("ipad"))
            return "Tablet";
        return "Desktop";
    }

    #endregion
}

#region 分析相关DTO类

/// <summary>
/// 免费路由性能分析DTO
/// </summary>
public class FreeRoutePerformanceAnalysisDto
{
    public Guid RouteId { get; set; }
    public AnalysisPeriodDto AnalysisPeriod { get; set; } = new();
    public int TotalRequests { get; set; }
    public double AverageResponseTime { get; set; }
    public int UniqueIpCount { get; set; }
    public double SuccessRate { get; set; }
    public double ErrorRate { get; set; }
    public int SuccessCount { get; set; }
    public int ErrorCount { get; set; }
}

/// <summary>
/// 配额使用分析DTO
/// </summary>
public class QuotaUsageAnalysisDto
{
    public Guid RouteId { get; set; }
    public QuotaPeriodUsageDto DailyQuota { get; set; } = new();
    public QuotaPeriodUsageDto WeeklyQuota { get; set; } = new();
    public QuotaPeriodUsageDto MonthlyQuota { get; set; } = new();
    public int IpDailyLimit { get; set; }
    public bool RequireAuth { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// 配额周期使用DTO
/// </summary>
public class QuotaPeriodUsageDto
{
    public int Limit { get; set; }
    public int Used { get; set; }
    public int Remaining { get; set; }
    public double UsagePercentage { get; set; }
}

/// <summary>
/// 免费路由概览分析DTO
/// </summary>
public class FreeRoutesOverviewAnalysisDto
{
    public AnalysisPeriodDto AnalysisPeriod { get; set; } = new();
    public int TotalFreeRoutes { get; set; }
    public int ActiveRoutes { get; set; }
    public int TotalRequests { get; set; }
    public List<RouteOverviewDto> RouteOverviews { get; set; } = new();
}

/// <summary>
/// 路由概览DTO
/// </summary>
public class RouteOverviewDto
{
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string RoutePath { get; set; } = string.Empty;
    public int RequestCount { get; set; }
    public double AverageResponseTime { get; set; }
}

/// <summary>
/// 用户代理类型统计DTO
/// </summary>
public class UserAgentTypeStatisticDto
{
    public string UserAgentType { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}

/// <summary>
/// 分析周期DTO
/// </summary>
public class AnalysisPeriodDto
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}

/// <summary>
/// 免费路由使用报表DTO
/// </summary>
public class FreeRouteUsageReportDto
{
    public Guid RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string RoutePath { get; set; } = string.Empty;
    public DateTime ReportGeneratedAt { get; set; }
    public AnalysisPeriodDto AnalysisPeriod { get; set; } = new();
    public FreeRoutePerformanceAnalysisDto PerformanceAnalysis { get; set; } = new();
    public QuotaUsageAnalysisDto QuotaAnalysis { get; set; } = new();
    public List<UsageTrendDataDto> TrendData { get; set; } = new();
    public List<IpUsageStatisticDto> TopIps { get; set; } = new();
    public List<ResponseStatusStatisticDto> ResponseStatusStatistics { get; set; } = new();
    public List<UserAgentTypeStatisticDto> UserAgentStatistics { get; set; } = new();
    public List<FreeRouteUsageDto>? DetailedUsageHistory { get; set; }
}

#endregion