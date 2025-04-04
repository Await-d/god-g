using Application.Auth;
using Microsoft.Extensions.DependencyInjection;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Application.Analytics.Services;
using GodApi.Application.Auth;
using GodApi.Application.Content;
using GodApi.Domain.Services.Content;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Content.Services;
using GodApi.Application.Routes.Interfaces;
using GodApi.Application.Routes.Services;
using GodApi.Domain.Services.Access;

namespace GodApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // 在AddDomainServices方法中添加随机内容选择服务的注册

        // 注册分析服务
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<IAuthApplicationService, AuthApplicationService>();

        // 注册媒体分类服务
        services.AddScoped<IMediaCategoryService, MediaCategoryService>();
        
        // 注册应用服务
        services.AddScoped<ICustomRouteService, CustomRouteService>();
        services.AddScoped<IFreeRouteApplicationService, FreeRouteApplicationService>();
        // 注册各个应用服务
        services.AddScoped<IContentApplicationService, ContentApplicationService>();
        // 注册路由模板服务
        services.AddScoped<GodApi.Application.Routes.Interfaces.IRouteTemplateService, GodApi.Application.Routes.Services.RouteTemplateService>();

        // 注册用户服务
        services.AddScoped<IUserService, UserService>();
        // 注册认证应用服务
        services.AddScoped<IAuthApplicationService, AuthApplicationService>();
        
        ServiceCollectionExtensions.AddAutoMapper(services);
        return services;
    }
}