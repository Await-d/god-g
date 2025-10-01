using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using GodApi.Api.Middleware;
using GodApi.Application.Security.Interfaces;
using GodApi.Application.Security.Services;
using GodApi.Infrastructure.Cache;
using GodApi.Domain.Services.Security;
using GodApi.Domain.Services.Analytics;
using GodApi.Domain.Services.Cache;

namespace GodApi.Api.Extensions;

/// <summary>
/// 安全中间件扩展方法
/// </summary>
public static class SecurityMiddlewareExtensions
{
    /// <summary>
    /// 注册安全服务到依赖注入容器
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddSecurityServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 注册安全应用服务
        services.AddScoped<ISecurityApplicationService, SecurityApplicationService>();

        // 配置IP访问控制选项
        services.Configure<IpAccessControlOptions>(
            configuration.GetSection("Security:IpAccessControl"));

        // 配置频率限制选项
        services.Configure<RateLimitOptions>(
            configuration.GetSection("Security:RateLimit"));

        // 注册安全缓存服务
        services.AddScoped<ICacheService, SecurityCacheService>();

        return services;
    }

    /// <summary>
    /// 使用完整的安全中间件管道
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseSecurityPipeline(this IApplicationBuilder app)
    {
        // 安全中间件的执行顺序很重要
        // 1. 首先进行IP访问控制（最基础的安全检查）
        app.UseIpAccessControl();

        // 2. 然后进行频率限制检查
        app.UseRateLimit();

        // 3. 安全日志记录（记录安全事件）
        app.UseSecurityLogging();

        return app;
    }


    /// <summary>
    /// 使用安全日志中间件
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseSecurityLogging(this IApplicationBuilder app)
    {
        return app.UseMiddleware<SecurityLoggingMiddleware>();
    }

    /// <summary>
    /// 使用开发环境安全配置
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseDevelopmentSecurity(this IApplicationBuilder app)
    {
        // 在开发环境中，可能需要放宽某些安全限制
        app.Use(async (context, next) =>
        {
            // 为开发环境添加特殊的安全头
            context.Response.Headers.Add("X-Security-Mode", "Development");
            await next.Invoke();
        });

        return app;
    }

    /// <summary>
    /// 使用生产环境安全配置
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseProductionSecurity(this IApplicationBuilder app)
    {
        // 在生产环境中，应用严格的安全策略
        app.Use(async (context, next) =>
        {
            // 添加安全头
            context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
            context.Response.Headers.Add("X-Frame-Options", "DENY");
            context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
            context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
            context.Response.Headers.Add("X-Security-Mode", "Production");

            await next.Invoke();
        });

        return app;
    }

    /// <summary>
    /// 使用安全健康检查端点
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseSecurityHealthChecks(this IApplicationBuilder app)
    {
        app.Map("/security/health", appBuilder =>
        {
            appBuilder.Run(async context =>
            {
                var securityService = context.RequestServices.GetService<ISecurityApplicationService>();
                
                try
                {
                    // 检查安全服务的健康状态
                    var config = await securityService.GetSecurityConfigAsync();
                    
                    var healthStatus = new
                    {
                        status = "healthy",
                        timestamp = DateTime.UtcNow,
                        securityConfig = new
                        {
                            ipAccessControlEnabled = config.EnableIpAccessControl,
                            rateLimitEnabled = config.EnableRateLimit,
                            accessLoggingEnabled = config.EnableAccessLogging
                        }
                    };

                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(healthStatus));
                }
                catch (Exception ex)
                {
                    context.Response.StatusCode = 503;
                    context.Response.ContentType = "application/json";
                    
                    var errorStatus = new
                    {
                        status = "unhealthy",
                        timestamp = DateTime.UtcNow,
                        error = ex.Message
                    };

                    await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(errorStatus));
                }
            });
        });

        return app;
    }

    /// <summary>
    /// 配置安全中间件的条件使用
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <param name="condition">条件函数</param>
    /// <param name="configure">配置动作</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseSecurityWhen(
        this IApplicationBuilder app, 
        Func<IServiceProvider, bool> condition,
        Action<IApplicationBuilder> configure)
    {
        return app.UseWhen(context => condition(context.RequestServices), configure);
    }

    /// <summary>
    /// 为特定路径配置安全策略
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <param name="pathMatch">路径匹配</param>
    /// <param name="configurePolicy">策略配置</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder MapSecurityPolicy(
        this IApplicationBuilder app,
        string pathMatch,
        Action<IApplicationBuilder> configurePolicy)
    {
        return app.Map(pathMatch, configurePolicy);
    }

    /// <summary>
    /// 使用安全事件监听器
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseSecurityEventListener(this IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            var startTime = DateTime.UtcNow;
            
            try
            {
                await next.Invoke();
            }
            catch (Exception ex)
            {
                // 记录安全相关的异常
                var logger = context.RequestServices.GetService<ILoggerFactory>()?.CreateLogger("SecurityMiddleware");
                logger?.LogError(ex, "Security-related error occurred for {Path} from {IpAddress}", 
                    context.Request.Path, context.Connection.RemoteIpAddress);
                throw;
            }
            finally
            {
                var duration = DateTime.UtcNow - startTime;
                
                // 如果请求处理时间过长，可能是安全攻击
                if (duration.TotalSeconds > 30)
                {
                    var logger = context.RequestServices.GetService<ILoggerFactory>()?.CreateLogger("SecurityMiddleware");
                    logger?.LogWarning("Slow request detected: {Path} from {IpAddress} took {Duration}ms", 
                        context.Request.Path, context.Connection.RemoteIpAddress, duration.TotalMilliseconds);
                }
            }
        });

        return app;
    }
}