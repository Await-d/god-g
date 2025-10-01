using System;
using System.Collections.Generic;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// 威胁分析结果DTO
/// </summary>
public class ThreatAnalysisDto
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
    public List<SecurityThreatDto> Threats { get; set; } = new();

    /// <summary>
    /// 分析时间戳
    /// </summary>
    public DateTime AnalysisTimestamp { get; set; }
}

/// <summary>
/// 安全威胁DTO
/// </summary>
public class SecurityThreatDto
{
    /// <summary>
    /// 威胁类型
    /// </summary>
    public string ThreatType { get; set; } = string.Empty;

    /// <summary>
    /// 威胁等级 (Low, Medium, High, Critical)
    /// </summary>
    public string ThreatLevel { get; set; } = string.Empty;

    /// <summary>
    /// 来源IP地址（如果适用）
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
    /// 置信度 (0.0 - 1.0)
    /// </summary>
    public double Confidence { get; set; }

    /// <summary>
    /// 威胁元数据
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// 安全事件报告DTO
/// </summary>
public class SecurityEventReportDto
{
    /// <summary>
    /// 报告时间段描述
    /// </summary>
    public string ReportPeriod { get; set; } = string.Empty;

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 总请求数
    /// </summary>
    public int TotalRequests { get; set; }

    /// <summary>
    /// 被阻止的请求数
    /// </summary>
    public int BlockedRequests { get; set; }

    /// <summary>
    /// 失败请求数
    /// </summary>
    public int FailedRequests { get; set; }

    /// <summary>
    /// 安全评分 (0-100)
    /// </summary>
    public double SecurityScore { get; set; }

    /// <summary>
    /// 按类型分组的违规统计
    /// </summary>
    public Dictionary<string, int> ViolationsByType { get; set; } = new();

    /// <summary>
    /// 最危险的IP列表
    /// </summary>
    public List<IpThreatDto> TopThreatIps { get; set; } = new();

    /// <summary>
    /// 安全指标
    /// </summary>
    public List<SecurityMetricDto> SecurityMetrics { get; set; } = new();

    /// <summary>
    /// 报告生成时间
    /// </summary>
    public DateTime GeneratedAt { get; set; }
}

/// <summary>
/// IP威胁DTO
/// </summary>
public class IpThreatDto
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
    /// 威胁评分 (0-100)
    /// </summary>
    public double ThreatScore { get; set; }
}

/// <summary>
/// 安全指标DTO
/// </summary>
public class SecurityMetricDto
{
    /// <summary>
    /// 指标名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 平均值
    /// </summary>
    public double AverageValue { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public double MaxValue { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    public double MinValue { get; set; }

    /// <summary>
    /// 单位
    /// </summary>
    public string Unit { get; set; } = string.Empty;
}

/// <summary>
/// 实时威胁监控DTO
/// </summary>
public class RealTimeThreatMonitorDto
{
    /// <summary>
    /// 当前威胁级别 (Low, Medium, High, Critical)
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
    public List<HourlySecurityTrendDto> HourlyTrend { get; set; } = new();

    /// <summary>
    /// 最活跃的威胁IP列表
    /// </summary>
    public List<ActiveThreatIpDto> TopActiveThreatIps { get; set; } = new();

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// 每小时安全趋势DTO
/// </summary>
public class HourlySecurityTrendDto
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
/// 活跃威胁IP DTO
/// </summary>
public class ActiveThreatIpDto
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

/// <summary>
/// 失败请求分析DTO
/// </summary>
public class FailedRequestAnalysisDto
{
    /// <summary>
    /// HTTP状态码
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// 失败次数
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 占失败请求的百分比
    /// </summary>
    public double Percentage { get; set; }
}