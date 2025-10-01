using System;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// IP CIDR范围DTO
/// </summary>
public class IpCidrRangeDto
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 所属IP访问控制ID
    /// </summary>
    public Guid IpAccessControlId { get; set; }

    /// <summary>
    /// CIDR表示法
    /// </summary>
    public string CidrNotation { get; set; } = string.Empty;

    /// <summary>
    /// 起始IP地址
    /// </summary>
    public string StartIp { get; set; } = string.Empty;

    /// <summary>
    /// 结束IP地址
    /// </summary>
    public string EndIp { get; set; } = string.Empty;

    /// <summary>
    /// 前缀长度
    /// </summary>
    public int PrefixLength { get; set; }

    /// <summary>
    /// 描述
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
}

/// <summary>
/// 创建IP CIDR范围DTO
/// </summary>
public class CreateIpCidrRangeDto
{
    /// <summary>
    /// 所属IP访问控制ID
    /// </summary>
    public Guid IpAccessControlId { get; set; }

    /// <summary>
    /// CIDR表示法
    /// </summary>
    public string CidrNotation { get; set; } = string.Empty;

    /// <summary>
    /// 描述
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// 更新IP CIDR范围DTO
/// </summary>
public class UpdateIpCidrRangeDto
{
    /// <summary>
    /// CIDR表示法
    /// </summary>
    public string? CidrNotation { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string? Description { get; set; }
}