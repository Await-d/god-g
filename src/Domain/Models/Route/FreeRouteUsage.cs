using System;

namespace GodApi.Domain.Models.Route;

/// <summary>
/// 免费路由使用记录
/// </summary>
public class FreeRouteUsage
{
    /// <summary>
    /// 唯一标识符
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 用户ID (可选)
    /// </summary>
    public Guid? UserId { get; private set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 使用日期
    /// </summary>
    public DateTime UsageDate { get; private set; }

    /// <summary>
    /// 请求ID
    /// </summary>
    public string RequestId { get; private set; }

    /// <summary>
    /// 请求路径
    /// </summary>
    public string RequestPath { get; private set; }

    /// <summary>
    /// 请求方法
    /// </summary>
    public string RequestMethod { get; private set; }

    /// <summary>
    /// 响应状态码
    /// </summary>
    public int StatusCode { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private FreeRouteUsage()
    {
    }

    /// <summary>
    /// 创建新的免费路由使用记录
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="requestId">请求ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="requestMethod">请求方法</param>
    /// <param name="userId">用户ID (可选)</param>
    public FreeRouteUsage(
        Guid routeId,
        string requestId,
        string ipAddress,
        string requestPath,
        string requestMethod,
        Guid? userId = null)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (string.IsNullOrWhiteSpace(requestId))
        {
            throw new ArgumentException("请求ID不能为空", nameof(requestId));
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        Id = Guid.NewGuid();
        RouteId = routeId;
        UserId = userId;
        IpAddress = ipAddress;
        UsageDate = DateTime.UtcNow.Date; // 只保留日期部分，便于按日统计
        RequestId = requestId;
        RequestPath = requestPath ?? "";
        RequestMethod = requestMethod ?? "";
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置响应状态码
    /// </summary>
    /// <param name="statusCode">状态码</param>
    public void SetStatusCode(int statusCode)
    {
        StatusCode = statusCode;
    }

    /// <summary>
    /// 检查使用记录是否是今天的
    /// </summary>
    /// <returns>是否是今天的记录</returns>
    public bool IsToday()
    {
        return UsageDate.Date == DateTime.UtcNow.Date;
    }

    /// <summary>
    /// 检查使用记录是否是本周的
    /// </summary>
    /// <returns>是否是本周的记录</returns>
    public bool IsThisWeek()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek); // 从周日开始
        var endOfWeek = startOfWeek.AddDays(7);

        return UsageDate >= startOfWeek && UsageDate < endOfWeek;
    }

    /// <summary>
    /// 检查使用记录是否是本月的
    /// </summary>
    /// <returns>是否是本月的记录</returns>
    public bool IsThisMonth()
    {
        var now = DateTime.UtcNow;
        return UsageDate.Month == now.Month && UsageDate.Year == now.Year;
    }
}