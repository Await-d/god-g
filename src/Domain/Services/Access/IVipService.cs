using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Services.Access;

/// <summary>
/// VIP服务接口
/// </summary>
public interface IVipService:IDomainService
{
    /// <summary>
    /// 根据ID获取VIP订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <returns>VIP订阅</returns>
    Task<VipSubscription> GetByIdAsync(Guid id);
    
    /// <summary>
    /// 创建VIP订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="planType">订阅计划类型</param>
    /// <param name="months">订阅月数</param>
    /// <param name="autoRenew">是否自动续费</param>
    /// <param name="orderId">订单ID</param>
    /// <returns>创建的VIP订阅</returns>
    Task<VipSubscription> CreateSubscriptionAsync(Guid userId, VipPlanType planType, int months, bool autoRenew = false, Guid? orderId = null);
    
    /// <summary>
    /// 延长VIP订阅
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="months">延长月数</param>
    /// <returns>更新后的VIP订阅</returns>
    Task<VipSubscription> ExtendSubscriptionAsync(Guid subscriptionId, int months);
    
    /// <summary>
    /// 更改订阅计划
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="newPlanType">新的订阅计划类型</param>
    /// <returns>更新后的VIP订阅</returns>
    Task<VipSubscription> ChangePlanAsync(Guid subscriptionId, VipPlanType newPlanType);
    
    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="reason">取消原因</param>
    /// <returns>操作是否成功</returns>
    Task<bool> CancelSubscriptionAsync(Guid subscriptionId, string reason = null);
    
    /// <summary>
    /// 设置自动续费状态
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="autoRenew">是否自动续费</param>
    /// <returns>更新后的VIP订阅</returns>
    Task<VipSubscription> SetAutoRenewAsync(Guid subscriptionId, bool autoRenew);
    
    /// <summary>
    /// 获取用户的VIP订阅信息
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的VIP订阅</returns>
    Task<VipSubscription> GetUserSubscriptionAsync(Guid userId);
    
    /// <summary>
    /// 检查用户是否为VIP
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>是否为VIP</returns>
    Task<bool> IsUserVipAsync(Guid userId);
    
    /// <summary>
    /// 获取用户的自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>自定义路由配额</returns>
    Task<int> GetUserCustomRouteQuotaAsync(Guid userId);
    
    /// <summary>
    /// 获取用户的媒体存储配额（MB）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>媒体存储配额（MB）</returns>
    Task<long> GetUserMediaStorageQuotaAsync(Guid userId);
    
    /// <summary>
    /// 检查用户的自定义路由是否超过配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentRouteCount">当前路由数量</param>
    /// <returns>是否超过配额</returns>
    Task<bool> CheckCustomRouteQuotaExceededAsync(Guid userId, int currentRouteCount);
    
    /// <summary>
    /// 检查用户的媒体存储是否超过配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentStorageSize">当前存储大小（MB）</param>
    /// <returns>是否超过配额</returns>
    Task<bool> CheckMediaStorageQuotaExceededAsync(Guid userId, long currentStorageSize);
    
    /// <summary>
    /// 处理即将到期的订阅（发送通知等）
    /// </summary>
    /// <returns>处理的订阅数量</returns>
    Task<int> ProcessExpiringSubscriptionsAsync();
    
    /// <summary>
    /// 自动续费处理
    /// </summary>
    /// <returns>自动续费的订阅数量</returns>
    Task<int> ProcessAutoRenewalsAsync();
} 