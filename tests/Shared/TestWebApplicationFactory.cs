using System;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using GodApi.Infrastructure.Data;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data.Repositories;
using GodApi.Infrastructure.Cache;
using Microsoft.Extensions.Caching.Memory;

namespace GodApi.Tests.Shared;

/// <summary>
/// 自定义测试Web应用工厂
/// 用于集成测试的ASP.NET Core TestHost配置
/// </summary>
/// <typeparam name="TStartup">启动类类型</typeparam>
public class TestWebApplicationFactory<TStartup> : WebApplicationFactory<TStartup>
    where TStartup : class
{
    /// <summary>
    /// 配置测试服务
    /// </summary>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddJsonFile("appsettings.Test.json", optional: false, reloadOnChange: true);
        });

        builder.ConfigureServices(services =>
        {
            // 移除现有的数据库上下文配置
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<GodApiDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            // 配置内存数据库
            services.AddDbContext<GodApiDbContext>(options =>
            {
                options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}");
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            });

            // 确保缓存服务已注册
            if (!services.Any(s => s.ServiceType == typeof(IMemoryCache)))
            {
                services.AddMemoryCache();
            }

            // 注册VIP缓存服务
            services.AddScoped<VipBenefitCacheService>();

            // 替换为测试用的日志配置
            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Information);
            });

            // 构建服务提供者并创建数据库
            var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<GodApiDbContext>();
            
            try
            {
                context.Database.EnsureCreated();
                SeedTestData(context);
            }
            catch (Exception ex)
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<TestWebApplicationFactory<TStartup>>>();
                logger.LogError(ex, "创建测试数据库或种子数据失败");
                throw;
            }
        });

        builder.UseEnvironment("Test");
    }

    /// <summary>
    /// 种子测试数据
    /// </summary>
    /// <param name="context">数据库上下文</param>
    private static void SeedTestData(GodApiDbContext context)
    {
        // 这里会在具体的测试类中通过TestDataFactory来处理
        // 保持基类简洁，避免硬编码测试数据
    }

    /// <summary>
    /// 获取作用域服务
    /// </summary>
    /// <typeparam name="T">服务类型</typeparam>
    /// <returns>服务实例</returns>
    public T GetService<T>() where T : notnull
    {
        using var scope = Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<T>();
    }

    /// <summary>
    /// 获取数据库上下文
    /// </summary>
    /// <returns>数据库上下文</returns>
    public GodApiDbContext GetDbContext()
    {
        var scope = Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<GodApiDbContext>();
    }

    /// <summary>
    /// 清理数据库
    /// </summary>
    public async Task CleanupDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<GodApiDbContext>();
        
        // 清理所有表数据
        await context.Database.ExecuteSqlRawAsync("DELETE FROM VipBenefits");
        await context.Database.ExecuteSqlRawAsync("DELETE FROM VipBenefitTemplates");
        await context.Database.ExecuteSqlRawAsync("DELETE FROM VipSubscriptions");
        await context.Database.ExecuteSqlRawAsync("DELETE FROM Users");
        
        await context.SaveChangesAsync();
    }
}