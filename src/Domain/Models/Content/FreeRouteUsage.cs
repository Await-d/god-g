// // ******************************************************************
// //       /\ /|       @file       FreeRouteUsage.cs
// //       \ V/        @brief      免费路由使用记录实体
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 免费路由使用记录
/// </summary>
public class FreeRouteUsage : Entity, IAuditableEntity
{
    protected FreeRouteUsage()
    {
    }

    public FreeRouteUsage(
        Guid routeId,
        string ipAddress,
        string requestMethod,
        string requestPath,
        int responseStatus,
        long responseTime,
        string? userAgent = null,
        Guid? userId = null)
    {
        Id = Guid.NewGuid();
        RouteId = routeId;
        IpAddress = ipAddress;
        UserId = userId;
        RequestMethod = requestMethod;
        RequestPath = requestPath;
        ResponseStatus = responseStatus;
        ResponseTime = responseTime;
        UserAgent = userAgent ?? string.Empty;
        AccessTime = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 关联的自定义路由
    /// </summary>
    public virtual CustomRoute? Route { get; private set; }

    /// <summary>
    /// 访问IP地址
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 用户ID(可选，如果用户已认证)
    /// </summary>
    public Guid? UserId { get; private set; }

    /// <summary>
    /// 访问时间
    /// </summary>
    public DateTime AccessTime { get; private set; }

    /// <summary>
    /// 请求方法 (GET, POST, etc.)
    /// </summary>
    public string RequestMethod { get; private set; }

    /// <summary>
    /// 请求路径
    /// </summary>
    public string RequestPath { get; private set; }

    /// <summary>
    /// 响应状态码
    /// </summary>
    public int ResponseStatus { get; private set; }

    /// <summary>
    /// 响应时间（毫秒）
    /// </summary>
    public long ResponseTime { get; private set; }

    /// <summary>
    /// 用户代理字符串
    /// </summary>
    public string UserAgent { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否是成功请求
    /// </summary>
    public bool IsSuccessful => ResponseStatus >= 200 && ResponseStatus < 300;

    /// <summary>
    /// 是否是客户端错误
    /// </summary>
    public bool IsClientError => ResponseStatus >= 400 && ResponseStatus < 500;

    /// <summary>
    /// 是否是服务器错误
    /// </summary>
    public bool IsServerError => ResponseStatus >= 500;

    /// <summary>
    /// 获取响应状态类别
    /// </summary>
    public string ResponseStatusCategory => ResponseStatus switch
    {
        >= 200 and < 300 => "Success",
        >= 300 and < 400 => "Redirection", 
        >= 400 and < 500 => "ClientError",
        >= 500 => "ServerError",
        _ => "Unknown"
    };

    /// <summary>
    /// 是否是慢请求（超过1秒）
    /// </summary>
    public bool IsSlowRequest => ResponseTime > 1000;

    /// <summary>
    /// 获取访问时间的日期部分（用于按日统计）
    /// </summary>
    public DateTime AccessDate => AccessTime.Date;

    /// <summary>
    /// 获取访问时间的小时（用于按小时统计）
    /// </summary>
    public int AccessHour => AccessTime.Hour;

    /// <summary>
    /// 获取用户代理类型（简化版本）
    /// </summary>
    public string UserAgentType
    {
        get
        {
            var ua = UserAgent.ToLowerInvariant();
            if (ua.Contains("bot") || ua.Contains("spider") || ua.Contains("crawl"))
                return "Bot";
            if (ua.Contains("mobile") || ua.Contains("android") || ua.Contains("iphone"))
                return "Mobile";
            if (ua.Contains("tablet") || ua.Contains("ipad"))
                return "Tablet";
            return "Desktop";
        }
    }

    /// <summary>
    /// 创建使用记录的静态工厂方法
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="requestMethod">请求方法</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="responseStatus">响应状态</param>
    /// <param name="responseTime">响应时间</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="userId">用户ID</param>
    /// <returns>使用记录实例</returns>
    public static FreeRouteUsage CreateUsageRecord(
        Guid routeId,
        string ipAddress,
        string requestMethod,
        string requestPath,
        int responseStatus,
        long responseTime,
        string? userAgent = null,
        Guid? userId = null)
    {
        return new FreeRouteUsage(
            routeId,
            ipAddress,
            requestMethod,
            requestPath,
            responseStatus,
            responseTime,
            userAgent,
            userId);
    }

    /// <summary>
    /// 检查是否匹配指定的时间范围
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>是否在时间范围内</returns>
    public bool IsInTimeRange(DateTime startTime, DateTime endTime)
    {
        return AccessTime >= startTime && AccessTime <= endTime;
    }

    /// <summary>
    /// 检查是否匹配指定的IP地址
    /// </summary>
    /// <param name="targetIp">目标IP地址</param>
    /// <returns>是否匹配</returns>
    public bool MatchesIpAddress(string targetIp)
    {
        return string.Equals(IpAddress, targetIp, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 检查是否为指定用户的访问记录
    /// </summary>
    /// <param name="targetUserId">目标用户ID</param>
    /// <returns>是否匹配</returns>
    public bool MatchesUser(Guid targetUserId)
    {
        return UserId.HasValue && UserId.Value == targetUserId;
    }
}