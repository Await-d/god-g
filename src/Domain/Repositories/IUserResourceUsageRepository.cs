using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 用户资源使用情况仓储接口
/// </summary>
public interface IUserResourceUsageRepository : IRepository<UserResourceUsage>
{
    /// <summary>
    /// 添加用户资源使用情况
    /// </summary>
    /// <param name="resourceUsage">用户资源使用情况实体</param>
    /// <returns>添加后的实体</returns>
    Task<UserResourceUsage> AddAsync(UserResourceUsage resourceUsage);

    /// <summary>
    /// 更新用户资源使用情况
    /// </summary>
    /// <param name="resourceUsage">用户资源使用情况实体</param>
    /// <returns>更新后的实体</returns>
    Task<UserResourceUsage> UpdateAsync(UserResourceUsage resourceUsage);

    /// <summary>
    /// 获取用户资源使用情况
    /// </summary>
    /// <param name="id">实体ID</param>
    /// <returns>用户资源使用情况实体</returns>
    Task<UserResourceUsage> GetByIdAsync(Guid id);

    /// <summary>
    /// 获取用户的资源使用情况
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的资源使用情况，如果不存在则返回null</returns>
    Task<UserResourceUsage> GetByUserIdAsync(Guid userId);
    
    /// <summary>
    /// 获取所有用户的资源使用情况
    /// </summary>
    /// <returns>所有用户的资源使用情况</returns>
    Task<IEnumerable<UserResourceUsage>> GetAllAsync();
    
    /// <summary>
    /// 获取接近或超过自定义路由配额的用户
    /// </summary>
    /// <param name="thresholdPercentage">阈值百分比（默认80%）</param>
    /// <returns>接近或超过自定义路由配额的用户的资源使用情况</returns>
    Task<IEnumerable<(UserResourceUsage, int)>> GetUsersNearCustomRouteQuotaAsync(double thresholdPercentage = 80);
    
    /// <summary>
    /// 获取接近或超过媒体存储配额的用户
    /// </summary>
    /// <param name="thresholdPercentage">阈值百分比（默认80%）</param>
    /// <returns>接近或超过媒体存储配额的用户的资源使用情况</returns>
    Task<IEnumerable<(UserResourceUsage, long)>> GetUsersNearMediaStorageQuotaAsync(double thresholdPercentage = 80);
    
    /// <summary>
    /// 增加用户的自定义路由计数
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">增加的数量</param>
    /// <returns>更新后的用户资源使用情况</returns>
    Task<UserResourceUsage> IncrementCustomRouteCountAsync(Guid userId, int count = 1);
    
    /// <summary>
    /// 减少用户的自定义路由计数
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">减少的数量</param>
    /// <returns>更新后的用户资源使用情况</returns>
    Task<UserResourceUsage> DecrementCustomRouteCountAsync(Guid userId, int count = 1);
    
    /// <summary>
    /// 设置用户的自定义路由计数
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">路由计数</param>
    /// <returns>更新后的用户资源使用情况</returns>
    Task<UserResourceUsage> SetCustomRouteCountAsync(Guid userId, int count);
    
    /// <summary>
    /// 增加用户的媒体存储使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">增加的大小（MB）</param>
    /// <returns>更新后的用户资源使用情况</returns>
    Task<UserResourceUsage> IncrementMediaStorageUsageAsync(Guid userId, long sizeInMB);
    
    /// <summary>
    /// 减少用户的媒体存储使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">减少的大小（MB）</param>
    /// <returns>更新后的用户资源使用情况</returns>
    Task<UserResourceUsage> DecrementMediaStorageUsageAsync(Guid userId, long sizeInMB);
    
    /// <summary>
    /// 设置用户的媒体存储使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">存储大小（MB）</param>
    /// <returns>更新后的用户资源使用情况</returns>
    Task<UserResourceUsage> SetMediaStorageUsageAsync(Guid userId, long sizeInMB);
    
    /// <summary>
    /// 重置用户的所有使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>更新后的用户资源使用情况</returns>
    Task<UserResourceUsage> ResetUsageAsync(Guid userId);
    
    /// <summary>
    /// 删除用户资源使用情况
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeleteAsync(Guid userId);
} 