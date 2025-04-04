using Microsoft.Extensions.DependencyInjection;
using GodApi.Application.Analytics.Mapping;
using GodApi.Application.Content.Mapping;
using GodApi.Application.Routes.Interfaces;
using GodApi.Application.Routes.Services;

namespace GodApi.Application;

/// <summary>
/// 服务集合扩展
/// </summary>
public static class ServiceCollectionExtensions
{

    public static IServiceCollection AddAutoMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(config =>
        {
            // ... existing profiles ...

            // 添加分析模块映射配置
            config.AddProfile<AnalyticsMappingProfile>();

            // 添加内容模块映射配置
            config.AddProfile<ContentMappingProfile>();
        });

        return services;
    }
}