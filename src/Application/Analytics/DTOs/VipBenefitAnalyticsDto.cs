using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// VIP权益分析数据传输对象
    /// </summary>
    public class VipBenefitAnalyticsDto
    {
        /// <summary>
        /// 分析时间范围开始
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 分析时间范围结束
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// VIP用户总数
        /// </summary>
        public int TotalVipUsers { get; set; }

        /// <summary>
        /// 活跃VIP用户数
        /// </summary>
        public int ActiveVipUsers { get; set; }

        /// <summary>
        /// 新增VIP用户数
        /// </summary>
        public int NewVipUsers { get; set; }

        /// <summary>
        /// 流失VIP用户数
        /// </summary>
        public int ChurnedVipUsers { get; set; }

        /// <summary>
        /// VIP转化率（百分比）
        /// </summary>
        public decimal ConversionRate { get; set; }

        /// <summary>
        /// VIP用户留存率（百分比）
        /// </summary>
        public decimal RetentionRate { get; set; }

        /// <summary>
        /// VIP收入总额
        /// </summary>
        public decimal TotalRevenue { get; set; }

        /// <summary>
        /// 平均每用户收入（ARPU）
        /// </summary>
        public decimal AverageRevenuePerUser { get; set; }

        /// <summary>
        /// 按VIP等级分组的统计
        /// </summary>
        public List<VipPlanStatisticsDto> PlanStatistics { get; set; } = new List<VipPlanStatisticsDto>();

        /// <summary>
        /// 按权益类型分组的使用统计
        /// </summary>
        public List<VipBenefitUsageDto> BenefitUsageStatistics { get; set; } = new List<VipBenefitUsageDto>();

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// VIP计划统计DTO
    /// </summary>
    public class VipPlanStatisticsDto
    {
        /// <summary>
        /// VIP计划类型
        /// </summary>
        public string PlanType { get; set; }

        /// <summary>
        /// 用户数量
        /// </summary>
        public int UserCount { get; set; }

        /// <summary>
        /// 收入金额
        /// </summary>
        public decimal Revenue { get; set; }

        /// <summary>
        /// 转化率（百分比）
        /// </summary>
        public decimal ConversionRate { get; set; }

        /// <summary>
        /// 平均订阅时长（天）
        /// </summary>
        public double AverageSubscriptionDays { get; set; }

        /// <summary>
        /// 续费率（百分比）
        /// </summary>
        public decimal RenewalRate { get; set; }
    }

    /// <summary>
    /// VIP权益使用统计DTO
    /// </summary>
    public class VipBenefitUsageDto
    {
        /// <summary>
        /// 权益类型
        /// </summary>
        public string BenefitType { get; set; }

        /// <summary>
        /// 权益名称
        /// </summary>
        public string BenefitName { get; set; }

        /// <summary>
        /// 使用用户数
        /// </summary>
        public int UsersCount { get; set; }

        /// <summary>
        /// 总使用次数
        /// </summary>
        public long TotalUsage { get; set; }

        /// <summary>
        /// 平均使用率（百分比）
        /// </summary>
        public decimal AverageUsageRate { get; set; }

        /// <summary>
        /// 配额利用率（百分比）
        /// </summary>
        public decimal QuotaUtilizationRate { get; set; }

        /// <summary>
        /// 最受欢迎程度排名
        /// </summary>
        public int PopularityRank { get; set; }
    }

    /// <summary>
    /// VIP转化漏斗分析DTO
    /// </summary>
    public class VipConversionFunnelDto
    {
        /// <summary>
        /// 漏斗阶段名称
        /// </summary>
        public string StageName { get; set; }

        /// <summary>
        /// 用户数量
        /// </summary>
        public int UserCount { get; set; }

        /// <summary>
        /// 转化率（百分比）
        /// </summary>
        public decimal ConversionRate { get; set; }

        /// <summary>
        /// 流失率（百分比）
        /// </summary>
        public decimal DropOffRate { get; set; }
    }

    /// <summary>
    /// VIP收入分析DTO
    /// </summary>
    public class VipRevenueAnalyticsDto
    {
        /// <summary>
        /// 分析日期
        /// </summary>
        public DateTime AnalysisDate { get; set; }

        /// <summary>
        /// 每月经常性收入（MRR）
        /// </summary>
        public decimal MonthlyRecurringRevenue { get; set; }

        /// <summary>
        /// 年化经常性收入（ARR）
        /// </summary>
        public decimal AnnualRecurringRevenue { get; set; }

        /// <summary>
        /// 客户生命周期价值（LTV）
        /// </summary>
        public decimal CustomerLifetimeValue { get; set; }

        /// <summary>
        /// 平均客户获取成本（CAC）
        /// </summary>
        public decimal CustomerAcquisitionCost { get; set; }

        /// <summary>
        /// LTV/CAC比率
        /// </summary>
        public decimal LtvToCacRatio { get; set; }

        /// <summary>
        /// 收入增长率（百分比）
        /// </summary>
        public decimal RevenueGrowthRate { get; set; }
    }

    /// <summary>
    /// VIP用户行为分析DTO
    /// </summary>
    public class VipUserBehaviorAnalyticsDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// VIP等级
        /// </summary>
        public string VipLevel { get; set; }

        /// <summary>
        /// 平均日活跃时长（分钟）
        /// </summary>
        public double AverageDailyActiveMinutes { get; set; }

        /// <summary>
        /// 功能使用频次分布
        /// </summary>
        public Dictionary<string, int> FeatureUsageFrequency { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 权益满意度评分
        /// </summary>
        public decimal BenefitSatisfactionScore { get; set; }

        /// <summary>
        /// 流失风险评分
        /// </summary>
        public decimal ChurnRiskScore { get; set; }

        /// <summary>
        /// 升级潜力评分
        /// </summary>
        public decimal UpgradePotentialScore { get; set; }
    }
}