using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Analytics;

/// <summary>
/// 限制策略类型
/// </summary>
public enum RateLimitPolicyType
{
    /// <summary>
    /// 固定窗口（每个时间段内限制固定请求数）
    /// </summary>
    FixedWindow = 0,

    /// <summary>
    /// 滑动窗口（过去一段时间内的请求数）
    /// </summary>
    SlidingWindow = 1,

    /// <summary>
    /// 令牌桶（平滑处理突发流量）
    /// </summary>
    TokenBucket = 2
}

/// <summary>
/// 时间窗口单位
/// </summary>
public enum TimeWindowUnit
{
    /// <summary>
    /// 秒
    /// </summary>
    Second = 0,

    /// <summary>
    /// 分钟
    /// </summary>
    Minute = 1,

    /// <summary>
    /// 小时
    /// </summary>
    Hour = 2,

    /// <summary>
    /// 天
    /// </summary>
    Day = 3
}

/// <summary>
/// 频率限制规则实体
/// </summary>
public class RateLimitRule : Entity
{
    /// <summary>
    /// 规则名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 请求匹配模式（路由路径、正则表达式等）
    /// </summary>
    public string PathPattern { get; private set; }

    /// <summary>
    /// 针对特定API令牌的限制
    /// </summary>
    public Guid? ApiTokenId { get; private set; }

    /// <summary>
    /// 针对特定IP的限制
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 针对特定HTTP方法的限制
    /// </summary>
    public string HttpMethod { get; private set; }

    /// <summary>
    /// 时间窗口值
    /// </summary>
    public int TimeWindow { get; private set; }

    /// <summary>
    /// 时间窗口单位
    /// </summary>
    public TimeWindowUnit TimeWindowUnit { get; private set; }

    /// <summary>
    /// 限制策略类型
    /// </summary>
    public RateLimitPolicyType PolicyType { get; private set; }

    /// <summary>
    /// 最大请求数量
    /// </summary>
    public int MaxRequests { get; private set; }

    /// <summary>
    /// 优先级（数字越小优先级越高）
    /// </summary>
    public int Priority { get; private set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; private set; }

    /// <summary>
    /// 规则描述
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// 为ORM提供的保护构造函数
    /// </summary>
    protected RateLimitRule() { }

    /// <summary>
    /// 创建新的频率限制规则
    /// </summary>
    /// <param name="name">规则名称</param>
    /// <param name="pathPattern">请求匹配模式</param>
    /// <param name="timeWindow">时间窗口值</param>
    /// <param name="timeWindowUnit">时间窗口单位</param>
    /// <param name="maxRequests">最大请求数量</param>
    /// <param name="policyType">限制策略类型</param>
    /// <param name="priority">优先级</param>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="httpMethod">HTTP方法</param>
    /// <param name="description">规则描述</param>
    public RateLimitRule(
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
        string description = null)
    {
        ValidateParameters(name, pathPattern, timeWindow, maxRequests);

        Id = Guid.NewGuid();
        Name = name;
        PathPattern = pathPattern;
        ApiTokenId = apiTokenId;
        IpAddress = ipAddress;
        HttpMethod = httpMethod;
        TimeWindow = timeWindow;
        TimeWindowUnit = timeWindowUnit;
        PolicyType = policyType;
        MaxRequests = maxRequests;
        Priority = priority;
        IsEnabled = true;
        Description = description ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新频率限制规则
    /// </summary>
    /// <param name="name">规则名称</param>
    /// <param name="pathPattern">请求匹配模式</param>
    /// <param name="timeWindow">时间窗口值</param>
    /// <param name="timeWindowUnit">时间窗口单位</param>
    /// <param name="maxRequests">最大请求数量</param>
    /// <param name="policyType">限制策略类型</param>
    /// <param name="priority">优先级</param>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="httpMethod">HTTP方法</param>
    /// <param name="description">规则描述</param>
    public void Update(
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
        string description = null)
    {
        ValidateParameters(name, pathPattern, timeWindow, maxRequests);

        Name = name;
        PathPattern = pathPattern;
        ApiTokenId = apiTokenId;
        IpAddress = ipAddress;
        HttpMethod = httpMethod;
        TimeWindow = timeWindow;
        TimeWindowUnit = timeWindowUnit;
        PolicyType = policyType;
        MaxRequests = maxRequests;
        Priority = priority;
        Description = description ?? Description;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 启用规则
    /// </summary>
    public void Enable()
    {
        IsEnabled = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用规则
    /// </summary>
    public void Disable()
    {
        IsEnabled = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 计算时间窗口的总秒数
    /// </summary>
    /// <returns>时间窗口的秒数</returns>
    public int GetTimeWindowInSeconds()
    {
        return TimeWindowUnit switch
        {
            TimeWindowUnit.Second => TimeWindow,
            TimeWindowUnit.Minute => TimeWindow * 60,
            TimeWindowUnit.Hour => TimeWindow * 3600,
            TimeWindowUnit.Day => TimeWindow * 86400,
            _ => throw new ArgumentOutOfRangeException(nameof(TimeWindowUnit), "不支持的时间窗口单位")
        };
    }

    /// <summary>
    /// 验证参数是否有效
    /// </summary>
    private void ValidateParameters(string name, string pathPattern, int timeWindow, int maxRequests)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("规则名称不能为空", nameof(name));

        if (string.IsNullOrWhiteSpace(pathPattern))
            throw new ArgumentException("路径模式不能为空", nameof(pathPattern));

        if (timeWindow <= 0)
            throw new ArgumentException("时间窗口必须大于0", nameof(timeWindow));

        if (maxRequests <= 0)
            throw new ArgumentException("最大请求数必须大于0", nameof(maxRequests));
    }

    /// <summary>
    /// 检查请求是否匹配此规则
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <returns>是否匹配</returns>
    public bool IsMatch(string path, string method, string ipAddress, Guid? apiTokenId)
    {
        if (!IsEnabled)
            return false;

        // 检查路径是否匹配
        if (!string.IsNullOrEmpty(PathPattern))
        {
            // 简单的全路径匹配或前缀匹配
            bool pathMatches = PathPattern.EndsWith("*")
                ? path.StartsWith(PathPattern.TrimEnd('*'))
                : path == PathPattern;

            if (!pathMatches)
                return false;
        }

        // 检查HTTP方法是否匹配
        if (!string.IsNullOrEmpty(HttpMethod) && !string.Equals(method, HttpMethod, StringComparison.OrdinalIgnoreCase))
            return false;

        // 检查IP地址是否匹配
        if (!string.IsNullOrEmpty(IpAddress) && !string.Equals(ipAddress, IpAddress, StringComparison.OrdinalIgnoreCase))
            return false;

        // 检查API令牌是否匹配
        if (ApiTokenId.HasValue && ApiTokenId != apiTokenId)
            return false;

        return true;
    }
}