using System;

namespace GodApi.Api.Models.Responses.FreeRoute;

/// <summary>
/// 配额检查响应模型
/// </summary>
public class QuotaCheckResponseVo
{
    /// <summary>
    /// 是否允许访问
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 拒绝原因
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// 当前使用计数
    /// </summary>
    public int CurrentUsageCount { get; set; }

    /// <summary>
    /// 配额限制
    /// </summary>
    public int QuotaLimit { get; set; }

    /// <summary>
    /// 剩余配额
    /// </summary>
    public int RemainingQuota { get; set; }

    /// <summary>
    /// 重置时间
    /// </summary>
    public DateTime? ResetTime { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 检查时间
    /// </summary>
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 配额类型（日/周/月）
    /// </summary>
    public string QuotaType { get; set; } = string.Empty;

    /// <summary>
    /// 使用百分比
    /// </summary>
    public double UsagePercentage => QuotaLimit > 0 ? (double)CurrentUsageCount / QuotaLimit * 100 : 0;
}