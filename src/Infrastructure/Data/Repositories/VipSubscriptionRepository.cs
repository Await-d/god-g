using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// VIP订阅仓储实现
/// </summary>
public class VipSubscriptionRepository : Repository<VipSubscription>,IVipSubscriptionRepository
{
    private readonly GodApiDbContext _dbContext;
    private readonly ILogger<VipSubscriptionRepository> _logger;
    
    /// <summary>
    /// 初始化VIP订阅仓储
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="logger">日志器</param>
    public VipSubscriptionRepository(GodApiDbContext dbContext, ILogger<VipSubscriptionRepository> logger):base(dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    /// <summary>
    /// 添加订阅
    /// </summary>
    /// <param name="subscription">VIP订阅实体</param>
    /// <returns>添加后的实体</returns>
    public async Task<VipSubscription> AddAsync(VipSubscription subscription)
    {
        _logger.LogInformation("添加VIP订阅: UserId={UserId}, PlanType={PlanType}", subscription.UserId, subscription.PlanType);
        
        await _dbContext.VipSubscriptions.AddAsync(subscription);
        await _dbContext.SaveChangesAsync();
        
        return subscription;
    }
    
    /// <summary>
    /// 更新订阅
    /// </summary>
    /// <param name="subscription">VIP订阅实体</param>
    /// <returns>更新后的实体</returns>
    public async Task<VipSubscription> UpdateAsync(VipSubscription subscription)
    {
        _logger.LogInformation("更新VIP订阅: Id={Id}, UserId={UserId}", subscription.Id, subscription.UserId);
        
        _dbContext.VipSubscriptions.Update(subscription);
        await _dbContext.SaveChangesAsync();
        
        return subscription;
    }
    
    /// <summary>
    /// 获取订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <returns>VIP订阅实体</returns>
    public async Task<VipSubscription> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("获取VIP订阅: Id={Id}", id);
        
        return await _dbContext.VipSubscriptions
            .FirstOrDefaultAsync(s => s.Id == id);
    }
    
    /// <summary>
    /// 获取用户的订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的所有订阅</returns>
    public async Task<IEnumerable<VipSubscription>> GetByUserIdAsync(Guid userId)
    {
        _logger.LogInformation("获取用户的VIP订阅: UserId={UserId}", userId);
        
        return await _dbContext.VipSubscriptions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
    
    /// <summary>
    /// 获取用户当前有效的订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户当前有效的订阅，如果不存在则返回null</returns>
    public async Task<VipSubscription> GetActiveSubscriptionByUserIdAsync(Guid userId)
    {
        _logger.LogInformation("获取用户当前有效的VIP订阅: UserId={UserId}", userId);
        
        return await _dbContext.VipSubscriptions
            .Where(s => s.UserId == userId && s.IsActive && s.EndDate > DateTime.UtcNow)
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefaultAsync();
    }
    
    /// <summary>
    /// 检查用户是否为VIP
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>是否为VIP</returns>
    public async Task<bool> IsUserVipAsync(Guid userId)
    {
        _logger.LogInformation("检查用户是否为VIP: UserId={UserId}", userId);
        
        return await _dbContext.VipSubscriptions
            .AnyAsync(s => s.UserId == userId && s.IsActive && s.EndDate > DateTime.UtcNow);
    }
    
    /// <summary>
    /// 获取即将到期的订阅（30天内）
    /// </summary>
    /// <returns>即将到期的订阅列表</returns>
    public async Task<IEnumerable<VipSubscription>> GetExpiringSubscriptionsAsync()
    {
        _logger.LogInformation("获取即将到期的VIP订阅");
        
        var thirtyDaysFromNow = DateTime.UtcNow.AddDays(30);
        return await _dbContext.VipSubscriptions
            .Where(s => s.IsActive && s.EndDate > DateTime.UtcNow && s.EndDate <= thirtyDaysFromNow)
            .OrderBy(s => s.EndDate)
            .ToListAsync();
    }
    
    /// <summary>
    /// 获取已过期的订阅（过期但仍处于激活状态）
    /// </summary>
    /// <returns>已过期的订阅列表</returns>
    public async Task<IEnumerable<VipSubscription>> GetExpiredSubscriptionsAsync()
    {
        _logger.LogInformation("获取已过期的VIP订阅");
        
        return await _dbContext.VipSubscriptions
            .Where(s => s.IsActive && s.EndDate <= DateTime.UtcNow)
            .OrderBy(s => s.EndDate)
            .ToListAsync();
    }
    
    /// <summary>
    /// 删除订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <returns>操作是否成功</returns>
    public async Task<bool> DeleteAsync(Guid id)
    {
        _logger.LogInformation("删除VIP订阅: Id={Id}", id);
        
        var subscription = await _dbContext.VipSubscriptions.FindAsync(id);
        if (subscription == null)
        {
            _logger.LogWarning("尝试删除不存在的VIP订阅: Id={Id}", id);
            return false;
        }
        
        _dbContext.VipSubscriptions.Remove(subscription);
        await _dbContext.SaveChangesAsync();
        
        return true;
    }

    /// <summary>
    /// 获取指定时间段内的订阅
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <returns>订阅列表</returns>
    public async Task<List<VipSubscription>> GetSubscriptionsInPeriodAsync(DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("获取时间段内的VIP订阅: {StartDate} - {EndDate}", startDate, endDate);
        
        return await _dbContext.VipSubscriptions
            .Where(s => s.CreatedAt >= startDate && s.CreatedAt <= endDate)
            .OrderBy(s => s.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 获取所有活跃订阅
    /// </summary>
    /// <returns>活跃订阅列表</returns>
    public async Task<List<VipSubscription>> GetActiveSubscriptionsAsync()
    {
        _logger.LogInformation("获取所有活跃的VIP订阅");
        
        return await _dbContext.VipSubscriptions
            .Where(s => s.IsActive && s.EndDate > DateTime.UtcNow)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
} 