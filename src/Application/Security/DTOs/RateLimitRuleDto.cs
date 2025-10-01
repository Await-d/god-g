using System;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// 频率限制规则DTO
/// </summary>
public class RateLimitRuleDto
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 规则名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 请求匹配模式
    /// </summary>
    public string PathPattern { get; set; } = string.Empty;

    /// <summary>
    /// 针对特定API令牌的限制
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// 针对特定IP的限制
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 针对特定HTTP方法的限制
    /// </summary>
    public string? HttpMethod { get; set; }

    /// <summary>
    /// 时间窗口值
    /// </summary>
    public int TimeWindow { get; set; }

    /// <summary>
    /// 时间窗口单位（0=秒，1=分钟，2=小时，3=天）
    /// </summary>
    public int TimeWindowUnit { get; set; }

    /// <summary>
    /// 时间窗口单位名称
    /// </summary>
    public string TimeWindowUnitName => TimeWindowUnit switch
    {
        0 => "秒",
        1 => "分钟", 
        2 => "小时",
        3 => "天",
        _ => "未知"
    };

    /// <summary>
    /// 限制策略类型（0=固定窗口，1=滑动窗口）
    /// </summary>
    public int PolicyType { get; set; }

    /// <summary>
    /// 策略类型名称
    /// </summary>
    public string PolicyTypeName => PolicyType == 0 ? "固定窗口" : "滑动窗口";

    /// <summary>
    /// 最大请求数量
    /// </summary>
    public int MaxRequests { get; set; }

    /// <summary>
    /// 优先级，数字越小优先级越高
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// 规则描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// 完整描述
    /// </summary>
    public string FullDescription => 
        $"在 {TimeWindow} {TimeWindowUnitName}内最多允许 {MaxRequests} 次请求";
}

/// <summary>
/// 创建频率限制规则DTO
/// </summary>
public class CreateRateLimitRuleDto
{
    /// <summary>
    /// 规则名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 请求匹配模式
    /// </summary>
    public string PathPattern { get; set; } = string.Empty;

    /// <summary>
    /// 针对特定API令牌的限制
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// 针对特定IP的限制
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 针对特定HTTP方法的限制
    /// </summary>
    public string? HttpMethod { get; set; }

    /// <summary>
    /// 时间窗口值
    /// </summary>
    public int TimeWindow { get; set; }

    /// <summary>
    /// 时间窗口单位（0=秒，1=分钟，2=小时，3=天）
    /// </summary>
    public int TimeWindowUnit { get; set; }

    /// <summary>
    /// 限制策略类型（0=固定窗口，1=滑动窗口）
    /// </summary>
    public int PolicyType { get; set; } = 0;

    /// <summary>
    /// 最大请求数量
    /// </summary>
    public int MaxRequests { get; set; }

    /// <summary>
    /// 优先级，数字越小优先级越高
    /// </summary>
    public int Priority { get; set; } = 100;

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 规则描述
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// 更新频率限制规则DTO
/// </summary>
public class UpdateRateLimitRuleDto
{
    /// <summary>
    /// 规则名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 请求匹配模式
    /// </summary>
    public string? PathPattern { get; set; }

    /// <summary>
    /// 针对特定API令牌的限制
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// 针对特定IP的限制
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 针对特定HTTP方法的限制
    /// </summary>
    public string? HttpMethod { get; set; }

    /// <summary>
    /// 时间窗口值
    /// </summary>
    public int? TimeWindow { get; set; }

    /// <summary>
    /// 时间窗口单位（0=秒，1=分钟，2=小时，3=天）
    /// </summary>
    public int? TimeWindowUnit { get; set; }

    /// <summary>
    /// 限制策略类型（0=固定窗口，1=滑动窗口）
    /// </summary>
    public int? PolicyType { get; set; }

    /// <summary>
    /// 最大请求数量
    /// </summary>
    public int? MaxRequests { get; set; }

    /// <summary>
    /// 优先级，数字越小优先级越高
    /// </summary>
    public int? Priority { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 规则描述
    /// </summary>
    public string? Description { get; set; }
}