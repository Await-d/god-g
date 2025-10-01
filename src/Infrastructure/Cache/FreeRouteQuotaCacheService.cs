// // ******************************************************************
// //       /\ /|       @file       FreeRouteQuotaCacheService.cs
// //       \ V/        @brief      免费路由配额缓存服务
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 23:58
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 23:58 Await
// // ******************************************************************

using GodApi.Domain.Models.Content;
using GodApi.Domain.Services.Cache;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Cache;

/// <summary>
/// 免费路由配额专用缓存服务
/// </summary>
/// <remarks>
/// 提供免费路由配额和使用计数的高性能缓存机制，
/// 优化配额检查性能，确保在50ms内完成配额验证。
/// </remarks>
public class FreeRouteQuotaCacheService : IFreeRouteQuotaCacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<FreeRouteQuotaCacheService> _logger;
    
    private static readonly TimeSpan DefaultQuotaCacheExpiry = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan DefaultUsageCounterExpiry = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan DailyCounterExpiry = TimeSpan.FromHours(25); // Slightly longer than a day
    
    private const string QuotaKeyPrefix = "freeroute_quota_";
    private const string DailyUsageKeyPrefix = "freeroute_daily_usage_";
    private const string WeeklyUsageKeyPrefix = "freeroute_weekly_usage_";
    private const string MonthlyUsageKeyPrefix = "freeroute_monthly_usage_";
    private const string IpDailyUsageKeyPrefix = "freeroute_ip_daily_usage_";

    public FreeRouteQuotaCacheService(
        IMemoryCache memoryCache,
        ILogger<FreeRouteQuotaCacheService> logger)
    {
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region 配额配置缓存

    /// <inheritdoc />
    public async Task<FreeRouteQuota?> GetQuotaAsync(Guid routeId)
    {
        var cacheKey = GetQuotaCacheKey(routeId);
        
        if (_memoryCache.TryGetValue(cacheKey, out FreeRouteQuota? cachedQuota))
        {
            _logger.LogDebug("配额缓存命中 - RouteId: {RouteId}", routeId);
            return cachedQuota;
        }

        _logger.LogDebug("配额缓存未命中 - RouteId: {RouteId}", routeId);
        return null;
    }

    /// <inheritdoc />
    public async Task SetQuotaAsync(FreeRouteQuota quota, TimeSpan? expiry = null)
    {
        var cacheKey = GetQuotaCacheKey(quota.RouteId);
        var expiryTime = expiry ?? DefaultQuotaCacheExpiry;

        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiryTime,
            Priority = CacheItemPriority.High
        };

        _memoryCache.Set(cacheKey, quota, cacheEntryOptions);
        
        _logger.LogDebug("配额已缓存 - RouteId: {RouteId}, Expiry: {Expiry}", 
            quota.RouteId, expiryTime);
    }

    /// <inheritdoc />
    public async Task RemoveQuotaAsync(Guid routeId)
    {
        var cacheKey = GetQuotaCacheKey(routeId);
        _memoryCache.Remove(cacheKey);
        
        _logger.LogDebug("配额缓存已移除 - RouteId: {RouteId}", routeId);
    }

    #endregion

    #region 使用计数器缓存

    /// <inheritdoc />
    public async Task<int> GetDailyUsageCountAsync(Guid routeId)
    {
        var cacheKey = GetDailyUsageCacheKey(routeId);
        return _memoryCache.TryGetValue(cacheKey, out int count) ? count : 0;
    }

    /// <inheritdoc />
    public async Task SetDailyUsageCountAsync(Guid routeId, int count, TimeSpan? expiry = null)
    {
        var cacheKey = GetDailyUsageCacheKey(routeId);
        var expiryTime = expiry ?? DailyCounterExpiry;

        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiryTime,
            Priority = CacheItemPriority.High
        };

        _memoryCache.Set(cacheKey, count, cacheEntryOptions);
        
        _logger.LogDebug("每日使用计数已缓存 - RouteId: {RouteId}, Count: {Count}", routeId, count);
    }

    /// <inheritdoc />
    public async Task<int> IncrementDailyUsageCountAsync(Guid routeId)
    {
        var cacheKey = GetDailyUsageCacheKey(routeId);
        var currentCount = await GetDailyUsageCountAsync(routeId);
        var newCount = currentCount + 1;
        
        await SetDailyUsageCountAsync(routeId, newCount);
        
        _logger.LogDebug("每日使用计数已递增 - RouteId: {RouteId}, NewCount: {NewCount}", routeId, newCount);
        return newCount;
    }

    /// <inheritdoc />
    public async Task<int> GetWeeklyUsageCountAsync(Guid routeId)
    {
        var cacheKey = GetWeeklyUsageCacheKey(routeId);
        return _memoryCache.TryGetValue(cacheKey, out int count) ? count : 0;
    }

    /// <inheritdoc />
    public async Task SetWeeklyUsageCountAsync(Guid routeId, int count, TimeSpan? expiry = null)
    {
        var cacheKey = GetWeeklyUsageCacheKey(routeId);
        var expiryTime = expiry ?? TimeSpan.FromDays(8); // Slightly longer than a week

        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiryTime,
            Priority = CacheItemPriority.Normal
        };

        _memoryCache.Set(cacheKey, count, cacheEntryOptions);
        
        _logger.LogDebug("每周使用计数已缓存 - RouteId: {RouteId}, Count: {Count}", routeId, count);
    }

    /// <inheritdoc />
    public async Task<int> GetMonthlyUsageCountAsync(Guid routeId)
    {
        var cacheKey = GetMonthlyUsageCacheKey(routeId);
        return _memoryCache.TryGetValue(cacheKey, out int count) ? count : 0;
    }

    /// <inheritdoc />
    public async Task SetMonthlyUsageCountAsync(Guid routeId, int count, TimeSpan? expiry = null)
    {
        var cacheKey = GetMonthlyUsageCacheKey(routeId);
        var expiryTime = expiry ?? TimeSpan.FromDays(32); // Slightly longer than a month

        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiryTime,
            Priority = CacheItemPriority.Normal
        };

        _memoryCache.Set(cacheKey, count, cacheEntryOptions);
        
        _logger.LogDebug("每月使用计数已缓存 - RouteId: {RouteId}, Count: {Count}", routeId, count);
    }

    /// <inheritdoc />
    public async Task<int> GetIpDailyUsageCountAsync(Guid routeId, string ipAddress)
    {
        var cacheKey = GetIpDailyUsageCacheKey(routeId, ipAddress);
        return _memoryCache.TryGetValue(cacheKey, out int count) ? count : 0;
    }

    /// <inheritdoc />
    public async Task SetIpDailyUsageCountAsync(Guid routeId, string ipAddress, int count, TimeSpan? expiry = null)
    {
        var cacheKey = GetIpDailyUsageCacheKey(routeId, ipAddress);
        var expiryTime = expiry ?? DailyCounterExpiry;

        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiryTime,
            Priority = CacheItemPriority.High,
            SlidingExpiration = TimeSpan.FromMinutes(30) // Refresh if accessed within 30 minutes
        };

        _memoryCache.Set(cacheKey, count, cacheEntryOptions);
        
        _logger.LogDebug("IP每日使用计数已缓存 - RouteId: {RouteId}, IP: {IpAddress}, Count: {Count}", 
            routeId, ipAddress, count);
    }

    /// <inheritdoc />
    public async Task<int> IncrementIpDailyUsageCountAsync(Guid routeId, string ipAddress)
    {
        var currentCount = await GetIpDailyUsageCountAsync(routeId, ipAddress);
        var newCount = currentCount + 1;
        
        await SetIpDailyUsageCountAsync(routeId, ipAddress, newCount);
        
        _logger.LogDebug("IP每日使用计数已递增 - RouteId: {RouteId}, IP: {IpAddress}, NewCount: {NewCount}", 
            routeId, ipAddress, newCount);
        return newCount;
    }

    #endregion

    #region 批量操作和清理

    /// <inheritdoc />
    public async Task RefreshUsageCountersAsync(Guid routeId, int dailyCount, int weeklyCount, int monthlyCount)
    {
        await Task.WhenAll(
            SetDailyUsageCountAsync(routeId, dailyCount),
            SetWeeklyUsageCountAsync(routeId, weeklyCount),
            SetMonthlyUsageCountAsync(routeId, monthlyCount)
        );

        _logger.LogDebug("使用计数器已批量刷新 - RouteId: {RouteId}, Daily: {Daily}, Weekly: {Weekly}, Monthly: {Monthly}", 
            routeId, dailyCount, weeklyCount, monthlyCount);
    }

    /// <inheritdoc />
    public async Task ClearRouteCache(Guid routeId)
    {
        var keysToRemove = new[]
        {
            GetQuotaCacheKey(routeId),
            GetDailyUsageCacheKey(routeId),
            GetWeeklyUsageCacheKey(routeId),
            GetMonthlyUsageCacheKey(routeId)
        };

        foreach (var key in keysToRemove)
        {
            _memoryCache.Remove(key);
        }

        _logger.LogDebug("路由缓存已清理 - RouteId: {RouteId}", routeId);
    }

    /// <inheritdoc />
    public async Task<ICacheStatistics> GetCacheStatisticsAsync()
    {
        var statistics = new CacheStatistics
        {
            QuotaCacheSize = GetCacheSize(QuotaKeyPrefix),
            UsageCounterCacheSize = GetCacheSize(DailyUsageKeyPrefix) + 
                                   GetCacheSize(WeeklyUsageKeyPrefix) + 
                                   GetCacheSize(MonthlyUsageKeyPrefix) + 
                                   GetCacheSize(IpDailyUsageKeyPrefix),
            LastUpdated = DateTime.UtcNow
        };

        return statistics;
    }

    #endregion

    #region 私有方法

    private static string GetQuotaCacheKey(Guid routeId)
        => $"{QuotaKeyPrefix}{routeId}";

    private static string GetDailyUsageCacheKey(Guid routeId)
        => $"{DailyUsageKeyPrefix}{routeId}_{DateTime.UtcNow:yyyy-MM-dd}";

    private static string GetWeeklyUsageCacheKey(Guid routeId)
    {
        var startOfWeek = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
        return $"{WeeklyUsageKeyPrefix}{routeId}_{startOfWeek:yyyy-MM-dd}";
    }

    private static string GetMonthlyUsageCacheKey(Guid routeId)
        => $"{MonthlyUsageKeyPrefix}{routeId}_{DateTime.UtcNow:yyyy-MM}";

    private static string GetIpDailyUsageCacheKey(Guid routeId, string ipAddress)
        => $"{IpDailyUsageKeyPrefix}{routeId}_{ipAddress}_{DateTime.UtcNow:yyyy-MM-dd}";

    private int GetCacheSize(string keyPrefix)
    {
        // Note: MemoryCache doesn't provide a direct way to get cache size by prefix
        // In a real implementation, you might need to maintain a separate counter
        // or use a more advanced caching solution like Redis
        return 0;
    }

    #endregion
}

/// <summary>
/// 缓存统计信息实现
/// </summary>
internal class CacheStatistics : ICacheStatistics
{
    /// <summary>
    /// 配额缓存大小
    /// </summary>
    public int QuotaCacheSize { get; set; }

    /// <summary>
    /// 使用计数器缓存大小
    /// </summary>
    public int UsageCounterCacheSize { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdated { get; set; }

    /// <summary>
    /// 总缓存大小
    /// </summary>
    public int TotalCacheSize => QuotaCacheSize + UsageCounterCacheSize;
}