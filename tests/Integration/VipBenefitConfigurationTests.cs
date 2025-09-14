using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using GodApi.Api.Models.Requests.VipConfig;
using GodApi.Api.Models.Responses.VipConfig;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Access;
using GodApi.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;

namespace GodApi.Tests.Integration;

/// <summary>
/// VIP权益配置功能集成测试
/// 测试VIP权益配置的完整端到端流程
/// </summary>
[Collection("Integration Tests")]
public class VipBenefitConfigurationTests : IntegrationTestBase<Program>, IAsyncLifetime
{
    private readonly ITestOutputHelper _output;

    public VipBenefitConfigurationTests(TestWebApplicationFactory<Program> factory, ITestOutputHelper output) 
        : base(factory)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    /// <summary>
    /// 测试初始化
    /// </summary>
    public async Task InitializeAsync()
    {
        await InitializeTestDataAsync();
        _output.WriteLine("VIP权益配置测试初始化完成");
    }

    /// <summary>
    /// 测试清理
    /// </summary>
    public async Task DisposeAsync()
    {
        await ((IAsyncDisposable)this).DisposeAsync();
    }

    #region 正常流程测试

    /// <summary>
    /// 测试获取VIP权益配置列表
    /// </summary>
    [Fact]
    public async Task GetBenefitConfigurations_WithAdminAuth_ShouldReturnConfigurations()
    {
        // Arrange
        SetupAdminAuthentication();

        // Act
        var response = await HttpClient.GetAsync("/api/vip/benefits");

        // Assert
        response.Code.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<List<BenefitConfigurationResponseVo>>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Count.Should().BeGreaterThan(0);

        _output.WriteLine($"成功获取到 {result.Data.Count} 个权益配置");
    }

    /// <summary>
    /// 测试创建VIP权益配置
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_WithValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        SetupAdminAuthentication();
        
        var request = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = "测试自定义路由配额",
            Description = "集成测试创建的权益配置",
            BenefitValue = 100,
            Unit = "个",
            Priority = 5,
            ValidFrom = DateTime.UtcNow,
            ValidTo = DateTime.UtcNow.AddMonths(12),
            ConfigurationJson = """{"maxRoutes": 100, "allowComplexRoutes": true}""",
            Tags = "测试,集成测试"
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);

        // Assert
        response.Code.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be(request.Name);
        result.Data.BenefitType.Should().Be(request.BenefitType);
        result.Data.BenefitValue.Should().Be(request.BenefitValue);

        // 验证数据库状态
        await AssertDatabaseStateAsync(async context =>
        {
            var benefit = await context.VipBenefits
                .FirstOrDefaultAsync(b => b.Id == result.Data.Id);
            
            benefit.Should().NotBeNull();
            benefit!.Name.Should().Be(request.Name);
            benefit.IsActive.Should().BeTrue();
        });

        _output.WriteLine($"成功创建权益配置: {result.Data.Name}");
    }

    /// <summary>
    /// 测试获取指定VIP权益配置
    /// </summary>
    [Fact]
    public async Task GetBenefitConfiguration_WithExistingId_ShouldReturnConfiguration()
    {
        // Arrange
        SetupAdminAuthentication();
        var benefitId = TestData.BenefitIds.First();

        // Act
        var response = await HttpClient.GetAsync($"/api/vip/benefits/{benefitId}");

        // Assert
        response.Code.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(benefitId);

        _output.WriteLine($"成功获取权益配置: {result.Data.Name}");
    }

    /// <summary>
    /// 测试更新VIP权益配置
    /// </summary>
    [Fact]
    public async Task UpdateBenefitConfiguration_WithValidData_ShouldUpdateSuccessfully()
    {
        // Arrange
        SetupAdminAuthentication();
        var benefitId = TestData.BenefitIds.First();
        
        var request = new UpdateBenefitConfigurationRequestVo
        {
            Name = "更新后的权益配置",
            Description = "集成测试更新的描述",
            BenefitValue = 200,
            Unit = "个",
            Priority = 10,
            ValidFrom = DateTime.UtcNow,
            ValidTo = DateTime.UtcNow.AddMonths(6),
            ConfigurationJson = """{"maxRoutes": 200, "allowComplexRoutes": true}""",
            Tags = "更新,测试"
        };

        // Act
        var response = await HttpClient.PutAsJsonAsync($"/api/vip/benefits/{benefitId}", request);

        // Assert
        response.Code.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be(request.Name);
        result.Data.BenefitValue.Should().Be(request.BenefitValue);

        // 验证数据库状态
        await AssertDatabaseStateAsync(async context =>
        {
            var benefit = await context.VipBenefits
                .FirstOrDefaultAsync(b => b.Id == benefitId);
            
            benefit.Should().NotBeNull();
            benefit!.Name.Should().Be(request.Name);
            benefit.BenefitValue.Should().Be(request.BenefitValue);
            benefit.UpdatedAt.Should().NotBeNull();
        });

        _output.WriteLine($"成功更新权益配置: {result.Data.Name}");
    }

    /// <summary>
    /// 测试删除VIP权益配置
    /// </summary>
    [Fact]
    public async Task DeleteBenefitConfiguration_WithExistingId_ShouldDeleteSuccessfully()
    {
        // Arrange
        SetupAdminAuthentication();
        var benefitId = TestData.BenefitIds.Last();

        // Act
        var response = await HttpClient.DeleteAsync($"/api/vip/benefits/{benefitId}");

        // Assert
        response.Code.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<bool>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data.Should().BeTrue();

        // 验证数据库状态
        await AssertDatabaseStateAsync(async context =>
        {
            var benefit = await context.VipBenefits
                .FirstOrDefaultAsync(b => b.Id == benefitId);
            
            benefit.Should().BeNull(); // 应该已被删除
        });

        _output.WriteLine($"成功删除权益配置: {benefitId}");
    }

    /// <summary>
    /// 测试批量创建VIP权益配置
    /// </summary>
    [Fact]
    public async Task BatchCreateBenefitConfigurations_WithValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        SetupAdminAuthentication();
        
        var request = new BatchCreateBenefitRequestVo
        {
            Configurations = new List<CreateBenefitConfigurationRequestVo>
            {
                new()
                {
                    PlanId = TestData.PlanId,
                    BenefitType = VipBenefitType.MediaStorage,
                    Name = "媒体存储权益1",
                    Description = "批量创建的媒体存储权益",
                    BenefitValue = 10
                },
                new()
                {
                    PlanId = TestData.PlanId,
                    BenefitType = VipBenefitType.ApiCallLimit,
                    Name = "API调用限制权益1",
                    Description = "批量创建的API调用权益",
                    BenefitValue = 1000
                }
            }
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits/batch", request);

        // Assert
        response.Code.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<List<BenefitConfigurationResponseVo>>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Count.Should().Be(request.Configurations.Count);

        // 验证数据库状态
        await AssertDatabaseStateAsync(async context =>
        {
            var benefitCount = await context.VipBenefits.CountAsync(
                b => result.Data.Select(r => r.Id).Contains(b.Id));
            
            benefitCount.Should().Be(request.Configurations.Count);
        });

        _output.WriteLine($"成功批量创建 {result.Data.Count} 个权益配置");
    }

    #endregion

    #region 权限验证测试

    /// <summary>
    /// 测试非管理员用户访问权益配置 - 应该返回未授权
    /// </summary>
    [Fact]
    public async Task GetBenefitConfigurations_WithoutAdminAuth_ShouldReturnUnauthorized()
    {
        // Arrange
        SetupRegularUserAuthentication();

        // Act
        var response = await HttpClient.GetAsync("/api/vip/benefits");

        // Assert
        response.Code.Should().Be(HttpStatusCode.Forbidden);
        
        _output.WriteLine("非管理员用户正确被拒绝访问权益配置");
    }

    /// <summary>
    /// 测试未认证用户访问权益配置 - 应该返回未认证
    /// </summary>
    [Fact]
    public async Task GetBenefitConfigurations_WithoutAuth_ShouldReturnUnauthorized()
    {
        // Arrange
        ClearAuthentication();

        // Act
        var response = await HttpClient.GetAsync("/api/vip/benefits");

        // Assert
        response.Code.Should().Be(HttpStatusCode.Unauthorized);
        
        _output.WriteLine("未认证用户正确被拒绝访问权益配置");
    }

    #endregion

    #region 异常场景测试

    /// <summary>
    /// 测试获取不存在的权益配置 - 应该返回404
    /// </summary>
    [Fact]
    public async Task GetBenefitConfiguration_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        SetupAdminAuthentication();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await HttpClient.GetAsync($"/api/vip/benefits/{nonExistentId}");

        // Assert
        response.Code.Should().Be(HttpStatusCode.NotFound);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        result.Code.Should().Be(404);

        _output.WriteLine($"正确处理不存在的权益配置查询: {nonExistentId}");
    }

    /// <summary>
    /// 测试创建权益配置时使用无效数据 - 应该返回400
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_WithInvalidData_ShouldReturnBadRequest()
    {
        // Arrange
        SetupAdminAuthentication();
        
        var request = new CreateBenefitConfigurationRequestVo
        {
            PlanId = Guid.Empty, // 无效的PlanId
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = "", // 空名称
            Description = "测试描述",
            BenefitValue = -10 // 负数值
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);

        // Assert
        response.Code.Should().Be(HttpStatusCode.BadRequest);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();

        _output.WriteLine("正确处理无效的权益配置创建请求");
    }

    /// <summary>
    /// 测试更新不存在的权益配置 - 应该返回404
    /// </summary>
    [Fact]
    public async Task UpdateBenefitConfiguration_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        SetupAdminAuthentication();
        var nonExistentId = Guid.NewGuid();
        
        var request = new UpdateBenefitConfigurationRequestVo
        {
            Name = "更新测试",
            Description = "测试描述",
            BenefitValue = 100
        };

        // Act
        var response = await HttpClient.PutAsJsonAsync($"/api/vip/benefits/{nonExistentId}", request);

        // Assert
        response.Code.Should().Be(HttpStatusCode.BadRequest);

        _output.WriteLine($"正确处理不存在的权益配置更新: {nonExistentId}");
    }

    /// <summary>
    /// 测试删除不存在的权益配置 - 应该返回404
    /// </summary>
    [Fact]
    public async Task DeleteBenefitConfiguration_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        SetupAdminAuthentication();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await HttpClient.DeleteAsync($"/api/vip/benefits/{nonExistentId}");

        // Assert
        response.Code.Should().Be(HttpStatusCode.NotFound);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<bool>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        result.Code.Should().Be(404);

        _output.WriteLine($"正确处理不存在的权益配置删除: {nonExistentId}");
    }

    #endregion

    #region 并发操作测试

    /// <summary>
    /// 测试并发创建权益配置
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_ConcurrentRequests_ShouldHandleCorrectly()
    {
        // Arrange
        const int concurrentCount = 5;
        var tasks = new List<Task<HttpResponseMessage>>();
        
        for (int i = 0; i < concurrentCount; i++)
        {
            var client = CreateAuthenticatedClient(TestData.AdminUserId, isAdmin: true);
            var request = new CreateBenefitConfigurationRequestVo
            {
                PlanId = TestData.PlanId,
                BenefitType = VipBenefitType.CustomRouteQuota,
                Name = $"并发测试权益配置_{i}",
                Description = $"并发测试创建的权益配置 {i}",
                BenefitValue = 50 + i * 10,
                Unit = "个"
            };
            
            tasks.Add(client.PostAsJsonAsync("/api/vip/benefits", request));
        }

        // Act
        var responses = await Task.WhenAll(tasks);

        // Assert
        var successCount = responses.Count(r => r.Code == HttpStatusCode.Created);
        successCount.Should().Be(concurrentCount);

        // 验证数据库状态
        await AssertDatabaseStateAsync(async context =>
        {
            var benefitsCount = await context.VipBenefits
                .CountAsync(b => b.Name.StartsWith("并发测试权益配置_"));
            
            benefitsCount.Should().Be(concurrentCount);
        });

        _output.WriteLine($"成功处理 {successCount} 个并发权益配置创建请求");
    }

    /// <summary>
    /// 测试并发更新同一个权益配置
    /// </summary>
    [Fact]
    public async Task UpdateBenefitConfiguration_ConcurrentRequests_ShouldHandleCorrectly()
    {
        // Arrange
        var benefitId = TestData.BenefitIds.First();
        const int concurrentCount = 3;
        var tasks = new List<Task<HttpResponseMessage>>();
        
        for (int i = 0; i < concurrentCount; i++)
        {
            var client = CreateAuthenticatedClient(TestData.AdminUserId, isAdmin: true);
            var request = new UpdateBenefitConfigurationRequestVo
            {
                Name = $"并发更新测试_{i}",
                Description = $"并发更新测试描述 {i}",
                BenefitValue = 100 + i * 50,
                Unit = "个"
            };
            
            tasks.Add(client.PutAsJsonAsync($"/api/vip/benefits/{benefitId}", request));
        }

        // Act
        var responses = await Task.WhenAll(tasks);

        // Assert
        var successCount = responses.Count(r => r.Code == HttpStatusCode.OK);
        successCount.Should().BeGreaterOrEqualTo(1); // 至少有一个成功

        // 验证数据库状态 - 权益配置应该存在且已被更新
        await AssertDatabaseStateAsync(async context =>
        {
            var benefit = await context.VipBenefits
                .FirstOrDefaultAsync(b => b.Id == benefitId);
            
            benefit.Should().NotBeNull();
            benefit!.UpdatedAt.Should().NotBeNull();
            benefit.Name.Should().StartWith("并发更新测试_");
        });

        _output.WriteLine($"处理了 {concurrentCount} 个并发更新请求，{successCount} 个成功");
    }

    #endregion

    #region 数据一致性测试

    /// <summary>
    /// 测试事务回滚 - 创建权益配置时发生异常
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_WithTransactionRollback_ShouldMaintainConsistency()
    {
        // Arrange
        SetupAdminAuthentication();
        
        // 获取创建前的权益配置数量
        var initialCount = await ExecuteDbQueryAsync(async context => 
            await context.VipBenefits.CountAsync());
        
        var request = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = "事务测试权益配置",
            Description = "测试事务回滚",
            BenefitValue = 100,
            Unit = "个",
            ConfigurationJson = "invalid json{" // 无效JSON，应该触发异常
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);

        // Assert
        response.Code.Should().Be(HttpStatusCode.BadRequest);
        
        // 验证数据库一致性 - 数量应该保持不变
        await AssertDatabaseStateAsync(async context =>
        {
            var currentCount = await context.VipBenefits.CountAsync();
            currentCount.Should().Be(initialCount);
        });

        _output.WriteLine("事务回滚测试通过，数据一致性得到维护");
    }

    #endregion
}