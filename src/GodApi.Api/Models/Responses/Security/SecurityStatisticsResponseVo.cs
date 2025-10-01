namespace GodApi.Api.Models.Responses.Security;

/// <summary>
/// 安全概览响应VO
/// </summary>
public class SecurityOverviewResponseVo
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
    /// 总IP访问控制规则数
    /// </summary>
    public int TotalIpAccessRules { get; set; }

    /// <summary>
    /// 启用的IP访问控制规则数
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
    public double ViolationTrend { get; set; }

    /// <summary>
    /// 统计生成时间
    /// </summary>
    public DateTime GeneratedAt { get; set; }
}

/// <summary>
/// 威胁分析响应VO
/// </summary>
public class ThreatAnalysisResponseVo
{
    /// <summary>
    /// 分析开始时间
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 分析结束时间
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 总威胁数量
    /// </summary>
    public int TotalThreats { get; set; }

    /// <summary>
    /// 高危威胁数量
    /// </summary>
    public int HighSeverityThreats { get; set; }

    /// <summary>
    /// 中危威胁数量
    /// </summary>
    public int MediumSeverityThreats { get; set; }

    /// <summary>
    /// 低危威胁数量
    /// </summary>
    public int LowSeverityThreats { get; set; }

    /// <summary>
    /// 检测到的威胁列表
    /// </summary>
    public List<SecurityThreatResponseVo> Threats { get; set; } = new();

    /// <summary>
    /// 分析时间戳
    /// </summary>
    public DateTime AnalysisTimestamp { get; set; }
}

/// <summary>
/// 安全威胁响应VO
/// </summary>
public class SecurityThreatResponseVo
{
    /// <summary>
    /// 威胁类型
    /// </summary>
    public string ThreatType { get; set; } = string.Empty;

    /// <summary>
    /// 威胁等级
    /// </summary>
    public string ThreatLevel { get; set; } = string.Empty;

    /// <summary>
    /// 来源IP地址
    /// </summary>
    public string? SourceIp { get; set; }

    /// <summary>
    /// 威胁描述
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// 检测时间
    /// </summary>
    public DateTime DetectedAt { get; set; }

    /// <summary>
    /// 置信度
    /// </summary>
    public double Confidence { get; set; }

    /// <summary>
    /// 威胁元数据
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// 实时威胁监控响应VO
/// </summary>
public class RealTimeThreatMonitorResponseVo
{
    /// <summary>
    /// 当前威胁级别
    /// </summary>
    public string CurrentThreatLevel { get; set; } = string.Empty;

    /// <summary>
    /// 最后一小时请求数
    /// </summary>
    public int LastHourRequests { get; set; }

    /// <summary>
    /// 最后一小时被阻止请求数
    /// </summary>
    public int LastHourBlocked { get; set; }

    /// <summary>
    /// 阻止率百分比
    /// </summary>
    public double BlockRate { get; set; }

    /// <summary>
    /// 活跃威胁IP数量
    /// </summary>
    public int ActiveThreatIps { get; set; }

    /// <summary>
    /// 24小时安全趋势
    /// </summary>
    public List<HourlySecurityTrendResponseVo> HourlyTrend { get; set; } = new();

    /// <summary>
    /// 最活跃的威胁IP列表
    /// </summary>
    public List<ActiveThreatIpResponseVo> TopActiveThreatIps { get; set; } = new();

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// 每小时安全趋势响应VO
/// </summary>
public class HourlySecurityTrendResponseVo
{
    /// <summary>
    /// 小时时间戳
    /// </summary>
    public DateTime Hour { get; set; }

    /// <summary>
    /// 请求数
    /// </summary>
    public int Requests { get; set; }

    /// <summary>
    /// 违规数
    /// </summary>
    public int Violations { get; set; }

    /// <summary>
    /// 威胁级别
    /// </summary>
    public string ThreatLevel { get; set; } = string.Empty;
}

/// <summary>
/// 活跃威胁IP响应VO
/// </summary>
public class ActiveThreatIpResponseVo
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
    public DateTime LastViolation { get; set; }

    /// <summary>
    /// 是否当前被封禁
    /// </summary>
    public bool IsCurrentlyBlocked { get; set; }
}