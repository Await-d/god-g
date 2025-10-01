using Microsoft.Extensions.DependencyInjection;
using GodApi.Application.Analytics.Mapping;
using GodApi.Application.Analytics.Services;
using GodApi.Application.Content.Mapping;
using GodApi.Application.License.Interfaces;
using GodApi.Application.License.Services;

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

    /// <summary>
    /// 添加应用层服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // 注册VIP权益配置管理服务
        services.AddScoped<VipBenefitConfigurationService>();

        // 注册VIP分析服务
        services.AddScoped<VipAnalyticsService>();

        // 注册激活码服务
        services.AddScoped<IActivationCodeService, ActivationCodeService>();

        return services;
    }
}