using System;
using System.Collections.Generic;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// 安全统计概览DTO
/// </summary>
public class SecurityOverviewDto
{
    /// <summary>
    /// 统计时间范围开始
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 统计时间范围结束
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 总访问控制规则数
    /// </summary>
    public int TotalIpAccessRules { get; set; }

    /// <summary>
    /// 启用的访问控制规则数
    /// </summary>
    public int EnabledIpAccessRules { get; set; }

    /// <summary>
    /// 白名单规则数
    /// </summary>
    public int WhitelistRules { get; set; }

    /// <summary>
    /// 黑名单规则数
    /// </summary>
    public int BlacklistRules { get; set; }

    /// <summary>
    /// 总频率限制规则数
    /// </summary>
    public int TotalRateLimitRules { get; set; }

    /// <summary>
    /// 启用的频率限制规则数
    /// </summary>
    public int EnabledRateLimitRules { get; set; }

    /// <summary>
    /// 总违规记录数
    /// </summary>
    public int TotalViolations { get; set; }

    /// <summary>
    /// 当前被封禁的IP数量
    /// </summary>
    public int BlockedIpCount { get; set; }

    /// <summary>
    /// 今日违规次数
    /// </summary>
    public int TodayViolations { get; set; }

    /// <summary>
    /// 昨日违规次数
    /// </summary>
    public int YesterdayViolations { get; set; }

    /// <summary>
    /// 违规趋势（正数表示增长）
    /// </summary>
    public double ViolationTrend => YesterdayViolations == 0 ? 0 : 
        ((double)(TodayViolations - YesterdayViolations) / YesterdayViolations) * 100;

    /// <summary>
    /// 统计生成时间
    /// </summary>
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 频率限制统计DTO
/// </summary>
public class RateLimitStatisticsDto
{
    /// <summary>
    /// 统计时间范围开始
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 统计时间范围结束
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 总触发次数
    /// </summary>
    public int TotalTriggers { get; set; }

    /// <summary>
    /// 每日统计
    /// </summary>
    public List<DailyRateLimitStatDto> DailyStats { get; set; } = new();

    /// <summary>
    /// 按规则统计
    /// </summary>
    public List<RuleViolationStatDto> RuleStats { get; set; } = new();

    /// <summary>
    /// 平均每日违规次数
    /// </summary>
    public double AverageDaily => DailyStats.Count == 0 ? 0 : (double)TotalTriggers / DailyStats.Count;
}

/// <summary>
/// 每日频率限制统计DTO
/// </summary>
public class DailyRateLimitStatDto
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// 违规次数
    /// </summary>
    public int ViolationCount { get; set; }

    /// <summary>
    /// 封禁次数
    /// </summary>
    public int BlockCount { get; set; }

    /// <summary>
    /// 唯一IP数量
    /// </summary>
    public int UniqueIpCount { get; set; }
}

/// <summary>
/// 规则违规统计DTO
/// </summary>
public class RuleViolationStatDto
{
    /// <summary>
    /// 规则ID
    /// </summary>
    public Guid RuleId { get; set; }

    /// <summary>
    /// 规则名称
    /// </summary>
    public string RuleName { get; set; } = string.Empty;

    /// <summary>
    /// 路径模式
    /// </summary>
    public string PathPattern { get; set; } = string.Empty;

    /// <summary>
    /// 违规次数
    /// </summary>
    public int ViolationCount { get; set; }

    /// <summary>
    /// 影响的唯一IP数量
    /// </summary>
    public int AffectedIpCount { get; set; }

    /// <summary>
    /// 最后违规时间
    /// </summary>
    public DateTime? LastViolationTime { get; set; }
}

/// <summary>
/// IP访问统计DTO
/// </summary>
public class IpAccessStatisticsDto
{
    /// <summary>
    /// 统计时间范围开始
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 统计时间范围结束
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 总访问尝试次数
    /// </summary>
    public int TotalAccessAttempts { get; set; }

    /// <summary>
    /// 被拒绝的访问次数
    /// </summary>
    public int DeniedAccessCount { get; set; }

    /// <summary>
    /// 白名单命中次数
    /// </summary>
    public int WhitelistHits { get; set; }

    /// <summary>
    /// 黑名单命中次数
    /// </summary>
    public int BlacklistHits { get; set; }

    /// <summary>
    /// 访问拒绝率
    /// </summary>
    public double DenialRate => TotalAccessAttempts == 0 ? 0 : 
        (double)DeniedAccessCount / TotalAccessAttempts * 100;

    /// <summary>
    /// 每日统计
    /// </summary>
    public List<DailyIpAccessStatDto> DailyStats { get; set; } = new();
}

/// <summary>
/// 每日IP访问统计DTO
/// </summary>
public class DailyIpAccessStatDto
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// 访问尝试次数
    /// </summary>
    public int AccessAttempts { get; set; }

    /// <summary>
    /// 被拒绝次数
    /// </summary>
    public int DeniedCount { get; set; }

    /// <summary>
    /// 唯一IP数量
    /// </summary>
    public int UniqueIpCount { get; set; }

    /// <summary>
    /// 拒绝率
    /// </summary>
    public double DenialRate => AccessAttempts == 0 ? 0 : (double)DeniedCount / AccessAttempts * 100;
}

/// <summary>
/// IP违规统计DTO
/// </summary>
public class IpViolationStatsDto
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 违规次数
    /// </summary>
    public int ViolationCount { get; set; }

    /// <summary>
    /// 最后违规时间
    /// </summary>
    public DateTime LastViolationTime { get; set; }

    /// <summary>
    /// 涉及的规则数量
    /// </summary>
    public int AffectedRuleCount { get; set; }

    /// <summary>
    /// 当前封禁状态
    /// </summary>
    public bool IsCurrentlyBlocked { get; set; }

    /// <summary>
    /// 解封时间
    /// </summary>
    public DateTime? UnblockedAt { get; set; }
}