using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories.Analytics;
using GodApi.Domain.Services.Security;

namespace GodApi.Domain.Services.Analytics;

/// <summary>
/// 请求频率限制服务
/// </summary>
public class RateLimitService : IRateLimitService
{
    private readonly IRateLimitRepository _rateLimitRepository;
    private readonly IIpAccessControlService _ipAccessControlService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="rateLimitRepository">频率限制仓储</param>
    /// <param name="ipAccessControlService">IP访问控制服务</param>
    public RateLimitService(
        IRateLimitRepository rateLimitRepository,
        IIpAccessControlService ipAccessControlService)
    {
        _rateLimitRepository = rateLimitRepository ?? throw new ArgumentNullException(nameof(rateLimitRepository));
        _ipAccessControlService = ipAccessControlService ?? throw new ArgumentNullException(nameof(ipAccessControlService));
    }

    /// <inheritdoc />
    public async Task<bool> ShouldRateLimitRequestAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
        string userAgent = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("请求路径不能为空", nameof(path));

        if (string.IsNullOrWhiteSpace(method))
            throw new ArgumentException("HTTP方法不能为空", nameof(method));

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        // 检查IP是否在黑名单中
        if (await IsIpBlacklistedAsync(ipAddress, cancellationToken))
            return true;

        // 获取适用的规则
        var rules = await GetApplicableRulesAsync(path, method, ipAddress, apiTokenId, cancellationToken);
        if (!rules.Any())
            return false; // 没有适用的规则，不限制请求

        // 检查每个规则的请求计数
        foreach (var rule in rules)
        {
            // 获取当前请求计数
            var counter = await _rateLimitRepository.GetRequestCounterAsync(
                rule.Id,
                ipAddress,
                apiTokenId,
                path,
                cancellationToken);

            if (counter >= rule.MaxRequests)
            {
                // 记录违规
                await RecordViolationAsync(rule, path, method, ipAddress, counter, apiTokenId, userAgent, cancellationToken);
                return true; // 应该限制请求
            }
        }

        return false; // 通过所有规则检查，不限制请求
    }

    /// <inheritdoc />
    public async Task<bool> RecordRequestAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
        string userAgent = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("请求路径不能为空", nameof(path));

        if (string.IsNullOrWhiteSpace(method))
            throw new ArgumentException("HTTP方法不能为空", nameof(method));

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        // 获取适用的规则
        var rules = await GetApplicableRulesAsync(path, method, ipAddress, apiTokenId, cancellationToken);
        if (!rules.Any())
            return true; // 没有适用的规则，不需要记录

        // 对每个规则增加计数
        foreach (var rule in rules)
        {
            await _rateLimitRepository.IncrementRequestCounterAsync(
                rule.Id,
                ipAddress,
                apiTokenId,
                path,
                rule.GetTimeWindowInSeconds(),
                cancellationToken);
        }

        return true;
    }

    /// <inheritdoc />
    public async Task<(int CurrentCount, int LimitCount, TimeSpan ResetTime)> GetClientRequestCountAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("请求路径不能为空", nameof(path));

        if (string.IsNullOrWhiteSpace(method))
            throw new ArgumentException("HTTP方法不能为空", nameof(method));

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        // 获取适用的规则
        var rules = await GetApplicableRulesAsync(path, method, ipAddress, apiTokenId, cancellationToken);
        if (!rules.Any())
            return (0, int.MaxValue, TimeSpan.Zero); // 没有适用的规则

        // 找出最严格的规则（当前计数与限制数的比例最高）
        int highestCount = 0;
        int strictestLimit = int.MaxValue;
        TimeSpan shortestReset = TimeSpan.MaxValue;

        foreach (var rule in rules)
        {
            var counter = await _rateLimitRepository.GetRequestCounterAsync(
                rule.Id,
                ipAddress,
                apiTokenId,
                path,
                cancellationToken);

            var resetTime = await _rateLimitRepository.GetCounterResetTimeAsync(
                rule.Id,
                ipAddress,
                apiTokenId,
                path,
                cancellationToken);

            // 更新最严格的限制
            if (counter > 0 && rule.MaxRequests > 0)
            {
                double currentRatio = (double)counter / rule.MaxRequests;
                double highestRatio = highestCount > 0 && strictestLimit > 0
                    ? (double)highestCount / strictestLimit
                    : 0;

                if (currentRatio > highestRatio)
                {
                    highestCount = counter;
                    strictestLimit = rule.MaxRequests;
                }
            }

            // 更新最短的重置时间
            if (resetTime < shortestReset)
            {
                shortestReset = resetTime;
            }
        }

        return (highestCount, strictestLimit, shortestReset);
    }

    /// <inheritdoc />
    public async Task<RateLimitRule> CreateRuleAsync(
        string name,
        string pathPattern,
        int timeWindow,
        TimeWindowUnit timeWindowUnit,
        int maxRequests,
        RateLimitPolicyType policyType = RateLimitPolicyType.FixedWindow,
        int priority = 100,
        Guid? apiTokenId = null,
        string ipAddress = null,
        string httpMethod = null,
        string description = null,
        CancellationToken cancellationToken = default)
    {
        var rule = new RateLimitRule(
            name,
            pathPattern,
            timeWindow,
            timeWindowUnit,
            maxRequests,
            policyType,
            priority,
            apiTokenId,
            ipAddress,
            httpMethod,
            description);

        return await _rateLimitRepository.AddRuleAsync(rule, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<RateLimitRule> UpdateRuleAsync(
        Guid ruleId,
        string name,
        string pathPattern,
        int timeWindow,
        TimeWindowUnit timeWindowUnit,
        int maxRequests,
        RateLimitPolicyType policyType = RateLimitPolicyType.FixedWindow,
        int priority = 100,
        Guid? apiTokenId = null,
        string ipAddress = null,
        string httpMethod = null,
        string description = null,
        CancellationToken cancellationToken = default)
    {
        var rule = await _rateLimitRepository.GetRuleAsync(ruleId, cancellationToken);
        if (rule == null)
            throw new ArgumentException($"找不到ID为{ruleId}的频率限制规则", nameof(ruleId));

        rule.Update(
            name,
            pathPattern,
            timeWindow,
            timeWindowUnit,
            maxRequests,
            policyType,
            priority,
            apiTokenId,
            ipAddress,
            httpMethod,
            description);

        return await _rateLimitRepository.UpdateRuleAsync(rule, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        return await _rateLimitRepository.DeleteRuleAsync(ruleId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> EnableRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        var rule = await _rateLimitRepository.GetRuleAsync(ruleId, cancellationToken);
        if (rule == null)
            throw new ArgumentException($"找不到ID为{ruleId}的频率限制规则", nameof(ruleId));

        rule.Enable();
        await _rateLimitRepository.UpdateRuleAsync(rule, cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DisableRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        var rule = await _rateLimitRepository.GetRuleAsync(ruleId, cancellationToken);
        if (rule == null)
            throw new ArgumentException($"找不到ID为{ruleId}的频率限制规则", nameof(ruleId));

        rule.Disable();
        await _rateLimitRepository.UpdateRuleAsync(rule, cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<RateLimitRule> GetRuleAsync(Guid ruleId, CancellationToken cancellationToken = default)
    {
        return await _rateLimitRepository.GetRuleAsync(ruleId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<RateLimitRule>> GetAllRulesAsync(bool includeDisabled = false, CancellationToken cancellationToken = default)
    {
        var rules = await _rateLimitRepository.GetAllRulesAsync(cancellationToken);

        if (!includeDisabled)
            rules = rules.Where(r => r.IsEnabled).ToList();

        return rules;
    }

    /// <inheritdoc />
    public async Task<List<RateLimitRule>> GetApplicableRulesAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("请求路径不能为空", nameof(path));

        if (string.IsNullOrWhiteSpace(method))
            throw new ArgumentException("HTTP方法不能为空", nameof(method));

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        var allRules = await _rateLimitRepository.GetAllRulesAsync(cancellationToken);

        // 筛选出启用的且匹配当前请求的规则
        var applicableRules = allRules
            .Where(r => r.IsEnabled && r.IsMatch(path, method, ipAddress, apiTokenId))
            .OrderBy(r => r.Priority) // 按优先级排序（数字越小优先级越高）
            .ToList();

        return applicableRules;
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
        return await _rateLimitRepository.GetViolationsAsync(
            startTime,
            endTime,
            ipAddress,
            apiTokenId,
            pathPattern,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ResetClientCountersAsync(
        string ipAddress,
        Guid? apiTokenId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        return await _rateLimitRepository.ResetClientCountersAsync(ipAddress, apiTokenId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsIpBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        // 调用IP访问控制服务的黑名单检查方法
        return await _ipAccessControlService.IsIpBlacklistedAsync(ipAddress, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> BlacklistIpAsync(
        string ipAddress,
        string reason = null,
        DateTime? expirationTime = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        // 调用IP访问控制服务的添加黑名单方法
        var result = await _ipAccessControlService.AddToBlacklistAsync(
            ipAddress,
            reason,
            expirationTime,
            null, // createdById
            cancellationToken);

        return result != null;
    }

    /// <inheritdoc />
    public async Task<bool> RemoveIpFromBlacklistAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        // 调用IP访问控制服务的移除黑名单方法
        return await _ipAccessControlService.RemoveFromBlacklistAsync(ipAddress, cancellationToken);
    }

    /// <summary>
    /// 记录频率限制违规
    /// </summary>
    private async Task<RateLimitViolation> RecordViolationAsync(
        RateLimitRule rule,
        string path,
        string method,
        string ipAddress,
        int currentCount,
        Guid? apiTokenId = null,
        string userAgent = null,
        CancellationToken cancellationToken = default)
    {
        var violation = RateLimitViolation.CreateFromRule(
            rule,
            path,
            method,
            ipAddress,
            currentCount,
            apiTokenId,
            userAgent);

        return await _rateLimitRepository.AddViolationAsync(violation, cancellationToken);
    }
}