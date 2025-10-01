using GodApi.Application.Content.Interfaces;
using GodApi.Application.Content.Services;
using GodApi.Application.Analytics.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GodApi.Application.Content.Extensions
{
    /// <summary>
    /// 内容模块服务注册扩展
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 添加内容模块的服务
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddContentServices(this IServiceCollection services)
        {
            // 注册路由服务
            services.AddScoped<IRouteService, RouteService>();
            
            // 注册免费路由应用服务
            services.AddScoped<IFreeRouteApplicationService, FreeRouteApplicationService>();
            
            // 注册免费路由分析服务
            services.AddScoped<IFreeRouteAnalyticsService, FreeRouteAnalyticsService>();

            return services;
        }
    }
}