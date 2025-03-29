using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Analytics;

/// <summary>
/// API访问日志实体
/// </summary>
public class ApiAccessLog : Entity
{
    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; private set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string RoutePath { get; private set; }

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string HttpMethod { get; private set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string UserAgent { get; private set; }

    /// <summary>
    /// 国家
    /// </summary>
    public string Country { get; private set; }

    /// <summary>
    /// 城市
    /// </summary>
    public string City { get; private set; }

    /// <summary>
    /// 状态码
    /// </summary>
    public int StatusCode { get; private set; }

    /// <summary>
    /// 响应时间(毫秒)
    /// </summary>
    public long ResponseTime { get; private set; }

    /// <summary>
    /// 访问时间
    /// </summary>
    public DateTime Timestamp { get; private set; }

    protected ApiAccessLog() { }

    public ApiAccessLog(
        Guid? apiTokenId,
        string routePath,
        string httpMethod,
        string ipAddress,
        string userAgent,
        string country,
        string city,
        int statusCode,
        long responseTime)
    {
        if (string.IsNullOrWhiteSpace(routePath))
            throw new ArgumentNullException(nameof(routePath));

        if (string.IsNullOrWhiteSpace(httpMethod))
            throw new ArgumentNullException(nameof(httpMethod));

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentNullException(nameof(ipAddress));

        ApiTokenId = apiTokenId;
        RoutePath = routePath;
        HttpMethod = httpMethod;
        IpAddress = ipAddress;
        UserAgent = userAgent ?? string.Empty;
        Country = country ?? string.Empty;
        City = city ?? string.Empty;
        StatusCode = statusCode;
        ResponseTime = responseTime;
        Timestamp = DateTime.UtcNow;
    }
}