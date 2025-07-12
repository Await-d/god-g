using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Analytics;
using GodApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 频率限制仓储实现
/// </summary>
public class RateLimitRepository : IRateLimitRepository
{
    private readonly GodApiDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly ILogger<RateLimitRepository> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <param name="cache">内存缓存</param>
    /// <param name="logger">日志记录器</param>
    public RateLimitRepository(GodApiDbContext context, IMemoryCache cache, ILogger<RateLimitRepository> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    #region IRateLimitRepository 特定方法

    /// <summary>
    /// 获取频率限制规则
    /// </summary>
    public async Task<RateLimitRule> GetRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        return await _context.RateLimitRules.FirstOrDefaultAsync(r => r.Id == ruleId, cancellationToken);
    }

    /// <summary>
    /// 获取所有频率限制规则
    /// </summary>
    public async Task<List<RateLimitRule>> GetAllRulesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.RateLimitRules.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 添加频率限制规则
    /// </summary>
    public async Task<RateLimitRule> AddRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default)
    {
        _context.RateLimitRules.Add(rule);
        await _context.SaveChangesAsync(cancellationToken);
        return rule;
    }

    /// <summary>
    /// 更新频率限制规则
    /// </summary>
    public async Task<RateLimitRule> UpdateRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default)
    {
        _context.RateLimitRules.Update(rule);
        await _context.SaveChangesAsync(cancellationToken);
        return rule;
    }

    /// <summary>
    /// 删除频率限制规则
    /// </summary>
    public async Task<bool> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        var rule = await GetRuleAsync(ruleId, cancellationToken);
        if (rule != null)
        {
            _context.RateLimitRules.Remove(rule);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        return false;
    }

    /// <summary>
    /// 获取计数器重置时间
    /// </summary>
    public async Task<TimeSpan> GetCounterResetTimeAsync(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, CancellationToken cancellationToken = default)
    {
        var rule = await GetRuleAsync(ruleId, cancellationToken);
        if (rule == null)
            return TimeSpan.Zero;

        return rule.PolicyType switch
        {
            RateLimitPolicyType.FixedWindow => GetFixedWindowResetTime(ruleId, ipAddress, apiTokenId, requestPath, rule.GetTimeWindowInSeconds()),
            RateLimitPolicyType.SlidingWindow => TimeSpan.FromSeconds(rule.GetTimeWindowInSeconds()), // 滑动窗口始终为完整窗口时间
            RateLimitPolicyType.TokenBucket => GetTokenBucketResetTime(ruleId, ipAddress, apiTokenId, requestPath, rule.MaxRequests, rule.GetTimeWindowInSeconds()),
            _ => TimeSpan.FromSeconds(rule.GetTimeWindowInSeconds())
        };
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
                
                _cache.Remove(counterKey);
                _cache.Remove(slidingKey);
                _cache.Remove(bucketKey);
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
    /// 添加频率限制违规记录
    /// </summary>
    public async Task<RateLimitViolation> AddViolationAsync(RateLimitViolation violation, CancellationToken cancellationToken = default)
    {
        return await LogViolationAsync(violation, cancellationToken);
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
    /// 获取活跃的频率限制规则
    /// </summary>
    public async Task<List<RateLimitRule>> GetActiveRulesAsync(string endpoint = null, string method = null, CancellationToken cancellationToken = default)
    {
        var query = _context.RateLimitRules.Where(r => r.IsEnabled);
        
        if (!string.IsNullOrEmpty(endpoint))
        {
            query = query.Where(r => r.PathPattern == endpoint || r.PathPattern == "*");
        }
        
        if (!string.IsNullOrEmpty(method))
        {
            query = query.Where(r => r.HttpMethod == method || r.HttpMethod == "*");
        }
        
        return await query.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 记录频率限制违规
    /// </summary>
    public async Task<RateLimitViolation> LogViolationAsync(RateLimitViolation violation, CancellationToken cancellationToken = default)
    {
        _context.RateLimitViolations.Add(violation);
        await _context.SaveChangesAsync(cancellationToken);
        return violation;
    }

    /// <summary>
    /// 获取违规记录
    /// </summary>
    public async Task<List<RateLimitViolation>> GetViolationsAsync(string ipAddress = null, Guid? ruleId = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken cancellationToken = default)
    {
        var query = _context.RateLimitViolations.AsQueryable();
        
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
        
        return await query.OrderByDescending(v => v.ViolationTime).ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 清理过期的违规记录
    /// </summary>
    public async Task CleanupExpiredViolationsAsync(DateTime cutoffTime, CancellationToken cancellationToken = default)
    {
        var expiredViolations = await _context.RateLimitViolations
            .Where(v => v.ViolationTime < cutoffTime)
            .ToListAsync(cancellationToken);
            
        if (expiredViolations.Any())
        {
            _context.RateLimitViolations.RemoveRange(expiredViolations);
            await _context.SaveChangesAsync(cancellationToken);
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
    /// 重置请求计数器
    /// </summary>
    public Task ResetRequestCounterAsync(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, CancellationToken cancellationToken = default)
    {
        var counterKey = GetCounterKey(ruleId, ipAddress, apiTokenId, requestPath);
        _cache.Remove(counterKey);
        return Task.CompletedTask;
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
    /// 获取计数器值
    /// </summary>
    private int GetCounterValue(string counterKey)
    {
        return _cache.Get<int?>(counterKey) ?? 0;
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
        
        _cache.Set(counterKey, currentCount, options);
        
        // 设置重置时间（只在第一次设置时写入）
        if (!_cache.TryGetValue(resetTimeKey, out _))
        {
            _cache.Set(resetTimeKey, DateTime.UtcNow.AddSeconds(expirySeconds), options);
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
        var timestamps = _cache.Get<List<DateTime>>(timestampsKey) ?? new List<DateTime>();
        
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
        
        _cache.Set(timestampsKey, timestamps, options);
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
        var bucketState = _cache.Get<TokenBucketState>(bucketKey) ?? new TokenBucketState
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
        
        _cache.Set(bucketKey, bucketState, options);
        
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

        var timestamps = _cache.Get<List<DateTime>>(timestampsKey) ?? new List<DateTime>();
        return timestamps.Count(t => t > windowStart);
    }

    /// <summary>
    /// 获取令牌桶计数器值
    /// </summary>
    private int GetTokenBucketCounter(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath, int maxTokens, int refillIntervalSeconds)
    {
        var bucketKey = GetTokenBucketKey(ruleId, ipAddress, apiTokenId, requestPath);
        var now = DateTime.UtcNow;
        
        var bucketState = _cache.Get<TokenBucketState>(bucketKey) ?? new TokenBucketState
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
        
        if (_cache.TryGetValue(resetTimeKey, out DateTime resetTime))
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
        var bucketState = _cache.Get<TokenBucketState>(bucketKey);
        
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

    IQueryable<RateLimitRule> IRepository<RateLimitRule>.Query() => _context.RateLimitRules;

    async Task<RateLimitRule> IRepository<RateLimitRule>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _context.RateLimitRules.FindAsync(new object[] { id }, cancellationToken);

    async Task<RateLimitRule> IRepository<RateLimitRule>.FirstOrDefaultAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitRules.FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<RateLimitRule>> IRepository<RateLimitRule>.GetAllAsync(CancellationToken cancellationToken)
        => await _context.RateLimitRules.ToListAsync(cancellationToken);

    async Task<List<RateLimitRule>> IRepository<RateLimitRule>.FindAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitRules.Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<RateLimitRule>.AddAsync(RateLimitRule entity, CancellationToken cancellationToken)
    {
        await _context.RateLimitRules.AddAsync(entity, cancellationToken);
    }

    async Task IRepository<RateLimitRule>.AddRangeAsync(IEnumerable<RateLimitRule> entities, CancellationToken cancellationToken)
        => await _context.RateLimitRules.AddRangeAsync(entities, cancellationToken);

    void IRepository<RateLimitRule>.Update(RateLimitRule entity)
        => _context.RateLimitRules.Update(entity);

    void IRepository<RateLimitRule>.Remove(RateLimitRule entity)
        => _context.RateLimitRules.Remove(entity);

    void IRepository<RateLimitRule>.RemoveRange(IEnumerable<RateLimitRule> entities)
        => _context.RateLimitRules.RemoveRange(entities);

    async Task<bool> IRepository<RateLimitRule>.ExistsAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitRules.AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<RateLimitRule>.CountAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitRules.CountAsync(predicate, cancellationToken);

    #endregion

    #region IRepository<RateLimitViolation> 实现

    IQueryable<RateLimitViolation> IRepository<RateLimitViolation>.Query() => _context.RateLimitViolations;

    async Task<RateLimitViolation> IRepository<RateLimitViolation>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _context.RateLimitViolations.FindAsync(new object[] { id }, cancellationToken);

    async Task<RateLimitViolation> IRepository<RateLimitViolation>.FirstOrDefaultAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitViolations.FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<RateLimitViolation>> IRepository<RateLimitViolation>.GetAllAsync(CancellationToken cancellationToken)
        => await _context.RateLimitViolations.ToListAsync(cancellationToken);

    async Task<List<RateLimitViolation>> IRepository<RateLimitViolation>.FindAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitViolations.Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<RateLimitViolation>.AddAsync(RateLimitViolation entity, CancellationToken cancellationToken)
    {
        await _context.RateLimitViolations.AddAsync(entity, cancellationToken);
    }

    async Task IRepository<RateLimitViolation>.AddRangeAsync(IEnumerable<RateLimitViolation> entities, CancellationToken cancellationToken)
        => await _context.RateLimitViolations.AddRangeAsync(entities, cancellationToken);

    void IRepository<RateLimitViolation>.Update(RateLimitViolation entity)
        => _context.RateLimitViolations.Update(entity);

    void IRepository<RateLimitViolation>.Remove(RateLimitViolation entity)
        => _context.RateLimitViolations.Remove(entity);

    void IRepository<RateLimitViolation>.RemoveRange(IEnumerable<RateLimitViolation> entities)
        => _context.RateLimitViolations.RemoveRange(entities);

    async Task<bool> IRepository<RateLimitViolation>.ExistsAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitViolations.AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<RateLimitViolation>.CountAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
        => await _context.RateLimitViolations.CountAsync(predicate, cancellationToken);

    #endregion
}