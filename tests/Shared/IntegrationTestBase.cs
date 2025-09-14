using System;
using System.Net.Http;
using System.Threading.Tasks;
using GodApi.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GodApi.Tests.Shared;

/// <summary>
/// 集成测试基类
/// 提供通用的测试基础设施和清理逻辑
/// </summary>
/// <typeparam name="TStartup">启动类类型</typeparam>
public abstract class IntegrationTestBase<TStartup> : IClassFixture<TestWebApplicationFactory<TStartup>>, IAsyncDisposable
    where TStartup : class
{
    protected readonly TestWebApplicationFactory<TStartup> Factory;
    protected readonly HttpClient HttpClient;
    protected TestDataSeedResult? TestData { get; private set; }

    /// <summary>
    /// 初始化集成测试基类
    /// </summary>
    /// <param name="factory">测试Web应用工厂</param>
    protected IntegrationTestBase(TestWebApplicationFactory<TStartup> factory)
    {
        Factory = factory ?? throw new ArgumentNullException(nameof(factory));
        HttpClient = Factory.CreateClient();
    }

    /// <summary>
    /// 初始化测试数据
    /// 子类可以重写此方法来自定义测试数据
    /// </summary>
    /// <returns>初始化任务</returns>
    protected virtual async Task InitializeTestDataAsync()
    {
        await Factory.CleanupDatabaseAsync();
        
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<GodApiDbContext>();
        
        TestData = await TestDataFactory.SeedVipTestDataAsync(context);
    }

    /// <summary>
    /// 获取数据库上下文
    /// </summary>
    /// <returns>数据库上下文</returns>
    protected GodApiDbContext GetDbContext()
    {
        return Factory.GetDbContext();
    }

    /// <summary>
    /// 获取服务实例
    /// </summary>
    /// <typeparam name="T">服务类型</typeparam>
    /// <returns>服务实例</returns>
    protected T GetService<T>() where T : notnull
    {
        return Factory.GetService<T>();
    }

    /// <summary>
    /// 设置管理员认证
    /// </summary>
    protected void SetupAdminAuthentication()
    {
        if (TestData?.AdminUserId != null)
        {
            TestAuthenticationHelper.SetAdminAuthentication(HttpClient, TestData.AdminUserId);
        }
    }

    /// <summary>
    /// 设置VIP用户认证
    /// </summary>
    protected void SetupVipUserAuthentication()
    {
        if (TestData?.VipUserId != null)
        {
            TestAuthenticationHelper.SetVipUserAuthentication(HttpClient, TestData.VipUserId);
        }
    }

    /// <summary>
    /// 设置普通用户认证
    /// </summary>
    protected void SetupRegularUserAuthentication()
    {
        if (TestData?.RegularUserId != null)
        {
            TestAuthenticationHelper.SetUserAuthentication(HttpClient, TestData.RegularUserId);
        }
    }

    /// <summary>
    /// 清除认证
    /// </summary>
    protected void ClearAuthentication()
    {
        TestAuthenticationHelper.ClearAuthentication(HttpClient);
    }

    /// <summary>
    /// 创建新的HTTP客户端（用于并发测试）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="isAdmin">是否为管理员</param>
    /// <param name="isVip">是否为VIP用户</param>
    /// <returns>配置好认证的HTTP客户端</returns>
    protected HttpClient CreateAuthenticatedClient(Guid userId, bool isAdmin = false, bool isVip = false)
    {
        var client = Factory.CreateClient();
        
        if (isAdmin)
        {
            TestAuthenticationHelper.SetAdminAuthentication(client, userId);
        }
        else if (isVip)
        {
            TestAuthenticationHelper.SetVipUserAuthentication(client, userId);
        }
        else
        {
            TestAuthenticationHelper.SetUserAuthentication(client, userId);
        }
        
        return client;
    }

    /// <summary>
    /// 执行数据库操作
    /// </summary>
    /// <param name="action">数据库操作委托</param>
    /// <returns>操作任务</returns>
    protected async Task ExecuteDbOperationAsync(Func<GodApiDbContext, Task> action)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<GodApiDbContext>();
        await action(context);
    }

    /// <summary>
    /// 执行数据库查询
    /// </summary>
    /// <typeparam name="T">返回值类型</typeparam>
    /// <param name="query">数据库查询委托</param>
    /// <returns>查询结果</returns>
    protected async Task<T> ExecuteDbQueryAsync<T>(Func<GodApiDbContext, Task<T>> query)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<GodApiDbContext>();
        return await query(context);
    }

    /// <summary>
    /// 验证数据库状态
    /// </summary>
    /// <param name="assertion">断言委托</param>
    /// <returns>验证任务</returns>
    protected async Task AssertDatabaseStateAsync(Func<GodApiDbContext, Task> assertion)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<GodApiDbContext>();
        await assertion(context);
    }

    /// <summary>
    /// 清理资源
    /// </summary>
    /// <returns>清理任务</returns>
    public virtual async ValueTask DisposeAsync()
    {
        HttpClient?.Dispose();
        
        // 清理测试数据
        if (Factory != null)
        {
            await Factory.CleanupDatabaseAsync();
        }

        GC.SuppressFinalize(this);
    }
}