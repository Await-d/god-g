using Microsoft.Extensions.DependencyInjection;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Application.Analytics.Services;
using GodApi.Domain.Services.Content;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Content.Services;

namespace GodApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // 在AddDomainServices方法中添加随机内容选择服务的注册
        // 在其他服务注册之后添加
        services.AddScoped<IRandomContentSelectionService, RandomContentSelectionService>();

        // 注册分析服务
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        // 注册媒体分类服务
        services.AddScoped<IMediaCategoryService, MediaCategoryService>();

        ServiceCollectionExtensions.AddAutoMapper(services);
        return services;
    }
}