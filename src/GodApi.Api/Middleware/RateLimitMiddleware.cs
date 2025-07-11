using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using GodApi.Domain.Services.Analytics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GodApi.Api.Middleware;

/// <summary>
/// 频率限制中间件配置选项
/// </summary>
public class RateLimitOptions
{
    /// <summary>
    /// 是否启用频率限制
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 排除的路径列表（不进行频率限制检查）
    /// </summary>
    public List<string> ExcludedPaths { get; set; } = new();

    /// <summary>
    /// 是否启用分布式缓存（Redis）
    /// </summary>
    public bool EnableDistributedCache { get; set; } = false;

    /// <summary>
    /// 缓存过期时间（秒）
    /// </summary>
    public int CacheExpirationSeconds { get; set; } = 300;

    /// <summary>
    /// 信任的代理头部字段
    /// </summary>
    public List<string> TrustedHeaders { get; set; } = new() { "X-Forwarded-For", "X-Real-IP" };

    /// <summary>
    /// 触发频率限制时的响应消息
    /// </summary>
    public string TooManyRequestsMessage { get; set; } = "Too many requests. Please try again later.";

    /// <summary>
    /// 是否在响应头中包含限制信息
    /// </summary>
    public bool IncludeRateLimitHeaders { get; set; } = true;

    /// <summary>
    /// 默认全局频率限制配置
    /// </summary>
    public GlobalRateLimitConfig? GlobalConfig { get; set; }
}

/// <summary>
/// 全局频率限制配置
/// </summary>
public class GlobalRateLimitConfig
{
    /// <summary>
    /// 时间窗口（秒）
    /// </summary>
    public int TimeWindowSeconds { get; set; } = 60;

    /// <summary>
    /// 最大请求数
    /// </summary>
    public int MaxRequests { get; set; } = 100;

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool Enabled { get; set; } = true;
}

/// <summary>
/// 频率限制中间件
/// </summary>
public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitMiddleware> _logger;
    private readonly RateLimitOptions _options;
    private readonly IMemoryCache _cache;

    public RateLimitMiddleware(
        RequestDelegate next,
        ILogger<RateLimitMiddleware> logger,
        IOptions<RateLimitOptions> options,
        IMemoryCache cache)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
        _cache = cache;
    }

    /// <summary>
    /// 处理HTTP请求
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    /// <param name="rateLimitService">频率限制服务</param>
    /// <returns>异步任务</returns>
    public async Task InvokeAsync(HttpContext context, IRateLimitService rateLimitService)
    {
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        var path = context.Request.Path.Value;
        var method = context.Request.Method;

        // 检查是否在排除列表中
        if (IsPathExcluded(path))
        {
            await _next(context);
            return;
        }

        var clientIp = GetClientIpAddress(context);
        var apiTokenId = GetApiTokenId(context);
        var userAgent = context.Request.Headers["User-Agent"].ToString();

        try
        {
            // 检查是否触发频率限制
            var shouldLimit = await ShouldRateLimitAsync(
                rateLimitService, path, method, clientIp, apiTokenId, userAgent);

            if (shouldLimit)
            {
                await HandleRateLimitExceededAsync(context, clientIp, path);
                return;
            }

            // 记录请求
            await RecordRequestAsync(rateLimitService, path, method, clientIp, apiTokenId, userAgent);

            // 添加频率限制相关的响应头
            await AddRateLimitHeadersAsync(context, rateLimitService, path, method, clientIp, apiTokenId);

            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in rate limit middleware for IP: {ClientIp}, Path: {Path}", 
                clientIp, path);
            
            // 发生错误时继续处理请求，避免中断正常业务
            await _next(context);
        }
    }

    /// <summary>
    /// 检查是否应该进行频率限制
    /// </summary>
    private async Task<bool> ShouldRateLimitAsync(
        IRateLimitService rateLimitService, 
        string path, 
        string method, 
        string clientIp, 
        Guid? apiTokenId, 
        string userAgent)
    {
        // 使用缓存键来避免重复计算
        var cacheKey = $"rate_limit_check_{clientIp}_{path}_{method}_{apiTokenId}";
        
        if (_cache.TryGetValue(cacheKey, out bool cachedResult))
        {
            return cachedResult;
        }

        var shouldLimit = await rateLimitService.ShouldRateLimitRequestAsync(
            path, method, clientIp, apiTokenId, userAgent);

        // 缓存结果，避免短时间内重复计算
        _cache.Set(cacheKey, shouldLimit, TimeSpan.FromSeconds(1));

        return shouldLimit;
    }

    /// <summary>
    /// 记录请求
    /// </summary>
    private async Task RecordRequestAsync(
        IRateLimitService rateLimitService, 
        string path, 
        string method, 
        string clientIp, 
        Guid? apiTokenId, 
        string userAgent)
    {
        try
        {
            await rateLimitService.RecordRequestAsync(path, method, clientIp, apiTokenId, userAgent);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to record request for rate limiting: {ClientIp}, {Path}", 
                clientIp, path);
        }
    }

    /// <summary>
    /// 添加频率限制相关的响应头
    /// </summary>
    private async Task AddRateLimitHeadersAsync(
        HttpContext context, 
        IRateLimitService rateLimitService, 
        string path, 
        string method, 
        string clientIp, 
        Guid? apiTokenId)
    {
        if (!_options.IncludeRateLimitHeaders)
            return;

        try
        {
            var (currentCount, limitCount, resetTime) = await rateLimitService.GetClientRequestCountAsync(
                path, method, clientIp, apiTokenId);

            context.Response.Headers.Add("X-RateLimit-Limit", limitCount.ToString());
            context.Response.Headers.Add("X-RateLimit-Remaining", Math.Max(0, limitCount - currentCount).ToString());
            context.Response.Headers.Add("X-RateLimit-Reset", ((DateTimeOffset)DateTime.UtcNow.Add(resetTime)).ToUnixTimeSeconds().ToString());
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to add rate limit headers for: {ClientIp}, {Path}", clientIp, path);
        }
    }

    /// <summary>
    /// 处理频率限制超出的情况
    /// </summary>
    private async Task HandleRateLimitExceededAsync(HttpContext context, string clientIp, string path)
    {
        _logger.LogWarning("Rate limit exceeded for IP: {ClientIp}, Path: {Path}", clientIp, path);

        context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = "Too Many Requests",
            message = _options.TooManyRequestsMessage,
            statusCode = 429,
            timestamp = DateTime.UtcNow.ToString("O"),
            path = path
        };

        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }

    /// <summary>
    /// 检查路径是否在排除列表中
    /// </summary>
    private bool IsPathExcluded(string path)
    {
        if (string.IsNullOrEmpty(path))
            return false;

        return _options.ExcludedPaths.Any(excludedPath =>
        {
            if (excludedPath.EndsWith("*"))
            {
                // 通配符匹配
                var prefix = excludedPath.TrimEnd('*');
                return path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                // 精确匹配
                return string.Equals(path, excludedPath, StringComparison.OrdinalIgnoreCase);
            }
        });
    }

    /// <summary>
    /// 获取客户端IP地址
    /// </summary>
    private string GetClientIpAddress(HttpContext context)
    {
        // 优先从信任的代理头部获取IP
        foreach (var header in _options.TrustedHeaders)
        {
            var headerValue = context.Request.Headers[header].FirstOrDefault();
            if (!string.IsNullOrEmpty(headerValue))
            {
                // 处理多个IP的情况，取第一个
                var firstIp = headerValue.Split(',').FirstOrDefault()?.Trim();
                if (!string.IsNullOrEmpty(firstIp) && IsValidIpAddress(firstIp))
                {
                    return firstIp;
                }
            }
        }

        // 使用连接的远程IP
        var remoteIp = context.Connection.RemoteIpAddress?.ToString();
        if (!string.IsNullOrEmpty(remoteIp))
        {
            return remoteIp;
        }

        // 备用方案
        return "unknown";
    }

    /// <summary>
    /// 验证IP地址格式
    /// </summary>
    private bool IsValidIpAddress(string ip)
    {
        return IPAddress.TryParse(ip, out _);
    }

    /// <summary>
    /// 从请求中获取API令牌ID
    /// </summary>
    private Guid? GetApiTokenId(HttpContext context)
    {
        // 从Authorization头部获取
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
        {
            var token = authHeader.Substring("Bearer ".Length).Trim();
            // 这里可以根据实际的JWT token解析逻辑来获取token ID
            // 暂时返回null，实际项目中需要实现JWT解析逻辑
        }

        // 从查询参数获取
        var apiKeyQuery = context.Request.Query["apikey"].FirstOrDefault();
        if (!string.IsNullOrEmpty(apiKeyQuery) && Guid.TryParse(apiKeyQuery, out var apiKeyGuid))
        {
            return apiKeyGuid;
        }

        // 从自定义头部获取
        var apiKeyHeader = context.Request.Headers["X-API-Key"].FirstOrDefault();
        if (!string.IsNullOrEmpty(apiKeyHeader) && Guid.TryParse(apiKeyHeader, out var apiKeyHeaderGuid))
        {
            return apiKeyHeaderGuid;
        }

        return null;
    }
}

/// <summary>
/// 频率限制中间件扩展方法
/// </summary>
public static class RateLimitMiddlewareExtensions
{
    /// <summary>
    /// 使用频率限制中间件
    /// </summary>
    /// <param name="builder">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseRateLimit(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RateLimitMiddleware>();
    }
}