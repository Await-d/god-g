using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Analytics;
using GodApi.Domain.Services.Cache;
using GodApi.Infrastructure.Data;
using GodApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 频率限制仓储实现 - 继承RepositoryBase并实现高性能缓存
/// </summary>
public class RateLimitRepository : RepositoryBase<RateLimitRule>, IRateLimitRepository
{
    private readonly IMemoryCache _memoryCache;
    private readonly ICacheService _cacheService;
    private readonly ILogger<RateLimitRepository> _logger;
    
    private const string RulesCacheKey = "RateLimitRules:All";
    private const string CounterCachePrefix = "RateLimit:Counter:";
    private const string ResetTimeCachePrefix = "RateLimit:ResetTime:";
    private static readonly TimeSpan DefaultCacheExpiration = TimeSpan.FromMinutes(15);

    /// <summary>
    /// 构造函数 - 继承RepositoryBase模式并集成缓存服务
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <param name="memoryCache">内存缓存（用于高频计数器操作）</param>
    /// <param name="cacheService">缓存服务（用于规则缓存）</param>
    /// <param name="logger">日志记录器</param>
    public RateLimitRepository(
        GodApiDbContext context, 
        IMemoryCache memoryCache,
        ICacheService cacheService, 
        ILogger<RateLimitRepository> logger)
        : base(context)
    {
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region IRateLimitRepository 特定方法

    /// <summary>
    /// 获取频率限制规则 - 优化缓存策略和错误处理
    /// </summary>
    public async Task<RateLimitRule> GetRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取频率限制规则 {RuleId}", ruleId);
            
            // 先尝试从缓存获取规则列表，然后在内存中查找
            var cachedRules = await _cacheService.GetAsync<List<RateLimitRule>>(RulesCacheKey, cancellationToken);
            if (cachedRules != null && cachedRules.Any())
            {
                var cachedRule = cachedRules.FirstOrDefault(r => r.Id == ruleId);
                if (cachedRule != null)
                {
                    _logger.LogDebug("从缓存获取到频率限制规则 {RuleId}", ruleId);
                    return cachedRule;
                }
            }

            // 缓存未命中，从数据库查询
            var rule = await DbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == ruleId, cancellationToken);
                
            if (rule != null)
            {
                _logger.LogDebug("从数据库获取到频率限制规则 {RuleId}", ruleId);
            }
            else
            {
                _logger.LogWarning("频率限制规则不存在 {RuleId}", ruleId);
            }
                
            return rule;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取频率限制规则失败 {RuleId}", ruleId);
            throw;
        }
    }

    /// <summary>
    /// 获取所有频率限制规则 - 实现智能缓存策略优化查询性能
    /// </summary>
    public async Task<List<RateLimitRule>> GetAllRulesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // 尝试从缓存获取
            var cachedRules = await _cacheService.GetAsync<List<RateLimitRule>>(RulesCacheKey, cancellationToken);
            if (cachedRules != null && cachedRules.Any())
            {
                _logger.LogDebug("从缓存获取到 {Count} 条频率限制规则", cachedRules.Count);
                return cachedRules.Where(r => r.IsEnabled).OrderBy(r => r.Priority).ThenBy(r => r.CreatedAt).ToList();
            }

            _logger.LogDebug("缓存未命中，从数据库查询频率限制规则");
            
            // 从数据库查询所有启用的规则，按优先级排序
            var rules = await DbSet
                .AsNoTracking()
                .Where(r => r.IsEnabled)
                .OrderBy(r => r.Priority)
                .ThenBy(r => r.CreatedAt)
                .ToListAsync(cancellationToken);

            // 缓存结果以提高后续查询性能
            if (rules.Any())
            {
                await _cacheService.SetAsync(RulesCacheKey, rules, DefaultCacheExpiration, cancellationToken);
                _logger.LogDebug("已缓存 {Count} 条频率限制规则", rules.Count);
            }

            return rules;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有频率限制规则失败");
            throw;
        }
    }

    /// <summary>
    /// 添加频率限制规则 - 确保缓存一致性
    /// </summary>
    public async Task<RateLimitRule> AddRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("添加频率限制规则 {RuleName}", rule.Name);
            
            await DbSet.AddAsync(rule, cancellationToken);
            await DbContext.SaveChangesAsync(cancellationToken);

            // 清除缓存以确保一致性
            await _cacheService.RemoveAsync(RulesCacheKey, cancellationToken);
            
            _logger.LogInformation("成功添加频率限制规则 {RuleName} (ID: {RuleId})", rule.Name, rule.Id);
            return rule;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加频率限制规则失败 {RuleName}", rule.Name);
            throw;
        }
    }

    /// <summary>
    /// 更新频率限制规则 - 确保缓存一致性
    /// </summary>
    public async Task<RateLimitRule> UpdateRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("更新频率限制规则 {RuleName} (ID: {RuleId})", rule.Name, rule.Id);
            
            DbContext.Entry(rule).State = EntityState.Modified;
            await DbContext.SaveChangesAsync(cancellationToken);

            // 清除缓存以确保一致性
            await _cacheService.RemoveAsync(RulesCacheKey, cancellationToken);
            
            _logger.LogInformation("成功更新频率限制规则 {RuleName} (ID: {RuleId})", rule.Name, rule.Id);
            return rule;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新频率限制规则失败 {RuleName} (ID: {RuleId})", rule.Name, rule.Id);
            throw;
        }
    }

    /// <summary>
    /// 删除频率限制规则 - 确保缓存一致性
    /// </summary>
    public async Task<bool> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("删除频率限制规则 {RuleId}", ruleId);
            
            var rule = await GetRuleAsync(ruleId, cancellationToken);
            if (rule == null)
            {
                _logger.LogWarning("要删除的频率限制规则不存在 {RuleId}", ruleId);
                return false;
            }

            DbSet.Remove(rule);
            var affected = await DbContext.SaveChangesAsync(cancellationToken);

            if (affected > 0)
            {
                // 清除缓存以确保一致性
                await _cacheService.RemoveAsync(RulesCacheKey, cancellationToken);
                _logger.LogInformation("成功删除频率限制规则 {RuleId}", ruleId);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除频率限制规则失败 {RuleId}", ruleId);
            throw;
        }
    }

    /// <summary>
    /// 获取计数器重置时间
    /// </summary>
    public async Task<TimeSpan> GetCounterResetTimeAsync(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, CancellationToken cancellationToken = default)
    {
        try
        {
            var rule = await GetRuleAsync(ruleId, cancellationToken);
            if (rule == null)
            {
                _logger.LogWarning("无法获取规则 {RuleId} 的重置时间，规则不存在", ruleId);
                return TimeSpan.Zero;
            }

            return rule.PolicyType switch
            {
                RateLimitPolicyType.FixedWindow => GetFixedWindowResetTime(ruleId, ipAddress, apiTokenId, requestPath, rule.GetTimeWindowInSeconds()),
                RateLimitPolicyType.SlidingWindow => TimeSpan.FromSeconds(rule.GetTimeWindowInSeconds()), // 滑动窗口始终为完整窗口时间
                RateLimitPolicyType.TokenBucket => GetTokenBucketResetTime(ruleId, ipAddress, apiTokenId, requestPath, rule.MaxRequests, rule.GetTimeWindowInSeconds()),
                _ => TimeSpan.FromSeconds(rule.GetTimeWindowInSeconds())
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取计数器重置时间失败 RuleId: {RuleId}, IP: {IpAddress}", ruleId, ipAddress);
            return TimeSpan.Zero;
        }
    }

    /// <summary>
    /// 重置客户端计数器
    /// </summary>
    public async Task<bool> ResetClientCountersAsync(string ipAddress, Guid? apiTokenId, CancellationToken cancellationToken = default)
    {
        try
        {
            var tokenPart = apiTokenId?.ToString() ?? "anonymous";
            var keysToRemove = new List<object>();
            
            // 由于IMemoryCache不支持模式匹配，我们需要通过反射或其他方式来清理缓存
            // 这里使用一个简化的方法：通过获取所有活动规则来构建可能的缓存键
            var activeRules = await GetAllRulesAsync(cancellationToken);
            
            foreach (var rule in activeRules)
            {
                // 清理固定窗口和令牌桶缓存
                var counterKey = GetCounterKey(rule.Id, ipAddress, apiTokenId, "*");
                var slidingKey = GetSlidingWindowKey(rule.Id, ipAddress, apiTokenId, "*");
                var bucketKey = GetTokenBucketKey(rule.Id, ipAddress, apiTokenId, "*");
                
                _memoryCache.Remove(counterKey);
                _memoryCache.Remove(slidingKey);
                _memoryCache.Remove(bucketKey);
            }
            
            _logger.LogInformation("Reset rate limit counters for IP: {IpAddress}, TokenId: {TokenId}", 
                ipAddress, apiTokenId);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reset client counters for IP: {IpAddress}, TokenId: {TokenId}", 
                ipAddress, apiTokenId);
            return false;
        }
    }

    /// <summary>
    /// 添加频率限制违规记录 - 增强错误处理和日志记录
    /// </summary>
    public async Task<RateLimitViolation> AddViolationAsync(RateLimitViolation violation, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("添加频率限制违规记录 IP: {IpAddress}, Path: {Path}", 
                violation.IpAddress, violation.RequestPath);

            await DbContext.RateLimitViolations.AddAsync(violation, cancellationToken);
            await DbContext.SaveChangesAsync(cancellationToken);

            _logger.LogWarning("记录频率限制违规 - IP: {IpAddress}, Path: {Path}, Count: {Count}/{Limit}",
                violation.IpAddress, violation.RequestPath, violation.CurrentCount, violation.LimitCount);

            return violation;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加频率限制违规记录失败 IP: {IpAddress}", violation.IpAddress);
            throw;
        }
    }

    /// <summary>
    /// 获取频率限制违规记录
    /// </summary>
    public async Task<List<RateLimitViolation>> GetViolationsAsync(DateTime startTime, DateTime endTime, string ipAddress = null, Guid? apiTokenId = null, string pathPattern = null, CancellationToken cancellationToken = default)
    {
        return await GetViolationsAsync(ipAddress, null, startTime, endTime, cancellationToken);
    }

    /// <summary>
    /// 检查IP地址是否在黑名单中
    /// </summary>
    public Task<bool> IsIpBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("IsIpBlacklistedAsync called on RateLimitRepository. " +
                          "This should be handled by IpAccessControlService instead for IP: {IpAddress}", ipAddress);
        
        // IP黑名单功能应该由IpAccessControlService处理，这里返回false
        return Task.FromResult(false);
    }

    /// <summary>
    /// 将IP地址添加到黑名单
    /// </summary>
    public Task<bool> BlacklistIpAsync(string ipAddress, string reason = null, DateTime? expirationTime = null, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("BlacklistIpAsync called on RateLimitRepository. " +
                          "This should be handled by IpAccessControlService instead for IP: {IpAddress}", ipAddress);
        
        // IP黑名单功能应该由IpAccessControlService处理
        return Task.FromResult(false);
    }

    /// <summary>
    /// 从黑名单中移除IP地址
    /// </summary>
    public Task<bool> RemoveIpFromBlacklistAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("RemoveIpFromBlacklistAsync called on RateLimitRepository. " +
                          "This should be handled by IpAccessControlService instead for IP: {IpAddress}", ipAddress);
        
        // IP黑名单功能应该由IpAccessControlService处理
        return Task.FromResult(false);
    }

    /// <summary>
    /// 获取活跃的频率限制规则 - 优化查询性能
    /// </summary>
    public async Task<List<RateLimitRule>> GetActiveRulesAsync(string endpoint = null, string method = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取活跃的频率限制规则 Endpoint: {Endpoint}, Method: {Method}", endpoint, method);
            
            var query = DbSet.AsNoTracking().Where(r => r.IsEnabled);
            
            if (!string.IsNullOrEmpty(endpoint))
            {
                query = query.Where(r => r.PathPattern == endpoint || r.PathPattern == "*");
            }
            
            if (!string.IsNullOrEmpty(method))
            {
                query = query.Where(r => r.HttpMethod == method || r.HttpMethod == "*");
            }
            
            var rules = await query
                .OrderBy(r => r.Priority)
                .ThenBy(r => r.CreatedAt)
                .ToListAsync(cancellationToken);
                
            _logger.LogDebug("找到 {Count} 条匹配的活跃规则", rules.Count);
            return rules;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取活跃的频率限制规则失败 Endpoint: {Endpoint}, Method: {Method}", endpoint, method);
            throw;
        }
    }

    /// <summary>
    /// 记录频率限制违规 - 增强的违规记录方法
    /// </summary>
    public async Task<RateLimitViolation> LogViolationAsync(RateLimitViolation violation, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("记录频率限制违规 IP: {IpAddress}, Path: {Path}", violation.IpAddress, violation.RequestPath);
            
            DbContext.RateLimitViolations.Add(violation);
            await DbContext.SaveChangesAsync(cancellationToken);
            
            _logger.LogWarning("频率限制违规已记录 - IP: {IpAddress}, Rule: {RuleId}, Path: {Path}", 
                violation.IpAddress, violation.RateLimitRuleId, violation.RequestPath);
                
            return violation;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "记录频率限制违规失败 IP: {IpAddress}", violation.IpAddress);
            throw;
        }
    }

    /// <summary>
    /// 获取违规记录 - 增强查询性能和参数验证
    /// </summary>
    public async Task<List<RateLimitViolation>> GetViolationsAsync(string ipAddress = null, Guid? ruleId = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("查询频率限制违规记录 IP: {IpAddress}, RuleId: {RuleId}, StartTime: {StartTime}, EndTime: {EndTime}", 
                ipAddress, ruleId, startTime, endTime);

            var query = DbContext.RateLimitViolations.AsNoTracking();
            
            if (!string.IsNullOrEmpty(ipAddress))
            {
                query = query.Where(v => v.IpAddress == ipAddress);
            }
            
            if (ruleId.HasValue)
            {
                query = query.Where(v => v.RateLimitRuleId == ruleId.Value);
            }
            
            if (startTime.HasValue)
            {
                query = query.Where(v => v.ViolationTime >= startTime.Value);
            }
            
            if (endTime.HasValue)
            {
                query = query.Where(v => v.ViolationTime <= endTime.Value);
            }
            
            var violations = await query
                .OrderByDescending(v => v.ViolationTime)
                .Take(1000) // 限制结果数量以防止性能问题
                .ToListAsync(cancellationToken);
                
            _logger.LogDebug("找到 {Count} 条违规记录", violations.Count);
            return violations;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取频率限制违规记录失败");
            throw;
        }
    }

    /// <summary>
    /// 清理过期的违规记录 - 批量清理优化性能
    /// </summary>
    public async Task CleanupExpiredViolationsAsync(DateTime cutoffTime, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("清理过期的违规记录，截止时间: {CutoffTime}", cutoffTime);
            
            var expiredViolations = await DbContext.RateLimitViolations
                .Where(v => v.ViolationTime < cutoffTime)
                .ToListAsync(cancellationToken);
                
            if (expiredViolations.Any())
            {
                _logger.LogInformation("清理 {Count} 条过期违规记录", expiredViolations.Count);
                
                DbContext.RateLimitViolations.RemoveRange(expiredViolations);
                await DbContext.SaveChangesAsync(cancellationToken);
                
                _logger.LogInformation("成功清理 {Count} 条过期违规记录", expiredViolations.Count);
            }
            else
            {
                _logger.LogDebug("未找到过期的违规记录");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期违规记录失败，截止时间: {CutoffTime}", cutoffTime);
            throw;
        }
    }

    /// <summary>
    /// 递增请求计数器
    /// </summary>
    public async Task<int> IncrementRequestCounterAsync(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int expirySeconds, CancellationToken cancellationToken = default)
    {
        // 首先获取规则以确定策略类型
        var rule = await GetRuleAsync(ruleId, cancellationToken);
        if (rule == null)
            return 0;

        return rule.PolicyType switch
        {
            RateLimitPolicyType.FixedWindow => await IncrementFixedWindowCounter(ruleId, ipAddress, apiTokenId, requestPath, expirySeconds),
            RateLimitPolicyType.SlidingWindow => await IncrementSlidingWindowCounter(ruleId, ipAddress, apiTokenId, requestPath, expirySeconds),
            RateLimitPolicyType.TokenBucket => await IncrementTokenBucketCounter(ruleId, ipAddress, apiTokenId, requestPath, rule.MaxRequests, expirySeconds),
            _ => await IncrementFixedWindowCounter(ruleId, ipAddress, apiTokenId, requestPath, expirySeconds)
        };
    }

    /// <summary>
    /// 获取请求计数器值
    /// </summary>
    public async Task<int> GetRequestCounterAsync(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, CancellationToken cancellationToken = default)
    {
        // 首先获取规则以确定策略类型
        var rule = await GetRuleAsync(ruleId, cancellationToken);
        if (rule == null)
            return 0;

        return rule.PolicyType switch
        {
            RateLimitPolicyType.FixedWindow => GetFixedWindowCounter(ruleId, ipAddress, apiTokenId, requestPath),
            RateLimitPolicyType.SlidingWindow => GetSlidingWindowCounter(ruleId, ipAddress, apiTokenId, requestPath, rule.GetTimeWindowInSeconds()),
            RateLimitPolicyType.TokenBucket => GetTokenBucketCounter(ruleId, ipAddress, apiTokenId, requestPath, rule.MaxRequests, rule.GetTimeWindowInSeconds()),
            _ => GetFixedWindowCounter(ruleId, ipAddress, apiTokenId, requestPath)
        };
    }

    /// <summary>
    /// 重置请求计数器 - 清理内存缓存
    /// </summary>
    public Task ResetRequestCounterAsync(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, CancellationToken cancellationToken = default)
    {
        try
        {
            var counterKey = GetCounterKey(ruleId, ipAddress, apiTokenId, requestPath);
            _memoryCache.Remove(counterKey);
            
            _logger.LogDebug("重置请求计数器 {CounterKey}", counterKey);
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重置请求计数器失败 RuleId: {RuleId}, IP: {IpAddress}", ruleId, ipAddress);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// 获取计数器缓存键
    /// </summary>
    private string GetCounterKey(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath)
    {
        var tokenPart = apiTokenId?.ToString() ?? "anonymous";
        return $"rate_limit:{ruleId}:{ipAddress}:{tokenPart}:{requestPath}";
    }

    /// <summary>
    /// 获取计数器值 - 使用内存缓存优化性能
    /// </summary>
    private int GetCounterValue(string counterKey)
    {
        try
        {
            return _memoryCache.Get<int?>(counterKey) ?? 0;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "获取计数器值失败，使用默认值 Key: {CounterKey}", counterKey);
            return 0;
        }
    }

    #region 策略具体实现

    /// <summary>
    /// 固定窗口计数器递增
    /// </summary>
    private Task<int> IncrementFixedWindowCounter(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int expirySeconds)
    {
        var counterKey = GetCounterKey(ruleId, ipAddress, apiTokenId, requestPath);
        var resetTimeKey = $"{counterKey}_reset";
        var currentCount = GetCounterValue(counterKey);
        currentCount++;
        
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(expirySeconds),
            SlidingExpiration = null,
            Priority = CacheItemPriority.Normal
        };
        
        _memoryCache.Set(counterKey, currentCount, options);
        
        // 设置重置时间（只在第一次设置时写入）
        if (!_memoryCache.TryGetValue(resetTimeKey, out _))
        {
            _memoryCache.Set(resetTimeKey, DateTime.UtcNow.AddSeconds(expirySeconds), options);
        }
        
        return Task.FromResult(currentCount);
    }

    /// <summary>
    /// 滑动窗口计数器递增
    /// </summary>
    private Task<int> IncrementSlidingWindowCounter(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int windowSeconds)
    {
        var timestampsKey = GetSlidingWindowKey(ruleId, ipAddress, apiTokenId, requestPath);
        var now = DateTime.UtcNow;
        var windowStart = now.AddSeconds(-windowSeconds);

        // 获取现有时间戳列表
        var timestamps = _memoryCache.Get<List<DateTime>>(timestampsKey) ?? new List<DateTime>();
        
        // 移除过期的时间戳
        timestamps = timestamps.Where(t => t > windowStart).ToList();
        
        // 添加当前时间戳
        timestamps.Add(now);
        
        // 更新缓存
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(windowSeconds + 60), // 额外60秒防止数据丢失
            Priority = CacheItemPriority.Normal
        };
        
        _memoryCache.Set(timestampsKey, timestamps, options);
        return Task.FromResult(timestamps.Count);
    }

    /// <summary>
    /// 令牌桶计数器递增
    /// </summary>
    private Task<int> IncrementTokenBucketCounter(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int maxTokens, int refillIntervalSeconds)
    {
        var bucketKey = GetTokenBucketKey(ruleId, ipAddress, apiTokenId, requestPath);
        var now = DateTime.UtcNow;
        
        // 获取或创建令牌桶状态
        var bucketState = _memoryCache.Get<TokenBucketState>(bucketKey) ?? new TokenBucketState
        {
            Tokens = maxTokens,
            LastRefill = now,
            MaxTokens = maxTokens,
            RefillRate = (double)maxTokens / refillIntervalSeconds // 每秒补充的令牌数
        };
        
        // 计算需要补充的令牌
        var elapsed = (now - bucketState.LastRefill).TotalSeconds;
        var tokensToAdd = Math.Floor(elapsed * bucketState.RefillRate);
        
        if (tokensToAdd > 0)
        {
            bucketState.Tokens = Math.Min(bucketState.MaxTokens, bucketState.Tokens + (int)tokensToAdd);
            bucketState.LastRefill = now;
        }
        
        // 尝试消费一个令牌
        if (bucketState.Tokens > 0)
        {
            bucketState.Tokens--;
        }
        
        // 更新缓存
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(refillIntervalSeconds * 2),
            Priority = CacheItemPriority.Normal
        };
        
        _memoryCache.Set(bucketKey, bucketState, options);
        
        // 返回当前使用的令牌数（用于限流判断）
        return Task.FromResult(maxTokens - bucketState.Tokens);
    }

    /// <summary>
    /// 获取固定窗口计数器值
    /// </summary>
    private int GetFixedWindowCounter(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath)
    {
        var counterKey = GetCounterKey(ruleId, ipAddress, apiTokenId, requestPath);
        return GetCounterValue(counterKey);
    }

    /// <summary>
    /// 获取滑动窗口计数器值
    /// </summary>
    private int GetSlidingWindowCounter(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int windowSeconds)
    {
        var timestampsKey = GetSlidingWindowKey(ruleId, ipAddress, apiTokenId, requestPath);
        var now = DateTime.UtcNow;
        var windowStart = now.AddSeconds(-windowSeconds);

        var timestamps = _memoryCache.Get<List<DateTime>>(timestampsKey) ?? new List<DateTime>();
        return timestamps.Count(t => t > windowStart);
    }

    /// <summary>
    /// 获取令牌桶计数器值
    /// </summary>
    private int GetTokenBucketCounter(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int maxTokens, int refillIntervalSeconds)
    {
        var bucketKey = GetTokenBucketKey(ruleId, ipAddress, apiTokenId, requestPath);
        var now = DateTime.UtcNow;
        
        var bucketState = _memoryCache.Get<TokenBucketState>(bucketKey) ?? new TokenBucketState
        {
            Tokens = maxTokens,
            LastRefill = now,
            MaxTokens = maxTokens,
            RefillRate = (double)maxTokens / refillIntervalSeconds
        };
        
        // 计算当前可用令牌数
        var elapsed = (now - bucketState.LastRefill).TotalSeconds;
        var tokensToAdd = Math.Floor(elapsed * bucketState.RefillRate);
        
        if (tokensToAdd > 0)
        {
            bucketState.Tokens = Math.Min(bucketState.MaxTokens, bucketState.Tokens + (int)tokensToAdd);
        }
        
        // 返回已使用的令牌数
        return maxTokens - bucketState.Tokens;
    }

    /// <summary>
    /// 获取滑动窗口缓存键
    /// </summary>
    private string GetSlidingWindowKey(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath)
    {
        var tokenPart = apiTokenId?.ToString() ?? "anonymous";
        return $"sliding_window:{ruleId}:{ipAddress}:{tokenPart}:{requestPath}";
    }

    /// <summary>
    /// 获取令牌桶缓存键
    /// </summary>
    private string GetTokenBucketKey(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath)
    {
        var tokenPart = apiTokenId?.ToString() ?? "anonymous";
        return $"token_bucket:{ruleId}:{ipAddress}:{tokenPart}:{requestPath}";
    }

    /// <summary>
    /// 获取固定窗口重置时间
    /// </summary>
    private TimeSpan GetFixedWindowResetTime(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int windowSeconds)
    {
        var counterKey = GetCounterKey(ruleId, ipAddress, apiTokenId, requestPath);
        var resetTimeKey = $"{counterKey}_reset";
        
        if (_memoryCache.TryGetValue(resetTimeKey, out DateTime resetTime))
        {
            var remaining = resetTime - DateTime.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }
        
        return TimeSpan.FromSeconds(windowSeconds);
    }

    /// <summary>
    /// 获取令牌桶重置时间
    /// </summary>
    private TimeSpan GetTokenBucketResetTime(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int maxTokens, int refillIntervalSeconds)
    {
        var bucketKey = GetTokenBucketKey(ruleId, ipAddress, apiTokenId, requestPath);
        var bucketState = _memoryCache.Get<TokenBucketState>(bucketKey);
        
        if (bucketState == null || bucketState.Tokens >= maxTokens)
        {
            return TimeSpan.Zero; // 令牌桶已满，无需等待
        }
        
        // 计算下一个令牌的等待时间
        var timePerToken = (double)refillIntervalSeconds / maxTokens;
        return TimeSpan.FromSeconds(timePerToken);
    }

    #endregion

    /// <summary>
    /// 令牌桶状态
    /// </summary>
    private class TokenBucketState
    {
        public int Tokens { get; set; }
        public DateTime LastRefill { get; set; }
        public int MaxTokens { get; set; }
        public double RefillRate { get; set; }
    }

    #endregion

    #region IRepository<RateLimitRule> 实现

    IQueryable<RateLimitRule> IRepository<RateLimitRule>.Query() => DbContext.RateLimitRules;

    async Task<RateLimitRule> IRepository<RateLimitRule>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await DbContext.RateLimitRules.FindAsync(new object[] { id }, cancellationToken);

    async Task<RateLimitRule> IRepository<RateLimitRule>.FirstOrDefaultAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitRules.FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<RateLimitRule>> IRepository<RateLimitRule>.GetAllAsync(CancellationToken cancellationToken)
        => await DbContext.RateLimitRules.ToListAsync(cancellationToken);

    async Task<List<RateLimitRule>> IRepository<RateLimitRule>.FindAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitRules.Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<RateLimitRule>.AddAsync(RateLimitRule entity, CancellationToken cancellationToken)
    {
        await DbContext.RateLimitRules.AddAsync(entity, cancellationToken);
    }

    async Task IRepository<RateLimitRule>.AddRangeAsync(IEnumerable<RateLimitRule> entities, CancellationToken cancellationToken)
        => await DbContext.RateLimitRules.AddRangeAsync(entities, cancellationToken);

    void IRepository<RateLimitRule>.Update(RateLimitRule entity)
        => DbContext.RateLimitRules.Update(entity);

    void IRepository<RateLimitRule>.Remove(RateLimitRule entity)
        => DbContext.RateLimitRules.Remove(entity);

    void IRepository<RateLimitRule>.RemoveRange(IEnumerable<RateLimitRule> entities)
        => DbContext.RateLimitRules.RemoveRange(entities);

    async Task<bool> IRepository<RateLimitRule>.ExistsAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitRules.AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<RateLimitRule>.CountAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitRules.CountAsync(predicate, cancellationToken);

    async Task<IQueryable<RateLimitRule>> IRepository<RateLimitRule>.GetQueryableAsync(CancellationToken cancellationToken)
        => await Task.FromResult(DbContext.RateLimitRules.AsQueryable());

    async Task IRepository<RateLimitRule>.UpdateAsync(RateLimitRule entity, CancellationToken cancellationToken)
    {
        DbContext.Entry(entity).State = EntityState.Modified;
        await DbContext.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region IRepository<RateLimitViolation> 实现

    IQueryable<RateLimitViolation> IRepository<RateLimitViolation>.Query() => DbContext.RateLimitViolations;

    async Task<RateLimitViolation> IRepository<RateLimitViolation>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await DbContext.RateLimitViolations.FindAsync(new object[] { id }, cancellationToken);

    async Task<RateLimitViolation> IRepository<RateLimitViolation>.FirstOrDefaultAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitViolations.FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<RateLimitViolation>> IRepository<RateLimitViolation>.GetAllAsync(CancellationToken cancellationToken)
        => await DbContext.RateLimitViolations.ToListAsync(cancellationToken);

    async Task<List<RateLimitViolation>> IRepository<RateLimitViolation>.FindAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitViolations.Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<RateLimitViolation>.AddAsync(RateLimitViolation entity, CancellationToken cancellationToken)
    {
        await DbContext.RateLimitViolations.AddAsync(entity, cancellationToken);
    }

    async Task IRepository<RateLimitViolation>.AddRangeAsync(IEnumerable<RateLimitViolation> entities, CancellationToken cancellationToken)
        => await DbContext.RateLimitViolations.AddRangeAsync(entities, cancellationToken);

    void IRepository<RateLimitViolation>.Update(RateLimitViolation entity)
        => DbContext.RateLimitViolations.Update(entity);

    void IRepository<RateLimitViolation>.Remove(RateLimitViolation entity)
        => DbContext.RateLimitViolations.Remove(entity);

    void IRepository<RateLimitViolation>.RemoveRange(IEnumerable<RateLimitViolation> entities)
        => DbContext.RateLimitViolations.RemoveRange(entities);

    async Task<bool> IRepository<RateLimitViolation>.ExistsAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitViolations.AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<RateLimitViolation>.CountAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.RateLimitViolations.CountAsync(predicate, cancellationToken);

    async Task<IQueryable<RateLimitViolation>> IRepository<RateLimitViolation>.GetQueryableAsync(CancellationToken cancellationToken)
        => await Task.FromResult(DbContext.RateLimitViolations.AsQueryable());

    async Task IRepository<RateLimitViolation>.UpdateAsync(RateLimitViolation entity, CancellationToken cancellationToken)
    {
        DbContext.Entry(entity).State = EntityState.Modified;
        await DbContext.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region 安全分析扩展方法

    /// <inheritdoc />
    public async Task<List<ViolationStatDto>> GetViolationStatsByTimeRangeAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var violations = await DbContext.RateLimitViolations
                .Where(v => v.ViolationTime >= startDate && v.ViolationTime <= endDate)
                .GroupBy(v => v.RateLimitRuleId)
                .Select(g => new ViolationStatDto
                {
                    ViolationType = g.FirstOrDefault().RateLimitRuleId.ToString(), // 使用RateLimitRuleId作为类型标识
                    ViolationCount = g.Count()
                })
                .ToListAsync(cancellationToken);

            return violations;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取违规统计失败");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<int> GetViolationCountAsync(
        DateTime startDate,
        DateTime endDate,
        string ipAddress = null,
        Guid? ruleId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbContext.RateLimitViolations
                .Where(v => v.ViolationTime >= startDate && v.ViolationTime <= endDate);

            if (!string.IsNullOrEmpty(ipAddress))
                query = query.Where(v => v.IpAddress == ipAddress);

            if (ruleId.HasValue)
                query = query.Where(v => v.RateLimitRuleId == ruleId.Value);

            return await query.CountAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取违规计数失败");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<List<RateLimitViolation>> GetViolationsByTimeRangeAsync(
        DateTime startDate,
        DateTime endDate,
        string ipAddress = null,
        Guid? ruleId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbContext.RateLimitViolations
                .Where(v => v.ViolationTime >= startDate && v.ViolationTime <= endDate);

            if (!string.IsNullOrEmpty(ipAddress))
                query = query.Where(v => v.IpAddress == ipAddress);

            if (ruleId.HasValue)
                query = query.Where(v => v.RateLimitRuleId == ruleId.Value);

            return await query
                .OrderByDescending(v => v.ViolationTime)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取违规记录失败");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<List<IpViolationStatDto>> GetTopViolationIpsAsync(
        DateTime startDate,
        DateTime endDate,
        int count,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var topIps = await DbContext.RateLimitViolations
                .Where(v => v.ViolationTime >= startDate && v.ViolationTime <= endDate)
                .GroupBy(v => v.IpAddress)
                .Select(g => new IpViolationStatDto
                {
                    IpAddress = g.Key,
                    ViolationCount = g.Count(),
                    LastViolation = g.Max(v => v.ViolationTime)
                })
                .OrderByDescending(s => s.ViolationCount)
                .Take(count)
                .ToListAsync(cancellationToken);

            return topIps;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取最高违规IP列表失败");
            throw;
        }
    }

    #endregion
}