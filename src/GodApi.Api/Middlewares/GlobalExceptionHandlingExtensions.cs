using Microsoft.AspNetCore.Builder;

namespace GodApi.Api.Middlewares;

/// <summary>
/// 全局异常处理扩展方法
/// </summary>
public static class GlobalExceptionHandlingExtensions
{
    /// <summary>
    /// 使用全局异常处理中间件
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
    }
} 