namespace GodApi.Api.Models.Responses.Security;

/// <summary>
/// 频率限制规则响应VO
/// </summary>
public class RateLimitRuleResponseVo
{
    /// <summary>
    /// 规则ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 规则名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 规则描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 路径模式
    /// </summary>
    public string PathPattern { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string? HttpMethod { get; set; }

    /// <summary>
    /// 最大请求数
    /// </summary>
    public int MaxRequests { get; set; }

    /// <summary>
    /// 时间窗口（秒）
    /// </summary>
    public int TimeWindowSeconds { get; set; }

    /// <summary>
    /// 策略类型
    /// </summary>
    public int PolicyType { get; set; }

    /// <summary>
    /// 策略类型名称
    /// </summary>
    public string PolicyTypeName => PolicyType switch
    {
        0 => "固定窗口",
        1 => "滑动窗口", 
        2 => "令牌桶",
        _ => "未知"
    };

    /// <summary>
    /// 限制作用域
    /// </summary>
    public int LimitScope { get; set; }

    /// <summary>
    /// 限制作用域名称
    /// </summary>
    public string LimitScopeName => LimitScope switch
    {
        0 => "全局",
        1 => "IP地址",
        2 => "用户",
        3 => "API令牌",
        _ => "未知"
    };

    /// <summary>
    /// 封禁时长（秒）
    /// </summary>
    public int BlockDurationSeconds { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// 优先级
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 统计信息
    /// </summary>
    public RateLimitStatisticsResponseVo? Statistics { get; set; }
}

/// <summary>
/// 频率限制违规记录响应VO
/// </summary>
public class RateLimitViolationResponseVo
{
    /// <summary>
    /// 违规记录ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 规则ID
    /// </summary>
    public Guid RuleId { get; set; }

    /// <summary>
    /// 规则名称
    /// </summary>
    public string RuleName { get; set; } = string.Empty;

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 请求路径
    /// </summary>
    public string RequestPath { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string HttpMethod { get; set; } = string.Empty;

    /// <summary>
    /// 违规时间
    /// </summary>
    public DateTime ViolationTime { get; set; }

    /// <summary>
    /// 请求计数
    /// </summary>
    public int RequestCount { get; set; }

    /// <summary>
    /// 请求限制
    /// </summary>
    public int RequestLimit { get; set; }

    /// <summary>
    /// 时间窗口（秒）
    /// </summary>
    public int TimeWindowSeconds { get; set; }

    /// <summary>
    /// 封禁时长（秒）
    /// </summary>
    public int BlockDurationSeconds { get; set; }

    /// <summary>
    /// User-Agent
    /// </summary>
    public string? UserAgent { get; set; }
}

/// <summary>
/// 频率限制统计响应VO
/// </summary>
public class RateLimitStatisticsResponseVo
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
    public List<DailyRateLimitStatResponseVo> DailyStats { get; set; } = new();

    /// <summary>
    /// 按规则统计
    /// </summary>
    public List<RuleViolationStatResponseVo> RuleStats { get; set; } = new();

    /// <summary>
    /// 平均每日违规次数
    /// </summary>
    public double AverageDaily { get; set; }
}

/// <summary>
/// 每日频率限制统计响应VO
/// </summary>
public class DailyRateLimitStatResponseVo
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
/// 规则违规统计响应VO
/// </summary>
public class RuleViolationStatResponseVo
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