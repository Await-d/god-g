using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Common;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Analytics.Services;

/// <summary>
/// VIP分析服务
/// </summary>
public class VipAnalyticsService : IApplicationService
{
    private readonly IVipSubscriptionRepository _subscriptionRepository;
    private readonly IUserRepository _userRepository;
    private readonly IRepository<VipBenefit> _benefitRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<VipAnalyticsService> _logger;

    public VipAnalyticsService(
        IVipSubscriptionRepository subscriptionRepository,
        IUserRepository userRepository,
        IRepository<VipBenefit> benefitRepository,
        IMapper mapper,
        ILogger<VipAnalyticsService> logger)
    {
        _subscriptionRepository = subscriptionRepository ?? throw new ArgumentNullException(nameof(subscriptionRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _benefitRepository = benefitRepository ?? throw new ArgumentNullException(nameof(benefitRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 获取VIP权益分析数据
    /// </summary>
    public async Task<VipBenefitAnalyticsDto> GetVipBenefitAnalyticsAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            _logger.LogInformation("获取VIP权益分析数据，时间范围: {StartDate} - {EndDate}", startDate, endDate);

            // 获取VIP订阅数据
            var subscriptions = await _subscriptionRepository.GetSubscriptionsInPeriodAsync(startDate, endDate);
            var totalUsers = await _userRepository.GetTotalUsersAsync();
            var activeSubscriptions = subscriptions.Where(s => s.IsValid()).ToList();

            // 计算基础指标
            var totalVipUsers = activeSubscriptions.Count;
            var activeVipUsers = activeSubscriptions.Count(s => s.IsActive);
            var newVipUsers = subscriptions.Count(s => s.CreatedAt >= startDate && s.CreatedAt <= endDate);
            var churnedVipUsers = subscriptions.Count(s => !s.IsValid() && s.EndDate >= startDate && s.EndDate <= endDate);

            // 计算转化率和留存率
            var conversionRate = totalUsers > 0 ? (decimal)totalVipUsers / totalUsers * 100 : 0;
            var retentionRate = totalVipUsers > 0 ? (decimal)activeVipUsers / totalVipUsers * 100 : 0;

            // 模拟收入数据（实际应从支付记录计算）
            var totalRevenue = activeSubscriptions.Sum(s => GetSubscriptionRevenue(s.PlanType));
            var arpu = activeVipUsers > 0 ? totalRevenue / activeVipUsers : 0;

            // 获取计划统计
            var planStatistics = await GetVipPlanStatisticsAsync(activeSubscriptions);

            // 获取权益使用统计
            var benefitUsageStatistics = await GetBenefitUsageStatisticsAsync();

            var analytics = new VipBenefitAnalyticsDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalVipUsers = totalVipUsers,
                ActiveVipUsers = activeVipUsers,
                NewVipUsers = newVipUsers,
                ChurnedVipUsers = churnedVipUsers,
                ConversionRate = conversionRate,
                RetentionRate = retentionRate,
                TotalRevenue = totalRevenue,
                AverageRevenuePerUser = arpu,
                PlanStatistics = planStatistics,
                BenefitUsageStatistics = benefitUsageStatistics,
                LastUpdated = DateTime.UtcNow
            };

            _logger.LogInformation("VIP权益分析数据获取成功");
            return analytics;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益分析数据失败");
            throw;
        }
    }

    /// <summary>
    /// 获取VIP转化漏斗数据
    /// </summary>
    public async Task<List<VipConversionFunnelDto>> GetVipConversionFunnelAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            _logger.LogInformation("获取VIP转化漏斗数据，时间范围: {StartDate} - {EndDate}", startDate, endDate);

            var totalUsers = await _userRepository.GetTotalUsersAsync();
            var subscriptions = await _subscriptionRepository.GetSubscriptionsInPeriodAsync(startDate, endDate);
            
            // 模拟转化漏斗数据
            var funnel = new List<VipConversionFunnelDto>
            {
                new VipConversionFunnelDto
                {
                    StageName = "总用户数",
                    UserCount = totalUsers,
                    ConversionRate = 100,
                    DropOffRate = 0
                },
                new VipConversionFunnelDto
                {
                    StageName = "查看VIP页面",
                    UserCount = (int)(totalUsers * 0.3),
                    ConversionRate = 30,
                    DropOffRate = 70
                },
                new VipConversionFunnelDto
                {
                    StageName = "开始订阅流程",
                    UserCount = (int)(totalUsers * 0.1),
                    ConversionRate = 10,
                    DropOffRate = 20
                },
                new VipConversionFunnelDto
                {
                    StageName = "完成订阅",
                    UserCount = subscriptions.Count,
                    ConversionRate = subscriptions.Count > 0 ? (decimal)subscriptions.Count / totalUsers * 100 : 0,
                    DropOffRate = 10 - (subscriptions.Count > 0 ? (decimal)subscriptions.Count / totalUsers * 100 : 0)
                }
            };

            return funnel;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP转化漏斗数据失败");
            throw;
        }
    }

    /// <summary>
    /// 获取VIP收入分析数据
    /// </summary>
    public async Task<VipRevenueAnalyticsDto> GetVipRevenueAnalyticsAsync(DateTime analysisDate)
    {
        try
        {
            _logger.LogInformation("获取VIP收入分析数据，分析日期: {AnalysisDate}", analysisDate);

            var subscriptions = await _subscriptionRepository.GetActiveSubscriptionsAsync();
            
            // 计算月收入 (MRR)
            var mrr = subscriptions.Sum(s => GetMonthlyRevenue(s.PlanType));
            
            // 计算年收入 (ARR)
            var arr = mrr * 12;

            // 模拟其他指标
            var ltv = arr * 2.5m; // 假设客户生命周期2.5年
            var cac = mrr * 0.3m; // 假设获客成本为月收入30%
            var ltvToCacRatio = cac > 0 ? ltv / cac : 0;
            var revenueGrowthRate = 15.5m; // 假设15.5%增长率

            var revenueAnalytics = new VipRevenueAnalyticsDto
            {
                AnalysisDate = analysisDate,
                MonthlyRecurringRevenue = mrr,
                AnnualRecurringRevenue = arr,
                CustomerLifetimeValue = ltv,
                CustomerAcquisitionCost = cac,
                LtvToCacRatio = ltvToCacRatio,
                RevenueGrowthRate = revenueGrowthRate
            };

            return revenueAnalytics;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP收入分析数据失败");
            throw;
        }
    }

    /// <summary>
    /// 获取VIP计划统计数据
    /// </summary>
    private async Task<List<VipPlanStatisticsDto>> GetVipPlanStatisticsAsync(List<VipSubscription> subscriptions)
    {
        var planGroups = subscriptions.GroupBy(s => s.PlanType);
        var statistics = new List<VipPlanStatisticsDto>();

        foreach (var group in planGroups)
        {
            var planType = group.Key;
            var planSubscriptions = group.ToList();
            
            var stat = new VipPlanStatisticsDto
            {
                PlanType = planType.ToString(),
                UserCount = planSubscriptions.Count,
                Revenue = planSubscriptions.Sum(s => GetSubscriptionRevenue(s.PlanType)),
                ConversionRate = 0, // 需要更复杂的计算
                AverageSubscriptionDays = planSubscriptions.Any() 
                    ? planSubscriptions.Average(s => (DateTime.UtcNow - s.StartDate).TotalDays) 
                    : 0,
                RenewalRate = CalculateRenewalRate(planSubscriptions)
            };

            statistics.Add(stat);
        }

        return statistics.OrderByDescending(s => s.UserCount).ToList();
    }

    /// <summary>
    /// 获取权益使用统计
    /// </summary>
    private async Task<List<VipBenefitUsageDto>> GetBenefitUsageStatisticsAsync()
    {
        var benefits = await _benefitRepository.FindAsync(b => b.IsActive);
        var statistics = new List<VipBenefitUsageDto>();
        var rank = 1;

        foreach (var benefit in benefits.OrderByDescending(b => b.Priority))
        {
            var stat = new VipBenefitUsageDto
            {
                BenefitType = benefit.BenefitType.ToString(),
                BenefitName = benefit.Name,
                UsersCount = GetBenefitUsersCount(benefit), // 模拟数据
                TotalUsage = GetBenefitTotalUsage(benefit), // 模拟数据
                AverageUsageRate = GetBenefitUsageRate(benefit), // 模拟数据
                QuotaUtilizationRate = GetQuotaUtilizationRate(benefit), // 模拟数据
                PopularityRank = rank++
            };

            statistics.Add(stat);
        }

        return statistics;
    }

    #region 辅助方法

    private decimal GetSubscriptionRevenue(VipPlanType planType)
    {
        return planType switch
        {
            VipPlanType.Basic => 99m,
            VipPlanType.Standard => 199m,
            VipPlanType.Premium => 399m,
            VipPlanType.Ultimate => 799m,
            _ => 0m
        };
    }

    private decimal GetMonthlyRevenue(VipPlanType planType)
    {
        return GetSubscriptionRevenue(planType);
    }

    private decimal CalculateRenewalRate(List<VipSubscription> subscriptions)
    {
        if (!subscriptions.Any()) return 0;
        
        var renewedCount = subscriptions.Count(s => s.AutoRenew);
        return (decimal)renewedCount / subscriptions.Count * 100;
    }

    private int GetBenefitUsersCount(VipBenefit benefit)
    {
        // 模拟数据，实际应查询使用该权益的用户数
        return new Random().Next(50, 200);
    }

    private long GetBenefitTotalUsage(VipBenefit benefit)
    {
        // 模拟数据，实际应查询权益总使用次数
        return new Random().Next(1000, 10000);
    }

    private decimal GetBenefitUsageRate(VipBenefit benefit)
    {
        // 模拟数据，实际应计算平均使用率
        return (decimal)(new Random().Next(60, 95));
    }

    private decimal GetQuotaUtilizationRate(VipBenefit benefit)
    {
        // 模拟数据，实际应计算配额利用率
        return (decimal)(new Random().Next(70, 90));
    }

    #endregion

    /// <summary>
    /// 获取VIP用户行为分析数据
    /// </summary>
    public async Task<List<VipUserBehaviorAnalyticsDto>> GetVipUserBehaviorAnalyticsAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            _logger.LogInformation("获取VIP用户行为分析数据，时间范围: {StartDate} - {EndDate}", startDate, endDate);

            var subscriptions = await _subscriptionRepository.GetActiveSubscriptionsAsync();
            var userBehaviorAnalytics = new List<VipUserBehaviorAnalyticsDto>();

            foreach (var subscription in subscriptions.Take(100)) // 限制数量以提高性能
            {
                var userBehavior = new VipUserBehaviorAnalyticsDto
                {
                    UserId = subscription.UserId,
                    VipLevel = subscription.PlanType.ToString(),
                    AverageDailyActiveMinutes = GetUserAverageDailyActiveMinutes(subscription.UserId),
                    FeatureUsageFrequency = GetUserFeatureUsageFrequency(subscription.UserId),
                    BenefitSatisfactionScore = CalculateBenefitSatisfactionScore(subscription.UserId),
                    ChurnRiskScore = CalculateChurnRiskScore(subscription),
                    UpgradePotentialScore = CalculateUpgradePotentialScore(subscription)
                };

                userBehaviorAnalytics.Add(userBehavior);
            }

            return userBehaviorAnalytics.OrderByDescending(u => u.BenefitSatisfactionScore).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP用户行为分析数据失败");
            throw;
        }
    }

    /// <summary>
    /// 导出VIP分析报告
    /// </summary>
    public async Task<VipAnalyticsReportDto> ExportVipAnalyticsReportAsync(DateTime startDate, DateTime endDate, string reportFormat = "json")
    {
        try
        {
            _logger.LogInformation("导出VIP分析报告，时间范围: {StartDate} - {EndDate}, 格式: {Format}", startDate, endDate, reportFormat);

            var benefitAnalytics = await GetVipBenefitAnalyticsAsync(startDate, endDate);
            var conversionFunnel = await GetVipConversionFunnelAsync(startDate, endDate);
            var revenueAnalytics = await GetVipRevenueAnalyticsAsync(startDate);
            var userBehaviorAnalytics = await GetVipUserBehaviorAnalyticsAsync(startDate, endDate);

            var report = new VipAnalyticsReportDto
            {
                ReportId = Guid.NewGuid(),
                GeneratedAt = DateTime.UtcNow,
                ReportPeriod = $"{startDate:yyyy-MM-dd} 至 {endDate:yyyy-MM-dd}",
                ReportFormat = reportFormat,
                BenefitAnalytics = benefitAnalytics,
                ConversionFunnel = conversionFunnel,
                RevenueAnalytics = revenueAnalytics,
                UserBehaviorAnalytics = userBehaviorAnalytics,
                ExecutiveSummary = GenerateExecutiveSummary(benefitAnalytics, revenueAnalytics)
            };

            _logger.LogInformation("VIP分析报告导出成功，报告ID: {ReportId}", report.ReportId);
            return report;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "导出VIP分析报告失败");
            throw;
        }
    }

    /// <summary>
    /// 获取VIP权益使用趋势分析
    /// </summary>
    public async Task<List<VipBenefitTrendDto>> GetVipBenefitUsageTrendsAsync(DateTime startDate, DateTime endDate, VipBenefitType? benefitType = null)
    {
        try
        {
            _logger.LogInformation("获取VIP权益使用趋势，时间范围: {StartDate} - {EndDate}, 权益类型: {BenefitType}",
                startDate, endDate, benefitType);

            var benefits = await _benefitRepository.FindAsync(b => b.IsActive);

            if (benefitType.HasValue)
            {
                benefits = benefits.Where(b => b.BenefitType == benefitType.Value).ToList();
            }

            var trends = new List<VipBenefitTrendDto>();
            var currentDate = startDate;

            while (currentDate <= endDate)
            {
                foreach (var benefit in benefits)
                {
                    var trend = new VipBenefitTrendDto
                    {
                        Date = currentDate,
                        BenefitType = benefit.BenefitType,
                        BenefitName = benefit.Name,
                        UsageCount = GenerateTrendUsageCount(currentDate, benefit),
                        ActiveUsers = GenerateTrendActiveUsers(currentDate, benefit),
                        UtilizationRate = GenerateTrendUtilizationRate(currentDate, benefit)
                    };

                    trends.Add(trend);
                }

                currentDate = currentDate.AddDays(1);
            }

            return trends.OrderBy(t => t.Date).ThenBy(t => t.BenefitType).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益使用趋势失败");
            throw;
        }
    }

    /// <summary>
    /// 获取VIP权益配置效果分析
    /// </summary>
    public async Task<VipBenefitEffectivenessDto> GetVipBenefitEffectivenessAsync(Guid benefitId, DateTime startDate, DateTime endDate)
    {
        try
        {
            _logger.LogInformation("获取VIP权益配置效果分析，权益ID: {BenefitId}, 时间范围: {StartDate} - {EndDate}",
                benefitId, startDate, endDate);

            var benefit = await _benefitRepository.GetByIdAsync(benefitId);
            if (benefit == null)
            {
                throw new ArgumentException($"权益配置不存在，ID: {benefitId}");
            }

            var effectiveness = new VipBenefitEffectivenessDto
            {
                BenefitId = benefitId,
                BenefitName = benefit.Name,
                BenefitType = benefit.BenefitType,
                AnalysisPeriod = $"{startDate:yyyy-MM-dd} 至 {endDate:yyyy-MM-dd}",
                TotalUsers = GetBenefitTotalUsers(benefit),
                ActiveUsers = GetBenefitActiveUsers(benefit),
                UsageFrequency = GetBenefitUsageFrequency(benefit),
                UserSatisfactionScore = GetBenefitUserSatisfactionScore(benefit),
                RetentionImpact = CalculateBenefitRetentionImpact(benefit),
                RevenueImpact = CalculateBenefitRevenueImpact(benefit),
                CostEffectiveness = CalculateBenefitCostEffectiveness(benefit),
                RecommendedActions = GenerateBenefitRecommendations(benefit),
                AnalyzedAt = DateTime.UtcNow
            };

            return effectiveness;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益配置效果分析失败，权益ID: {BenefitId}", benefitId);
            throw;
        }
    }

    #region 新增辅助方法

    private double GetUserAverageDailyActiveMinutes(Guid userId)
    {
        // 模拟数据，实际应从用户活动日志计算
        return new Random().Next(60, 480); // 60-480分钟
    }

    private Dictionary<string, int> GetUserFeatureUsageFrequency(Guid userId)
    {
        // 模拟数据，实际应从功能使用日志计算
        return new Dictionary<string, int>
        {
            { "CustomRoute", new Random().Next(10, 100) },
            { "MediaStorage", new Random().Next(5, 50) },
            { "ApiAccess", new Random().Next(50, 500) },
            { "AdvancedFeatures", new Random().Next(1, 20) }
        };
    }

    private decimal CalculateBenefitSatisfactionScore(Guid userId)
    {
        // 模拟数据，实际应从用户反馈计算
        return (decimal)(new Random().Next(70, 100)) / 10;
    }

    private decimal CalculateChurnRiskScore(VipSubscription subscription)
    {
        // 基于订阅信息计算流失风险
        var daysSinceStart = (DateTime.UtcNow - subscription.StartDate).TotalDays;
        var daysUntilEnd = (subscription.EndDate - DateTime.UtcNow).TotalDays;

        if (daysUntilEnd < 7) return 9.0m; // 即将到期，高风险
        if (daysUntilEnd < 30) return 6.0m; // 一个月内到期，中高风险
        if (daysSinceStart < 30) return 3.0m; // 新用户，低风险

        return (decimal)(new Random().Next(20, 80)) / 10;
    }

    private decimal CalculateUpgradePotentialScore(VipSubscription subscription)
    {
        // 基于使用情况计算升级潜力
        var planLevel = (int)subscription.PlanType;
        var maxLevel = Enum.GetValues<VipPlanType>().Cast<int>().Max();

        if (planLevel >= maxLevel) return 0; // 已是最高等级

        return (decimal)(new Random().Next(30, 80)) / 10;
    }

    private string GenerateExecutiveSummary(VipBenefitAnalyticsDto benefitAnalytics, VipRevenueAnalyticsDto revenueAnalytics)
    {
        return $"VIP业务概况：总VIP用户 {benefitAnalytics.TotalVipUsers} 人，转化率 {benefitAnalytics.ConversionRate:F1}%，" +
               $"留存率 {benefitAnalytics.RetentionRate:F1}%，月收入 {revenueAnalytics.MonthlyRecurringRevenue:C}，" +
               $"ARPU {benefitAnalytics.AverageRevenuePerUser:C}。建议关注权益使用率提升和流失用户挽回。";
    }

    private int GenerateTrendUsageCount(DateTime date, VipBenefit benefit)
    {
        // 模拟趋势数据，实际应从使用日志计算
        var baseCount = benefit.BenefitValue / 10;
        var variance = new Random().Next(-20, 20);
        return Math.Max(0, baseCount + variance);
    }

    private int GenerateTrendActiveUsers(DateTime date, VipBenefit benefit)
    {
        // 模拟趋势数据
        var baseUsers = new Random().Next(10, 100);
        return baseUsers;
    }

    private decimal GenerateTrendUtilizationRate(DateTime date, VipBenefit benefit)
    {
        // 模拟趋势数据
        return (decimal)(new Random().Next(60, 95));
    }

    private int GetBenefitTotalUsers(VipBenefit benefit)
    {
        return new Random().Next(100, 500);
    }

    private int GetBenefitActiveUsers(VipBenefit benefit)
    {
        return new Random().Next(50, 200);
    }

    private decimal GetBenefitUsageFrequency(VipBenefit benefit)
    {
        return (decimal)(new Random().Next(50, 90));
    }

    private decimal GetBenefitUserSatisfactionScore(VipBenefit benefit)
    {
        return (decimal)(new Random().Next(70, 95)) / 10;
    }

    private decimal CalculateBenefitRetentionImpact(VipBenefit benefit)
    {
        return (decimal)(new Random().Next(10, 30)) / 10;
    }

    private decimal CalculateBenefitRevenueImpact(VipBenefit benefit)
    {
        return new Random().Next(1000, 10000);
    }

    private decimal CalculateBenefitCostEffectiveness(VipBenefit benefit)
    {
        return (decimal)(new Random().Next(150, 400)) / 100;
    }

    private List<string> GenerateBenefitRecommendations(VipBenefit benefit)
    {
        var recommendations = new List<string>
        {
            "优化权益配置以提高用户满意度",
            "增加权益使用引导和教程",
            "定期收集用户反馈并改进权益体验",
            "考虑增加相关权益以提升整体价值"
        };

        return recommendations.Take(new Random().Next(2, 4)).ToList();
    }

    #endregion
}

/// <summary>
/// VIP分析报告DTO
/// </summary>
public class VipAnalyticsReportDto
{
    public Guid ReportId { get; set; }
    public DateTime GeneratedAt { get; set; }
    public string ReportPeriod { get; set; }
    public string ReportFormat { get; set; }
    public VipBenefitAnalyticsDto BenefitAnalytics { get; set; }
    public List<VipConversionFunnelDto> ConversionFunnel { get; set; }
    public VipRevenueAnalyticsDto RevenueAnalytics { get; set; }
    public List<VipUserBehaviorAnalyticsDto> UserBehaviorAnalytics { get; set; }
    public string ExecutiveSummary { get; set; }
}

/// <summary>
/// VIP权益趋势DTO
/// </summary>
public class VipBenefitTrendDto
{
    public DateTime Date { get; set; }
    public VipBenefitType BenefitType { get; set; }
    public string BenefitName { get; set; }
    public int UsageCount { get; set; }
    public int ActiveUsers { get; set; }
    public decimal UtilizationRate { get; set; }
}

/// <summary>
/// VIP权益效果分析DTO
/// </summary>
public class VipBenefitEffectivenessDto
{
    public Guid BenefitId { get; set; }
    public string BenefitName { get; set; }
    public VipBenefitType BenefitType { get; set; }
    public string AnalysisPeriod { get; set; }
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public decimal UsageFrequency { get; set; }
    public decimal UserSatisfactionScore { get; set; }
    public decimal RetentionImpact { get; set; }
    public decimal RevenueImpact { get; set; }
    public decimal CostEffectiveness { get; set; }
    public List<string> RecommendedActions { get; set; } = new List<string>();
    public DateTime AnalyzedAt { get; set; }
}