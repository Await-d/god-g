using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Security.DTOs;
using GodApi.Application.Security.Interfaces;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Analytics;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Security.Services;

/// <summary>
/// 安全分析服务实现 - 提供安全事件分析和威胁检测功能
/// </summary>
public class SecurityAnalyticsService : ISecurityAnalyticsService
{
    private readonly IRateLimitRepository _rateLimitRepository;
    private readonly IApiAccessLogRepository _apiAccessLogRepository;
    private readonly ISystemMetricRepository _systemMetricRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<SecurityAnalyticsService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="rateLimitRepository">频率限制仓储</param>
    /// <param name="apiAccessLogRepository">API访问日志仓储</param>
    /// <param name="systemMetricRepository">系统指标仓储</param>
    /// <param name="mapper">AutoMapper映射器</param>
    /// <param name="logger">日志记录器</param>
    public SecurityAnalyticsService(
        IRateLimitRepository rateLimitRepository,
        IApiAccessLogRepository apiAccessLogRepository,
        ISystemMetricRepository systemMetricRepository,
        IMapper mapper,
        ILogger<SecurityAnalyticsService> logger)
    {
        _rateLimitRepository = rateLimitRepository ?? throw new ArgumentNullException(nameof(rateLimitRepository));
        _apiAccessLogRepository = apiAccessLogRepository ?? throw new ArgumentNullException(nameof(apiAccessLogRepository));
        _systemMetricRepository = systemMetricRepository ?? throw new ArgumentNullException(nameof(systemMetricRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region 威胁检测和分析

    /// <summary>
    /// 检测异常访问模式
    /// </summary>
    /// <param name="startDate">开始时间</param>
    /// <param name="endDate">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>异常访问模式检测结果</returns>
    public async Task<ThreatAnalysisDto> DetectAnomalousAccessPatternsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation($"Detecting anomalous access patterns from {startDate} to {endDate}");

        var threats = new List<SecurityThreatDto>();

        try
        {
            // 1. 检测高频请求IP
            var suspiciousIps = await DetectHighVolumeIpsAsync(startDate, endDate, cancellationToken);
            threats.AddRange(suspiciousIps);

            // 2. 检测异常时间访问
            var timeAnomalies = await DetectTimeBasedAnomaliesAsync(startDate, endDate, cancellationToken);
            threats.AddRange(timeAnomalies);

            // 3. 检测爬虫和机器人
            var botTraffic = await DetectBotTrafficAsync(startDate, endDate, cancellationToken);
            threats.AddRange(botTraffic);

            // 4. 检测频率限制违规模式
            var violationPatterns = await DetectViolationPatternsAsync(startDate, endDate, cancellationToken);
            threats.AddRange(violationPatterns);

            // 计算威胁级别统计
            var threatLevelStats = threats.GroupBy(t => t.ThreatLevel)
                .ToDictionary(g => g.Key, g => g.Count());

            return new ThreatAnalysisDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalThreats = threats.Count,
                HighSeverityThreats = threatLevelStats.GetValueOrDefault("High", 0),
                MediumSeverityThreats = threatLevelStats.GetValueOrDefault("Medium", 0),
                LowSeverityThreats = threatLevelStats.GetValueOrDefault("Low", 0),
                Threats = threats.Take(100).ToList(), // 限制返回数量
                AnalysisTimestamp = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error detecting anomalous access patterns");
            throw;
        }
    }

    /// <summary>
    /// 生成安全事件报告
    /// </summary>
    /// <param name="startDate">开始时间</param>
    /// <param name="endDate">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>安全事件报告</returns>
    public async Task<SecurityEventReportDto> GenerateSecurityEventReportAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation($"Generating security event report from {startDate} to {endDate}");

        try
        {
            // 获取违规事件统计
            var violations = await _rateLimitRepository.GetViolationStatsByTimeRangeAsync(
                startDate, endDate, cancellationToken);

            // 获取访问统计
            var accessStats = await _apiAccessLogRepository.GetAccessCountsAsync(
                startDate, endDate, null, cancellationToken);

            // 获取失败请求详情
            var failedRequests = await GetFailedRequestAnalysisAsync(startDate, endDate, cancellationToken);

            // 计算安全评分
            var securityScore = CalculateSecurityScore(violations, accessStats, failedRequests);

            return new SecurityEventReportDto
            {
                ReportPeriod = $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}",
                StartDate = startDate,
                EndDate = endDate,
                TotalRequests = accessStats.totalAccess,
                BlockedRequests = violations?.Sum(v => v.ViolationCount) ?? 0,
                FailedRequests = accessStats.failedRequests,
                SecurityScore = securityScore,
                ViolationsByType = violations?.ToDictionary(v => v.ViolationType, v => v.ViolationCount) ?? new Dictionary<string, int>(),
                TopThreatIps = await GetTopThreatIpsAsync(startDate, endDate, 10, cancellationToken),
                SecurityMetrics = await GetSecurityMetricsAsync(startDate, endDate, cancellationToken),
                GeneratedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating security event report");
            throw;
        }
    }

    /// <summary>
    /// 获取实时威胁监控数据
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实时威胁监控数据</returns>
    public async Task<RealTimeThreatMonitorDto> GetRealTimeThreatMonitorAsync(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting real-time threat monitor data");

        try
        {
            var now = DateTime.UtcNow;
            var lastHour = now.AddHours(-1);
            var last24Hours = now.AddHours(-24);

            // 过去1小时的数据
            var recentViolations = await _rateLimitRepository.GetViolationCountAsync(
                lastHour, now, null, null, cancellationToken);

            var recentRequests = await _apiAccessLogRepository.GetAccessCountsAsync(
                lastHour, now, null, cancellationToken);

            // 过去24小时的趋势数据
            var dailyTrend = await GetHourlySecurityTrendAsync(last24Hours, now, cancellationToken);

            // 活跃威胁IP
            var activeThreatIps = await GetActiveThreatIpsAsync(lastHour, cancellationToken);

            // 计算威胁级别
            var currentThreatLevel = CalculateCurrentThreatLevel(recentViolations, recentRequests);

            return new RealTimeThreatMonitorDto
            {
                CurrentThreatLevel = currentThreatLevel,
                LastHourRequests = recentRequests.totalAccess,
                LastHourBlocked = recentViolations,
                BlockRate = recentRequests.totalAccess > 0 ? (double)recentViolations / recentRequests.totalAccess * 100 : 0,
                ActiveThreatIps = activeThreatIps.Count,
                HourlyTrend = dailyTrend,
                TopActiveThreatIps = activeThreatIps.Take(10).ToList(),
                LastUpdated = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting real-time threat monitor data");
            throw;
        }
    }

    #endregion

    #region 私有方法 - 威胁检测算法

    private async Task<List<SecurityThreatDto>> DetectHighVolumeIpsAsync(
        DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var threats = new List<SecurityThreatDto>();
        
        // 获取高频访问IP（超过正常阈值的IP）
        var ipStats = await _apiAccessLogRepository.GetIpAccessStatsAsync(startDate, endDate, cancellationToken);
        
        // 计算平均请求数和标准差
        var avgRequests = ipStats.Average(s => s.RequestCount);
        var stdDev = Math.Sqrt(ipStats.Sum(s => Math.Pow(s.RequestCount - avgRequests, 2)) / ipStats.Count);
        var threshold = avgRequests + (2 * stdDev); // 2倍标准差作为阈值

        var suspiciousIps = ipStats.Where(s => s.RequestCount > threshold).ToList();

        foreach (var ip in suspiciousIps)
        {
            var severity = ip.RequestCount > avgRequests + (3 * stdDev) ? "High" : "Medium";
            
            threats.Add(new SecurityThreatDto
            {
                ThreatType = "HighVolumeTraffic",
                ThreatLevel = severity,
                SourceIp = ip.IpAddress,
                Description = $"IP {ip.IpAddress} generated {ip.RequestCount} requests (threshold: {threshold:F0})",
                DetectedAt = DateTime.UtcNow,
                Confidence = CalculateConfidence(ip.RequestCount, threshold),
                Metadata = new Dictionary<string, object>
                {
                    { "RequestCount", ip.RequestCount },
                    { "Threshold", threshold },
                    { "TimeSpan", (endDate - startDate).TotalHours }
                }
            });
        }

        return threats;
    }

    private async Task<List<SecurityThreatDto>> DetectTimeBasedAnomaliesAsync(
        DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var threats = new List<SecurityThreatDto>();

        // 检测非工作时间的异常访问
        var hourlyStats = await _apiAccessLogRepository.GetHourlyAccessStatsAsync(startDate, endDate, cancellationToken);

        // 定义正常工作时间（8:00-18:00）
        var workingHours = Enumerable.Range(8, 10).ToHashSet();
        var nonWorkingHourStats = hourlyStats.Where(h => !workingHours.Contains(h.Hour)).ToList();
        var workingHourStats = hourlyStats.Where(h => workingHours.Contains(h.Hour)).ToList();

        if (workingHourStats.Any())
        {
            var avgWorkingHourRequests = workingHourStats.Average(s => s.RequestCount);
            var suspiciousNonWorkingHours = nonWorkingHourStats.Where(s => s.RequestCount > avgWorkingHourRequests * 0.8).ToList();

            foreach (var stat in suspiciousNonWorkingHours)
            {
                threats.Add(new SecurityThreatDto
                {
                    ThreatType = "TimeBasedAnomaly",
                    ThreatLevel = "Medium",
                    Description = $"Unusual activity detected at {stat.Hour:00}:00 with {stat.RequestCount} requests",
                    DetectedAt = DateTime.UtcNow,
                    Confidence = 0.7,
                    Metadata = new Dictionary<string, object>
                    {
                        { "Hour", stat.Hour },
                        { "RequestCount", stat.RequestCount },
                        { "AvgWorkingHourRequests", avgWorkingHourRequests }
                    }
                });
            }
        }

        return threats;
    }

    private async Task<List<SecurityThreatDto>> DetectBotTrafficAsync(
        DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var threats = new List<SecurityThreatDto>();

        // 检测机器人流量特征
        var userAgentStats = await _apiAccessLogRepository.GetUserAgentStatsAsync(startDate, endDate, cancellationToken);

        // 检测可疑的User-Agent
        var botPatterns = new[]
        {
            "bot", "crawler", "spider", "scraper", "python", "curl", "wget",
            "http", "request", "client", "automation"
        };

        foreach (var stat in userAgentStats)
        {
            var userAgent = stat.UserAgent?.ToLower() ?? "";
            var isSuspicious = botPatterns.Any(pattern => userAgent.Contains(pattern)) || 
                              string.IsNullOrEmpty(stat.UserAgent) ||
                              stat.RequestCount > 1000; // 高频访问

            if (isSuspicious)
            {
                var severity = stat.RequestCount > 5000 ? "High" : "Medium";
                
                threats.Add(new SecurityThreatDto
                {
                    ThreatType = "BotTraffic",
                    ThreatLevel = severity,
                    Description = $"Potential bot traffic detected: {stat.UserAgent} ({stat.RequestCount} requests)",
                    DetectedAt = DateTime.UtcNow,
                    Confidence = CalculateBotConfidence(stat.UserAgent, stat.RequestCount),
                    Metadata = new Dictionary<string, object>
                    {
                        { "UserAgent", stat.UserAgent ?? "Unknown" },
                        { "RequestCount", stat.RequestCount }
                    }
                });
            }
        }

        return threats;
    }

    private async Task<List<SecurityThreatDto>> DetectViolationPatternsAsync(
        DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var threats = new List<SecurityThreatDto>();

        // 分析违规模式
        var violations = await _rateLimitRepository.GetViolationsByTimeRangeAsync(
            startDate, endDate, null, null, cancellationToken);

        // 按IP分组分析违规模式
        var ipViolationGroups = violations.GroupBy(v => v.IpAddress).ToList();

        foreach (var group in ipViolationGroups.Where(g => g.Count() > 5))
        {
            var violationCount = group.Count();
            var distinctRules = group.Select(v => v.RateLimitRuleId).Distinct().Count();
            var timeSpan = group.Max(v => v.OccurredAt) - group.Min(v => v.OccurredAt);

            // 检测重复违规模式
            if (violationCount > 10 && timeSpan.TotalMinutes < 60)
            {
                threats.Add(new SecurityThreatDto
                {
                    ThreatType = "RepeatedViolation",
                    ThreatLevel = "High",
                    SourceIp = group.Key,
                    Description = $"IP {group.Key} has {violationCount} violations in {timeSpan.TotalMinutes:F0} minutes",
                    DetectedAt = DateTime.UtcNow,
                    Confidence = 0.9,
                    Metadata = new Dictionary<string, object>
                    {
                        { "ViolationCount", violationCount },
                        { "DistinctRules", distinctRules },
                        { "TimeSpanMinutes", timeSpan.TotalMinutes }
                    }
                });
            }
        }

        return threats;
    }

    #endregion

    #region 私有方法 - 数据分析支持

    private async Task<List<FailedRequestAnalysisDto>> GetFailedRequestAnalysisAsync(
        DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var failedRequests = await _apiAccessLogRepository.GetFailedRequestsAsync(startDate, endDate, cancellationToken);
        
        return failedRequests.GroupBy(r => r.StatusCode)
            .Select(g => new FailedRequestAnalysisDto
            {
                StatusCode = g.Key,
                Count = g.Count(),
                Percentage = 0 // 将在调用方计算
            }).ToList();
    }

    private double CalculateSecurityScore(
        IEnumerable<dynamic> violations,
        dynamic accessStats,
        List<FailedRequestAnalysisDto> failedRequests)
    {
        var baseScore = 100.0;

        // 根据违规数量扣分
        var totalViolations = violations?.Sum(v => (int)v.ViolationCount) ?? 0;
        var totalRequests = (int)accessStats.totalAccess;

        if (totalRequests > 0)
        {
            var violationRate = (double)totalViolations / totalRequests;
            baseScore -= violationRate * 50; // 违规率影响
        }

        // 根据失败请求扣分
        var failureRate = totalRequests > 0 ? (double)accessStats.failedRequests / totalRequests : 0;
        baseScore -= failureRate * 30; // 失败率影响

        return Math.Max(0, Math.Min(100, baseScore));
    }

    private async Task<List<IpThreatDto>> GetTopThreatIpsAsync(
        DateTime startDate, DateTime endDate, int count, CancellationToken cancellationToken)
    {
        var ipViolations = await _rateLimitRepository.GetTopViolationIpsAsync(
            startDate, endDate, count, cancellationToken);

        return ipViolations.Select(iv => new IpThreatDto
        {
            IpAddress = iv.IpAddress,
            ViolationCount = iv.ViolationCount,
            LastViolation = iv.LastViolation,
            ThreatScore = CalculateIpThreatScore(iv.ViolationCount)
        }).ToList();
    }

    private async Task<List<SecurityMetricDto>> GetSecurityMetricsAsync(
        DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var metrics = new List<SecurityMetricDto>();

        // 获取安全相关系统指标
        var securityMetrics = await _systemMetricRepository.GetByDateRangeAsync(
            startDate, endDate, "Security", cancellationToken);

        foreach (var metric in securityMetrics.GroupBy(m => m.Name))
        {
            var values = metric.Select(m => double.TryParse(m.Value, out var val) ? val : 0).ToList();
            
            metrics.Add(new SecurityMetricDto
            {
                Name = metric.Key,
                AverageValue = values.Average(),
                MaxValue = values.Max(),
                MinValue = values.Min(),
                Unit = metric.FirstOrDefault()?.Unit ?? ""
            });
        }

        return metrics;
    }

    private string CalculateCurrentThreatLevel(int recentViolations, dynamic recentRequests)
    {
        if (recentRequests.totalAccess == 0) return "Low";

        var violationRate = (double)recentViolations / recentRequests.totalAccess;
        
        return violationRate switch
        {
            > 0.1 => "Critical",
            > 0.05 => "High",
            > 0.01 => "Medium",
            _ => "Low"
        };
    }

    private async Task<List<HourlySecurityTrendDto>> GetHourlySecurityTrendAsync(
        DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var trend = new List<HourlySecurityTrendDto>();
        var current = startDate;

        while (current < endDate)
        {
            var nextHour = current.AddHours(1);
            
            var violations = await _rateLimitRepository.GetViolationCountAsync(
                current, nextHour, null, null, cancellationToken);
            
            var requests = await _apiAccessLogRepository.GetAccessCountsAsync(
                current, nextHour, null, cancellationToken);

            trend.Add(new HourlySecurityTrendDto
            {
                Hour = current,
                Requests = requests.totalAccess,
                Violations = violations,
                ThreatLevel = CalculateCurrentThreatLevel(violations, requests)
            });

            current = nextHour;
        }

        return trend;
    }

    private async Task<List<ActiveThreatIpDto>> GetActiveThreatIpsAsync(
        DateTime since, CancellationToken cancellationToken)
    {
        var recentViolations = await _rateLimitRepository.GetViolationsByTimeRangeAsync(
            since, DateTime.UtcNow, null, null, cancellationToken);

        return recentViolations.GroupBy(v => v.IpAddress)
            .Select(g => new ActiveThreatIpDto
            {
                IpAddress = g.Key,
                ViolationCount = g.Count(),
                LastViolation = g.Max(v => v.OccurredAt),
                IsCurrentlyBlocked = false // TODO: 实现封禁状态检查
            }).ToList();
    }

    private double CalculateConfidence(int actualValue, double threshold)
    {
        if (threshold <= 0) return 0.5;
        var ratio = actualValue / threshold;
        return Math.Min(1.0, Math.Max(0.5, ratio - 1));
    }

    private double CalculateBotConfidence(string userAgent, int requestCount)
    {
        var confidence = 0.3; // 基础值

        if (string.IsNullOrEmpty(userAgent))
            confidence += 0.2;

        if (userAgent?.ToLower().Contains("bot") == true)
            confidence += 0.3;

        if (requestCount > 1000)
            confidence += 0.2;

        return Math.Min(1.0, confidence);
    }

    private double CalculateIpThreatScore(int violationCount)
    {
        return Math.Min(100, violationCount * 2.5); // 简单的线性评分
    }

    #endregion
}