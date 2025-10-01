using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using GodApi.Application.Security.Interfaces;

namespace GodApi.Api.Middleware;

/// <summary>
/// 安全日志中间件配置选项
/// </summary>
public class SecurityLoggingOptions
{
    /// <summary>
    /// 是否启用安全日志记录
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// 是否记录请求体
    /// </summary>
    public bool LogRequestBody { get; set; } = false;

    /// <summary>
    /// 是否记录响应体
    /// </summary>
    public bool LogResponseBody { get; set; } = false;

    /// <summary>
    /// 最大请求体记录大小（字节）
    /// </summary>
    public int MaxRequestBodySize { get; set; } = 32 * 1024; // 32KB

    /// <summary>
    /// 最大响应体记录大小（字节）
    /// </summary>
    public int MaxResponseBodySize { get; set; } = 32 * 1024; // 32KB

    /// <summary>
    /// 需要记录的HTTP状态码列表
    /// </summary>
    public int[] LoggedStatusCodes { get; set; } = { 400, 401, 403, 404, 429, 500, 502, 503 };

    /// <summary>
    /// 排除的路径列表（不进行安全日志记录）
    /// </summary>
    public string[] ExcludedPaths { get; set; } = { "/health", "/swagger", "/favicon.ico" };

    /// <summary>
    /// 慢请求阈值（毫秒）
    /// </summary>
    public int SlowRequestThresholdMs { get; set; } = 10000; // 10秒

    /// <summary>
    /// 敏感头部字段（不记录这些头部的值）
    /// </summary>
    public string[] SensitiveHeaders { get; set; } = 
    { 
        "Authorization", 
        "Cookie", 
        "X-API-Key", 
        "X-Auth-Token",
        "X-Access-Token"
    };
}

/// <summary>
/// 安全日志中间件 - 记录安全相关的请求和事件
/// </summary>
public class SecurityLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityLoggingMiddleware> _logger;
    private readonly SecurityLoggingOptions _options;

    /// <summary>
    /// 初始化安全日志中间件
    /// </summary>
    public SecurityLoggingMiddleware(
        RequestDelegate next, 
        ILogger<SecurityLoggingMiddleware> logger,
        IOptions<SecurityLoggingOptions> options)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
    }

    /// <summary>
    /// 处理HTTP请求
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        var path = context.Request.Path.Value;
        
        // 检查是否为排除路径
        if (IsExcludedPath(path))
        {
            await _next(context);
            return;
        }

        var startTime = DateTime.UtcNow;
        var requestId = context.TraceIdentifier;
        var clientIp = GetClientIpAddress(context);

        // 记录请求开始
        await LogRequestStartAsync(context, requestId, clientIp);

        // 准备记录响应体（如果需要）
        var originalBodyStream = context.Response.Body;
        using var responseBodyStream = new MemoryStream();

        try
        {
            if (_options.LogResponseBody)
            {
                context.Response.Body = responseBodyStream;
            }

            await _next(context);

            var duration = DateTime.UtcNow - startTime;

            // 记录请求完成
            await LogRequestCompleteAsync(context, requestId, clientIp, duration, responseBodyStream);
        }
        catch (Exception ex)
        {
            var duration = DateTime.UtcNow - startTime;
            
            // 记录异常
            await LogRequestExceptionAsync(context, requestId, clientIp, duration, ex);
            
            throw; // 重新抛出异常
        }
        finally
        {
            if (_options.LogResponseBody && responseBodyStream.Length > 0)
            {
                responseBodyStream.Seek(0, SeekOrigin.Begin);
                await responseBodyStream.CopyToAsync(originalBodyStream);
            }
        }
    }

    /// <summary>
    /// 记录请求开始
    /// </summary>
    private async Task LogRequestStartAsync(HttpContext context, string requestId, string clientIp)
    {
        var request = context.Request;
        
        var logData = new
        {
            EventType = "RequestStart",
            RequestId = requestId,
            Timestamp = DateTime.UtcNow,
            ClientIp = clientIp,
            Method = request.Method,
            Path = request.Path.Value,
            QueryString = request.QueryString.Value,
            UserAgent = request.Headers["User-Agent"].ToString(),
            Referer = request.Headers["Referer"].ToString(),
            Headers = GetSafeHeaders(request.Headers),
            RequestBody = _options.LogRequestBody ? await GetRequestBodyAsync(request) : null,
            ContentType = request.ContentType,
            ContentLength = request.ContentLength,
            Protocol = request.Protocol,
            Scheme = request.Scheme,
            Host = request.Host.Value,
            IsHttps = request.IsHttps
        };

        _logger.LogInformation("Security Request Start: {LogData}", JsonSerializer.Serialize(logData));
    }

    /// <summary>
    /// 记录请求完成
    /// </summary>
    private async Task LogRequestCompleteAsync(
        HttpContext context, 
        string requestId, 
        string clientIp, 
        TimeSpan duration,
        MemoryStream responseBodyStream)
    {
        var response = context.Response;
        
        var logData = new
        {
            EventType = "RequestComplete",
            RequestId = requestId,
            Timestamp = DateTime.UtcNow,
            ClientIp = clientIp,
            StatusCode = response.StatusCode,
            Duration = duration.TotalMilliseconds,
            ResponseHeaders = GetSafeHeaders(response.Headers),
            ResponseBody = _options.LogResponseBody ? await GetResponseBodyAsync(responseBodyStream) : null,
            ContentType = response.ContentType,
            ContentLength = response.ContentLength,
            IsSlowRequest = duration.TotalMilliseconds > _options.SlowRequestThresholdMs,
            IsSecurityRelevant = IsSecurityRelevantStatusCode(response.StatusCode)
        };

        var logLevel = GetLogLevel(response.StatusCode, duration);
        _logger.Log(logLevel, "Security Request Complete: {LogData}", JsonSerializer.Serialize(logData));

        // 记录特殊的安全事件
        await LogSecurityEventsAsync(context, requestId, clientIp, response.StatusCode);
    }

    /// <summary>
    /// 记录请求异常
    /// </summary>
    private async Task LogRequestExceptionAsync(
        HttpContext context, 
        string requestId, 
        string clientIp, 
        TimeSpan duration, 
        Exception exception)
    {
        var logData = new
        {
            EventType = "RequestException",
            RequestId = requestId,
            Timestamp = DateTime.UtcNow,
            ClientIp = clientIp,
            Duration = duration.TotalMilliseconds,
            ExceptionType = exception.GetType().Name,
            ExceptionMessage = exception.Message,
            StackTrace = exception.StackTrace,
            Path = context.Request.Path.Value,
            Method = context.Request.Method
        };

        _logger.LogError("Security Request Exception: {LogData}", JsonSerializer.Serialize(logData));
    }

    /// <summary>
    /// 记录特定的安全事件
    /// </summary>
    private async Task LogSecurityEventsAsync(HttpContext context, string requestId, string clientIp, int statusCode)
    {
        // 记录认证失败
        if (statusCode == 401)
        {
            await LogSecurityEventAsync("AuthenticationFailure", context, requestId, clientIp, 
                "Authentication failed for request");
        }
        // 记录授权失败
        else if (statusCode == 403)
        {
            await LogSecurityEventAsync("AuthorizationFailure", context, requestId, clientIp, 
                "Authorization failed for request");
        }
        // 记录频率限制触发
        else if (statusCode == 429)
        {
            await LogSecurityEventAsync("RateLimitExceeded", context, requestId, clientIp, 
                "Rate limit exceeded for request");
        }
        // 记录可疑的请求模式
        else if (statusCode >= 400 && statusCode < 500)
        {
            var path = context.Request.Path.Value?.ToLower();
            if (path != null && (path.Contains("admin") || path.Contains("config") || path.Contains("debug")))
            {
                await LogSecurityEventAsync("SuspiciousRequest", context, requestId, clientIp, 
                    $"Suspicious request to sensitive path: {path}");
            }
        }
    }

    /// <summary>
    /// 记录安全事件
    /// </summary>
    private async Task LogSecurityEventAsync(
        string eventType, 
        HttpContext context, 
        string requestId, 
        string clientIp, 
        string description)
    {
        var logData = new
        {
            EventType = eventType,
            RequestId = requestId,
            Timestamp = DateTime.UtcNow,
            ClientIp = clientIp,
            Path = context.Request.Path.Value,
            Method = context.Request.Method,
            UserAgent = context.Request.Headers["User-Agent"].ToString(),
            Description = description,
            Severity = GetEventSeverity(eventType)
        };

        _logger.LogWarning("Security Event: {LogData}", JsonSerializer.Serialize(logData));
    }

    /// <summary>
    /// 获取客户端IP地址
    /// </summary>
    private static string GetClientIpAddress(HttpContext context)
    {
        var xForwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xForwardedFor))
        {
            return xForwardedFor.Split(',')[0].Trim();
        }

        var xRealIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xRealIp))
        {
            return xRealIp;
        }

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    /// <summary>
    /// 获取安全的头部信息（过滤敏感信息）
    /// </summary>
    private Dictionary<string, string> GetSafeHeaders(IHeaderDictionary headers)
    {
        var safeHeaders = new Dictionary<string, string>();
        
        foreach (var header in headers)
        {
            var isSensitive = _options.SensitiveHeaders.Contains(header.Key, StringComparer.OrdinalIgnoreCase);
            safeHeaders[header.Key] = isSensitive ? "[REDACTED]" : header.Value.ToString();
        }

        return safeHeaders;
    }

    /// <summary>
    /// 获取请求体内容
    /// </summary>
    private async Task<string> GetRequestBodyAsync(HttpRequest request)
    {
        if (request.ContentLength == 0 || request.ContentLength > _options.MaxRequestBodySize)
        {
            return null;
        }

        try
        {
            request.EnableBuffering();
            var buffer = new byte[Convert.ToInt32(request.ContentLength)];
            await request.Body.ReadAsync(buffer, 0, buffer.Length);
            request.Body.Position = 0;

            return Encoding.UTF8.GetString(buffer);
        }
        catch
        {
            return "[ERROR READING BODY]";
        }
    }

    /// <summary>
    /// 获取响应体内容
    /// </summary>
    private async Task<string> GetResponseBodyAsync(MemoryStream responseBodyStream)
    {
        if (responseBodyStream.Length == 0 || responseBodyStream.Length > _options.MaxResponseBodySize)
        {
            return null;
        }

        try
        {
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            
            return responseBody;
        }
        catch
        {
            return "[ERROR READING BODY]";
        }
    }

    /// <summary>
    /// 检查是否为排除路径
    /// </summary>
    private bool IsExcludedPath(string path)
    {
        if (string.IsNullOrEmpty(path))
            return false;

        return _options.ExcludedPaths.Any(excludedPath =>
            path.StartsWith(excludedPath, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 检查状态码是否与安全相关
    /// </summary>
    private bool IsSecurityRelevantStatusCode(int statusCode)
    {
        return _options.LoggedStatusCodes.Contains(statusCode);
    }

    /// <summary>
    /// 获取日志级别
    /// </summary>
    private LogLevel GetLogLevel(int statusCode, TimeSpan duration)
    {
        if (statusCode >= 500)
            return LogLevel.Error;
        
        if (statusCode == 401 || statusCode == 403 || statusCode == 429)
            return LogLevel.Warning;
        
        if (duration.TotalMilliseconds > _options.SlowRequestThresholdMs)
            return LogLevel.Warning;
        
        if (statusCode >= 400)
            return LogLevel.Information;

        return LogLevel.Debug;
    }

    /// <summary>
    /// 获取事件严重程度
    /// </summary>
    private string GetEventSeverity(string eventType)
    {
        return eventType switch
        {
            "AuthenticationFailure" => "Medium",
            "AuthorizationFailure" => "Medium",
            "RateLimitExceeded" => "Low",
            "SuspiciousRequest" => "High",
            _ => "Low"
        };
    }
}