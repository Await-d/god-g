using System;
using System.Collections.Generic;

namespace GodApi.Api.Models.Responses.VipConfig;

/// <summary>
/// VIP分析数据响应对象
/// </summary>
public class VipAnalyticsResponseVo
{
    /// <summary>
    /// 分析开始日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 分析结束日期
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
    /// 转化率(%)
    /// </summary>
    public decimal ConversionRate { get; set; }

    /// <summary>
    /// 留存率(%)
    /// </summary>
    public decimal RetentionRate { get; set; }

    /// <summary>
    /// 总收入
    /// </summary>
    public decimal TotalRevenue { get; set; }

    /// <summary>
    /// 平均每用户收入
    /// </summary>
    public decimal AverageRevenuePerUser { get; set; }

    /// <summary>
    /// 计划统计数据
    /// </summary>
    public List<VipPlanStatisticsVo> PlanStatistics { get; set; } = new List<VipPlanStatisticsVo>();

    /// <summary>
    /// 权益使用统计数据
    /// </summary>
    public List<BenefitUsageStatisticsVo> BenefitUsageStatistics { get; set; } = new List<BenefitUsageStatisticsVo>();

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// VIP计划统计数据
/// </summary>
public class VipPlanStatisticsVo
{
    /// <summary>
    /// 计划类型
    /// </summary>
    public string PlanType { get; set; }

    /// <summary>
    /// 用户数量
    /// </summary>
    public int UserCount { get; set; }

    /// <summary>
    /// 收入
    /// </summary>
    public decimal Revenue { get; set; }

    /// <summary>
    /// 转化率(%)
    /// </summary>
    public decimal ConversionRate { get; set; }

    /// <summary>
    /// 平均订阅天数
    /// </summary>
    public double AverageSubscriptionDays { get; set; }

    /// <summary>
    /// 续费率(%)
    /// </summary>
    public decimal RenewalRate { get; set; }
}

/// <summary>
/// 权益使用统计数据
/// </summary>
public class BenefitUsageStatisticsVo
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
    /// 平均使用率(%)
    /// </summary>
    public decimal AverageUsageRate { get; set; }

    /// <summary>
    /// 配额利用率(%)
    /// </summary>
    public decimal QuotaUtilizationRate { get; set; }

    /// <summary>
    /// 受欢迎程度排名
    /// </summary>
    public int PopularityRank { get; set; }
}