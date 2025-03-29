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
using Microsoft.Extensions.Logging;
using Application.Auth;
using GodApi.Infrastructure.Repositories;

// using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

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
        // 注册认证服务
        services.AddScoped<GodApi.Domain.Services.Access.IAuthService, GodApi.Domain.Services.Access.AuthService>();

        // 注册VIP服务
        services.AddScoped<IVipService, VipService>();

        // 添加免费路由服务
        services.AddScoped<IFreeRouteService, FreeRouteService>();

        // 注册资源配额服务
        services.AddScoped<GodApi.Domain.Services.IResourceQuotaService, GodApi.Domain.Services.ResourceQuotaService>();

        // 注册路由模板服务
        services.AddScoped<GodApi.Application.Routes.Interfaces.IRouteTemplateService, GodApi.Application.Routes.Services.RouteTemplateService>();

        return services;
    }

    /// <summary>
    /// 添加应用服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        // 注册各个应用服务
        services.AddScoped<IContentApplicationService, ContentApplicationService>();
        // 注册各种服务
        services.AddScoped<GodApi.Domain.Services.Access.IResourceQuotaService, GodApi.Domain.Services.Access.ResourceQuotaService>();

        // 注册用户服务
        services.AddScoped<IUserService, UserService>();
        // 注册认证应用服务
        services.AddScoped<IAuthApplicationService, AuthApplicationService>();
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
        // 获取数据库提供程序配置
        var dbConfig = new DbProviderConfiguration();
        configuration.GetSection("Database").Bind(dbConfig);

        // 获取连接字符串
        var connectionString = configuration.GetConnectionString(dbConfig.ConnectionStringName);
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException($"未找到名为 {dbConfig.ConnectionStringName} 的连接字符串");
        }

        dbConfig.ConnectionString = connectionString;

        // 注册DbContext
        services.AddDbContext<GodApiDbContext>((serviceProvider, options) =>
        {
            ConfigureDbContext(options, dbConfig, serviceProvider);
        });

        return services;
    }

    /// <summary>
    /// 配置数据库上下文
    /// </summary>
    /// <param name="options">DbContext配置选项</param>
    /// <param name="dbConfig">数据库提供程序配置</param>
    /// <param name="serviceProvider">服务提供程序</param>
    private static void ConfigureDbContext(DbContextOptionsBuilder options, DbProviderConfiguration dbConfig, IServiceProvider serviceProvider)
    {
        // 启用敏感数据日志（如果配置为启用）
        if (dbConfig.EnableSensitiveDataLogging)
        {
            options.EnableSensitiveDataLogging();
        }

        // 启用详细错误（如果配置为启用）
        if (dbConfig.EnableDetailedErrors)
        {
            options.EnableDetailedErrors();
        }

        // 获取日志工厂
        var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
        if (loggerFactory != null)
        {
            options.UseLoggerFactory(loggerFactory);
        }

        // 根据提供程序类型配置数据库
        switch (dbConfig.ProviderType)
        {
            case DbProviderType.SQLite:
                ConfigureSqlite(options, dbConfig);
                break;
            case DbProviderType.SqlServer:
                ConfigureSqlServer(options, dbConfig);
                break;
            case DbProviderType.PostgreSQL:
                ConfigurePostgreSql(options, dbConfig);
                break;
            case DbProviderType.MySQL:
                ConfigureMySql(options, dbConfig);
                break;
            case DbProviderType.InMemory:
                ConfigureInMemory(options, dbConfig);
                break;
            default:
                throw new NotSupportedException($"不支持的数据库提供程序类型：{dbConfig.ProviderType}");
        }
    }

    /// <summary>
    /// 配置SQLite数据库
    /// </summary>
    private static void ConfigureSqlite(DbContextOptionsBuilder options, DbProviderConfiguration dbConfig)
    {
        var sqliteOptions = options.UseSqlite(
            dbConfig.ConnectionString,
            sqliteOptionsBuilder =>
            {
                // 设置迁移程序集
                if (!string.IsNullOrEmpty(dbConfig.MigrationsAssembly))
                {
                    sqliteOptionsBuilder.MigrationsAssembly(dbConfig.MigrationsAssembly);
                }

                // 设置命令超时
                if (dbConfig.CommandTimeout.HasValue)
                {
                    sqliteOptionsBuilder.CommandTimeout(dbConfig.CommandTimeout.Value);
                }
            });
    }

    /// <summary>
    /// 配置SQL Server数据库
    /// </summary>
    private static void ConfigureSqlServer(DbContextOptionsBuilder options, DbProviderConfiguration dbConfig)
    {
        options.UseSqlServer(
            dbConfig.ConnectionString,
            sqlServerOptionsBuilder =>
            {
                // 设置迁移程序集
                if (!string.IsNullOrEmpty(dbConfig.MigrationsAssembly))
                {
                    sqlServerOptionsBuilder.MigrationsAssembly(dbConfig.MigrationsAssembly);
                }

                // 设置命令超时
                if (dbConfig.CommandTimeout.HasValue)
                {
                    sqlServerOptionsBuilder.CommandTimeout(dbConfig.CommandTimeout.Value);
                }

                // 启用自动重试
                sqlServerOptionsBuilder.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            });
    }

    /// <summary>
    /// 配置PostgreSQL数据库
    /// </summary>
    private static void ConfigurePostgreSql(DbContextOptionsBuilder options, DbProviderConfiguration dbConfig)
    {
        options.UseNpgsql(
            dbConfig.ConnectionString,
            npgsqlOptionsBuilder =>
            {
                // 设置迁移程序集
                if (!string.IsNullOrEmpty(dbConfig.MigrationsAssembly))
                {
                    npgsqlOptionsBuilder.MigrationsAssembly(dbConfig.MigrationsAssembly);
                }

                // 设置命令超时
                if (dbConfig.CommandTimeout.HasValue)
                {
                    npgsqlOptionsBuilder.CommandTimeout(dbConfig.CommandTimeout.Value);
                }

                // 启用自动重试
                npgsqlOptionsBuilder.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
            });
    }

    /// <summary>
    /// 配置MySQL数据库
    /// </summary>
    private static void ConfigureMySql(DbContextOptionsBuilder options, DbProviderConfiguration dbConfig)
    {
        // MySQL支持暂未实现，由于版本兼容性问题
        throw new NotSupportedException("由于版本兼容性问题，MySQL数据库提供程序暂不支持");

        /*
        var serverVersion = ServerVersion.Parse(dbConfig.MySqlServerVersion);
        
        options.UseMySql(
            dbConfig.ConnectionString,
            serverVersion,
            mySqlOptionsBuilder =>
            {
                // 设置迁移程序集
                if (!string.IsNullOrEmpty(dbConfig.MigrationsAssembly))
                {
                    mySqlOptionsBuilder.MigrationsAssembly(dbConfig.MigrationsAssembly);
                }

                // 设置命令超时
                if (dbConfig.CommandTimeout.HasValue)
                {
                    mySqlOptionsBuilder.CommandTimeout(dbConfig.CommandTimeout.Value);
                }

                // 启用自动重试
                mySqlOptionsBuilder.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            });
        */
    }

    /// <summary>
    /// 配置内存数据库
    /// </summary>
    private static void ConfigureInMemory(DbContextOptionsBuilder options, DbProviderConfiguration dbConfig)
    {
        // 使用内存数据库，主要用于测试
        options.UseInMemoryDatabase(dbConfig.ConnectionString ?? "GodApi");
    }

    /// <summary>
    /// 添加仓储
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // 注册工作单元
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // 注册内容仓储
        services.AddScoped<IContentRepository, ContentRepository>();

        // 注册用户仓储
        services.AddScoped<IUserRepository, UserRepository>();

        // 注册资源使用情况仓储
        services.AddScoped<IUserResourceUsageRepository, UserResourceUsageRepository>();

        // 注册VIP订阅仓储
        services.AddScoped<IVipSubscriptionRepository, VipSubscriptionRepository>();

        // 注册自定义路由仓储
        services.AddScoped<ICustomRouteRepository, CustomRouteRepository>();

        // 注册媒体文件仓储
        services.AddScoped<IMediaFileRepository, MediaFileRepository>();

        // 注册系统指标仓储
        services.AddScoped<ISystemMetricRepository, SystemMetricRepository>();

        // 注册API访问日志仓储
        services.AddScoped<IApiAccessLogRepository, ApiAccessLogRepository>();

        // 注册媒体分类仓储
        services.AddScoped<IMediaCategoryRepository, GodApi.Infrastructure.Data.Repositories.MediaCategoryRepository>();

        // 注册路由模板仓储
        services.AddScoped<IRouteTemplateRepository, RouteTemplateRepository>();

        // 注册免费路由仓储
        services.AddScoped<IFreeRouteRepository, FreeRouteRepository>();

        // 注册路由审核仓储
        services.AddScoped<IRouteReviewRepository, RouteReviewRepository>();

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