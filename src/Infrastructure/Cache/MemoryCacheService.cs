using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Services.Cache;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Cache
{
    /// <summary>
    /// 内存缓存服务实现
    /// </summary>
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<MemoryCacheService> _logger;
        private static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(30);

        /// <summary>
        /// 初始化内存缓存服务
        /// </summary>
        /// <param name="memoryCache">内存缓存</param>
        /// <param name="logger">日志记录器</param>
        public MemoryCacheService(IMemoryCache memoryCache, ILogger<MemoryCacheService> logger)
        {
            _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("获取缓存: {Key}", key);
                var result = _memoryCache.TryGetValue(key, out T? value) ? value : default;
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取缓存失败: {Key}", key);
                return Task.FromResult<T?>(default);
            }
        }

        /// <inheritdoc />
        public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var cacheExpiration = expiration ?? DefaultExpiration;
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = cacheExpiration
                };

                _logger.LogDebug("设置缓存: {Key}, 过期时间: {Expiration}", key, cacheExpiration);
                _memoryCache.Set(key, value, cacheOptions);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "设置缓存失败: {Key}", key);
                return Task.CompletedTask;
            }
        }

        /// <inheritdoc />
        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogDebug("移除缓存: {Key}", key);
                _memoryCache.Remove(key);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "移除缓存失败: {Key}", key);
                return Task.CompletedTask;
            }
        }

        /// <inheritdoc />
        public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var exists = _memoryCache.TryGetValue(key, out _);
                _logger.LogDebug("检查缓存是否存在: {Key}, 结果: {Exists}", key, exists);
                return Task.FromResult(exists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查缓存是否存在失败: {Key}", key);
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
                        _logger.LogDebug("刷新缓存成功: {Key}", key);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新缓存失败: {Key}", key);
            }
        }
    }
} 