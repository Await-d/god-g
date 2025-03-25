using Microsoft.AspNetCore.Builder;

namespace GodApi.Api.Extensions
{
    /// <summary>
    /// 应用程序构建器扩展
    /// </summary>
    public static class ApplicationBuilderExtensions
    {
        /// <summary>
        /// 映射OpenAPI/Swagger端点
        /// </summary>
        /// <param name="app">应用程序构建器</param>
        /// <returns>应用程序构建器</returns>
        public static IApplicationBuilder MapOpenApi(this IApplicationBuilder app)
        {
            // 启用Swagger中间件
            app.UseSwagger();
            
            // 启用SwaggerUI中间件
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "GodApi API v1");
                options.RoutePrefix = string.Empty; // 将Swagger UI设置为应用程序根目录
                options.DocumentTitle = "GodApi API 文档";
                
                // 自定义Swagger UI
                options.EnableDeepLinking();
                options.DisplayRequestDuration();
                options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            });
            
            return app;
        }
    }
} 