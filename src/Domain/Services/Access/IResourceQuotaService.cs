using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Services.Access;

/// <summary>
/// 资源配额服务接口
/// </summary>
public interface IResourceQuotaService : IDomainService
{
    /// <summary>
    /// 获取用户的资源使用情况
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的资源使用情况</returns>
    Task<UserResourceUsage> GetUserResourceUsageAsync(Guid userId);

    /// <summary>
    /// 确保用户的资源使用情况记录存在
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的资源使用情况</returns>
    Task<UserResourceUsage> EnsureUserResourceUsageExistsAsync(Guid userId);

    /// <summary>
    /// 检查用户是否有足够的自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="requiredCount">需要的数量</param>
    /// <returns>是否有足够的配额</returns>
    Task<bool> HasSufficientCustomRouteQuotaAsync(Guid userId, int requiredCount = 1);

    /// <summary>
    /// 检查用户是否有足够的媒体存储配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="requiredSizeInMB">需要的大小（MB）</param>
    /// <returns>是否有足够的配额</returns>
    Task<bool> HasSufficientMediaStorageQuotaAsync(Guid userId, long requiredSizeInMB);

    /// <summary>
    /// 消耗自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">消耗的数量</param>
    /// <returns>操作后的配额状态</returns>
    Task<(bool IsSuccessful, int RemainingQuota)> ConsumeCustomRouteQuotaAsync(Guid userId, int count = 1);

    /// <summary>
    /// 消耗媒体存储配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">消耗的大小（MB）</param>
    /// <returns>操作后的配额状态</returns>
    Task<(bool IsSuccessful, long RemainingQuota)> ConsumeMediaStorageQuotaAsync(Guid userId, long sizeInMB);

    /// <summary>
    /// 释放自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="count">释放的数量</param>
    /// <returns>操作后的配额状态</returns>
    Task<(bool IsSuccessful, int RemainingQuota)> ReleaseCustomRouteQuotaAsync(Guid userId, int count = 1);

    /// <summary>
    /// 释放媒体存储配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">释放的大小（MB）</param>
    /// <returns>操作后的配额状态</returns>
    Task<(bool IsSuccessful, long RemainingQuota)> ReleaseMediaStorageQuotaAsync(Guid userId, long sizeInMB);

    /// <summary>
    /// 获取用户的配额信息
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>配额信息</returns>
    Task<QuotaInformation> GetQuotaInformationAsync(Guid userId);

    /// <summary>
    /// 重新计算用户的自定义路由使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>更新后的自定义路由使用量</returns>
    Task<int> RecalculateCustomRouteUsageAsync(Guid userId);

    /// <summary>
    /// 重新计算用户的媒体存储使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>更新后的媒体存储使用量（MB）</returns>
    Task<long> RecalculateMediaStorageUsageAsync(Guid userId);

    /// <summary>
    /// 获取所有接近配额限制的用户
    /// </summary>
    /// <param name="thresholdPercentage">阈值百分比</param>
    /// <returns>接近配额限制的用户信息</returns>
    Task<IEnumerable<(Guid UserId, string QuotaType, double UsagePercentage)>> GetUsersNearQuotaLimitAsync(double thresholdPercentage = 80);

    /// <summary>
    /// 处理接近配额限制的通知
    /// </summary>
    /// <param name="thresholdPercentage">阈值百分比</param>
    /// <returns>处理的通知数量</returns>
    Task<int> ProcessQuotaWarningsAsync(double thresholdPercentage = 80);

    /// <summary>
    /// 检查并升级用户配额（例如在VIP订阅变更时）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>是否成功升级</returns>
    Task<bool> CheckAndUpgradeQuotasAsync(Guid userId);

    /// <summary>
    /// 获取用户的媒体存储配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>媒体存储配额（MB）</returns>
    Task<long> GetMediaStorageQuotaAsync(Guid userId);
}