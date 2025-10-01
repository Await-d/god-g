using System;
using GodApi.Domain.Services.Content;

namespace GodApi.Api.Models.Responses.FreeRoute;

/// <summary>
/// IP访问控制响应模型
/// </summary>
public class IpAccessControlResponseVo
{
    /// <summary>
    /// 记录ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// IP地址或CIDR范围
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 列表类型
    /// </summary>
    public IpAccessListType ListType { get; set; }

    /// <summary>
    /// 列表类型名称
    /// </summary>
    public string ListTypeName => ListType switch
    {
        IpAccessListType.Whitelist => "白名单",
        IpAccessListType.Blacklist => "黑名单",
        _ => "未知"
    };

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

    /// <summary>
    /// 是否为CIDR范围
    /// </summary>
    public bool IsCidrRange => IpAddress.Contains('/');

    /// <summary>
    /// 最后匹配时间
    /// </summary>
    public DateTime? LastMatchedAt { get; set; }

    /// <summary>
    /// 匹配次数
    /// </summary>
    public int MatchCount { get; set; }
}

/// <summary>
/// IP访问检查结果响应模型
/// </summary>
public class IpAccessCheckResponseVo
{
    /// <summary>
    /// 是否允许访问
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 访问状态
    /// </summary>
    public IpAccessStatus AccessStatus { get; set; }

    /// <summary>
    /// 访问状态名称
    /// </summary>
    public string AccessStatusName => AccessStatus switch
    {
        IpAccessStatus.Allowed => "允许访问",
        IpAccessStatus.Whitelisted => "白名单",
        IpAccessStatus.Blacklisted => "黑名单",
        IpAccessStatus.Unknown => "未知IP",
        _ => "未知状态"
    };

    /// <summary>
    /// 拒绝原因
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 检查时间
    /// </summary>
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}