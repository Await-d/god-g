using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories;

/// <summary>
/// VIP订阅仓储接口
/// </summary>
public interface IVipSubscriptionRepository: IRepository<VipSubscription>
{
    /// <summary>
    /// 添加订阅
    /// </summary>
    /// <param name="subscription">VIP订阅实体</param>
    /// <returns>添加后的实体</returns>
    Task<VipSubscription> AddAsync(VipSubscription subscription);

    /// <summary>
    /// 更新订阅
    /// </summary>
    /// <param name="subscription">VIP订阅实体</param>
    /// <returns>更新后的实体</returns>
    Task<VipSubscription> UpdateAsync(VipSubscription subscription);

    /// <summary>
    /// 获取订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <returns>VIP订阅实体</returns>
    Task<VipSubscription> GetByIdAsync(Guid id);

    /// <summary>
    /// 获取用户的订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的所有订阅</returns>
    Task<IEnumerable<VipSubscription>> GetByUserIdAsync(Guid userId);
    
    /// <summary>
    /// 获取用户当前有效的订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户当前有效的订阅，如果不存在则返回null</returns>
    Task<VipSubscription> GetActiveSubscriptionByUserIdAsync(Guid userId);
    
    /// <summary>
    /// 检查用户是否为VIP
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>是否为VIP</returns>
    Task<bool> IsUserVipAsync(Guid userId);
    
    /// <summary>
    /// 获取即将到期的订阅（30天内）
    /// </summary>
    /// <returns>即将到期的订阅列表</returns>
    Task<IEnumerable<VipSubscription>> GetExpiringSubscriptionsAsync();
    
    /// <summary>
    /// 获取已过期的订阅（过期但仍处于激活状态）
    /// </summary>
    /// <returns>已过期的订阅列表</returns>
    Task<IEnumerable<VipSubscription>> GetExpiredSubscriptionsAsync();
    
    /// <summary>
    /// 删除订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// 获取指定时间段内的订阅
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <returns>订阅列表</returns>
    Task<List<VipSubscription>> GetSubscriptionsInPeriodAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// 获取所有活跃订阅
    /// </summary>
    /// <returns>活跃订阅列表</returns>
    Task<List<VipSubscription>> GetActiveSubscriptionsAsync();
} 