using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Responses.Git;

/// <summary>
/// Git凭据统计信息响应
/// </summary>
public class GitCredentialStatisticsResponseVo
{
    /// <summary>
    /// 总凭据数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 活跃凭据数量
    /// </summary>
    public int ActiveCount { get; set; }

    /// <summary>
    /// 已过期凭据数量
    /// </summary>
    public int ExpiredCount { get; set; }

    /// <summary>
    /// 即将过期凭据数量（7天内）
    /// </summary>
    public int ExpiringSoonCount { get; set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// 总使用次数
    /// </summary>
    public int TotalUsageCount { get; set; }

    /// <summary>
    /// 最常用的认证类型
    /// </summary>
    public GitAuthType? MostUsedAuthType { get; set; }

    /// <summary>
    /// 最常用认证类型名称
    /// </summary>
    public string? MostUsedAuthTypeName { get; set; }

    /// <summary>
    /// 按认证类型分组的统计
    /// </summary>
    public List<AuthTypeStatisticVo> AuthTypeStatistics { get; set; } = new();

    /// <summary>
    /// 统计生成时间
    /// </summary>
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 按认证类型分组的统计信息
/// </summary>
public class AuthTypeStatisticVo
{
    /// <summary>
    /// 认证类型
    /// </summary>
    public GitAuthType AuthType { get; set; }

    /// <summary>
    /// 认证类型名称
    /// </summary>
    public string AuthTypeName { get; set; } = "";

    /// <summary>
    /// 数量
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; set; }
}