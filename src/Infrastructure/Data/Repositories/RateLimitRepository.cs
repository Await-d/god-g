using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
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
    public RateLimitRepository(
        GodApiDbContext context,
        IMemoryCache cache,
        ILogger<RateLimitRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region 频率限制规则管理

    /// <inheritdoc />
    public async Task<RateLimitRule> GetRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"rate_limit_rule_{ruleId}";
        
        if (_cache.TryGetValue(cacheKey, out RateLimitRule cachedRule))
        {
            return cachedRule;
        }

        var rule = await _context.Set<RateLimitRule>()
            .FirstOrDefaultAsync(r => r.Id == ruleId, cancellationToken);

        if (rule != null)
        {
            _cache.Set(cacheKey, rule, TimeSpan.FromMinutes(10));
        }

        return rule;
    }

    /// <inheritdoc />
    public async Task<List<RateLimitRule>> GetAllRulesAsync(CancellationToken cancellationToken = default)
    {
        const string cacheKey = "all_rate_limit_rules";
        
        if (_cache.TryGetValue(cacheKey, out List<RateLimitRule> cachedRules))
        {
            return cachedRules;
        }

        var rules = await _context.Set<RateLimitRule>()
            .OrderBy(r => r.Priority)
            .ThenBy(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        _cache.Set(cacheKey, rules, TimeSpan.FromMinutes(5));

        return rules;
    }

    /// <inheritdoc />
    public async Task<RateLimitRule> AddRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default)
    {
        await _context.Set<RateLimitRule>().AddAsync(rule, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 清除缓存
        ClearRuleCache();

        _logger.LogInformation("Added new rate limit rule: {RuleName} for path: {PathPattern}", 
            rule.Name, rule.PathPattern);

        return rule;
    }

    /// <inheritdoc />
    public async Task<RateLimitRule> UpdateRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default)
    {
        _context.Set<RateLimitRule>().Update(rule);
        await _context.SaveChangesAsync(cancellationToken);

        // 清除缓存
        ClearRuleCache();
        _cache.Remove($"rate_limit_rule_{rule.Id}");

        _logger.LogInformation("Updated rate limit rule: {RuleName} (ID: {RuleId})", 
            rule.Name, rule.Id);

        return rule;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        var rule = await GetRuleAsync(ruleId, cancellationToken);
        if (rule == null)
            return false;

        _context.Set<RateLimitRule>().Remove(rule);
        var affected = await _context.SaveChangesAsync(cancellationToken);

        if (affected > 0)
        {
            // 清除缓存
            ClearRuleCache();
            _cache.Remove($"rate_limit_rule_{ruleId}");

            _logger.LogInformation("Deleted rate limit rule: {RuleName} (ID: {RuleId})", 
                rule.Name, ruleId);
        }

        return affected > 0;
    }

    #endregion

    #region 请求计数器管理

    /// <inheritdoc />
    public async Task<int> IncrementRequestCounterAsync(
        Guid ruleId,
        string ipAddress,
        Guid? apiTokenId,
        string requestPath,
        int expirySeconds,
        CancellationToken cancellationToken = default)
    {
        var counterKey = GetCounterKey(ruleId, ipAddress, apiTokenId, requestPath);
        var currentCount = GetCounterValue(counterKey);
        
        // 增加计数
        currentCount++;
        
        // 设置缓存过期时间
        var options = new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromSeconds(expirySeconds),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(expirySeconds)
        };

        _cache.Set(counterKey, currentCount, options);

        // 同时设置重置时间
        var resetTimeKey = GetResetTimeKey(ruleId, ipAddress, apiTokenId, requestPath);
        if (!_cache.TryGetValue(resetTimeKey, out _))
        {
            _cache.Set(resetTimeKey, DateTime.UtcNow.AddSeconds(expirySeconds), options);
        }

        return currentCount;
    }

    /// <inheritdoc />
    public async Task<int> GetRequestCounterAsync(
        Guid ruleId,
        string ipAddress,
        Guid? apiTokenId,
        string requestPath,
        CancellationToken cancellationToken = default)
    {
        var counterKey = GetCounterKey(ruleId, ipAddress, apiTokenId, requestPath);
        return GetCounterValue(counterKey);
    }

    /// <inheritdoc />
    public async Task<TimeSpan> GetCounterResetTimeAsync(
        Guid ruleId,
        string ipAddress,
        Guid? apiTokenId,
        string requestPath,
        CancellationToken cancellationToken = default)
    {
        var resetTimeKey = GetResetTimeKey(ruleId, ipAddress, apiTokenId, requestPath);
        
        if (_cache.TryGetValue(resetTimeKey, out DateTime resetTime))
        {
            var remaining = resetTime - DateTime.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }

        return TimeSpan.Zero;
    }

    /// <inheritdoc />
    public async Task<bool> ResetClientCountersAsync(
        string ipAddress,
        Guid? apiTokenId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("ResetClientCountersAsync called but MemoryCache doesn't support pattern-based key removal. " +
                          "Consider using Redis for production environments. IP: {IpAddress}, TokenId: {TokenId}", 
                          ipAddress, apiTokenId);

        return true;
    }

    #endregion

    #region 违规记录管理

    /// <inheritdoc />
    public async Task<RateLimitViolation> AddViolationAsync(
        RateLimitViolation violation,
        CancellationToken cancellationToken = default)
    {
        await _context.Set<RateLimitViolation>().AddAsync(violation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("Rate limit violation recorded: IP {IpAddress}, Path {Path}, Rule {RuleName}", 
            violation.IpAddress, violation.RequestPath, violation.RuleId);

        return violation;
    }

    /// <inheritdoc />
    public async Task<List<RateLimitViolation>> GetViolationsAsync(
        DateTime startTime,
        DateTime endTime,
        string ipAddress = null,
        Guid? apiTokenId = null,
        string pathPattern = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<RateLimitViolation>()
            .Where(v => v.ViolatedAt >= startTime && v.ViolatedAt <= endTime);

        if (!string.IsNullOrEmpty(ipAddress))
        {
            query = query.Where(v => v.IpAddress == ipAddress);
        }

        if (apiTokenId.HasValue)
        {
            query = query.Where(v => v.ApiTokenId == apiTokenId);
        }

        if (!string.IsNullOrEmpty(pathPattern))
        {
            query = query.Where(v => v.RequestPath.Contains(pathPattern));
        }

        return await query
            .OrderByDescending(v => v.ViolatedAt)
            .ToListAsync(cancellationToken);
    }

    #endregion

    #region IP黑名单管理

    /// <inheritdoc />
    public async Task<bool> IsIpBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("IsIpBlacklistedAsync called on RateLimitRepository. " +
                          "This should be handled by IpAccessControlService instead.");
        
        return false;
    }

    /// <inheritdoc />
    public async Task<bool> BlacklistIpAsync(
        string ipAddress,
        string reason = null,
        DateTime? expirationTime = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("BlacklistIpAsync called on RateLimitRepository. " +
                          "This should be handled by IpAccessControlService instead.");
        
        return false;
    }

    /// <inheritdoc />
    public async Task<bool> RemoveIpFromBlacklistAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("RemoveIpFromBlacklistAsync called on RateLimitRepository. " +
                          "This should be handled by IpAccessControlService instead.");
        
        return false;
    }

    #endregion

    #region IRepository<RateLimitRule> 实现

    IQueryable<RateLimitRule> IRepository<RateLimitRule>.Query()
    {
        return _context.Set<RateLimitRule>().AsQueryable();
    }

    async Task<RateLimitRule> IRepository<RateLimitRule>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetRuleAsync(id, cancellationToken);
    }

    async Task<RateLimitRule> IRepository<RateLimitRule>.FirstOrDefaultAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitRule>().FirstOrDefaultAsync(predicate, cancellationToken);
    }

    async Task<List<RateLimitRule>> IRepository<RateLimitRule>.GetAllAsync(CancellationToken cancellationToken)
    {
        return await GetAllRulesAsync(cancellationToken);
    }

    async Task<List<RateLimitRule>> IRepository<RateLimitRule>.FindAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitRule>().Where(predicate).ToListAsync(cancellationToken);
    }

    async Task IRepository<RateLimitRule>.AddAsync(RateLimitRule entity, CancellationToken cancellationToken)
    {
        await AddRuleAsync(entity, cancellationToken);
    }

    async Task IRepository<RateLimitRule>.AddRangeAsync(IEnumerable<RateLimitRule> entities, CancellationToken cancellationToken)
    {
        await _context.Set<RateLimitRule>().AddRangeAsync(entities, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        ClearRuleCache();
    }

    void IRepository<RateLimitRule>.Update(RateLimitRule entity)
    {
        _context.Set<RateLimitRule>().Update(entity);
        ClearRuleCache();
        _cache.Remove($"rate_limit_rule_{entity.Id}");
    }

    void IRepository<RateLimitRule>.Remove(RateLimitRule entity)
    {
        _context.Set<RateLimitRule>().Remove(entity);
        ClearRuleCache();
        _cache.Remove($"rate_limit_rule_{entity.Id}");
    }

    void IRepository<RateLimitRule>.RemoveRange(IEnumerable<RateLimitRule> entities)
    {
        _context.Set<RateLimitRule>().RemoveRange(entities);
        ClearRuleCache();
        foreach (var entity in entities)
        {
            _cache.Remove($"rate_limit_rule_{entity.Id}");
        }
    }

    async Task<bool> IRepository<RateLimitRule>.ExistsAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitRule>().AnyAsync(predicate, cancellationToken);
    }

    async Task<int> IRepository<RateLimitRule>.CountAsync(Expression<Func<RateLimitRule, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitRule>().CountAsync(predicate, cancellationToken);
    }

    #endregion

    #region IRepository<RateLimitViolation> 实现

    IQueryable<RateLimitViolation> IRepository<RateLimitViolation>.Query()
    {
        return _context.Set<RateLimitViolation>().AsQueryable();
    }

    async Task<RateLimitViolation> IRepository<RateLimitViolation>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitViolation>()
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    async Task<RateLimitViolation> IRepository<RateLimitViolation>.FirstOrDefaultAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitViolation>().FirstOrDefaultAsync(predicate, cancellationToken);
    }

    async Task<List<RateLimitViolation>> IRepository<RateLimitViolation>.GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitViolation>().ToListAsync(cancellationToken);
    }

    async Task<List<RateLimitViolation>> IRepository<RateLimitViolation>.FindAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitViolation>().Where(predicate).ToListAsync(cancellationToken);
    }

    async Task IRepository<RateLimitViolation>.AddAsync(RateLimitViolation entity, CancellationToken cancellationToken)
    {
        await AddViolationAsync(entity, cancellationToken);
    }

    async Task IRepository<RateLimitViolation>.AddRangeAsync(IEnumerable<RateLimitViolation> entities, CancellationToken cancellationToken)
    {
        await _context.Set<RateLimitViolation>().AddRangeAsync(entities, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    void IRepository<RateLimitViolation>.Update(RateLimitViolation entity)
    {
        _context.Set<RateLimitViolation>().Update(entity);
    }

    void IRepository<RateLimitViolation>.Remove(RateLimitViolation entity)
    {
        _context.Set<RateLimitViolation>().Remove(entity);
    }

    void IRepository<RateLimitViolation>.RemoveRange(IEnumerable<RateLimitViolation> entities)
    {
        _context.Set<RateLimitViolation>().RemoveRange(entities);
    }

    async Task<bool> IRepository<RateLimitViolation>.ExistsAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitViolation>().AnyAsync(predicate, cancellationToken);
    }

    async Task<int> IRepository<RateLimitViolation>.CountAsync(Expression<Func<RateLimitViolation, bool>> predicate, CancellationToken cancellationToken)
    {
        return await _context.Set<RateLimitViolation>().CountAsync(predicate, cancellationToken);
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 清除规则相关的缓存
    /// </summary>
    private void ClearRuleCache()
    {
        _cache.Remove("all_rate_limit_rules");
    }

    /// <summary>
    /// 生成计数器缓存键
    /// </summary>
    private string GetCounterKey(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath)
    {
        return $"rate_limit_counter_{ruleId}_{ipAddress}_{apiTokenId?.ToString() ?? "null"}_{requestPath?.GetHashCode() ?? 0}";
    }

    /// <summary>
    /// 生成重置时间缓存键
    /// </summary>
    private string GetResetTimeKey(Guid ruleId, string ipAddress, Guid? apiTokenId, string requestPath)
    {
        return $"rate_limit_reset_{ruleId}_{ipAddress}_{apiTokenId?.ToString() ?? "null"}_{requestPath?.GetHashCode() ?? 0}";
    }

    /// <summary>
    /// 获取计数器值
    /// </summary>
    private int GetCounterValue(string counterKey)
    {
        return _cache.TryGetValue(counterKey, out int value) ? value : 0;
    }

    #endregion
}