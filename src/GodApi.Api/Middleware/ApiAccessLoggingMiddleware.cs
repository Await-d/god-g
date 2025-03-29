using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using GodApi.Application.Analytics.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http.Extensions;

namespace GodApi.Api.Middleware;

/// <summary>
/// API访问日志中间件
/// </summary>
public class ApiAccessLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiAccessLoggingMiddleware> _logger;

    public ApiAccessLoggingMiddleware(
        RequestDelegate next,
        ILogger<ApiAccessLoggingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 跳过非API请求
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        var originalBodyStream = context.Response.Body;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            // 继续处理请求
            await _next(context);

            stopwatch.Stop();

            // 记录API访问日志
            await LogApiAccess(context, stopwatch.ElapsedMilliseconds);

            // 将响应复制到原始流
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理API请求时发生错误");
            throw;
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    private async Task LogApiAccess(HttpContext context, long responseTimeMs)
    {
        try
        {
            var analyticsService = context.RequestServices.GetRequiredService<IAnalyticsService>();

            // 获取API令牌ID
            Guid? apiTokenId = null;
            if (context.Items.TryGetValue("ApiTokenId", out var tokenIdObj) && tokenIdObj is Guid tokenId)
            {
                apiTokenId = tokenId;
            }

            // 获取路由路径
            var routePath = context.Request.Path.Value;

            // 获取HTTP方法
            var httpMethod = context.Request.Method;

            // 获取IP地址
            var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            // 获取用户代理
            var userAgent = context.Request.Headers["User-Agent"].ToString();

            // 获取状态码
            var statusCode = context.Response.StatusCode;

            // 地理位置信息(需要集成IP地理位置服务)
            var country = GetCountryFromIp(ipAddress);
            var city = GetCityFromIp(ipAddress);

            await analyticsService.LogApiAccessAsync(
                apiTokenId,
                routePath,
                httpMethod,
                ipAddress,
                userAgent,
                country,
                city,
                statusCode,
                responseTimeMs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "记录API访问日志时发生错误");
        }
    }

    // 简单实现，实际中应该集成IP地理位置服务
    private string GetCountryFromIp(string ipAddress)
    {
        // 实际生产环境应该集成IP地理位置服务，如MaxMind GeoIP2
        return "Unknown";
    }

    private string GetCityFromIp(string ipAddress)
    {
        // 实际生产环境应该集成IP地理位置服务，如MaxMind GeoIP2
        return "Unknown";
    }
}