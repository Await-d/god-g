using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;

namespace GodApi.Api.Middleware;

/// <summary>
/// IP访问控制中间件扩展方法
/// </summary>
public static class IpAccessControlMiddlewareExtensions
{
    /// <summary>
    /// 添加IP访问控制中间件配置
    /// </summary>
    public static IServiceCollection AddIpAccessControl(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // 注册配置选项
        services.Configure<IpAccessControlOptions>(
            configuration.GetSection("IpAccessControl"));

        return services;
    }

    /// <summary>
    /// 添加IP访问控制中间件配置（使用委托配置）
    /// </summary>
    public static IServiceCollection AddIpAccessControl(
        this IServiceCollection services,
        Action<IpAccessControlOptions> configureOptions)
    {
        services.Configure(configureOptions);
        return services;
    }

    /// <summary>
    /// 使用IP访问控制中间件
    /// </summary>
    public static IApplicationBuilder UseIpAccessControl(this IApplicationBuilder app)
    {
        return app.UseMiddleware<IpAccessControlMiddleware>();
    }
}