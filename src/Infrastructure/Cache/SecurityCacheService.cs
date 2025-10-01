using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Models.Security;
using GodApi.Domain.Services.Cache;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Cache;

/// <summary>
/// 安全缓存服务 - 专门处理安全相关的高性能缓存需求
/// </summary>
public class SecurityCacheService : ICacheService
{
    private readonly ICacheService _distributedCache;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<SecurityCacheService> _logger;

    // 缓存键前缀
    private const string RATE_LIMIT_COUNTER_PREFIX = "rl:counter:";
    private const string RATE_LIMIT_RULES_PREFIX = "rl:rules:";
    private const string IP_ACCESS_CONTROL_PREFIX = "ip:access:";
    private const string IP_CIDR_RANGES_PREFIX = "ip:cidr:";

    // 缓存过期时间
    private static readonly TimeSpan DefaultRateLimitCounterExpiration = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan DefaultRulesExpiration = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan DefaultIpControlExpiration = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan DefaultMemoryCacheExpiration = TimeSpan.FromMinutes(2);

    // 内存缓存的原子计数器
    private readonly ConcurrentDictionary<string, (long Value, DateTime LastReset)> _rateLimitCounters;
    
    /// <summary>
    /// 初始化安全缓存服务
    /// </summary>
    /// <param name="distributedCache">分布式缓存服务</param>
    /// <param name="memoryCache">内存缓存</param>
    /// <param name="logger">日志记录器</param>
    public SecurityCacheService(
        ICacheService distributedCache,
        IMemoryCache memoryCache,
        ILogger<SecurityCacheService> logger)
    {
        _distributedCache = distributedCache ?? throw new ArgumentNullException(nameof(distributedCache));
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _rateLimitCounters = new ConcurrentDictionary<string, (long Value, DateTime LastReset)>();
    }

    #region 基础缓存操作

    /// <inheritdoc />
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            // 首先尝试内存缓存
            if (_memoryCache.TryGetValue(key, out T? memoryValue))
            {
                _logger.LogDebug("安全缓存内存命中: {Key}", key);
                return memoryValue;
            }

            // 然后尝试分布式缓存
            var distributedValue = await _distributedCache.GetAsync<T>(key, cancellationToken);
            if (distributedValue != null)
            {
                // 将分布式缓存的值存入内存缓存
                await SetMemoryCacheAsync(key, distributedValue, DefaultMemoryCacheExpiration);
                _logger.LogDebug("安全缓存分布式命中: {Key}", key);
                return distributedValue;
            }

            _logger.LogDebug("安全缓存未命中: {Key}", key);
            return default;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取安全缓存失败: {Key}", key);
            return default;
        }
    }

    /// <inheritdoc />
    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheExpiration = expiration ?? DefaultRulesExpiration;
            
            // 同时设置内存缓存和分布式缓存
            var tasks = new[]
            {
                SetMemoryCacheAsync(key, value, DefaultMemoryCacheExpiration),
                _distributedCache.SetAsync(key, value, cacheExpiration, cancellationToken)
            };

            await Task.WhenAll(tasks);
            _logger.LogDebug("设置安全缓存成功: {Key}, 过期时间: {Expiration}", key, cacheExpiration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "设置安全缓存失败: {Key}", key);
        }
    }

    /// <inheritdoc />
    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            // 从内存缓存和分布式缓存中移除
            _memoryCache.Remove(key);
            await _distributedCache.RemoveAsync(key, cancellationToken);
            
            // 如果是计数器键，也从内存计数器中移除
            if (key.StartsWith(RATE_LIMIT_COUNTER_PREFIX))
            {
                _rateLimitCounters.TryRemove(key, out _);
            }

            _logger.LogDebug("移除安全缓存成功: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "移除安全缓存失败: {Key}", key);
        }
    }

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            // 检查内存缓存
            if (_memoryCache.TryGetValue(key, out _))
            {
                return true;
            }

            // 检查分布式缓存
            return await _distributedCache.ExistsAsync(key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查安全缓存是否存在失败: {Key}", key);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task RefreshAsync(string key, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        try
        {
            await _distributedCache.RefreshAsync(key, expiration, cancellationToken);
            
            // 从内存缓存中移除以强制下次从分布式缓存重新加载
            _memoryCache.Remove(key);
            
            _logger.LogDebug("刷新安全缓存成功: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新安全缓存失败: {Key}", key);
        }
    }

    #endregion

    #region 频率限制缓存操作

    /// <summary>
    /// 获取频率限制计数器值
    /// </summary>
    /// <param name="clientKey">客户端标识键</param>
    /// <param name="timeWindow">时间窗口</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>当前计数值和重置时间</returns>
    public async Task<(long Count, DateTime ResetTime)> GetRateLimitCounterAsync(
        string clientKey, 
        TimeSpan timeWindow,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheKey = $"{RATE_LIMIT_COUNTER_PREFIX}{clientKey}";
            var now = DateTime.UtcNow;

            // 首先检查内存计数器
            if (_rateLimitCounters.TryGetValue(cacheKey, out var counter))
            {
                var elapsed = now - counter.LastReset;
                if (elapsed < timeWindow)
                {
                    var resetTime = counter.LastReset.Add(timeWindow);
                    _logger.LogDebug("频率限制计数器内存命中: {Key}, 当前值: {Count}", clientKey, counter.Value);
                    return (counter.Value, resetTime);
                }
                else
                {
                    // 时间窗口已过，重置计数器
                    _rateLimitCounters.TryRemove(cacheKey, out _);
                }
            }

            // 从分布式缓存获取
            var distributedCounter = await _distributedCache.GetAsync<(long Count, DateTime LastReset)>(cacheKey, cancellationToken);
            if (distributedCounter != default)
            {
                var elapsed = now - distributedCounter.LastReset;
                if (elapsed < timeWindow)
                {
                    // 同步到内存缓存
                    _rateLimitCounters.TryAdd(cacheKey, distributedCounter);
                    var resetTime = distributedCounter.LastReset.Add(timeWindow);
                    _logger.LogDebug("频率限制计数器分布式命中: {Key}, 当前值: {Count}", clientKey, distributedCounter.Count);
                    return (distributedCounter.Count, resetTime);
                }
                else
                {
                    // 时间窗口已过，清除过期数据
                    await _distributedCache.RemoveAsync(cacheKey, cancellationToken);
                }
            }

            // 返回新的计数器
            var newResetTime = now.Add(timeWindow);
            _logger.LogDebug("创建新的频率限制计数器: {Key}", clientKey);
            return (0, newResetTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取频率限制计数器失败: {ClientKey}", clientKey);
            return (0, DateTime.UtcNow.Add(timeWindow));
        }
    }

    /// <summary>
    /// 原子递增频率限制计数器
    /// </summary>
    /// <param name="clientKey">客户端标识键</param>
    /// <param name="timeWindow">时间窗口</param>
    /// <param name="increment">递增值（默认1）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>递增后的计数值和重置时间</returns>
    public async Task<(long NewCount, DateTime ResetTime)> IncrementRateLimitCounterAsync(
        string clientKey,
        TimeSpan timeWindow,
        long increment = 1,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheKey = $"{RATE_LIMIT_COUNTER_PREFIX}{clientKey}";
            var now = DateTime.UtcNow;

            // 原子操作：获取或创建计数器并递增
            var newCounter = _rateLimitCounters.AddOrUpdate(
                cacheKey,
                // 新增时的值
                (increment, now),
                // 更新时的逻辑
                (key, existing) =>
                {
                    var elapsed = now - existing.LastReset;
                    if (elapsed >= timeWindow)
                    {
                        // 时间窗口已过，重置计数器
                        return (increment, now);
                    }
                    else
                    {
                        // 在时间窗口内，递增计数器
                        return (existing.Value + increment, existing.LastReset);
                    }
                });

            var resetTime = newCounter.LastReset.Add(timeWindow);

            // 异步更新分布式缓存（不等待完成以提高性能）
            _ = Task.Run(async () =>
            {
                try
                {
                    await _distributedCache.SetAsync(
                        cacheKey,
                        newCounter,
                        DefaultRateLimitCounterExpiration,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "更新频率限制计数器到分布式缓存失败: {ClientKey}", clientKey);
                }
            }, cancellationToken);

            _logger.LogDebug("递增频率限制计数器: {Key}, 新值: {Count}, 重置时间: {ResetTime}",
                clientKey, newCounter.Value, resetTime);

            return (newCounter.Value, resetTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "递增频率限制计数器失败: {ClientKey}", clientKey);
            
            // 降级到基本计数
            var resetTime = DateTime.UtcNow.Add(timeWindow);
            return (increment, resetTime);
        }
    }

    /// <summary>
    /// 重置客户端的频率限制计数器
    /// </summary>
    /// <param name="clientKey">客户端标识键</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ResetRateLimitCounterAsync(string clientKey, CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheKey = $"{RATE_LIMIT_COUNTER_PREFIX}{clientKey}";
            
            // 从内存和分布式缓存中移除
            _rateLimitCounters.TryRemove(cacheKey, out _);
            await _distributedCache.RemoveAsync(cacheKey, cancellationToken);

            _logger.LogDebug("重置频率限制计数器: {ClientKey}", clientKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重置频率限制计数器失败: {ClientKey}", clientKey);
        }
    }

    /// <summary>
    /// 缓存频率限制规则
    /// </summary>
    /// <param name="rules">频率限制规则列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task CacheRateLimitRulesAsync(
        List<RateLimitRule> rules, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (rules == null || !rules.Any())
            {
                _logger.LogDebug("频率限制规则列表为空，跳过缓存");
                return;
            }

            var cacheKey = $"{RATE_LIMIT_RULES_PREFIX}all";
            await SetAsync(cacheKey, rules, DefaultRulesExpiration, cancellationToken);

            // 按路径和方法分组缓存
            var groupedRules = rules
                .Where(r => r.IsEnabled)
                .GroupBy(r => $"{r.PathPattern}:{r.HttpMethod ?? "*"}")
                .ToDictionary(g => g.Key, g => g.OrderBy(r => r.Priority).ToList());

            foreach (var group in groupedRules)
            {
                var pathMethodKey = $"{RATE_LIMIT_RULES_PREFIX}path:{group.Key}";
                await SetAsync(pathMethodKey, group.Value, DefaultRulesExpiration, cancellationToken);
            }

            _logger.LogDebug("缓存频率限制规则成功，总数: {Count}", rules.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "缓存频率限制规则失败");
        }
    }

    /// <summary>
    /// 获取缓存的频率限制规则
    /// </summary>
    /// <param name="pathPattern">路径模式（可选）</param>
    /// <param name="httpMethod">HTTP方法（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>匹配的频率限制规则列表</returns>
    public async Task<List<RateLimitRule>?> GetCachedRateLimitRulesAsync(
        string? pathPattern = null,
        string? httpMethod = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!string.IsNullOrEmpty(pathPattern))
            {
                var pathMethodKey = $"{RATE_LIMIT_RULES_PREFIX}path:{pathPattern}:{httpMethod ?? "*"}";
                var specificRules = await GetAsync<List<RateLimitRule>>(pathMethodKey, cancellationToken);
                if (specificRules != null)
                {
                    _logger.LogDebug("获取特定路径频率限制规则: {PathPattern}, 数量: {Count}", pathPattern, specificRules.Count);
                    return specificRules;
                }
            }

            // 获取所有规则
            var allRulesKey = $"{RATE_LIMIT_RULES_PREFIX}all";
            var allRules = await GetAsync<List<RateLimitRule>>(allRulesKey, cancellationToken);
            
            if (allRules != null)
            {
                _logger.LogDebug("获取所有频率限制规则: {Count}", allRules.Count);
                return allRules.Where(r => r.IsEnabled).ToList();
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取缓存的频率限制规则失败");
            return null;
        }
    }

    #endregion

    #region IP访问控制缓存操作

    /// <summary>
    /// 缓存IP访问控制列表
    /// </summary>
    /// <param name="ipControls">IP访问控制记录列表</param>
    /// <param name="controlType">控制类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task CacheIpAccessControlListAsync(
        List<IpAccessControl> ipControls,
        IpAccessControlType controlType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (ipControls == null || !ipControls.Any())
            {
                _logger.LogDebug("IP访问控制列表为空，跳过缓存");
                return;
            }

            var cacheKey = $"{IP_ACCESS_CONTROL_PREFIX}{controlType.ToString().ToLower()}";
            var validControls = ipControls
                .Where(ip => ip.IsEnabled && !ip.IsExpired())
                .Select(ip => ip.IpAddress)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            await SetAsync(cacheKey, validControls, DefaultIpControlExpiration, cancellationToken);

            _logger.LogDebug("缓存IP访问控制列表成功，类型: {ControlType}, 数量: {Count}",
                controlType, validControls.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "缓存IP访问控制列表失败，类型: {ControlType}", controlType);
        }
    }

    /// <summary>
    /// 检查IP是否在缓存的访问控制列表中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="controlType">控制类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否在列表中</returns>
    public async Task<bool?> IsIpInCachedControlListAsync(
        string ipAddress,
        IpAccessControlType controlType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheKey = $"{IP_ACCESS_CONTROL_PREFIX}{controlType.ToString().ToLower()}";
            var controlList = await GetAsync<HashSet<string>>(cacheKey, cancellationToken);

            if (controlList == null)
            {
                _logger.LogDebug("IP访问控制列表缓存未命中，类型: {ControlType}", controlType);
                return null; // 缓存未命中
            }

            var result = controlList.Contains(ipAddress);
            _logger.LogDebug("检查IP访问控制: {IpAddress}, 类型: {ControlType}, 结果: {Result}",
                ipAddress, controlType, result);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查IP访问控制缓存失败: {IpAddress}, 类型: {ControlType}", ipAddress, controlType);
            return null;
        }
    }

    /// <summary>
    /// 缓存IP CIDR范围列表
    /// </summary>
    /// <param name="cidrRanges">CIDR范围列表</param>
    /// <param name="controlType">控制类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task CacheIpCidrRangesAsync(
        List<IpCidrRange> cidrRanges,
        IpAccessControlType controlType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (cidrRanges == null || !cidrRanges.Any())
            {
                _logger.LogDebug("IP CIDR范围列表为空，跳过缓存");
                return;
            }

            var cacheKey = $"{IP_CIDR_RANGES_PREFIX}{controlType.ToString().ToLower()}";
            var validRanges = cidrRanges
                .Where(cidr => cidr.IsEnabled && !cidr.IsExpired())
                .ToList();

            await SetAsync(cacheKey, validRanges, DefaultIpControlExpiration, cancellationToken);

            _logger.LogDebug("缓存IP CIDR范围成功，类型: {ControlType}, 数量: {Count}",
                controlType, validRanges.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "缓存IP CIDR范围失败，类型: {ControlType}", controlType);
        }
    }

    /// <summary>
    /// 获取缓存的IP CIDR范围列表
    /// </summary>
    /// <param name="controlType">控制类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>CIDR范围列表</returns>
    public async Task<List<IpCidrRange>?> GetCachedIpCidrRangesAsync(
        IpAccessControlType controlType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cacheKey = $"{IP_CIDR_RANGES_PREFIX}{controlType.ToString().ToLower()}";
            var cidrRanges = await GetAsync<List<IpCidrRange>>(cacheKey, cancellationToken);

            if (cidrRanges != null)
            {
                _logger.LogDebug("获取缓存的IP CIDR范围: 类型: {ControlType}, 数量: {Count}",
                    controlType, cidrRanges.Count);
            }

            return cidrRanges;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取缓存的IP CIDR范围失败，类型: {ControlType}", controlType);
            return null;
        }
    }

    #endregion

    #region 缓存清理和维护

    /// <summary>
    /// 清理过期的频率限制计数器
    /// </summary>
    /// <param name="timeWindow">时间窗口</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理的计数器数量</returns>
    public async Task<int> CleanExpiredRateLimitCountersAsync(
        TimeSpan timeWindow,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var now = DateTime.UtcNow;
            var expiredKeys = new List<string>();

            foreach (var kvp in _rateLimitCounters)
            {
                var elapsed = now - kvp.Value.LastReset;
                if (elapsed >= timeWindow)
                {
                    expiredKeys.Add(kvp.Key);
                }
            }

            var cleanedCount = 0;
            foreach (var key in expiredKeys)
            {
                if (_rateLimitCounters.TryRemove(key, out _))
                {
                    cleanedCount++;
                    
                    // 同时从分布式缓存中清除
                    try
                    {
                        await _distributedCache.RemoveAsync(key, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "清理分布式缓存中的过期计数器失败: {Key}", key);
                    }
                }
            }

            if (cleanedCount > 0)
            {
                _logger.LogDebug("清理过期的频率限制计数器: {Count}", cleanedCount);
            }

            return cleanedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期频率限制计数器失败");
            return 0;
        }
    }

    /// <summary>
    /// 使安全规则缓存无效
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task InvalidateSecurityRulesCacheAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var tasks = new List<Task>();

            // 清除频率限制规则缓存
            tasks.Add(RemoveAsync($"{RATE_LIMIT_RULES_PREFIX}all", cancellationToken));

            // 清除IP访问控制缓存
            tasks.Add(RemoveAsync($"{IP_ACCESS_CONTROL_PREFIX}whitelist", cancellationToken));
            tasks.Add(RemoveAsync($"{IP_ACCESS_CONTROL_PREFIX}blacklist", cancellationToken));

            // 清除CIDR范围缓存
            tasks.Add(RemoveAsync($"{IP_CIDR_RANGES_PREFIX}whitelist", cancellationToken));
            tasks.Add(RemoveAsync($"{IP_CIDR_RANGES_PREFIX}blacklist", cancellationToken));

            await Task.WhenAll(tasks);

            _logger.LogInformation("安全规则缓存无效化完成");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "使安全规则缓存无效失败");
        }
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 设置内存缓存
    /// </summary>
    private Task SetMemoryCacheAsync<T>(string key, T value, TimeSpan expiration)
    {
        try
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            _memoryCache.Set(key, value, cacheOptions);
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "设置内存缓存失败: {Key}", key);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// 生成客户端标识键
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <returns>客户端标识键</returns>
    public static string GenerateClientKey(string path, string method, string ipAddress, Guid? apiTokenId = null)
    {
        if (apiTokenId.HasValue)
        {
            return $"{method}:{path}:token:{apiTokenId.Value}";
        }
        else
        {
            return $"{method}:{path}:ip:{ipAddress}";
        }
    }

    #endregion
}