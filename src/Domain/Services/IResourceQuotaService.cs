using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Services;

/// <summary>
/// 资源配额服务接口
/// </summary>
public interface IResourceQuotaService : IDomainService
{
    /// <summary>
    /// 获取用户资源使用情况
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户资源使用情况</returns>
    Task<UserResourceUsage> GetUserResourceUsageAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 确保用户资源使用记录存在
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户资源使用情况</returns>
    Task<UserResourceUsage> EnsureUserResourceUsageExistsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查用户自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有足够配额</returns>
    Task<bool> HasSufficientCustomRouteQuotaAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查用户媒体存储配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">需要的存储大小（MB）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有足够配额</returns>
    Task<bool> HasSufficientMediaStorageQuotaAsync(Guid userId, long sizeInMB, CancellationToken cancellationToken = default);

    /// <summary>
    /// 消耗自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ConsumeCustomRouteQuotaAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 消耗媒体存储配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">存储大小（MB）</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ConsumeMediaStorageQuotaAsync(Guid userId, long sizeInMB, CancellationToken cancellationToken = default);

    /// <summary>
    /// 释放自定义路由配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ReleaseCustomRouteQuotaAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 释放媒体存储配额
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="sizeInMB">存储大小（MB）</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ReleaseMediaStorageQuotaAsync(Guid userId, long sizeInMB, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户配额信息
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额信息</returns>
    Task<QuotaInformation> GetQuotaInformationAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 重新计算用户资源使用量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RecalculateUsageAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 处理配额警告
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    Task ProcessQuotaWarningsAsync(CancellationToken cancellationToken = default);
}