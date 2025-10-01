using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using GodApi.Domain.Services.Content;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GodApi.Api.Middleware;

/// <summary>
/// 免费路由配额中间件配置选项
/// </summary>
public class FreeRouteQuotaOptions
{
    /// <summary>
    /// 是否启用免费路由配额检查
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 排除的路径列表（不进行配额检查）
    /// </summary>
    public List<string> ExcludedPaths { get; set; } = new()
    {
        "/health",
        "/swagger",
        "/api/health",
        "/api/auth"
    };

    /// <summary>
    /// 信任的代理头部字段
    /// </summary>
    public List<string> TrustedHeaders { get; set; } = new() { "X-Forwarded-For", "X-Real-IP", "CF-Connecting-IP" };

    /// <summary>
    /// 配额检查缓存过期时间（秒）
    /// </summary>
    public int QuotaCacheExpirationSeconds { get; set; } = 30;

    /// <summary>
    /// IP检查缓存过期时间（秒）
    /// </summary>
    public int IpCacheExpirationSeconds { get; set; } = 300;

    /// <summary>
    /// 是否在响应头中包含配额信息
    /// </summary>
    public bool IncludeQuotaHeaders { get; set; } = true;

    /// <summary>
    /// 配额超出时的响应消息
    /// </summary>
    public string QuotaExceededMessage { get; set; } = "Free route quota exceeded. Please try again later.";

    /// <summary>
    /// IP访问被拒绝时的响应消息
    /// </summary>
    public string IpAccessDeniedMessage { get; set; } = "Access denied from your IP address.";

    /// <summary>
    /// 发生错误时是否允许访问
    /// </summary>
    public bool AllowOnError { get; set; } = true;
}

/// <summary>
/// 免费路由配额检查中间件
/// 自动拦截和验证免费路由请求配额，集成IP访问控制
/// </summary>
public class FreeRouteQuotaMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<FreeRouteQuotaMiddleware> _logger;
    private readonly FreeRouteQuotaOptions _options;
    private readonly IMemoryCache _cache;

    public FreeRouteQuotaMiddleware(
        RequestDelegate next,
        ILogger<FreeRouteQuotaMiddleware> logger,
        IOptions<FreeRouteQuotaOptions> options,
        IMemoryCache cache)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
    }

    /// <summary>
    /// 处理HTTP请求
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    /// <param name="freeRouteService">免费路由服务</param>
    /// <returns>异步任务</returns>
    public async Task InvokeAsync(HttpContext context, IFreeRouteService freeRouteService)
    {
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        var path = context.Request.Path.Value ?? string.Empty;
        var method = context.Request.Method;

        // 检查是否在排除列表中
        if (IsPathExcluded(path))
        {
            await _next(context);
            return;
        }

        // 检查是否为免费路由
        var routeId = await GetRouteIdFromRequestAsync(context, path, method);
        if (!routeId.HasValue)
        {
            // 不是免费路由，跳过检查
            await _next(context);
            return;
        }

        var clientIp = GetClientIpAddress(context);
        var userId = GetUserId(context);
        var userAgent = context.Request.Headers["User-Agent"].ToString();

        var startTime = DateTime.UtcNow;
        Exception? processingException = null;

        try
        {
            // 1. 检查IP访问权限
            var ipAccessResult = await CheckIpAccessWithCacheAsync(
                freeRouteService, routeId.Value, clientIp);

            if (!ipAccessResult.IsAllowed)
            {
                await HandleIpAccessDeniedAsync(context, clientIp, path, ipAccessResult.RejectionReason);
                return;
            }

            // 2. 检查配额
            var quotaResult = await CheckQuotaWithCacheAsync(
                freeRouteService, routeId.Value, clientIp, userId);

            if (!quotaResult.IsAllowed)
            {
                await HandleQuotaExceededAsync(context, clientIp, path, quotaResult);
                return;
            }

            // 3. 添加配额信息到响应头
            if (_options.IncludeQuotaHeaders)
            {
                AddQuotaHeaders(context, quotaResult);
            }

            // 4. 继续处理请求
            await _next(context);

            // 5. 记录成功使用
            var responseTime = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
            await RecordUsageAsync(freeRouteService, routeId.Value, clientIp, method, path, 
                context.Response.StatusCode, responseTime, userAgent, userId);
        }
        catch (Exception ex)
        {
            processingException = ex;
            _logger.LogError(ex, "Error in free route quota middleware for RouteId: {RouteId}, IP: {ClientIp}, Path: {Path}", 
                routeId, clientIp, path);

            if (_options.AllowOnError)
            {
                await _next(context);
            }
            else
            {
                await HandleErrorAsync(context, ex);
                return;
            }
        }
        finally
        {
            // 记录失败的使用（如果有异常且允许继续处理）
            if (processingException != null && _options.AllowOnError && routeId.HasValue)
            {
                try
                {
                    var responseTime = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
                    await RecordUsageAsync(freeRouteService, routeId.Value, clientIp, method, path, 
                        context.Response.StatusCode, responseTime, userAgent, userId);
                }
                catch (Exception recordEx)
                {
                    _logger.LogWarning(recordEx, "Failed to record usage after error for RouteId: {RouteId}", routeId);
                }
            }
        }
    }

    /// <summary>
    /// 从请求中获取路由ID
    /// </summary>
    private async Task<Guid?> GetRouteIdFromRequestAsync(HttpContext context, string path, string method)
    {
        // 缓存键基于路径和方法
        var cacheKey = $"route_id_{path}_{method}";
        
        if (_cache.TryGetValue(cacheKey, out Guid? cachedRouteId))
        {
            return cachedRouteId;
        }

        try
        {
            // 这里需要根据实际的路由匹配逻辑来获取路由ID
            // 可以通过路由表、数据库查询或其他方式获取
            // 暂时返回null，实际实现时需要注入路由服务来查询
            
            // 从路由数据中获取路由ID（如果有的话）
            if (context.GetRouteData()?.Values.TryGetValue("routeId", out var routeIdValue) == true)
            {
                if (Guid.TryParse(routeIdValue?.ToString(), out var routeId))
                {
                    // 缓存结果
                    _cache.Set(cacheKey, (Guid?)routeId, TimeSpan.FromMinutes(5));
                    return routeId;
                }
            }

            // 缓存null结果，避免重复查询
            _cache.Set(cacheKey, (Guid?)null, TimeSpan.FromMinutes(1));
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get route ID for path: {Path}, method: {Method}", path, method);
            return null;
        }
    }

    /// <summary>
    /// 使用缓存检查IP访问权限
    /// </summary>
    private async Task<IpAccessResult> CheckIpAccessWithCacheAsync(
        IFreeRouteService freeRouteService, Guid routeId, string clientIp)
    {
        var cacheKey = $"ip_access_{routeId}_{clientIp}";
        
        if (_cache.TryGetValue(cacheKey, out IpAccessResult? cachedResult) && cachedResult != null)
        {
            return cachedResult;
        }

        var result = await freeRouteService.CheckIpAccessAsync(routeId, clientIp);

        // 缓存结果
        var cacheExpiration = result.IsAllowed 
            ? TimeSpan.FromSeconds(_options.IpCacheExpirationSeconds)
            : TimeSpan.FromSeconds(60); // 拒绝访问的结果缓存时间较短

        _cache.Set(cacheKey, result, cacheExpiration);

        return result;
    }

    /// <summary>
    /// 使用缓存检查配额
    /// </summary>
    private async Task<QuotaCheckResult> CheckQuotaWithCacheAsync(
        IFreeRouteService freeRouteService, Guid routeId, string clientIp, Guid? userId)
    {
        var cacheKey = $"quota_check_{routeId}_{clientIp}_{userId}";
        
        if (_cache.TryGetValue(cacheKey, out QuotaCheckResult? cachedResult) && cachedResult != null)
        {
            return cachedResult;
        }

        var result = await freeRouteService.CheckQuotaAsync(routeId, clientIp, userId);

        // 缓存结果，配额检查结果缓存时间较短以保证准确性
        _cache.Set(cacheKey, result, TimeSpan.FromSeconds(_options.QuotaCacheExpirationSeconds));

        return result;
    }

    /// <summary>
    /// 记录使用情况
    /// </summary>
    private async Task RecordUsageAsync(
        IFreeRouteService freeRouteService, 
        Guid routeId, 
        string clientIp, 
        string method, 
        string path, 
        int statusCode, 
        long responseTime, 
        string? userAgent, 
        Guid? userId)
    {
        try
        {
            await freeRouteService.RecordUsageAsync(
                routeId, clientIp, method, path, statusCode, responseTime, userAgent, userId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to record usage for RouteId: {RouteId}, IP: {ClientIp}", routeId, clientIp);
        }
    }

    /// <summary>
    /// 添加配额信息到响应头
    /// </summary>
    private void AddQuotaHeaders(HttpContext context, QuotaCheckResult quotaResult)
    {
        try
        {
            context.Response.Headers.Add("X-Quota-Limit", quotaResult.QuotaLimit.ToString());
            context.Response.Headers.Add("X-Quota-Remaining", quotaResult.RemainingQuota.ToString());
            context.Response.Headers.Add("X-Quota-Used", quotaResult.CurrentUsageCount.ToString());
            
            if (quotaResult.ResetTime.HasValue)
            {
                var resetTimestamp = ((DateTimeOffset)quotaResult.ResetTime.Value).ToUnixTimeSeconds();
                context.Response.Headers.Add("X-Quota-Reset", resetTimestamp.ToString());
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to add quota headers");
        }
    }

    /// <summary>
    /// 处理IP访问被拒绝的情况
    /// </summary>
    private async Task HandleIpAccessDeniedAsync(HttpContext context, string clientIp, string path, string? reason)
    {
        _logger.LogWarning("IP access denied for IP: {ClientIp}, Path: {Path}, Reason: {Reason}", 
            clientIp, path, reason);

        context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = "Access Denied",
            message = _options.IpAccessDeniedMessage,
            reason = reason,
            statusCode = 403,
            timestamp = DateTime.UtcNow.ToString("O"),
            path = path
        };

        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }

    /// <summary>
    /// 处理配额超出的情况
    /// </summary>
    private async Task HandleQuotaExceededAsync(HttpContext context, string clientIp, string path, QuotaCheckResult quotaResult)
    {
        _logger.LogWarning("Quota exceeded for IP: {ClientIp}, Path: {Path}, Used: {Used}/{Limit}", 
            clientIp, path, quotaResult.CurrentUsageCount, quotaResult.QuotaLimit);

        context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
        context.Response.ContentType = "application/json";

        // 添加配额信息到响应头
        if (_options.IncludeQuotaHeaders)
        {
            AddQuotaHeaders(context, quotaResult);
        }

        var response = new
        {
            error = "Quota Exceeded",
            message = _options.QuotaExceededMessage,
            reason = quotaResult.RejectionReason,
            quota = new
            {
                limit = quotaResult.QuotaLimit,
                used = quotaResult.CurrentUsageCount,
                remaining = quotaResult.RemainingQuota,
                resetTime = quotaResult.ResetTime?.ToString("O")
            },
            statusCode = 429,
            timestamp = DateTime.UtcNow.ToString("O"),
            path = path
        };

        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }

    /// <summary>
    /// 处理中间件错误
    /// </summary>
    private async Task HandleErrorAsync(HttpContext context, Exception ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = "Internal Server Error",
            message = "An error occurred while checking free route quota.",
            statusCode = 500,
            timestamp = DateTime.UtcNow.ToString("O")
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
    /// 从请求中获取用户ID
    /// </summary>
    private Guid? GetUserId(HttpContext context)
    {
        try
        {
            // 从JWT token中获取用户ID
            var userIdClaim = context.User?.FindFirst("sub") ?? context.User?.FindFirst("userId");
            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return userId;
            }

            // 从自定义头部获取
            var userIdHeader = context.Request.Headers["X-User-ID"].FirstOrDefault();
            if (!string.IsNullOrEmpty(userIdHeader) && Guid.TryParse(userIdHeader, out var userIdFromHeader))
            {
                return userIdFromHeader;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to get user ID from request");
            return null;
        }
    }
}

/// <summary>
/// 免费路由配额中间件扩展方法
/// </summary>
public static class FreeRouteQuotaMiddlewareExtensions
{
    /// <summary>
    /// 添加免费路由配额中间件配置
    /// </summary>
    public static IServiceCollection AddFreeRouteQuota(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // 注册配置选项
        services.Configure<FreeRouteQuotaOptions>(
            configuration.GetSection("FreeRouteQuota"));

        return services;
    }

    /// <summary>
    /// 添加免费路由配额中间件配置（使用委托配置）
    /// </summary>
    public static IServiceCollection AddFreeRouteQuota(
        this IServiceCollection services,
        Action<FreeRouteQuotaOptions> configureOptions)
    {
        services.Configure(configureOptions);
        return services;
    }

    /// <summary>
    /// 使用免费路由配额中间件
    /// </summary>
    /// <param name="builder">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseFreeRouteQuota(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<FreeRouteQuotaMiddleware>();
    }
}