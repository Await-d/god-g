using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace GodApi.Domain.Services.Access;

/// <summary>
/// VIP服务实现
/// </summary>
public class VipService: DomainServiceBase, IVipService
{
    private readonly IVipSubscriptionRepository _subscriptionRepository;
    private readonly ILogger<VipService> _logger;
    
    /// <summary>
    /// 初始化VIP服务
    /// </summary>
    /// <param name="subscriptionRepository">VIP订阅仓储</param>
    /// <param name="logger">日志器</param>
    public VipService(IVipSubscriptionRepository subscriptionRepository, ILogger<VipService> logger,
        IDomainEventService domainEventService) : base(domainEventService)
    {
        _subscriptionRepository = subscriptionRepository ?? throw new ArgumentNullException(nameof(subscriptionRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    /// <summary>
    /// 根据ID获取VIP订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <returns>VIP订阅</returns>
    public async Task<VipSubscription> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("获取VIP订阅: SubscriptionId={SubscriptionId}", id);
        
        var subscription = await _subscriptionRepository.GetByIdAsync(id);
        
        if (subscription == null)
        {
            _logger.LogWarning("找不到VIP订阅: SubscriptionId={SubscriptionId}", id);
        }
        
        return subscription;
    }
    
    /// <summary>
    /// 创建VIP订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="planType">订阅计划类型</param>
    /// <param name="months">订阅月数</param>
    /// <param name="autoRenew">是否自动续费</param>
    /// <param name="orderId">订单ID</param>
    /// <returns>创建的VIP订阅</returns>
    public async Task<VipSubscription> CreateSubscriptionAsync(Guid userId, VipPlanType planType, int months, bool autoRenew = false, Guid? orderId = null)
    {
        _logger.LogInformation("为用户创建VIP订阅: UserId={UserId}, PlanType={PlanType}, Months={Months}", userId, planType, months);
        
        // 检查用户是否已有有效订阅
        var existingSubscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);
        if (existingSubscription != null)
        {
            _logger.LogWarning("用户已有有效订阅: UserId={UserId}, SubscriptionId={SubscriptionId}", userId, existingSubscription.Id);
            throw new InvalidOperationException($"用户已有有效订阅，到期日期为: {existingSubscription.EndDate}");
        }
        
        if (months <= 0)
        {
            throw new ArgumentException("订阅月数必须大于0", nameof(months));
        }
        
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddMonths(months);
        
        var subscription = new VipSubscription(userId, planType, startDate, endDate, autoRenew, orderId);
        
        // 添加到数据库
        await _subscriptionRepository.AddAsync(subscription);
        
        _logger.LogInformation("已成功创建VIP订阅: UserId={UserId}, SubscriptionId={SubscriptionId}, EndDate={EndDate}", 
            userId, subscription.Id, subscription.EndDate);
        
        return subscription;
    }
    
    /// <summary>
    /// 延长VIP订阅
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="months">延长月数</param>
    /// <returns>更新后的VIP订阅</returns>
    public async Task<VipSubscription> ExtendSubscriptionAsync(Guid subscriptionId, int months)
    {
        _logger.LogInformation("延长VIP订阅: SubscriptionId={SubscriptionId}, Months={Months}", subscriptionId, months);
        
        if (months <= 0)
        {
            throw new ArgumentException("延长月数必须大于0", nameof(months));
        }
        
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (subscription == null)
        {
            _logger.LogWarning("尝试延长不存在的VIP订阅: SubscriptionId={SubscriptionId}", subscriptionId);
            throw new InvalidOperationException($"找不到ID为 {subscriptionId} 的VIP订阅");
        }
        
        // 计算新的结束日期
        var newEndDate = subscription.EndDate;
        if (newEndDate < DateTime.UtcNow)
        {
            // 如果已过期，从当前日期开始计算
            newEndDate = DateTime.UtcNow;
        }
        newEndDate = newEndDate.AddMonths(months);
        
        // 延长订阅
        subscription.ExtendSubscription(newEndDate);
        
        // 更新到数据库
        await _subscriptionRepository.UpdateAsync(subscription);
        
        _logger.LogInformation("已成功延长VIP订阅: SubscriptionId={SubscriptionId}, NewEndDate={NewEndDate}", 
            subscriptionId, subscription.EndDate);
        
        return subscription;
    }
    
    /// <summary>
    /// 更改订阅计划
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="newPlanType">新的订阅计划类型</param>
    /// <returns>更新后的VIP订阅</returns>
    public async Task<VipSubscription> ChangePlanAsync(Guid subscriptionId, VipPlanType newPlanType)
    {
        _logger.LogInformation("更改VIP订阅计划: SubscriptionId={SubscriptionId}, NewPlanType={NewPlanType}", subscriptionId, newPlanType);
        
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (subscription == null)
        {
            _logger.LogWarning("尝试更改不存在的VIP订阅计划: SubscriptionId={SubscriptionId}", subscriptionId);
            throw new InvalidOperationException($"找不到ID为 {subscriptionId} 的VIP订阅");
        }
        
        if (!subscription.IsValid())
        {
            _logger.LogWarning("尝试更改无效的VIP订阅计划: SubscriptionId={SubscriptionId}", subscriptionId);
            throw new InvalidOperationException("只能更改有效的VIP订阅计划");
        }
        
        // 记录旧计划类型
        var oldPlanType = subscription.PlanType;
        
        // 更改计划
        subscription.ChangePlan(newPlanType);
        
        // 更新到数据库
        await _subscriptionRepository.UpdateAsync(subscription);
        
        _logger.LogInformation("已成功更改VIP订阅计划: SubscriptionId={SubscriptionId}, OldPlanType={OldPlanType}, NewPlanType={NewPlanType}", 
            subscriptionId, oldPlanType, newPlanType);
        
        return subscription;
    }
    
    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="reason">取消原因</param>
    /// <returns>操作是否成功</returns>
    public async Task<bool> CancelSubscriptionAsync(Guid subscriptionId, string reason = null)
    {
        _logger.LogInformation("取消VIP订阅: SubscriptionId={SubscriptionId}, Reason={Reason}", subscriptionId, reason);
        
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (subscription == null)
        {
            _logger.LogWarning("尝试取消不存在的VIP订阅: SubscriptionId={SubscriptionId}", subscriptionId);
            throw new InvalidOperationException($"找不到ID为 {subscriptionId} 的VIP订阅");
        }
        
        // 取消订阅
        subscription.Cancel();
        
        // 更新到数据库
        await _subscriptionRepository.UpdateAsync(subscription);
        
        _logger.LogInformation("已成功取消VIP订阅: SubscriptionId={SubscriptionId}", subscriptionId);
        
        return true;
    }
    
    /// <summary>
    /// 设置自动续费状态
    /// </summary>
    /// <param name="subscriptionId">订阅ID</param>
    /// <param name="autoRenew">是否自动续费</param>
    /// <returns>更新后的VIP订阅</returns>
    public async Task<VipSubscription> SetAutoRenewAsync(Guid subscriptionId, bool autoRenew)
    {
        _logger.LogInformation("设置VIP订阅自动续费状态: SubscriptionId={SubscriptionId}, AutoRenew={AutoRenew}", subscriptionId, autoRenew);
        
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (subscription == null)
        {
            _logger.LogWarning("尝试设置不存在的VIP订阅自动续费状态: SubscriptionId={SubscriptionId}", subscriptionId);
            throw new InvalidOperationException($"找不到ID为 {subscriptionId} 的VIP订阅");
        }
        
        // 设置自动续费状态
        subscription.SetAutoRenew(autoRenew);
        
        // 更新到数据库
        await _subscriptionRepository.UpdateAsync(subscription);
        
        _logger.LogInformation("已成功设置VIP订阅自动续费状态: SubscriptionId={SubscriptionId}, AutoRenew={AutoRenew}", 
            subscriptionId, autoRenew);
        
        return subscription;
    }
    
    /// <summary>
    /// 获取用户的VIP订阅信息
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的VIP订阅</returns>
    public async Task<VipSubscription> GetUserSubscriptionAsync(Guid userId)
    {
        _logger.LogInformation("获取用户的VIP订阅信息: UserId={UserId}", userId);
        
        return await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);
    }
    
    /// <summary>
    /// 检查用户是否为VIP
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>是否为VIP</returns>
    public async Task<bool> IsUserVipAsync(Guid userId)
    {
        _logger.LogInformation("检查用户是否为VIP: UserId={UserId}", userId);
        
        return await _subscriptionRepository.IsUserVipAsync(userId);
    }
    
    /// <summary>
    /// 获取用户的自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>自定义路由配额</returns>
    public async Task<int> GetUserCustomRouteQuotaAsync(Guid userId)
    {
        _logger.LogInformation("获取用户的自定义路由配额: UserId={UserId}", userId);
        
        var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);
        if (subscription == null || !subscription.IsValid())
        {
            _logger.LogInformation("用户没有有效的VIP订阅, 返回默认配额0: UserId={UserId}", userId);
            return 0; // 非VIP用户没有自定义路由配额
        }
        
        return subscription.CustomRouteLimit;
    }
    
    /// <summary>
    /// 获取用户的媒体存储配额（MB）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>媒体存储配额（MB）</returns>
    public async Task<long> GetUserMediaStorageQuotaAsync(Guid userId)
    {
        _logger.LogInformation("获取用户的媒体存储配额: UserId={UserId}", userId);
        
        var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);
        if (subscription == null || !subscription.IsValid())
        {
            _logger.LogInformation("用户没有有效的VIP订阅, 返回默认配额0: UserId={UserId}", userId);
            return 0; // 非VIP用户没有媒体存储配额
        }
        
        return subscription.MediaStorageLimit;
    }
    
    /// <summary>
    /// 检查用户的自定义路由是否超过配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentRouteCount">当前路由数量</param>
    /// <returns>是否超过配额</returns>
    public async Task<bool> CheckCustomRouteQuotaExceededAsync(Guid userId, int currentRouteCount)
    {
        _logger.LogInformation("检查用户的自定义路由是否超过配额: UserId={UserId}, CurrentRouteCount={CurrentRouteCount}", 
            userId, currentRouteCount);
        
        var quota = await GetUserCustomRouteQuotaAsync(userId);
        
        var result = currentRouteCount >= quota;
        _logger.LogInformation("用户自定义路由配额检查结果: UserId={UserId}, CurrentRouteCount={CurrentRouteCount}, Quota={Quota}, Exceeded={Exceeded}", 
            userId, currentRouteCount, quota, result);
        
        return result;
    }
    
    /// <summary>
    /// 检查用户的媒体存储是否超过配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="currentStorageSize">当前存储大小（MB）</param>
    /// <returns>是否超过配额</returns>
    public async Task<bool> CheckMediaStorageQuotaExceededAsync(Guid userId, long currentStorageSize)
    {
        _logger.LogInformation("检查用户的媒体存储是否超过配额: UserId={UserId}, CurrentStorageSize={CurrentStorageSize}MB", 
            userId, currentStorageSize);
        
        var quota = await GetUserMediaStorageQuotaAsync(userId);
        
        var result = currentStorageSize >= quota;
        _logger.LogInformation("用户媒体存储配额检查结果: UserId={UserId}, CurrentStorageSize={CurrentStorageSize}MB, Quota={Quota}MB, Exceeded={Exceeded}", 
            userId, currentStorageSize, quota, result);
        
        return result;
    }
    
    /// <summary>
    /// 处理即将到期的订阅（发送通知等）
    /// </summary>
    /// <returns>处理的订阅数量</returns>
    public async Task<int> ProcessExpiringSubscriptionsAsync()
    {
        _logger.LogInformation("处理即将到期的VIP订阅");
        
        var expiringSubscriptions = await _subscriptionRepository.GetExpiringSubscriptionsAsync();
        int count = 0;
        
        foreach (var subscription in expiringSubscriptions)
        {
            // 这里可以添加发送通知的代码
            _logger.LogInformation("发现即将到期的VIP订阅: SubscriptionId={SubscriptionId}, UserId={UserId}, ExpirationDate={ExpirationDate}, DaysRemaining={DaysRemaining}", 
                subscription.Id, subscription.UserId, subscription.EndDate, (subscription.EndDate - DateTime.UtcNow).TotalDays);
            
            count++;
        }
        
        _logger.LogInformation("已处理 {Count} 个即将到期的VIP订阅", count);
        
        return count;
    }
    
    /// <summary>
    /// 自动续费处理
    /// </summary>
    /// <returns>自动续费的订阅数量</returns>
    public async Task<int> ProcessAutoRenewalsAsync()
    {
        _logger.LogInformation("处理VIP订阅自动续费");
        
        // 获取已过期但仍处于激活状态的订阅
        var expiredSubscriptions = await _subscriptionRepository.GetExpiredSubscriptionsAsync();
        int renewedCount = 0;
        
        foreach (var subscription in expiredSubscriptions)
        {
            if (subscription.AutoRenew)
            {
                try
                {
                    // 自动续费逻辑
                    // 这里可以添加支付处理的代码
                    _logger.LogInformation("处理VIP订阅自动续费: SubscriptionId={SubscriptionId}, UserId={UserId}", 
                        subscription.Id, subscription.UserId);
                    
                    // 默认续费1个月
                    var newEndDate = DateTime.UtcNow.AddMonths(1);
                    subscription.ExtendSubscription(newEndDate);
                    
                    // 更新到数据库
                    await _subscriptionRepository.UpdateAsync(subscription);
                    
                    renewedCount++;
                    
                    _logger.LogInformation("VIP订阅自动续费成功: SubscriptionId={SubscriptionId}, UserId={UserId}, NewEndDate={NewEndDate}", 
                        subscription.Id, subscription.UserId, subscription.EndDate);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "VIP订阅自动续费失败: SubscriptionId={SubscriptionId}, UserId={UserId}", 
                        subscription.Id, subscription.UserId);
                }
            }
            else
            {
                // 非自动续费的过期订阅，设为非活跃状态
                subscription.Cancel();
                await _subscriptionRepository.UpdateAsync(subscription);
                
                _logger.LogInformation("VIP订阅已过期且未设置自动续费，已取消: SubscriptionId={SubscriptionId}, UserId={UserId}", 
                    subscription.Id, subscription.UserId);
            }
        }
        
        _logger.LogInformation("已完成 {RenewedCount} 个VIP订阅的自动续费处理", renewedCount);
        
        return renewedCount;
    }
} 