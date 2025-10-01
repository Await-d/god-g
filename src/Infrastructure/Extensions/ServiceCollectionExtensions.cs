// // ******************************************************************
// //       /\ /|       @file       ServiceCollectionExtensions.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 19:19
// //    *(__\_\        @Copyright  Copyright (c) , 2025-03-24 20:03 Await
// // ******************************************************************

using System.Reflection;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Analytics;
using GodApi.Domain.Repositories.Auth;
using GodApi.Domain.Repositories.Security;
using GodApi.Domain.Services;
using GodApi.Domain.Services.Access;
using GodApi.Domain.Services.Analytics;
using GodApi.Domain.Services.Creative;
using GodApi.Domain.Services.Route;
using GodApi.Domain.Services.Security;
using GodApi.Domain.Services.Cache;
using GodApi.Domain.Services.Content;
using GodApi.Domain.Services.Git;
using GodApi.Infrastructure.Data;
using GodApi.Infrastructure.Data.Repositories;
using GodApi.Infrastructure.DomainEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GodApi.Infrastructure.Cache;
using GodApi.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using GodApi.Infrastructure.Repositories;
using GodApi.Domain.Repositories.Access;
using GodApi.Domain.Repositories.Git;
using GodApi.Domain.Repositories.License;
using GodApi.Domain.Services.License;
using GodApi.Infrastructure.Services.Git;
using GodApi.Infrastructure.Security;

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
        if (assemblies != null && assemblies.Length > 0) RegisterDomainEventHandlers(services, assemblies);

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
        services.AddScoped<ICreativeService, CreativeService>();
        services.AddScoped<IRouteService, RouteService>();
        services.AddScoped<IOAuthService, OAuthService>();
        // 注册认证服务
        services.AddScoped<IAuthService, AuthService>();

        // 注册VIP服务
        services.AddScoped<IVipService, VipService>();

        // 注册各种服务
        services.AddScoped<IResourceQuotaService, ResourceQuotaService>();
        // 添加密码哈希服务
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        // 注册IP访问控制服务
        services.AddScoped<IIpAccessControlService, IpAccessControlService>();
        
        // 注册频率限制服务
        services.AddScoped<IRateLimitService, RateLimitService>();
        
        // 注册免费路由服务
        services.AddScoped<IFreeRouteService, FreeRouteService>();

        // 注册Git认证提供者
        services.AddScoped<IGitAuthProvider, SshKeyProvider>();

        // 注册Git认证服务
        services.AddScoped<IGitAuthService, GitAuthService>();

        // 注册Git认证应用服务 (简化版本，仅支持SSH)
        services.AddScoped<GitAuthApplicationService>();

        // 注册激活码加密服务
        services.AddScoped<IActivationCodeCryptographyService, ActivationCodeCryptographyService>();

        // 注册通用加密服务
        services.AddScoped<ICryptographicService, CryptographicService>();

        return services;
    }

    /// <summary>
    /// 添加激活码系统配置
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddActivationCodeConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        // 配置激活码加密选项
        services.Configure<ActivationCodeCryptographyOptions>(options =>
        {
            configuration.GetSection("ActivationCode:Cryptography").Bind(options);
        });

        return services;
    }

    /// <summary>
    /// 添加通用加密服务配置
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddCryptographicServiceConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        // 配置加密服务选项
        services.Configure<CryptographicServiceOptions>(options =>
        {
            configuration.GetSection("Cryptography").Bind(options);

            // 验证配置
            try
            {
                options.Validate();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"加密服务配置无效: {ex.Message}", ex);
            }
        });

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
        if (string.IsNullOrEmpty(connectionString)) throw new InvalidOperationException($"未找到名为 {dbConfig.ConnectionStringName} 的连接字符串");

        dbConfig.ConnectionString = connectionString;

        // 注册DbContext
        services.AddDbContext<GodApiDbContext>((serviceProvider, options) => { ConfigureDbContext(options, dbConfig, serviceProvider); });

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
        if (dbConfig.EnableSensitiveDataLogging) options.EnableSensitiveDataLogging();

        // 启用详细错误（如果配置为启用）
        if (dbConfig.EnableDetailedErrors) options.EnableDetailedErrors();

        // 获取日志工厂
        var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
        if (loggerFactory != null) options.UseLoggerFactory(loggerFactory);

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
                if (!string.IsNullOrEmpty(dbConfig.MigrationsAssembly)) sqliteOptionsBuilder.MigrationsAssembly(dbConfig.MigrationsAssembly);

                // 设置命令超时
                if (dbConfig.CommandTimeout.HasValue) sqliteOptionsBuilder.CommandTimeout(dbConfig.CommandTimeout.Value);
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
                if (!string.IsNullOrEmpty(dbConfig.MigrationsAssembly)) sqlServerOptionsBuilder.MigrationsAssembly(dbConfig.MigrationsAssembly);

                // 设置命令超时
                if (dbConfig.CommandTimeout.HasValue) sqlServerOptionsBuilder.CommandTimeout(dbConfig.CommandTimeout.Value);

                // 启用自动重试
                sqlServerOptionsBuilder.EnableRetryOnFailure(
                    5,
                    TimeSpan.FromSeconds(30),
                    null);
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
                if (!string.IsNullOrEmpty(dbConfig.MigrationsAssembly)) npgsqlOptionsBuilder.MigrationsAssembly(dbConfig.MigrationsAssembly);

                // 设置命令超时
                if (dbConfig.CommandTimeout.HasValue) npgsqlOptionsBuilder.CommandTimeout(dbConfig.CommandTimeout.Value);

                // 启用自动重试
                npgsqlOptionsBuilder.EnableRetryOnFailure(
                    5,
                    TimeSpan.FromSeconds(30),
                    null);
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

        // 注册用户仓储
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IRoleRepository, RoleRepository>();

        // 注册资源使用情况仓储
        services.AddScoped<IUserResourceUsageRepository, UserResourceUsageRepository>();

        // 注册VIP订阅仓储
        services.AddScoped<IVipSubscriptionRepository, VipSubscriptionRepository>();

        // 注册媒体文件仓储
        services.AddScoped<IMediaFileRepository, MediaFileRepository>();

        // 注册系统指标仓储
        services.AddScoped<ISystemMetricRepository, SystemMetricRepository>();

        // 注册API访问日志仓储
        services.AddScoped<IApiAccessLogRepository, ApiAccessLogRepository>();

        // 注册媒体分类仓储
        services.AddScoped<IMediaCategoryRepository, MediaCategoryRepository>();

        // 注册用户第三方账号仓储
        services.AddScoped<IUserOAuthRepository, UserOAuthRepository>();

        services.AddScoped<IAuthProviderRepository, AuthProviderRepository>();
        
        services.AddScoped<IUserActivityRepository, UserActivityRepository>();

        services.AddScoped<ICustomRouteRepository, CustomRouteRepository>();

        // 注册IP访问控制仓储
        services.AddScoped<IIpAccessControlRepository, IpAccessControlRepository>();
        
        // 注册频率限制仓储
        services.AddScoped<IRateLimitRepository, RateLimitRepository>();
        
        // 注册免费路由仓储
        services.AddScoped<IFreeRouteRepository, FreeRouteRepository>();
        
        // 注册VIP权益配置仓储
        services.AddScoped<IVipBenefitConfigRepository, VipBenefitConfigRepository>();

        // 注册Git凭据仓储
        services.AddScoped<IGitCredentialRepository, GitCredentialRepository>();

        // 注册Git认证配置仓储
        services.AddScoped<IGitAuthConfigurationRepository, GitAuthConfigurationRepository>();

        // 注册激活码仓储
        services.AddScoped<IActivationCodeRepository, ActivationCodeRepository>();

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
        
        // 注册免费路由配额缓存服务
        services.AddScoped<IFreeRouteQuotaCacheService, FreeRouteQuotaCacheService>();
        
        // 注册VIP权益缓存服务
        services.AddScoped<VipBenefitCacheService>();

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
                // 为每个处理的事件类型注册处理程序
                services.AddScoped(handlerInterface, handlerType);
        }
    }
}