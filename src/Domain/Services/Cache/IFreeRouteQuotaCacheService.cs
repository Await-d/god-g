// // ******************************************************************
// //       /\ /|       @file       IFreeRouteQuotaCacheService.cs
// //       \ V/        @brief      免费路由配额缓存服务接口
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 23:58
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 23:58 Await
// // ******************************************************************

using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Services.Cache;

/// <summary>
/// 免费路由配额缓存服务接口
/// </summary>
/// <remarks>
/// 定义免费路由配额和使用计数的缓存操作契约，
/// 用于优化配额检查性能，确保快速响应。
/// </remarks>
public interface IFreeRouteQuotaCacheService
{
    #region 配额配置缓存

    /// <summary>
    /// 获取缓存的免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>缓存的配额信息，如果不存在则返回null</returns>
    Task<FreeRouteQuota?> GetQuotaAsync(Guid routeId);

    /// <summary>
    /// 设置免费路由配额缓存
    /// </summary>
    /// <param name="quota">配额信息</param>
    /// <param name="expiry">过期时间</param>
    Task SetQuotaAsync(FreeRouteQuota quota, TimeSpan? expiry = null);

    /// <summary>
    /// 移除免费路由配额缓存
    /// </summary>
    /// <param name="routeId">路由ID</param>
    Task RemoveQuotaAsync(Guid routeId);

    #endregion

    #region 使用计数器缓存

    /// <summary>
    /// 获取每日使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>每日使用计数</returns>
    Task<int> GetDailyUsageCountAsync(Guid routeId);

    /// <summary>
    /// 设置每日使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="count">使用计数</param>
    /// <param name="expiry">过期时间</param>
    Task SetDailyUsageCountAsync(Guid routeId, int count, TimeSpan? expiry = null);

    /// <summary>
    /// 递增每日使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>递增后的计数</returns>
    Task<int> IncrementDailyUsageCountAsync(Guid routeId);

    /// <summary>
    /// 获取每周使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>每周使用计数</returns>
    Task<int> GetWeeklyUsageCountAsync(Guid routeId);

    /// <summary>
    /// 设置每周使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="count">使用计数</param>
    /// <param name="expiry">过期时间</param>
    Task SetWeeklyUsageCountAsync(Guid routeId, int count, TimeSpan? expiry = null);

    /// <summary>
    /// 获取每月使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>每月使用计数</returns>
    Task<int> GetMonthlyUsageCountAsync(Guid routeId);

    /// <summary>
    /// 设置每月使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="count">使用计数</param>
    /// <param name="expiry">过期时间</param>
    Task SetMonthlyUsageCountAsync(Guid routeId, int count, TimeSpan? expiry = null);

    /// <summary>
    /// 获取IP每日使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>IP每日使用计数</returns>
    Task<int> GetIpDailyUsageCountAsync(Guid routeId, string ipAddress);

    /// <summary>
    /// 设置IP每日使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="count">使用计数</param>
    /// <param name="expiry">过期时间</param>
    Task SetIpDailyUsageCountAsync(Guid routeId, string ipAddress, int count, TimeSpan? expiry = null);

    /// <summary>
    /// 递增IP每日使用计数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>递增后的计数</returns>
    Task<int> IncrementIpDailyUsageCountAsync(Guid routeId, string ipAddress);

    #endregion

    #region 批量操作和管理

    /// <summary>
    /// 刷新使用计数器缓存
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="dailyCount">每日计数</param>
    /// <param name="weeklyCount">每周计数</param>
    /// <param name="monthlyCount">每月计数</param>
    Task RefreshUsageCountersAsync(Guid routeId, int dailyCount, int weeklyCount, int monthlyCount);

    /// <summary>
    /// 清理指定路由的所有缓存
    /// </summary>
    /// <param name="routeId">路由ID</param>
    Task ClearRouteCache(Guid routeId);

    /// <summary>
    /// 获取缓存统计信息
    /// </summary>
    /// <returns>缓存统计信息</returns>
    Task<ICacheStatistics> GetCacheStatisticsAsync();

    #endregion
}