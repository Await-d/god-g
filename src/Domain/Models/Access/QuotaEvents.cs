using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 自定义路由配额即将用尽事件
/// </summary>
public class CustomRouteQuotaNearLimitEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 当前使用量
    /// </summary>
    public int CurrentUsage { get; }
    
    /// <summary>
    /// 配额限制
    /// </summary>
    public int Quota { get; }
    
    /// <summary>
    /// 使用百分比
    /// </summary>
    public double UsagePercentage { get; }

    /// <summary>
    /// 创建自定义路由配额即将用尽事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentUsage">当前使用量</param>
    /// <param name="quota">配额限制</param>
    public CustomRouteQuotaNearLimitEvent(Guid userId, int currentUsage, int quota)
    {
        UserId = userId;
        CurrentUsage = currentUsage;
        Quota = quota;
        UsagePercentage = quota > 0 ? (double)currentUsage / quota * 100 : 0;
    }
}

/// <summary>
/// 自定义路由配额已用尽事件
/// </summary>
public class CustomRouteQuotaExceededEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 当前使用量
    /// </summary>
    public int CurrentUsage { get; }
    
    /// <summary>
    /// 配额限制
    /// </summary>
    public int Quota { get; }

    /// <summary>
    /// 创建自定义路由配额已用尽事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentUsage">当前使用量</param>
    /// <param name="quota">配额限制</param>
    public CustomRouteQuotaExceededEvent(Guid userId, int currentUsage, int quota)
    {
        UserId = userId;
        CurrentUsage = currentUsage;
        Quota = quota;
    }
}

/// <summary>
/// 媒体存储配额即将用尽事件
/// </summary>
public class MediaStorageQuotaNearLimitEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 当前使用量（MB）
    /// </summary>
    public long CurrentUsage { get; }
    
    /// <summary>
    /// 配额限制（MB）
    /// </summary>
    public long Quota { get; }
    
    /// <summary>
    /// 使用百分比
    /// </summary>
    public double UsagePercentage { get; }

    /// <summary>
    /// 创建媒体存储配额即将用尽事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentUsage">当前使用量（MB）</param>
    /// <param name="quota">配额限制（MB）</param>
    public MediaStorageQuotaNearLimitEvent(Guid userId, long currentUsage, long quota)
    {
        UserId = userId;
        CurrentUsage = currentUsage;
        Quota = quota;
        UsagePercentage = quota > 0 ? (double)currentUsage / quota * 100 : 0;
    }
}

/// <summary>
/// 媒体存储配额已用尽事件
/// </summary>
public class MediaStorageQuotaExceededEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 当前使用量（MB）
    /// </summary>
    public long CurrentUsage { get; }
    
    /// <summary>
    /// 配额限制（MB）
    /// </summary>
    public long Quota { get; }

    /// <summary>
    /// 创建媒体存储配额已用尽事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentUsage">当前使用量（MB）</param>
    /// <param name="quota">配额限制（MB）</param>
    public MediaStorageQuotaExceededEvent(Guid userId, long currentUsage, long quota)
    {
        UserId = userId;
        CurrentUsage = currentUsage;
        Quota = quota;
    }
} 