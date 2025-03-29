using GodApi.Api.Middleware;

namespace GodApi.Api;

public class Startup
{
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // 注册API访问日志中间件
        app.UseMiddleware<ApiAccessLoggingMiddleware>();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}