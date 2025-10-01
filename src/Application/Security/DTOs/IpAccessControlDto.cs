using System;
using System.Collections.Generic;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// IP访问控制DTO
/// </summary>
public class IpAccessControlDto
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 控制类型（0=白名单，1=黑名单）
    /// </summary>
    public int ControlType { get; set; }

    /// <summary>
    /// 控制类型名称
    /// </summary>
    public string ControlTypeName => ControlType == 0 ? "白名单" : "黑名单";

    /// <summary>
    /// 描述/原因
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid? CreatedById { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdatedAt { get; set; }

    /// <summary>
    /// 关联的CIDR范围列表
    /// </summary>
    public List<IpCidrRangeDto> CidrRanges { get; set; } = new();

    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
}

/// <summary>
/// 创建IP访问控制DTO
/// </summary>
public class CreateIpAccessControlDto
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 控制类型（0=白名单，1=黑名单）
    /// </summary>
    public int ControlType { get; set; }

    /// <summary>
    /// 描述/原因
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// 更新IP访问控制DTO
/// </summary>
public class UpdateIpAccessControlDto
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 控制类型（0=白名单，1=黑名单）
    /// </summary>
    public int? ControlType { get; set; }

    /// <summary>
    /// 描述/原因
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// IP访问检查结果DTO
/// </summary>
public class IpAccessCheckResultDto
{
    /// <summary>
    /// 是否允许访问
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 匹配的控制规则
    /// </summary>
    public IpAccessControlDto? MatchedRule { get; set; }

    /// <summary>
    /// 拒绝原因
    /// </summary>
    public string? DenialReason { get; set; }

    /// <summary>
    /// 检查时间
    /// </summary>
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}