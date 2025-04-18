using Microsoft.AspNetCore.Builder;

namespace GodApi.Api.Middleware
{
    /// <summary>
    /// 动态路由中间件扩展方法
    /// </summary>
    public static class DynamicRouteMiddlewareExtensions
    {
        /// <summary>
        /// 使用动态路由中间件
        /// </summary>
        /// <param name="app">应用程序构建器</param>
        /// <returns>应用程序构建器</returns>
        public static IApplicationBuilder UseDynamicRoutes(this IApplicationBuilder app)
        {
            return app.UseMiddleware<DynamicRouteMiddleware>();
        }
    }
}