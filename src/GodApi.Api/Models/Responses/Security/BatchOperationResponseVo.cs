namespace GodApi.Api.Models.Responses.Security;

/// <summary>
/// 批量操作结果响应VO
/// </summary>
/// <typeparam name="T">操作结果类型</typeparam>
public class BatchOperationResultResponseVo<T>
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 成功数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 失败数量
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// 总数量
    /// </summary>
    public int TotalCount => SuccessCount + FailureCount;

    /// <summary>
    /// 成功结果列表
    /// </summary>
    public List<T> SuccessResults { get; set; } = new();

    /// <summary>
    /// 错误列表
    /// </summary>
    public List<BatchOperationErrorResponseVo> Errors { get; set; } = new();

    /// <summary>
    /// 操作开始时间
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 操作结束时间
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 操作耗时（毫秒）
    /// </summary>
    public long ElapsedMilliseconds => (long)(EndTime - StartTime).TotalMilliseconds;

    /// <summary>
    /// 成功率
    /// </summary>
    public double SuccessRate => TotalCount == 0 ? 0 : (double)SuccessCount / TotalCount * 100;
}

/// <summary>
/// 批量操作错误响应VO
/// </summary>
public class BatchOperationErrorResponseVo
{
    /// <summary>
    /// 错误的项目索引
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 项目ID（如果有）
    /// </summary>
    public Guid? ItemId { get; set; }

    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息
    /// </summary>
    public string ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 错误详情
    /// </summary>
    public string? ErrorDetails { get; set; }
}

/// <summary>
/// 安全配置响应VO
/// </summary>
public class SecurityConfigResponseVo
{
    /// <summary>
    /// 配置版本
    /// </summary>
    public int Version { get; set; }

    /// <summary>
    /// 是否启用IP访问控制
    /// </summary>
    public bool EnableIpAccessControl { get; set; }

    /// <summary>
    /// 是否启用频率限制
    /// </summary>
    public bool EnableRateLimit { get; set; }

    /// <summary>
    /// 默认频率限制规则
    /// </summary>
    public DefaultRateLimitConfigResponseVo DefaultRateLimit { get; set; } = new();

    /// <summary>
    /// 安全日志设置
    /// </summary>
    public SecurityLoggingConfigResponseVo Logging { get; set; } = new();

    /// <summary>
    /// 威胁检测设置
    /// </summary>
    public ThreatDetectionConfigResponseVo ThreatDetection { get; set; } = new();

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// 默认频率限制配置响应VO
/// </summary>
public class DefaultRateLimitConfigResponseVo
{
    /// <summary>
    /// 默认最大请求数
    /// </summary>
    public int MaxRequests { get; set; }

    /// <summary>
    /// 默认时间窗口（秒）
    /// </summary>
    public int TimeWindowSeconds { get; set; }

    /// <summary>
    /// 默认封禁时长（秒）
    /// </summary>
    public int BlockDurationSeconds { get; set; }
}

/// <summary>
/// 安全日志配置响应VO
/// </summary>
public class SecurityLoggingConfigResponseVo
{
    /// <summary>
    /// 是否启用访问日志
    /// </summary>
    public bool EnableAccessLog { get; set; }

    /// <summary>
    /// 是否启用违规日志
    /// </summary>
    public bool EnableViolationLog { get; set; }

    /// <summary>
    /// 日志保留天数
    /// </summary>
    public int LogRetentionDays { get; set; }

    /// <summary>
    /// 是否记录敏感信息
    /// </summary>
    public bool LogSensitiveData { get; set; }
}

/// <summary>
/// 威胁检测配置响应VO
/// </summary>
public class ThreatDetectionConfigResponseVo
{
    /// <summary>
    /// 是否启用异常检测
    /// </summary>
    public bool EnableAnomalyDetection { get; set; }

    /// <summary>
    /// 异常检测阈值
    /// </summary>
    public double AnomalyThreshold { get; set; }

    /// <summary>
    /// 是否启用机器人检测
    /// </summary>
    public bool EnableBotDetection { get; set; }

    /// <summary>
    /// 机器人检测敏感度 (0.0-1.0)
    /// </summary>
    public double BotDetectionSensitivity { get; set; }

    /// <summary>
    /// 威胁分析时间窗口（分钟）
    /// </summary>
    public int AnalysisWindowMinutes { get; set; }
}