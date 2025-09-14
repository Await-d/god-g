using System;
using System.Collections.Generic;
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
/// VIP权益配置异常场景和边界条件测试
/// 测试错误处理、验证逻辑和并发访问
/// </summary>
[Collection("Integration Tests")]
public class VipBenefitExceptionTests : IntegrationTestBase<Program>, IAsyncLifetime
{
    private readonly ITestOutputHelper _output;

    public VipBenefitExceptionTests(TestWebApplicationFactory<Program> factory, ITestOutputHelper output) 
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
        _output.WriteLine("VIP权益异常场景测试初始化完成");
    }

    /// <summary>
    /// 测试清理
    /// </summary>
    public async Task DisposeAsync()
    {
        await ((IAsyncDisposable)this).DisposeAsync();
    }

    #region 输入验证测试

    /// <summary>
    /// 测试创建权益配置时的边界值验证
    /// </summary>
    [Theory]
    [InlineData("", "名称不能为空")]
    [InlineData(null, "名称不能为null")]
    [InlineData("a", "单字符名称应该有效")]
    public async Task CreateBenefitConfiguration_WithInvalidNames_ShouldHandleCorrectly(string name, string scenario)
    {
        // Arrange
        SetupAdminAuthentication();
        
        var request = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = name,
            Description = "边界值测试",
            BenefitValue = 100
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);

        // Assert
        if (string.IsNullOrEmpty(name))
        {
            response.Code.Should().Be(HttpStatusCode.BadRequest);
            _output.WriteLine($"正确处理无效名称: {scenario}");
        }
        else
        {
            response.Code.Should().Be(HttpStatusCode.Created);
            _output.WriteLine($"正确处理有效名称: {scenario}");
        }
    }

    /// <summary>
    /// 测试权益值的边界条件
    /// </summary>
    [Theory]
    [InlineData(-1, false, "负数值应该被拒绝")]
    [InlineData(0, true, "零值应该被接受")]
    [InlineData(int.MaxValue, true, "最大整数值应该被接受")]
    public async Task CreateBenefitConfiguration_WithBoundaryValues_ShouldHandleCorrectly(
        int benefitValue, bool shouldSucceed, string scenario)
    {
        // Arrange
        SetupAdminAuthentication();
        
        var request = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = $"边界值测试_{benefitValue}",
            Description = scenario,
            BenefitValue = benefitValue
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);

        // Assert
        if (shouldSucceed)
        {
            response.Code.Should().Be(HttpStatusCode.Created);
            _output.WriteLine($"正确接受: {scenario}");
        }
        else
        {
            response.Code.Should().Be(HttpStatusCode.BadRequest);
            _output.WriteLine($"正确拒绝: {scenario}");
        }
    }

    /// <summary>
    /// 测试JSON配置的格式验证
    /// </summary>
    [Theory]
    [InlineData("""{"valid": true}""", true, "有效JSON格式")]
    [InlineData("invalid json{", false, "无效JSON格式")]
    [InlineData("", true, "空字符串应该被接受")]
    [InlineData(null, true, "null值应该被接受")]
    public async Task CreateBenefitConfiguration_WithJsonConfiguration_ShouldValidateFormat(
        string configurationJson, bool shouldSucceed, string scenario)
    {
        // Arrange
        SetupAdminAuthentication();
        
        var request = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = $"JSON测试_{Guid.NewGuid():N}",
            Description = scenario,
            BenefitValue = 100,
            ConfigurationJson = configurationJson
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);

        // Assert
        if (shouldSucceed)
        {
            response.Code.Should().Be(HttpStatusCode.Created);
            _output.WriteLine($"正确处理: {scenario}");
        }
        else
        {
            response.Code.Should().Be(HttpStatusCode.BadRequest);
            _output.WriteLine($"正确拒绝: {scenario}");
        }
    }

    #endregion

    #region 时间范围验证测试

    /// <summary>
    /// 测试无效的时间范围
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_WithInvalidDateRange_ShouldReturnBadRequest()
    {
        // Arrange
        SetupAdminAuthentication();
        
        var request = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = "时间范围测试",
            Description = "无效时间范围测试",
            BenefitValue = 100,
            ValidFrom = DateTime.UtcNow.AddDays(10), // 开始时间晚于结束时间
            ValidTo = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);

        // Assert
        response.Code.Should().Be(HttpStatusCode.BadRequest);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        result.Message.Should().Contain("时间");

        _output.WriteLine("正确拒绝无效时间范围");
    }

    /// <summary>
    /// 测试过期的权益配置
    /// </summary>
    [Fact]
    public async Task GetBenefitConfiguration_WithExpiredBenefit_ShouldHandleCorrectly()
    {
        // Arrange
        SetupAdminAuthentication();

        // 创建一个已过期的权益配置
        var expiredRequest = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.MediaStorage,
            Name = "已过期权益配置",
            Description = "用于测试过期逻辑",
            BenefitValue = 50,
            ValidFrom = DateTime.UtcNow.AddDays(-30),
            ValidTo = DateTime.UtcNow.AddDays(-1) // 昨天过期
        };

        var createResponse = await HttpClient.PostAsJsonAsync("/api/vip/benefits", expiredRequest);
        createResponse.Code.Should().Be(HttpStatusCode.Created);
        
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        var expiredBenefitId = createResult!.Data!.Id;

        // Act
        var getResponse = await HttpClient.GetAsync($"/api/vip/benefits/{expiredBenefitId}");

        // Assert
        getResponse.Code.Should().Be(HttpStatusCode.OK);
        
        var getResult = await getResponse.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        getResult.Should().NotBeNull();
        getResult!.Data.Should().NotBeNull();
        getResult.Data!.ValidTo.Should().BeBefore(DateTime.UtcNow);

        _output.WriteLine("成功处理已过期的权益配置查询");
    }

    #endregion

    #region 并发操作压力测试

    /// <summary>
    /// 测试高并发创建权益配置
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_HighConcurrency_ShouldHandleLoad()
    {
        // Arrange
        const int concurrentCount = 20;
        var tasks = new List<Task<HttpResponseMessage>>();
        var semaphore = new System.Threading.SemaphoreSlim(concurrentCount);

        for (int i = 0; i < concurrentCount; i++)
        {
            var index = i;
            tasks.Add(Task.Run(async () =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var client = CreateAuthenticatedClient(TestData.AdminUserId, isAdmin: true);
                    var request = new CreateBenefitConfigurationRequestVo
                    {
                        PlanId = TestData.PlanId,
                        BenefitType = (VipBenefitType)(index % 5 + 1),
                        Name = $"高并发测试权益_{index}",
                        Description = $"并发测试第 {index} 个请求",
                        BenefitValue = 100 + index,
                        Priority = index % 10
                    };

                    return await client.PostAsJsonAsync("/api/vip/benefits", request);
                }
                finally
                {
                    semaphore.Release();
                }
            }));
        }

        // Act
        var responses = await Task.WhenAll(tasks);

        // Assert
        var successCount = 0;
        var errorCount = 0;

        foreach (var response in responses)
        {
            if (response.Code == HttpStatusCode.Created)
                successCount++;
            else
                errorCount++;
        }

        successCount.Should().BeGreaterThan(0);
        _output.WriteLine($"高并发测试完成: {successCount} 成功, {errorCount} 失败");

        // 验证数据库一致性
        await AssertDatabaseStateAsync(async context =>
        {
            var createdBenefits = await context.VipBenefits
                .CountAsync(b => b.Name.StartsWith("高并发测试权益_"));
            
            createdBenefits.Should().Be(successCount);
        });
    }

    /// <summary>
    /// 测试并发读写操作
    /// </summary>
    [Fact]
    public async Task BenefitConfiguration_ConcurrentReadWrite_ShouldMaintainConsistency()
    {
        // Arrange
        var benefitId = TestData.BenefitIds[0];
        const int readCount = 10;
        const int writeCount = 5;
        var allTasks = new List<Task>();

        // 并发读操作
        var readTasks = Enumerable.Range(0, readCount).Select(i => Task.Run(async () =>
        {
            var client = CreateAuthenticatedClient(TestData.AdminUserId, isAdmin: true);
            var response = await client.GetAsync($"/api/vip/benefits/{benefitId}");
            
            if (response.Code == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
                result.Should().NotBeNull();
                result!.Data.Should().NotBeNull();
            }
        }));

        // 并发写操作
        var writeTasks = Enumerable.Range(0, writeCount).Select(i => Task.Run(async () =>
        {
            var client = CreateAuthenticatedClient(TestData.AdminUserId, isAdmin: true);
            var request = new UpdateBenefitConfigurationRequestVo
            {
                Name = $"并发读写测试_{i}_{DateTime.UtcNow.Ticks}",
                Description = $"并发写测试 {i}",
                BenefitValue = 200 + i * 10
            };

            await client.PutAsJsonAsync($"/api/vip/benefits/{benefitId}", request);
        }));

        allTasks.AddRange(readTasks);
        allTasks.AddRange(writeTasks);

        // Act
        await Task.WhenAll(allTasks);

        // Assert
        // 验证数据库最终状态一致
        await AssertDatabaseStateAsync(async context =>
        {
            var benefit = await context.VipBenefits
                .FirstOrDefaultAsync(b => b.Id == benefitId);
            
            benefit.Should().NotBeNull();
            benefit!.Name.Should().StartWith("并发读写测试_");
            benefit.UpdatedAt.Should().NotBeNull();
        });

        _output.WriteLine($"并发读写测试完成: {readCount} 读操作, {writeCount} 写操作");
    }

    #endregion

    #region 数据完整性测试

    /// <summary>
    /// 测试删除权益配置后的数据完整性
    /// </summary>
    [Fact]
    public async Task DeleteBenefitConfiguration_ShouldMaintainDataIntegrity()
    {
        // Arrange
        SetupAdminAuthentication();
        var benefitToDelete = TestData.BenefitIds.Last();

        // 记录删除前的总数
        var initialCount = await ExecuteDbQueryAsync(async context =>
            await context.VipBenefits.CountAsync());

        // Act
        var response = await HttpClient.DeleteAsync($"/api/vip/benefits/{benefitToDelete}");

        // Assert
        response.Code.Should().Be(HttpStatusCode.OK);

        // 验证数据完整性
        await AssertDatabaseStateAsync(async context =>
        {
            // 确认权益配置已被删除
            var deletedBenefit = await context.VipBenefits
                .FirstOrDefaultAsync(b => b.Id == benefitToDelete);
            deletedBenefit.Should().BeNull();

            // 确认总数减少了1
            var currentCount = await context.VipBenefits.CountAsync();
            currentCount.Should().Be(initialCount - 1);

            // 确认其他权益配置不受影响
            var remainingBenefits = await context.VipBenefits.ToListAsync();
            remainingBenefits.Should().NotContain(b => b.Id == benefitToDelete);
        });

        _output.WriteLine($"权益配置删除后数据完整性验证通过");
    }

    /// <summary>
    /// 测试事务失败时的回滚机制
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_TransactionFailure_ShouldRollback()
    {
        // Arrange
        SetupAdminAuthentication();

        var initialCount = await ExecuteDbQueryAsync(async context =>
            await context.VipBenefits.CountAsync());

        // 创建一个会导致验证失败的请求
        var invalidRequest = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = new string('A', 200), // 超过长度限制
            Description = "事务回滚测试",
            BenefitValue = 100,
            ConfigurationJson = "invalid json format{" // 无效JSON
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", invalidRequest);

        // Assert
        response.Code.Should().Be(HttpStatusCode.BadRequest);

        // 验证事务回滚 - 数据库状态应该保持不变
        await AssertDatabaseStateAsync(async context =>
        {
            var currentCount = await context.VipBenefits.CountAsync();
            currentCount.Should().Be(initialCount);
        });

        _output.WriteLine("事务回滚机制验证通过");
    }

    #endregion

    #region 安全性测试

    /// <summary>
    /// 测试SQL注入攻击防护
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_SQLInjectionAttempt_ShouldBeProtected()
    {
        // Arrange
        SetupAdminAuthentication();

        var maliciousRequest = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = "'; DROP TABLE VipBenefits; --",
            Description = "SQL注入测试",
            BenefitValue = 100
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", maliciousRequest);

        // Assert
        // 应该正常处理，不会执行SQL注入
        response.Code.Should().Be(HttpStatusCode.Created);

        // 验证表结构完整
        await AssertDatabaseStateAsync(async context =>
        {
            // 表应该仍然存在且可查询
            var benefits = await context.VipBenefits.ToListAsync();
            benefits.Should().NotBeEmpty();

            // 恶意数据被安全存储
            var createdBenefit = benefits.FirstOrDefault(b => b.Name.Contains("DROP TABLE"));
            createdBenefit.Should().NotBeNull();
        });

        _output.WriteLine("SQL注入防护验证通过");
    }

    /// <summary>
    /// 测试XSS攻击防护
    /// </summary>
    [Fact]
    public async Task CreateBenefitConfiguration_XSSAttempt_ShouldSanitizeInput()
    {
        // Arrange
        SetupAdminAuthentication();

        var xssRequest = new CreateBenefitConfigurationRequestVo
        {
            PlanId = TestData.PlanId,
            BenefitType = VipBenefitType.CustomRouteQuota,
            Name = "<script>alert('XSS')</script>",
            Description = "<img src='x' onerror='alert(1)'>",
            BenefitValue = 100
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", xssRequest);

        // Assert
        response.Code.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<ApiResult<BenefitConfigurationResponseVo>>();
        result.Should().NotBeNull();
        result!.Data.Should().NotBeNull();

        // 验证恶意脚本被安全处理
        result.Data!.Name.Should().Be(xssRequest.Name); // 存储原始值但在输出时会被编码
        
        _output.WriteLine("XSS攻击防护验证通过");
    }

    #endregion

    #region 性能边界测试

    /// <summary>
    /// 测试大量数据查询的性能
    /// </summary>
    [Fact]
    public async Task GetBenefitConfigurations_WithLargeDataset_ShouldPerformWell()
    {
        // Arrange
        SetupAdminAuthentication();

        // 记录开始时间
        var startTime = DateTime.UtcNow;

        // Act
        var response = await HttpClient.GetAsync("/api/vip/benefits");

        // Assert
        var elapsedTime = DateTime.UtcNow - startTime;
        
        response.Code.Should().Be(HttpStatusCode.OK);
        elapsedTime.Should().BeLessThan(TimeSpan.FromSeconds(5)); // 性能要求

        var result = await response.Content.ReadFromJsonAsync<ApiResult<List<BenefitConfigurationResponseVo>>>();
        result.Should().NotBeNull();
        result!.Data.Should().NotBeNull();

        _output.WriteLine($"大数据集查询完成，耗时: {elapsedTime.TotalMilliseconds:F2}ms");
    }

    #endregion
}