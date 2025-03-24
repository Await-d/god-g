using System;
using System.Linq;
using System.Reflection;
using GodApi.Application.Common;
using GodApi.Application.Common.Commands;
using GodApi.Application.Common.Queries;
using GodApi.Application.Content;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services;
using GodApi.Domain.Services.Access;
using GodApi.Domain.Services.Analytics;
using GodApi.Domain.Services.Content;
using GodApi.Domain.Services.Creative;
using GodApi.Domain.Services.Route;
using GodApi.Infrastructure.CQRS;
using GodApi.Infrastructure.Data;
using GodApi.Infrastructure.Data.Repositories;
using GodApi.Infrastructure.DomainEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GodApi.Domain.Services.Cache;
using GodApi.Infrastructure.Cache;
using Microsoft.Extensions.Caching.Memory;

namespace GodApi.Infrastructure.Extensions;

/// <summary>
/// 服务集合扩展方法
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 添加领域事件服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="assemblies">包含领域事件处理程序的程序集</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddDomainEvents(this IServiceCollection services, params Assembly[] assemblies)
    {
        // 注册领域事件服务
        services.AddScoped<IDomainEventService, DomainEventService>();
        
        // 自动注册领域事件处理程序
        if (assemblies != null && assemblies.Length > 0)
        {
            RegisterDomainEventHandlers(services, assemblies);
        }
        
        return services;
    }
    
    /// <summary>
    /// 添加领域服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        // 注册各个领域服务
        services.AddScoped<IAccessService, AccessService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<IContentService, ContentService>();
        services.AddScoped<ICreativeService, CreativeService>();
        services.AddScoped<IRouteService, RouteService>();
        
        return services;
    }
    
    /// <summary>
    /// 添加应用服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // 注册各个应用服务
        services.AddScoped<IContentApplicationService, ContentApplicationService>();
        
        return services;
    }
    
    /// <summary>
    /// 添加数据库服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        // 注册DbContext
        services.AddDbContext<GodApiDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                });
        });
        
        return services;
    }
    
    /// <summary>
    /// 添加仓储服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // 注册工作单元
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        // 注册通用仓储
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        
        // 注册特定仓储
        services.AddScoped<IContentRepository, ContentRepository>();
        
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
        if (assemblies != null && assemblies.Length > 0)
        {
            RegisterCommandAndQueryHandlers(services, assemblies);
        }
        
        return services;
    }
    
    /// <summary>
    /// 添加缓存服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddCacheServices(this IServiceCollection services)
    {
        // 注册内存缓存服务
        services.AddMemoryCache();
        services.AddScoped<ICacheService, MemoryCacheService>();
        
        return services;
    }
    
    /// <summary>
    /// 注册领域事件处理程序
    /// </summary>
    private static void RegisterDomainEventHandlers(IServiceCollection services, Assembly[] assemblies)
    {
        // 查找所有领域事件处理程序类型
        var handlerTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .Where(t => t.GetInterfaces().Any(i => 
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>)));

        foreach (var handlerType in handlerTypes)
        {
            // 获取该处理程序实现的所有事件处理接口
            var handlerInterfaces = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>));

            foreach (var handlerInterface in handlerInterfaces)
            {
                // 为每个处理的事件类型注册处理程序
                services.AddScoped(handlerInterface, handlerType);
            }
        }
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

            foreach (var handlerInterface in handlerInterfaces)
            {
                services.AddScoped(handlerInterface, handlerType);
            }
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

            foreach (var handlerInterface in handlerInterfaces)
            {
                services.AddScoped(handlerInterface, handlerType);
            }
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

            foreach (var handlerInterface in handlerInterfaces)
            {
                services.AddScoped(handlerInterface, handlerType);
            }
        }
    }
} 