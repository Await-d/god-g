using System;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// 频率限制违规记录DTO
/// </summary>
public class RateLimitViolationDto
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 违反的规则ID
    /// </summary>
    public Guid RuleId { get; set; }

    /// <summary>
    /// 违反的规则信息
    /// </summary>
    public RateLimitRuleDto? Rule { get; set; }

    /// <summary>
    /// 违规IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 请求路径
    /// </summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// 违规时间
    /// </summary>
    public DateTime ViolationTime { get; set; }

    /// <summary>
    /// 违规时的请求计数
    /// </summary>
    public int RequestCount { get; set; }

    /// <summary>
    /// 允许的请求计数
    /// </summary>
    public int AllowedCount { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 来源
    /// </summary>
    public string? Referer { get; set; }

    /// <summary>
    /// 封禁持续时间（分钟）
    /// </summary>
    public int? BlockDuration { get; set; }

    /// <summary>
    /// 是否被封禁
    /// </summary>
    public bool IsBlocked { get; set; }

    /// <summary>
    /// 解封时间
    /// </summary>
    public DateTime? UnblockedAt { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 超出数量
    /// </summary>
    public int ExceededCount => RequestCount - AllowedCount;

    /// <summary>
    /// 是否仍在封禁期
    /// </summary>
    public bool IsCurrentlyBlocked => IsBlocked && (!UnblockedAt.HasValue || UnblockedAt.Value > DateTime.UtcNow);
}

/// <summary>
/// 创建频率限制违规记录DTO
/// </summary>
public class CreateRateLimitViolationDto
{
    /// <summary>
    /// 违反的规则ID
    /// </summary>
    public Guid RuleId { get; set; }

    /// <summary>
    /// 违规IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 请求路径
    /// </summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// 违规时间
    /// </summary>
    public DateTime ViolationTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 违规时的请求计数
    /// </summary>
    public int RequestCount { get; set; }

    /// <summary>
    /// 允许的请求计数
    /// </summary>
    public int AllowedCount { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 来源
    /// </summary>
    public string? Referer { get; set; }

    /// <summary>
    /// 封禁持续时间（分钟）
    /// </summary>
    public int? BlockDuration { get; set; }

    /// <summary>
    /// 是否封禁
    /// </summary>
    public bool IsBlocked { get; set; } = false;
}

/// <summary>
/// IP封禁状态DTO
/// </summary>
public class IpBlockStatusDto
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 是否被封禁
    /// </summary>
    public bool IsBlocked { get; set; }

    /// <summary>
    /// 解封时间
    /// </summary>
    public DateTime? UnblockedAt { get; set; }

    /// <summary>
    /// 封禁原因
    /// </summary>
    public string? BlockReason { get; set; }

    /// <summary>
    /// 最近违规记录
    /// </summary>
    public RateLimitViolationDto? LatestViolation { get; set; }

    /// <summary>
    /// 违规次数（24小时内）
    /// </summary>
    public int ViolationCount24h { get; set; }

    /// <summary>
    /// 检查时间
    /// </summary>
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 剩余封禁时间（分钟）
    /// </summary>
    public int? RemainingBlockMinutes
    {
        get
        {
            if (!IsBlocked || !UnblockedAt.HasValue) return null;
            var remaining = (UnblockedAt.Value - DateTime.UtcNow).TotalMinutes;
            return remaining > 0 ? (int)Math.Ceiling(remaining) : 0;
        }
    }
}