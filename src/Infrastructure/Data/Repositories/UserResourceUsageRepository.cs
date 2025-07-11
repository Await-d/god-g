using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 用户资源使用情况仓储实现
/// </summary>
public class UserResourceUsageRepository : Repository<UserResourceUsage>, IUserResourceUsageRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public UserResourceUsageRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <summary>
    /// 添加用户资源使用情况
    /// </summary>
    /// <param name="resourceUsage">用户资源使用情况实体</param>
    /// <returns>添加后的实体</returns>
    public async Task<UserResourceUsage> AddAsync(UserResourceUsage resourceUsage)
    {
        await _dbSet.AddAsync(resourceUsage);
        await _dbContext.SaveChangesAsync();
        return resourceUsage;
    }

    /// <summary>
    /// 更新用户资源使用情况
    /// </summary>
    /// <param name="resourceUsage">用户资源使用情况实体</param>
    /// <returns>更新后的实体</returns>
    public async Task<UserResourceUsage> UpdateAsync(UserResourceUsage resourceUsage)
    {
        _dbContext.Entry(resourceUsage).State = EntityState.Modified;
        await _dbContext.SaveChangesAsync();
        return resourceUsage;
    }

    /// <summary>
    /// 获取用户资源使用情况
    /// </summary>
    /// <param name="id">实体ID</param>
    /// <returns>用户资源使用情况实体</returns>
    public async Task<UserResourceUsage> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    /// <summary>
    /// 获取用户的资源使用情况
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的资源使用情况，如果不存在则返回null</returns>
    public async Task<UserResourceUsage> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.UserId == userId);
    }

    /// <summary>
    /// 获取所有用户的资源使用情况
    /// </summary>
    /// <returns>所有用户的资源使用情况</returns>
    public async Task<IEnumerable<UserResourceUsage>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    /// <summary>
    /// 获取接近或超过自定义路由配额的用户
    /// </summary>
    /// <param name="thresholdPercentage">阈值百分比（默认80%）</param>
    /// <returns>接近或超过自定义路由配额的用户的资源使用情况</returns>
    public async Task<IEnumerable<(UserResourceUsage, int)>> GetUsersNearCustomRouteQuotaAsync(double thresholdPercentage = 80)
    {
        var result = new List<(UserResourceUsage, int)>();
        var usages = await _dbSet.ToListAsync();

        // 这里需要注入配额服务才能获取用户的配额信息
        // 简化实现，假设所有用户的配额都是10
        const int defaultQuota = 10;

        foreach (var usage in usages)
        {
            var usedPercentage = (usage.CustomRouteUsed * 100.0) / defaultQuota;
            if (usedPercentage >= thresholdPercentage)
            {
                result.Add((usage, defaultQuota));
            }
        }

        return result;
    }

    /// <summary>
    /// 获取接近或超过媒体存储配额的用户
    /// </summary>
    /// <param name="thresholdPercentage">阈值百分比（默认80%）</param>
    /// <returns>接近或超过媒体存储配额的用户的资源使用情况</returns>
    public async Task<IEnumerable<(UserResourceUsage, long)>> GetUsersNearMediaStorageQuotaAsync(double thresholdPercentage = 80)
    {
        var result = new List<(UserResourceUsage, long)>();
        var usages = await _dbSet.ToListAsync();

        // 这里需要注入配额服务才能获取用户的配额信息
        // 简化实现，假设所有用户的配额都是1024MB (1GB)
        const long defaultQuota = 1024;

        foreach (var usage in usages)
        {
            var usedPercentage = (usage.MediaStorageUsed * 100.0) / defaultQuota;
            if (usedPercentage >= thresholdPercentage)
            {
                result.Add((usage, defaultQuota));
            }
        }

        return result;
    }

    /// <summary>
    /// 增加用户的自定义路由计数
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">增加的数量</param>
    /// <returns>更新后的用户资源使用情况</returns>
    public async Task<UserResourceUsage> IncrementCustomRouteCountAsync(Guid userId, int count = 1)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            usage = new UserResourceUsage(userId);
            usage.IncreaseCustomRouteUsage(count);
            return await AddAsync(usage);
        }

        usage.IncreaseCustomRouteUsage(count);
        return await UpdateAsync(usage);
    }

    /// <summary>
    /// 减少用户的自定义路由计数
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">减少的数量</param>
    /// <returns>更新后的用户资源使用情况</returns>
    public async Task<UserResourceUsage> DecrementCustomRouteCountAsync(Guid userId, int count = 1)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            // 如果不存在，则创建一个新的，但计数为0（已经减少了）
            return await AddAsync(new UserResourceUsage(userId));
        }

        usage.DecreaseCustomRouteUsage(count);
        return await UpdateAsync(usage);
    }

    /// <summary>
    /// 设置用户的自定义路由计数
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">路由计数</param>
    /// <returns>更新后的用户资源使用情况</returns>
    public async Task<UserResourceUsage> SetCustomRouteCountAsync(Guid userId, int count)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            usage = new UserResourceUsage(userId);
            usage.SetCustomRouteUsage(count);
            return await AddAsync(usage);
        }

        usage.SetCustomRouteUsage(count);
        return await UpdateAsync(usage);
    }

    /// <summary>
    /// 增加用户的媒体存储使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">增加的大小（MB）</param>
    /// <returns>更新后的用户资源使用情况</returns>
    public async Task<UserResourceUsage> IncrementMediaStorageUsageAsync(Guid userId, long sizeInMB)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            usage = new UserResourceUsage(userId);
            usage.IncreaseMediaStorageUsage(sizeInMB);
            return await AddAsync(usage);
        }

        usage.IncreaseMediaStorageUsage(sizeInMB);
        return await UpdateAsync(usage);
    }

    /// <summary>
    /// 减少用户的媒体存储使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">减少的大小（MB）</param>
    /// <returns>更新后的用户资源使用情况</returns>
    public async Task<UserResourceUsage> DecrementMediaStorageUsageAsync(Guid userId, long sizeInMB)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            // 如果不存在，则创建一个新的，但存储量为0（已经减少了）
            return await AddAsync(new UserResourceUsage(userId));
        }

        usage.DecreaseMediaStorageUsage(sizeInMB);
        return await UpdateAsync(usage);
    }

    /// <summary>
    /// 设置用户的媒体存储使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">存储大小（MB）</param>
    /// <returns>更新后的用户资源使用情况</returns>
    public async Task<UserResourceUsage> SetMediaStorageUsageAsync(Guid userId, long sizeInMB)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            usage = new UserResourceUsage(userId);
            usage.SetMediaStorageUsage(sizeInMB);
            return await AddAsync(usage);
        }

        usage.SetMediaStorageUsage(sizeInMB);
        return await UpdateAsync(usage);
    }

    /// <summary>
    /// 重置用户的所有使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>更新后的用户资源使用情况</returns>
    public async Task<UserResourceUsage> ResetUsageAsync(Guid userId)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            // 如果不存在，则创建一个新的（默认就是重置状态）
            return await AddAsync(new UserResourceUsage(userId));
        }

        usage.Reset();
        return await UpdateAsync(usage);
    }

    /// <summary>
    /// 删除用户资源使用情况
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>操作是否成功</returns>
    public async Task<bool> DeleteAsync(Guid userId)
    {
        var usage = await GetByUserIdAsync(userId);
        if (usage == null)
        {
            return false;
        }

        _dbSet.Remove(usage);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}