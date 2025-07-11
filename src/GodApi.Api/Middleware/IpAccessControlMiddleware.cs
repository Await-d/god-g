using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Net;
using GodApi.Domain.Services.Security;

namespace GodApi.Api.Middleware;

/// <summary>
/// IP访问控制中间件
/// 提供基于IP白名单/黑名单的访问控制功能
/// </summary>
public class IpAccessControlMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<IpAccessControlMiddleware> _logger;
    private readonly IMemoryCache _cache;
    private readonly IpAccessControlOptions _options;

    public IpAccessControlMiddleware(
        RequestDelegate next,
        ILogger<IpAccessControlMiddleware> logger,
        IMemoryCache cache,
        IOptions<IpAccessControlOptions> options)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task InvokeAsync(HttpContext context, IIpAccessControlService ipAccessControlService)
    {
        // 如果中间件被禁用，直接跳过
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        // 获取客户端真实IP地址
        var clientIp = GetClientIpAddress(context);
        
        if (string.IsNullOrEmpty(clientIp))
        {
            _logger.LogWarning("无法获取客户端IP地址，跳过IP访问控制检查");
            await _next(context);
            return;
        }

        // 检查是否为排除的路径
        if (IsExcludedPath(context.Request.Path))
        {
            await _next(context);
            return;
        }

        try
        {
            // 检查IP是否被允许访问（使用缓存优化）
            var isAllowed = await IsIpAllowedWithCacheAsync(clientIp, ipAccessControlService);
            
            if (!isAllowed)
            {
                // 记录被拒绝的访问
                _logger.LogWarning("IP {ClientIp} 被拒绝访问 {Path} {Method}", 
                    clientIp, context.Request.Path, context.Request.Method);
                
                // 返回403 Forbidden
                await HandleForbiddenAsync(context, clientIp);
                return;
            }

            // IP被允许，继续处理请求
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "IP访问控制检查过程中发生错误，IP: {ClientIp}", clientIp);
            
            // 发生错误时的策略：根据配置决定是允许还是拒绝
            if (_options.AllowOnError)
            {
                await _next(context);
            }
            else
            {
                await HandleErrorAsync(context, ex);
            }
        }
    }

    /// <summary>
    /// 获取客户端真实IP地址
    /// 支持代理和负载均衡器
    /// </summary>
    private string GetClientIpAddress(HttpContext context)
    {
        // 检查自定义头部
        foreach (var headerName in _options.TrustedHeaders)
        {
            if (context.Request.Headers.TryGetValue(headerName, out var headerValue))
            {
                var ip = headerValue.FirstOrDefault();
                if (!string.IsNullOrEmpty(ip) && IsValidIpAddress(ip))
                {
                    return ip;
                }
            }
        }

        // 检查标准的转发头部
        var xForwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xForwardedFor))
        {
            // X-Forwarded-For 可能包含多个IP，取第一个
            var firstIp = xForwardedFor.Split(',')[0].Trim();
            if (IsValidIpAddress(firstIp))
            {
                return firstIp;
            }
        }

        // 检查 X-Real-IP
        var xRealIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xRealIp) && IsValidIpAddress(xRealIp))
        {
            return xRealIp;
        }

        // 最后使用连接的远程IP
        return context.Connection.RemoteIpAddress?.ToString();
    }

    /// <summary>
    /// 验证IP地址格式
    /// </summary>
    private static bool IsValidIpAddress(string ipAddress)
    {
        return IPAddress.TryParse(ipAddress, out _);
    }

    /// <summary>
    /// 检查是否为排除的路径
    /// </summary>
    private bool IsExcludedPath(PathString path)
    {
        return _options.ExcludedPaths.Any(excludedPath => 
            path.StartsWithSegments(excludedPath, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 使用缓存优化的IP检查
    /// </summary>
    private async Task<bool> IsIpAllowedWithCacheAsync(string clientIp, IIpAccessControlService ipAccessControlService)
    {
        var cacheKey = $"ip_access_{clientIp}";
        
        if (_cache.TryGetValue(cacheKey, out bool cachedResult))
        {
            return cachedResult;
        }

        // 执行实际的IP检查
        var isAllowed = await ipAccessControlService.IsIpAllowedAsync(
            clientIp, 
            _options.DefaultAllow);

        // 缓存结果
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_options.CacheExpirationSeconds),
            SlidingExpiration = TimeSpan.FromSeconds(_options.CacheSlidingExpirationSeconds),
            Priority = CacheItemPriority.High
        };

        _cache.Set(cacheKey, isAllowed, cacheOptions);

        return isAllowed;
    }

    /// <summary>
    /// 处理被禁止的访问
    /// </summary>
    private async Task HandleForbiddenAsync(HttpContext context, string clientIp)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = "Access Forbidden",
            message = "Your IP address is not allowed to access this resource.",
            statusCode = 403,
            timestamp = DateTime.UtcNow,
            path = context.Request.Path.Value
        };

        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }

    /// <summary>
    /// 处理检查过程中的错误
    /// </summary>
    private async Task HandleErrorAsync(HttpContext context, Exception ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = "Internal Server Error",
            message = "An error occurred while checking access permissions.",
            statusCode = 500,
            timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }
}

/// <summary>
/// IP访问控制中间件配置选项
/// </summary>
public class IpAccessControlOptions
{
    /// <summary>
    /// 是否启用IP访问控制
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 默认是否允许访问（当IP既不在白名单也不在黑名单时）
    /// </summary>
    public bool DefaultAllow { get; set; } = true;

    /// <summary>
    /// 发生错误时是否允许访问
    /// </summary>
    public bool AllowOnError { get; set; } = true;

    /// <summary>
    /// 缓存过期时间（秒）
    /// </summary>
    public int CacheExpirationSeconds { get; set; } = 300; // 5分钟

    /// <summary>
    /// 缓存滑动过期时间（秒）
    /// </summary>
    public int CacheSlidingExpirationSeconds { get; set; } = 60; // 1分钟

    /// <summary>
    /// 排除的路径（不进行IP检查）
    /// </summary>
    public List<string> ExcludedPaths { get; set; } = new()
    {
        "/health",
        "/swagger",
        "/api/health"
    };

    /// <summary>
    /// 受信任的代理头部（用于获取真实IP）
    /// </summary>
    public List<string> TrustedHeaders { get; set; } = new()
    {
        "CF-Connecting-IP", // Cloudflare
        "X-Forwarded-For",
        "X-Real-IP"
    };
}