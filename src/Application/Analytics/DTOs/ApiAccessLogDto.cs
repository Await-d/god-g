using System;

namespace GodApi.Application.Analytics.DTOs;

/// <summary>
/// API访问日志DTO
/// </summary>
public class ApiAccessLogDto
{
    /// <summary>
    /// 日志ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string RoutePath { get; set; }

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string HttpMethod { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string UserAgent { get; set; }

    /// <summary>
    /// 国家
    /// </summary>
    public string Country { get; set; }

    /// <summary>
    /// 城市
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// 状态码
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// 响应时间(毫秒)
    /// </summary>
    public long ResponseTime { get; set; }

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
}