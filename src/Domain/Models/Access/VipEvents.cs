using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// VIP订阅创建事件
/// </summary>
public class VipSubscriptionCreatedEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 订阅ID
    /// </summary>
    public Guid SubscriptionId { get; }
    
    /// <summary>
    /// 订阅计划类型
    /// </summary>
    public VipPlanType PlanType { get; }
    
    /// <summary>
    /// 订阅结束日期
    /// </summary>
    public DateTime EndDate { get; }

    /// <summary>
    /// 创建VIP订阅创建事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="planType">订阅计划类型</param>
    /// <param name="endDate">订阅结束日期</param>
    public VipSubscriptionCreatedEvent(Guid userId, Guid subscriptionId, VipPlanType planType, DateTime endDate)
    {
        UserId = userId;
        SubscriptionId = subscriptionId;
        PlanType = planType;
        EndDate = endDate;
    }
}

/// <summary>
/// VIP订阅延期事件
/// </summary>
public class VipSubscriptionExtendedEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 订阅ID
    /// </summary>
    public Guid SubscriptionId { get; }
    
    /// <summary>
    /// 新的结束日期
    /// </summary>
    public DateTime NewEndDate { get; }
    
    /// <summary>
    /// 创建VIP订阅延期事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="newEndDate">新的结束日期</param>
    public VipSubscriptionExtendedEvent(Guid userId, Guid subscriptionId, DateTime newEndDate)
    {
        UserId = userId;
        SubscriptionId = subscriptionId;
        NewEndDate = newEndDate;
    }
}

/// <summary>
/// VIP订阅计划变更事件
/// </summary>
public class VipPlanChangedEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 订阅ID
    /// </summary>
    public Guid SubscriptionId { get; }
    
    /// <summary>
    /// 旧计划类型
    /// </summary>
    public VipPlanType OldPlanType { get; }
    
    /// <summary>
    /// 新计划类型
    /// </summary>
    public VipPlanType NewPlanType { get; }
    
    /// <summary>
    /// 创建VIP订阅计划变更事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="oldPlanType">旧计划类型</param>
    /// <param name="newPlanType">新计划类型</param>
    public VipPlanChangedEvent(Guid userId, Guid subscriptionId, VipPlanType oldPlanType, VipPlanType newPlanType)
    {
        UserId = userId;
        SubscriptionId = subscriptionId;
        OldPlanType = oldPlanType;
        NewPlanType = newPlanType;
    }
}

/// <summary>
/// VIP订阅取消事件
/// </summary>
public class VipSubscriptionCancelledEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 订阅ID
    /// </summary>
    public Guid SubscriptionId { get; }
    
    /// <summary>
    /// 取消原因
    /// </summary>
    public string Reason { get; }
    
    /// <summary>
    /// 创建VIP订阅取消事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="reason">取消原因</param>
    public VipSubscriptionCancelledEvent(Guid userId, Guid subscriptionId, string reason = null)
    {
        UserId = userId;
        SubscriptionId = subscriptionId;
        Reason = reason;
    }
}

/// <summary>
/// VIP订阅即将到期事件
/// </summary>
public class VipSubscriptionExpiringEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 订阅ID
    /// </summary>
    public Guid SubscriptionId { get; }
    
    /// <summary>
    /// 到期日期
    /// </summary>
    public DateTime ExpirationDate { get; }
    
    /// <summary>
    /// 剩余天数
    /// </summary>
    public int DaysRemaining { get; }
    
    /// <summary>
    /// 创建VIP订阅即将到期事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="expirationDate">到期日期</param>
    public VipSubscriptionExpiringEvent(Guid userId, Guid subscriptionId, DateTime expirationDate)
    {
        UserId = userId;
        SubscriptionId = subscriptionId;
        ExpirationDate = expirationDate;
        DaysRemaining = (int)(expirationDate - DateTime.UtcNow).TotalDays;
    }
} 