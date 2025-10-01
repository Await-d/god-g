// // ******************************************************************
// //       /\ /|       @file       DependencyInjection.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 19:18
// //    *(__\_\        @Copyright  Copyright (c) , 2025-03-29 12:03 Await
// // ******************************************************************

using System.Reflection;
using Application.Auth;
using Microsoft.Extensions.DependencyInjection;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Application.Analytics.Services;
using GodApi.Application.Auth;
using GodApi.Application.Common;
using GodApi.Application.Content;
using GodApi.Application.Content.Extensions;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Content.Services;
using GodApi.Application.Portal.Interfaces;
using GodApi.Application.Portal.Services;
using GodApi.Domain.Services.Access;
using GodApi.Domain.Services.Analytics;
using GodApi.Infrastructure.Common.Commands;
using GodApi.Infrastructure.Common.Queries;
using GodApi.Infrastructure.CQRS;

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

        services.AddScoped<IRouteExecutionService, RouteExecutionService>();
        services.AddScoped<ICustomRouteService, CustomRouteService>();

        // 注册内容模块服务
        services.AddContentServices();

        // 注册用户服务
        services.AddScoped<IUserService, UserService>();
        // 注册认证应用服务
        services.AddScoped<IAuthProviderApplicationService, AuthProviderApplicationService>();

        services.AddScoped<IUserApplicationService, UserApplicationService>();

        services.AddScoped<IUserActivityService, UserActivityService>();
        
        services.AddScoped<IApiAccessAnalyticsService, ApiAccessAnalyticsService>();
        
        // 注册VIP权益配置管理服务
        services.AddScoped<VipBenefitConfigurationService>();
        
        // 注册VIP分析服务
        services.AddScoped<VipAnalyticsService>();

        // 注册门户服务
        services.AddScoped<IPortalApplicationService, PortalApplicationService>();

        // 注册Git认证应用服务
        services.AddScoped<GodApi.Infrastructure.Services.Git.GitAuthApplicationService>();

        // 注册激活码相关服务
        services.AddApplicationServices();

        ServiceCollectionExtensions.AddAutoMapper(services);
        return services;
    }


    /// <summary>
    /// 添加CQRS服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="assemblies">包含命令和查询处理程序的程序集</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddCqrs(this IServiceCollection services, params Assembly[] assemblies)
    {
        // 注册命令和查询分发器
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();

        // 自动注册命令和查询处理程序
        if (assemblies != null && assemblies.Length > 0) RegisterCommandAndQueryHandlers(services, assemblies);

        return services;
    }


    /// <summary>
    /// 注册命令和查询处理程序
    /// </summary>
    private static void RegisterCommandAndQueryHandlers(IServiceCollection services, Assembly[] assemblies)
    {
        // 注册命令处理程序
        RegisterCommandHandlers(services, assemblies);

        // 注册查询处理程序
        RegisterQueryHandlers(services, assemblies);
    }

    /// <summary>
    /// 注册命令处理程序
    /// </summary>
    private static void RegisterCommandHandlers(IServiceCollection services, Assembly[] assemblies)
    {
        // 查找所有不带返回值的命令处理程序
        var commandHandlerTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .Where(t => t.GetInterfaces().Any(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<>)));

        foreach (var handlerType in commandHandlerTypes)
        {
            var handlerInterfaces = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<>));

            foreach (var handlerInterface in handlerInterfaces) services.AddScoped(handlerInterface, handlerType);
        }

        // 查找所有带返回值的命令处理程序
        var commandWithResultHandlerTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .Where(t => t.GetInterfaces().Any(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>)));

        foreach (var handlerType in commandWithResultHandlerTypes)
        {
            var handlerInterfaces = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>));

            foreach (var handlerInterface in handlerInterfaces) services.AddScoped(handlerInterface, handlerType);
        }
    }

    /// <summary>
    /// 注册查询处理程序
    /// </summary>
    private static void RegisterQueryHandlers(IServiceCollection services, Assembly[] assemblies)
    {
        // 查找所有查询处理程序
        var queryHandlerTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .Where(t => t.GetInterfaces().Any(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)));

        foreach (var handlerType in queryHandlerTypes)
        {
            var handlerInterfaces = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>));

            foreach (var handlerInterface in handlerInterfaces) services.AddScoped(handlerInterface, handlerType);
        }
    }
}