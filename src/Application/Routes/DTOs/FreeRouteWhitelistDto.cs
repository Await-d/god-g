using System;

namespace GodApi.Application.Routes.DTOs;

/// <summary>
/// 免费路由IP白名单DTO
/// </summary>
public class FreeRouteWhitelistDto
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 是否生效中
    /// </summary>
    public bool IsActive { get; set; }
}