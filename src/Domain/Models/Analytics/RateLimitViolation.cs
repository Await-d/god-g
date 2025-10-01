using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Analytics;

/// <summary>
/// 频率限制违规记录实体
/// </summary>
public class RateLimitViolation : Entity
{
    /// <summary>
    /// 关联的频率限制规则ID
    /// </summary>
    public Guid RateLimitRuleId { get; private set; }

    /// <summary>
    /// 关联的频率限制规则（导航属性）
    /// </summary>
    public RateLimitRule Rule { get; private set; }

    /// <summary>
    /// API令牌ID（可选）
    /// </summary>
    public Guid? ApiTokenId { get; private set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 请求路径
    /// </summary>
    public string RequestPath { get; private set; }

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string HttpMethod { get; private set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string UserAgent { get; private set; }

    /// <summary>
    /// 违规时间
    /// </summary>
    public DateTime ViolationTime { get; private set; }

    /// <summary>
    /// 发生时间（OccurredAt是ViolationTime的别名）
    /// </summary>
    public DateTime OccurredAt => ViolationTime;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 解封时间（如果已被阻止）
    /// </summary>
    public DateTime? UnblockedAt { get; private set; }

    /// <summary>
    /// 违规类型
    /// </summary>
    public string ViolationType { get; private set; }

    /// <summary>
    /// 当前请求计数
    /// </summary>
    public int CurrentCount { get; private set; }

    /// <summary>
    /// 规则限制的最大请求数
    /// </summary>
    public int LimitCount { get; private set; }

    /// <summary>
    /// 为ORM提供的保护构造函数
    /// </summary>
    protected RateLimitViolation() { }

    /// <summary>
    /// 创建新的频率限制违规记录
    /// </summary>
    /// <param name="rateLimitRuleId">关联的频率限制规则ID</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="httpMethod">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="currentCount">当前请求计数</param>
    /// <param name="limitCount">规则限制的最大请求数</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="userAgent">用户代理（可选）</param>
    /// <param name="violationType">违规类型（可选）</param>
    public RateLimitViolation(
        Guid rateLimitRuleId,
        string requestPath,
        string httpMethod,
        string ipAddress,
        int currentCount,
        int limitCount,
        Guid? apiTokenId = null,
        string userAgent = null,
        string violationType = "超出请求限制")
    {
        if (rateLimitRuleId == Guid.Empty)
            throw new ArgumentException("频率限制规则ID不能为空", nameof(rateLimitRuleId));

        if (string.IsNullOrWhiteSpace(requestPath))
            throw new ArgumentException("请求路径不能为空", nameof(requestPath));

        if (string.IsNullOrWhiteSpace(httpMethod))
            throw new ArgumentException("HTTP方法不能为空", nameof(httpMethod));

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        if (currentCount <= 0)
            throw new ArgumentException("当前请求计数必须大于0", nameof(currentCount));

        if (limitCount <= 0)
            throw new ArgumentException("限制请求数必须大于0", nameof(limitCount));

        Id = Guid.NewGuid();
        RateLimitRuleId = rateLimitRuleId;
        RequestPath = requestPath;
        HttpMethod = httpMethod;
        IpAddress = ipAddress;
        ApiTokenId = apiTokenId;
        UserAgent = userAgent ?? string.Empty;
        ViolationType = violationType;
        CurrentCount = currentCount;
        LimitCount = limitCount;
        ViolationTime = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 创建新的频率限制违规记录（基于规则）
    /// </summary>
    /// <param name="rule">违反的频率限制规则</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="httpMethod">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="currentCount">当前请求计数</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="userAgent">用户代理（可选）</param>
    public static RateLimitViolation CreateFromRule(
        RateLimitRule rule,
        string requestPath,
        string httpMethod,
        string ipAddress,
        int currentCount,
        Guid? apiTokenId = null,
        string userAgent = null)
    {
        if (rule == null)
            throw new ArgumentNullException(nameof(rule));

        return new RateLimitViolation(
            rule.Id,
            requestPath,
            httpMethod,
            ipAddress,
            currentCount,
            rule.MaxRequests,
            apiTokenId,
            userAgent);
    }

    /// <summary>
    /// 获取违规程度百分比
    /// </summary>
    /// <returns>违规程度（当前计数与限制计数的比率）</returns>
    public double GetViolationRatio()
    {
        return (double)CurrentCount / LimitCount;
    }

    /// <summary>
    /// 违规是否发生在指定的时间范围内
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>是否在时间范围内</returns>
    public bool IsInTimeRange(DateTime startTime, DateTime endTime)
    {
        return ViolationTime >= startTime && ViolationTime <= endTime;
    }

    /// <summary>
    /// 设置解封时间
    /// </summary>
    /// <param name="unblockedAt">解封时间</param>
    public void SetUnblockedAt(DateTime? unblockedAt)
    {
        UnblockedAt = unblockedAt;
    }

    /// <summary>
    /// 检查是否已被阻止
    /// </summary>
    /// <returns>是否被阻止</returns>
    public bool IsBlocked()
    {
        return UnblockedAt.HasValue && UnblockedAt.Value > DateTime.UtcNow;
    }
}