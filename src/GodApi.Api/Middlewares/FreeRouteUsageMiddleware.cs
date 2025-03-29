using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GodApi.Application.Routes.Interfaces;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Middlewares;

/// <summary>
/// 免费路由使用中间件
/// </summary>
/// <remarks>
/// 此中间件用于检查请求是否针对免费路由，并进行相应的访问控制与使用情况记录
/// </remarks>
public class FreeRouteUsageMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<FreeRouteUsageMiddleware> _logger;
    private readonly Dictionary<string, Guid> _pathToRouteIdCache;

    /// <summary>
    /// 初始化中间件
    /// </summary>
    /// <param name="next">请求处理管道中的下一个委托</param>
    /// <param name="logger">日志记录器</param>
    public FreeRouteUsageMiddleware(RequestDelegate next, ILogger<FreeRouteUsageMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _pathToRouteIdCache = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 处理HTTP请求
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    /// <param name="freeRouteService">免费路由服务</param>
    /// <param name="customRouteRepository">自定义路由仓储</param>
    public async Task InvokeAsync(
        HttpContext context,
        IFreeRouteService freeRouteService,
        ICustomRouteRepository customRouteRepository)
    {
        // 获取请求路径和IP地址
        string path = context.Request.Path.Value?.ToLowerInvariant();
        string ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        if (string.IsNullOrEmpty(path))
        {
            await _next(context);
            return;
        }

        // 尝试从缓存获取路由ID
        Guid routeId;
        if (!_pathToRouteIdCache.TryGetValue(path, out routeId))
        {
            // 获取所有活跃的路由
            var activeRoutes = await customRouteRepository.GetAllActiveAsync();
            var matchingRoute = activeRoutes.FirstOrDefault(r => r.Path.Equals(path, StringComparison.OrdinalIgnoreCase));

            if (matchingRoute == null)
            {
                await _next(context);
                return;
            }

            // 将路由ID添加到缓存
            routeId = matchingRoute.Id;
            _pathToRouteIdCache[path] = routeId;
        }

        // 检查是否为免费路由
        bool isFreeRoute = await freeRouteService.IsFreeRouteAsync(routeId);
        if (!isFreeRoute)
        {
            await _next(context);
            return;
        }

        // 获取用户ID（如果已认证）
        Guid? userId = null;
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }
        }

        // 检查访问是否允许
        bool accessAllowed = await freeRouteService.CheckFreeRouteAccessAllowedAsync(routeId, ipAddress, userId);
        if (!accessAllowed)
        {
            _logger.LogWarning("免费路由访问被拒绝，路由ID：{RouteId}，IP：{IpAddress}", routeId, ipAddress);
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            await context.Response.WriteAsJsonAsync(new
            {
                success = false,
                message = "免费路由访问超过限额或不满足访问条件"
            });
            return;
        }

        // 生成请求ID
        string requestId = Guid.NewGuid().ToString();

        // 保存原始响应体流的位置，以便后续恢复
        var originalBodyStream = context.Response.Body;

        try
        {
            // 执行下一个委托
            await _next(context);

            // 记录免费路由使用情况
            await freeRouteService.RecordFreeRouteUsageAsync(
                routeId,
                requestId,
                ipAddress,
                context.Request.Path,
                context.Request.Method,
                context.Response.StatusCode,
                userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理免费路由请求时发生错误，路由ID：{RouteId}", routeId);
            throw;
        }
    }
}

/// <summary>
/// 免费路由中间件扩展
/// </summary>
public static class FreeRouteUsageMiddlewareExtensions
{
    /// <summary>
    /// 添加免费路由使用中间件
    /// </summary>
    /// <param name="builder">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseFreeRouteUsage(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<FreeRouteUsageMiddleware>();
    }
}