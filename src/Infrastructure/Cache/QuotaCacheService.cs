using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Services.Cache;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Cache
{
    /// <summary>
    /// 配额缓存服务实现
    /// 专门用于处理免费路由配额计数和缓存管理
    /// </summary>
    public class QuotaCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<QuotaCacheService> _logger;
        private static readonly TimeSpan DefaultQuotaExpiration = TimeSpan.FromMinutes(60);
        private static readonly object _lockObject = new object();

        /// <summary>
        /// 初始化配额缓存服务
        /// </summary>
        /// <param name="memoryCache">内存缓存</param>
        /// <param name="logger">日志记录器</param>
        public QuotaCacheService(IMemoryCache memoryCache, ILogger<QuotaCacheService> logger)
        {
            _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("获取配额缓存: {Key}", key);
                var result = _memoryCache.TryGetValue(key, out T? value) ? value : default;
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取配额缓存失败: {Key}", key);
                return Task.FromResult<T?>(default);
            }
        }

        /// <inheritdoc />
        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheExpiration = expiration ?? DefaultQuotaExpiration;
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = cacheExpiration,
                    Priority = CacheItemPriority.High // 配额缓存优先级较高
                };

                _logger.LogDebug("设置配额缓存: {Key}, 过期时间: {Expiration}", key, cacheExpiration);
                _memoryCache.Set(key, value, cacheOptions);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "设置配额缓存失败: {Key}", key);
                return Task.CompletedTask;
            }
        }

        /// <inheritdoc />
        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("移除配额缓存: {Key}", key);
                _memoryCache.Remove(key);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "移除配额缓存失败: {Key}", key);
                return Task.CompletedTask;
            }
        }

        /// <inheritdoc />
        public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var exists = _memoryCache.TryGetValue(key, out _);
                _logger.LogDebug("检查配额缓存是否存在: {Key}, 结果: {Exists}", key, exists);
                return Task.FromResult(exists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查配额缓存是否存在失败: {Key}", key);
                return Task.FromResult(false);
            }
        }

        /// <inheritdoc />
        public async Task RefreshAsync(string key, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        {
            try
            {
                if (await ExistsAsync(key, cancellationToken))
                {
                    var value = await GetAsync<object>(key, cancellationToken);
                    if (value != null)
                    {
                        await SetAsync(key, value, expiration, cancellationToken);
                        _logger.LogDebug("刷新配额缓存成功: {Key}", key);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新配额缓存失败: {Key}", key);
            }
        }

        /// <summary>
        /// 原子性递增配额计数器
        /// </summary>
        /// <param name="key">配额键</param>
        /// <param name="increment">递增量，默认为1</param>
        /// <param name="expiration">过期时间</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>递增后的值</returns>
        public Task<long> IncrementAsync(string key, long increment = 1, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        {
            try
            {
                lock (_lockObject)
                {
                    var currentValue = _memoryCache.TryGetValue(key, out long value) ? value : 0L;
                    var newValue = currentValue + increment;

                    var cacheExpiration = expiration ?? DefaultQuotaExpiration;
                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = cacheExpiration,
                        Priority = CacheItemPriority.High
                    };

                    _memoryCache.Set(key, newValue, cacheOptions);
                    _logger.LogDebug("递增配额计数器: {Key}, 当前值: {CurrentValue}, 递增量: {Increment}, 新值: {NewValue}", 
                        key, currentValue, increment, newValue);

                    return Task.FromResult(newValue);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "递增配额计数器失败: {Key}", key);
                return Task.FromResult(0L);
            }
        }

        /// <summary>
        /// 原子性递减配额计数器
        /// </summary>
        /// <param name="key">配额键</param>
        /// <param name="decrement">递减量，默认为1</param>
        /// <param name="expiration">过期时间</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>递减后的值</returns>
        public Task<long> DecrementAsync(string key, long decrement = 1, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        {
            try
            {
                lock (_lockObject)
                {
                    var currentValue = _memoryCache.TryGetValue(key, out long value) ? value : 0L;
                    var newValue = Math.Max(0, currentValue - decrement); // 确保不会变为负数

                    var cacheExpiration = expiration ?? DefaultQuotaExpiration;
                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = cacheExpiration,
                        Priority = CacheItemPriority.High
                    };

                    _memoryCache.Set(key, newValue, cacheOptions);
                    _logger.LogDebug("递减配额计数器: {Key}, 当前值: {CurrentValue}, 递减量: {Decrement}, 新值: {NewValue}", 
                        key, currentValue, decrement, newValue);

                    return Task.FromResult(newValue);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "递减配额计数器失败: {Key}", key);
                return Task.FromResult(0L);
            }
        }

        /// <summary>
        /// 获取配额计数器当前值
        /// </summary>
        /// <param name="key">配额键</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>当前计数值</returns>
        public Task<long> GetCounterAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var value = _memoryCache.TryGetValue(key, out long counter) ? counter : 0L;
                _logger.LogDebug("获取配额计数器: {Key}, 当前值: {Value}", key, value);
                return Task.FromResult(value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取配额计数器失败: {Key}", key);
                return Task.FromResult(0L);
            }
        }

        /// <summary>
        /// 重置配额计数器
        /// </summary>
        /// <param name="key">配额键</param>
        /// <param name="expiration">过期时间</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>操作任务</returns>
        public Task ResetCounterAsync(string key, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheExpiration = expiration ?? DefaultQuotaExpiration;
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = cacheExpiration,
                    Priority = CacheItemPriority.High
                };

                _memoryCache.Set(key, 0L, cacheOptions);
                _logger.LogDebug("重置配额计数器: {Key}", key);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重置配额计数器失败: {Key}", key);
                return Task.CompletedTask;
            }
        }

        /// <summary>
        /// 生成配额缓存键
        /// </summary>
        /// <param name="routeId">路由ID</param>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="period">时间周期</param>
        /// <returns>缓存键</returns>
        public static string GenerateQuotaKey(int routeId, string ipAddress, string period = "hourly")
        {
            return $"quota:{routeId}:{ipAddress}:{period}";
        }

        /// <summary>
        /// 生成配额配置缓存键
        /// </summary>
        /// <param name="routeId">路由ID</param>
        /// <returns>配置缓存键</returns>
        public static string GenerateQuotaConfigKey(int routeId)
        {
            return $"quota_config:{routeId}";
        }

        /// <summary>
        /// 批量检查配额状态
        /// </summary>
        /// <param name="keys">配额键集合</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>配额状态字典</returns>
        public async Task<Dictionary<string, long>> BatchGetCountersAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<string, long>();
            
            try
            {
                foreach (var key in keys)
                {
                    var value = await GetCounterAsync(key, cancellationToken);
                    result[key] = value;
                }

                _logger.LogDebug("批量获取配额计数器完成，键数量: {KeyCount}", keys.Count());
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量获取配额计数器失败");
                return result;
            }
        }

        /// <summary>
        /// 清理过期的配额缓存
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>操作任务</returns>
        public Task CleanupExpiredQuotasAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // 内存缓存会自动清理过期项，这里主要用于日志记录
                _logger.LogInformation("配额缓存清理操作完成");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理过期配额缓存失败");
                return Task.CompletedTask;
            }
        }
    }
}