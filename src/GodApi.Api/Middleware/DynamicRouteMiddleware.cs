// // ******************************************************************
// //       /\ /|       @file       DynamicRouteMiddleware.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 20:55
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-18 21:04 Await
// // ******************************************************************

using GodApi.Application.Content.Interfaces;
using GodApi.Domain.Models.Content;

namespace GodApi.Api.Middleware;

/// <summary>
/// 动态路由中间件
/// </summary>
public class DynamicRouteMiddleware
{
    private readonly ILogger<DynamicRouteMiddleware> _logger;
    private readonly RequestDelegate _next;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="next">请求委托</param>
    /// <param name="logger">日志记录器</param>
    public DynamicRouteMiddleware(RequestDelegate next, ILogger<DynamicRouteMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// 处理请求
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="routeExecutionService">路由执行服务</param>
    /// <returns>处理任务</returns>
    public async Task InvokeAsync(
        HttpContext context,
        ICustomRouteService customRouteService,
        IRouteExecutionService routeExecutionService)
    {
        // 获取请求路径
        var path = context.Request.Path.Value;
        
        // 过滤掉不需要检查的路径（提高性能）
        if (ShouldSkipPath(path))
        {
            await _next(context);
            return;
        }

        // 尝试去掉前导斜杠
        if (path.StartsWith("/")) path = path.Substring(1);

        try
        {
            // 检查是否存在匹配的自定义路由
            var route = await customRouteService.GetRouteByPathAsync(path);

            // 如果找不到路由，继续到下一个中间件
            if (route == null)
            {
                await _next(context);
                return;
            }

            _logger.LogInformation("找到动态路由: {Path}, 响应类型: {ResponseType}", path, route.ResponseType);

            // 提取查询参数
            var parameters = new Dictionary<string, string>();
            foreach (var queryParam in context.Request.Query) parameters[queryParam.Key] = queryParam.Value.ToString();

            // 尝试提取表单数据（如果是POST请求）
            if (context.Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase) &&
                context.Request.HasFormContentType)
                foreach (var formParam in context.Request.Form)
                    parameters[formParam.Key] = formParam.Value.ToString();

            // 提取请求相关信息
            Guid? userId = null;
            if (context.User?.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = context.User.FindFirst("sub") ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var parsedUserId)) userId = parsedUserId;
            }

            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            var userAgent = context.Request.Headers.UserAgent.ToString();
            var referrer = context.Request.Headers.Referer.ToString();

            // 执行路由
            var result = await routeExecutionService.ExecuteRouteAsync(
                path,
                parameters,
                userId,
                ipAddress,
                userAgent,
                referrer);

            // 根据响应类型设置响应
            await SetResponseBasedOnResult(context, result);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "动态路由不存在: {Path}", path);
            // 继续到下一个中间件，可能会到达404处理
            await _next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "没有权限访问动态路由: {Path}", path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("未授权访问: " + ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理动态路由时出错: {Path}", path);

            // 如果响应已经开始，我们不能再设置状态码，只能记录错误
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("处理路由时发生内部错误");
            }
        }
    }

    /// <summary>
    /// 根据路由执行结果设置HTTP响应
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    /// <param name="result">路由执行结果</param>
    /// <returns>处理任务</returns>
    private async Task SetResponseBasedOnResult(HttpContext context, Application.Content.DTOs.RouteResultDto result)
    {
        // 设置内容类型
        context.Response.ContentType = result.ContentType ?? "text/plain";

        // 根据响应类型处理
        switch (result.ResponseType)
        {
            case CustomRouteResponseType.Json:
                // 返回JSON内容
                await context.Response.WriteAsync(result.Content ?? result.JsonData ?? "{}");
                break;

            case CustomRouteResponseType.Html:
                // 返回HTML内容
                await context.Response.WriteAsync(result.Content ?? "");
                break;

            case CustomRouteResponseType.Text:
                // 返回纯文本内容
                await context.Response.WriteAsync(result.Content ?? "");
                break;

            case CustomRouteResponseType.Xml:
                // 返回XML内容
                await context.Response.WriteAsync(result.Content ?? "");
                break;

            case CustomRouteResponseType.Image:
                // 对于图片，我们应该重定向到文件URL或直接返回文件内容
                if (result.FilePaths != null && result.FilePaths.Count > 0)
                {
                    context.Response.Redirect(result.FilePaths[0]);
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync("找不到图片文件");
                }

                break;

            case CustomRouteResponseType.Video:
                // 对于视频，重定向到文件URL
                if (result.FilePaths != null && result.FilePaths.Count > 0)
                {
                    context.Response.Redirect(result.FilePaths[0]);
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync("找不到视频文件");
                }

                break;

            case CustomRouteResponseType.Audio:
                // 对于音频，重定向到文件URL
                if (result.FilePaths != null && result.FilePaths.Count > 0)
                {
                    context.Response.Redirect(result.FilePaths[0]);
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync("找不到音频文件");
                }

                break;

            case CustomRouteResponseType.FileStream:
                // 对于文件流，重定向到文件URL
                if (result.FilePaths != null && result.FilePaths.Count > 0)
                {
                    context.Response.Redirect(result.FilePaths[0]);
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync("找不到文件");
                }

                break;

            default:
                // 默认情况，返回文本内容
                await context.Response.WriteAsync(result.Content ?? "");
                break;
        }
    }
    
    /// <summary>
    /// 判断是否应该跳过路径检查（优化性能）
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <returns>是否跳过</returns>
    private static bool ShouldSkipPath(string path)
    {
        if (string.IsNullOrEmpty(path) || path == "/")
            return false;
            
        // 跳过API路由
        if (path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
            return true;
            
        // 跳过静态文件扩展名
        var staticExtensions = new[] 
        {
            ".css", ".js", ".png", ".jpg", ".jpeg", ".gif", ".ico", 
            ".svg", ".woff", ".woff2", ".ttf", ".eot", ".map", 
            ".json", ".xml", ".txt", ".pdf", ".zip", ".mp4", ".mp3"
        };
        
        return staticExtensions.Any(ext => path.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
    }
}