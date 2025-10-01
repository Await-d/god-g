namespace GodApi.Api.Models.Responses.Security;

/// <summary>
/// IP访问控制响应VO
/// </summary>
public class IpAccessControlResponseVo
{
    /// <summary>
    /// 规则ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 控制类型
    /// </summary>
    public int ControlType { get; set; }

    /// <summary>
    /// 控制类型名称
    /// </summary>
    public string ControlTypeName => ControlType == 0 ? "白名单" : "黑名单";

    /// <summary>
    /// 规则名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 规则描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// CIDR范围列表
    /// </summary>
    public List<IpCidrRangeResponseVo> CidrRanges { get; set; } = new();

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// 优先级
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid? CreatedById { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
}

/// <summary>
/// IP CIDR范围响应VO
/// </summary>
public class IpCidrRangeResponseVo
{
    /// <summary>
    /// 范围ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// CIDR表示法
    /// </summary>
    public string CidrNotation { get; set; } = string.Empty;

    /// <summary>
    /// 开始IP地址
    /// </summary>
    public string StartIpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 结束IP地址
    /// </summary>
    public string EndIpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// IP访问检查结果响应VO
/// </summary>
public class IpAccessCheckResultResponseVo
{
    /// <summary>
    /// 是否允许访问
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 匹配的规则ID
    /// </summary>
    public Guid? MatchedRuleId { get; set; }

    /// <summary>
    /// 匹配的规则名称
    /// </summary>
    public string? MatchedRuleName { get; set; }

    /// <summary>
    /// 控制类型
    /// </summary>
    public int? ControlType { get; set; }

    /// <summary>
    /// 拒绝原因
    /// </summary>
    public string? DenyReason { get; set; }

    /// <summary>
    /// 检查时间
    /// </summary>
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// IP封禁状态响应VO
/// </summary>
public class IpBlockStatusResponseVo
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
    /// 封禁开始时间
    /// </summary>
    public DateTime? BlockedAt { get; set; }

    /// <summary>
    /// 封禁结束时间
    /// </summary>
    public DateTime? BlockedUntil { get; set; }

    /// <summary>
    /// 封禁原因
    /// </summary>
    public string? BlockReason { get; set; }

    /// <summary>
    /// 违规次数
    /// </summary>
    public int ViolationCount { get; set; }

    /// <summary>
    /// 最后违规时间
    /// </summary>
    public DateTime? LastViolationTime { get; set; }

    /// <summary>
    /// 剩余封禁时间（秒）
    /// </summary>
    public int RemainingBlockSeconds
    {
        get
        {
            if (!IsBlocked || !BlockedUntil.HasValue)
                return 0;

            var remaining = (BlockedUntil.Value - DateTime.UtcNow).TotalSeconds;
            return Math.Max(0, (int)remaining);
        }
    }
}