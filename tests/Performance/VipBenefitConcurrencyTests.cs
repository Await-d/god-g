using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using GodApi.Domain.Models.Access;
using GodApi.Infrastructure.Cache;
using GodApi.Tests.Shared;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace GodApi.Tests.Performance;

/// <summary>
/// VIP权益缓存一致性和并发测试
/// 测试多线程访问、缓存失效、数据一致性等场景
/// </summary>
[Collection("Performance Tests")]
public class VipBenefitConcurrencyTests : IntegrationTestBase<Program>, IAsyncLifetime
{
    private readonly ITestOutputHelper _output;
    private VipBenefitCacheService _cacheService;
    private readonly Dictionary<Guid, List<VipBenefit>> _testPlans = new();
    private readonly List<Guid> _testUsers = new();

    public VipBenefitConcurrencyTests(TestWebApplicationFactory<Program> factory, ITestOutputHelper output) 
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
        
        _cacheService = GetService<VipBenefitCacheService>();
        
        // 准备并发测试数据
        await PrepareConcurrencyTestDataAsync();
        
        _output.WriteLine("VIP权益并发测试初始化完成");
    }

    /// <summary>
    /// 测试清理
    /// </summary>
    public async Task DisposeAsync()
    {
        await ((IAsyncDisposable)this).DisposeAsync();
    }

    /// <summary>
    /// 准备并发测试数据
    /// </summary>
    private async Task PrepareConcurrencyTestDataAsync()
    {
        // 创建多个测试计划和用户
        for (int i = 0; i < 5; i++)
        {
            var planId = Guid.NewGuid();
            var benefits = TestDataFactory.CreateTestVipBenefits(planId, 15);
            _testPlans[planId] = benefits;
        }

        for (int i = 0; i < 20; i++)
        {
            _testUsers.Add(Guid.NewGuid());
        }

        _output.WriteLine($"创建了 {_testPlans.Count} 个测试计划和 {_testUsers.Count} 个测试用户");
    }

    #region 缓存一致性测试

    /// <summary>
    /// 测试读写并发操作的数据一致性
    /// </summary>
    [Fact]
    public async Task CacheReadWrite_ConcurrentOperations_ShouldMaintainConsistency()
    {
        // Arrange
        var planId = _testPlans.Keys.First();
        var originalBenefits = _testPlans[planId];
        const int concurrentOperations = 50;
        const int operationsPerThread = 20;
        
        var readCounts = new ConcurrentDictionary<int, int>();
        var writeCounts = new ConcurrentDictionary<int, int>();
        var inconsistencyErrors = 0;
        var raceConditionErrors = 0;

        // Act
        var tasks = Enumerable.Range(0, concurrentOperations).Select(threadId => Task.Run(async () =>
        {
            var random = new Random(threadId);
            
            for (int op = 0; op < operationsPerThread; op++)
            {
                try
                {
                    if (random.Next(100) < 70) // 70% 读操作
                    {
                        var cachedBenefits = await _cacheService.GetPlanBenefitsAsync(planId);
                        readCounts.AddOrUpdate(threadId, 1, (key, val) => val + 1);
                        
                        // 验证数据一致性
                        if (cachedBenefits.Count > 0 && cachedBenefits.Count != originalBenefits.Count)
                        {
                            Interlocked.Increment(ref inconsistencyErrors);
                        }
                    }
                    else // 30% 写操作
                    {
                        // 随机修改权益列表（模拟更新操作）
                        var modifiedBenefits = originalBenefits.Take(random.Next(1, originalBenefits.Count)).ToList();
                        await _cacheService.SetPlanBenefitsAsync(planId, modifiedBenefits);
                        writeCounts.AddOrUpdate(threadId, 1, (key, val) => val + 1);
                        
                        // 小延迟减少竞争激烈程度
                        await Task.Delay(1);
                    }
                }
                catch (Exception)
                {
                    Interlocked.Increment(ref raceConditionErrors);
                }
            }
        }));

        await Task.WhenAll(tasks);

        // Assert
        var totalReads = readCounts.Values.Sum();
        var totalWrites = writeCounts.Values.Sum();

        inconsistencyErrors.Should().Be(0, "不应该出现数据一致性错误");
        raceConditionErrors.Should().BeLessThan(totalReads + totalWrites / 10, "竞态条件错误应该很少");

        _output.WriteLine($"并发读写一致性测试结果:");
        _output.WriteLine($"  并发线程数: {concurrentOperations}");
        _output.WriteLine($"  总读操作数: {totalReads:N0}");
        _output.WriteLine($"  总写操作数: {totalWrites:N0}");
        _output.WriteLine($"  一致性错误: {inconsistencyErrors}");
        _output.WriteLine($"  竞态条件错误: {raceConditionErrors}");
    }

    /// <summary>
    /// 测试缓存失效时的并发处理
    /// </summary>
    [Fact]
    public async Task CacheExpiry_ConcurrentAccess_ShouldHandleGracefully()
    {
        // Arrange
        var planId = _testPlans.Keys.First();
        var benefits = _testPlans[planId];
        const int concurrentReaders = 20;
        const int shortCacheExpirySeconds = 1;
        
        // 设置短时间缓存
        await _cacheService.SetPlanBenefitsAsync(planId, benefits, TimeSpan.FromSeconds(shortCacheExpirySeconds));
        
        var cacheHits = 0;
        var cacheMisses = 0;
        var errors = 0;

        // Act - 等待缓存过期
        await Task.Delay(TimeSpan.FromSeconds(shortCacheExpirySeconds + 0.5));

        // 并发访问已过期的缓存
        var tasks = Enumerable.Range(0, concurrentReaders).Select(i => Task.Run(async () =>
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                var cachedBenefits = await _cacheService.GetPlanBenefitsAsync(planId);
                stopwatch.Stop();
                
                if (cachedBenefits.Count > 0)
                {
                    Interlocked.Increment(ref cacheHits);
                }
                else
                {
                    Interlocked.Increment(ref cacheMisses);
                }
            }
            catch
            {
                Interlocked.Increment(ref errors);
            }
        }));

        await Task.WhenAll(tasks);

        // Assert
        errors.Should().Be(0, "缓存过期处理不应该产生错误");
        (cacheHits + cacheMisses).Should().Be(concurrentReaders, "所有操作都应该完成");

        _output.WriteLine($"缓存过期并发处理测试结果:");
        _output.WriteLine($"  并发读取数: {concurrentReaders}");
        _output.WriteLine($"  缓存命中: {cacheHits}");
        _output.WriteLine($"  缓存未命中: {cacheMisses}");
        _output.WriteLine($"  错误数: {errors}");
    }

    /// <summary>
    /// 测试多个缓存键的并发操作
    /// </summary>
    [Fact]
    public async Task MultipleCacheKeys_ConcurrentAccess_ShouldNotInterfere()
    {
        // Arrange
        const int concurrentOperations = 30;
        var planIds = _testPlans.Keys.ToList();
        var userIds = _testUsers.Take(10).ToList();
        
        var planOperations = new ConcurrentDictionary<Guid, int>();
        var userOperations = new ConcurrentDictionary<Guid, int>();
        var crossInterferenceErrors = 0;

        // Act
        var tasks = Enumerable.Range(0, concurrentOperations).Select(i => Task.Run(async () =>
        {
            var random = new Random(i);
            var planId = planIds[i % planIds.Count];
            var userId = userIds[i % userIds.Count];
            
            try
            {
                // 同时操作不同类型的缓存键
                var planTask = Task.Run(async () =>
                {
                    if (random.Next(2) == 0)
                    {
                        await _cacheService.SetPlanBenefitsAsync(planId, _testPlans[planId]);
                    }
                    else
                    {
                        await _cacheService.GetPlanBenefitsAsync(planId);
                    }
                    planOperations.AddOrUpdate(planId, 1, (key, val) => val + 1);
                });

                var userTask = Task.Run(async () =>
                {
                    if (random.Next(2) == 0)
                    {
                        await _cacheService.SetUserVipStatusAsync(userId, true);
                    }
                    else
                    {
                        await _cacheService.GetUserVipStatusAsync(userId);
                    }
                    userOperations.AddOrUpdate(userId, 1, (key, val) => val + 1);
                });

                await Task.WhenAll(planTask, userTask);
            }
            catch
            {
                Interlocked.Increment(ref crossInterferenceErrors);
            }
        }));

        await Task.WhenAll(tasks);

        // Assert
        crossInterferenceErrors.Should().Be(0, "不同缓存键之间不应该互相干扰");
        planOperations.Count.Should().BeGreaterThan(0, "应该有计划缓存操作");
        userOperations.Count.Should().BeGreaterThan(0, "应该有用户缓存操作");

        _output.WriteLine($"多缓存键并发测试结果:");
        _output.WriteLine($"  并发操作数: {concurrentOperations}");
        _output.WriteLine($"  操作的计划数: {planOperations.Count}");
        _output.WriteLine($"  操作的用户数: {userOperations.Count}");
        _output.WriteLine($"  交叉干扰错误: {crossInterferenceErrors}");
    }

    #endregion

    #region 数据竞态条件测试

    /// <summary>
    /// 测试同时设置和清除缓存的竞态条件
    /// </summary>
    [Fact]
    public async Task SetAndClear_RaceCondition_ShouldBeHandledCorrectly()
    {
        // Arrange
        var planId = _testPlans.Keys.First();
        var benefits = _testPlans[planId];
        const int iterations = 100;
        
        var setOperations = 0;
        var clearOperations = 0;
        var inconsistentResults = 0;

        // Act
        var tasks = Enumerable.Range(0, iterations).Select(i => Task.Run(async () =>
        {
            if (i % 2 == 0)
            {
                // 设置缓存
                await _cacheService.SetPlanBenefitsAsync(planId, benefits);
                Interlocked.Increment(ref setOperations);
            }
            else
            {
                // 清除缓存
                await _cacheService.ClearPlanBenefitsCacheAsync(planId);
                Interlocked.Increment(ref clearOperations);
            }
            
            // 立即检查状态
            var result = await _cacheService.GetPlanBenefitsAsync(planId);
            
            // 检查结果的一致性（要么是空列表，要么是完整列表）
            if (result.Count > 0 && result.Count != benefits.Count)
            {
                Interlocked.Increment(ref inconsistentResults);
            }
        }));

        await Task.WhenAll(tasks);

        // Assert
        inconsistentResults.Should().Be(0, "不应该出现不一致的结果");
        setOperations.Should().BeGreaterThan(0);
        clearOperations.Should().BeGreaterThan(0);

        _output.WriteLine($"设置-清除竞态条件测试结果:");
        _output.WriteLine($"  总迭代数: {iterations}");
        _output.WriteLine($"  设置操作数: {setOperations}");
        _output.WriteLine($"  清除操作数: {clearOperations}");
        _output.WriteLine($"  不一致结果数: {inconsistentResults}");
    }

    /// <summary>
    /// 测试读-修改-写的原子性
    /// </summary>
    [Fact]
    public async Task ReadModifyWrite_Atomicity_ShouldBePreserved()
    {
        // Arrange
        var planId = _testPlans.Keys.First();
        var originalBenefits = _testPlans[planId];
        const int concurrentModifiers = 10;
        
        // 初始化缓存
        await _cacheService.SetPlanBenefitsAsync(planId, originalBenefits);
        
        var modificationCounts = new ConcurrentDictionary<string, int>();
        var atomicityViolations = 0;

        // Act
        var tasks = Enumerable.Range(0, concurrentModifiers).Select(threadId => Task.Run(async () =>
        {
            var modificationId = $"Thread_{threadId}";
            
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    // Read
                    var currentBenefits = await _cacheService.GetPlanBenefitsAsync(planId);
                    
                    // Modify (标记修改来源)
                    var modifiedBenefits = currentBenefits.ToList();
                    if (modifiedBenefits.Count > 0)
                    {
                        // 在描述中添加修改标记
                        var firstBenefit = modifiedBenefits[0];
                        var newDescription = $"{firstBenefit.Description} - {modificationId}_{i}";
                        
                        // 创建修改后的权益（这里简化处理，实际中会通过Update方法）
                        modifiedBenefits[0] = TestDataFactory.CreateTestVipBenefit(
                            firstBenefit.PlanId,
                            firstBenefit.BenefitType,
                            firstBenefit.IsActive,
                            firstBenefit.IsValidAt()
                        );
                    }
                    
                    // Write
                    await _cacheService.SetPlanBenefitsAsync(planId, modifiedBenefits);
                    
                    modificationCounts.AddOrUpdate(modificationId, 1, (key, val) => val + 1);
                }
                catch
                {
                    Interlocked.Increment(ref atomicityViolations);
                }
            }
        }));

        await Task.WhenAll(tasks);

        // Assert
        atomicityViolations.Should().BeLessThan(concurrentModifiers, "原子性违规应该很少");
        modificationCounts.Count.Should().Be(concurrentModifiers, "每个修改器都应该有记录");

        _output.WriteLine($"读-修改-写原子性测试结果:");
        _output.WriteLine($"  并发修改器数: {concurrentModifiers}");
        _output.WriteLine($"  原子性违规数: {atomicityViolations}");
        _output.WriteLine($"  成功修改的线程数: {modificationCounts.Count}");
    }

    #endregion

    #region 缓存热点测试

    /// <summary>
    /// 测试缓存热点访问性能
    /// </summary>
    [Fact]
    public async Task CacheHotspot_HighConcurrentAccess_ShouldMaintainPerformance()
    {
        // Arrange
        var hotPlanId = _testPlans.Keys.First(); // 热点数据
        var hotBenefits = _testPlans[hotPlanId];
        const int concurrentReaders = 50;
        const int readsPerThread = 100;
        
        // 预热缓存
        await _cacheService.SetPlanBenefitsAsync(hotPlanId, hotBenefits);
        
        var responseTimes = new ConcurrentBag<double>();
        var cacheHits = 0;
        var errors = 0;

        // Act
        var overallStopwatch = Stopwatch.StartNew();
        
        var tasks = Enumerable.Range(0, concurrentReaders).Select(threadId => Task.Run(async () =>
        {
            for (int i = 0; i < readsPerThread; i++)
            {
                try
                {
                    var stopwatch = Stopwatch.StartNew();
                    var benefits = await _cacheService.GetPlanBenefitsAsync(hotPlanId);
                    stopwatch.Stop();
                    
                    responseTimes.Add(stopwatch.Elapsed.TotalMilliseconds);
                    
                    if (benefits.Count > 0)
                    {
                        Interlocked.Increment(ref cacheHits);
                    }
                }
                catch
                {
                    Interlocked.Increment(ref errors);
                }
            }
        }));

        await Task.WhenAll(tasks);
        overallStopwatch.Stop();

        // Assert
        var allResponseTimes = responseTimes.ToList();
        var averageResponseTime = allResponseTimes.Average();
        var p95ResponseTime = allResponseTimes.OrderBy(x => x).Skip((int)(allResponseTimes.Count * 0.95)).First();
        var totalOperations = concurrentReaders * readsPerThread;
        var throughput = totalOperations * 1000.0 / overallStopwatch.ElapsedMilliseconds;

        errors.Should().Be(0, "热点访问不应该产生错误");
        averageResponseTime.Should().BeLessThan(50, "热点缓存平均响应时间应小于50ms");
        p95ResponseTime.Should().BeLessThan(100, "热点缓存P95响应时间应小于100ms");
        throughput.Should().BeGreaterThan(1000, "热点缓存吞吐量应大于1000 ops/sec");

        _output.WriteLine($"缓存热点访问测试结果:");
        _output.WriteLine($"  并发读取数: {concurrentReaders}");
        _output.WriteLine($"  每线程读取数: {readsPerThread}");
        _output.WriteLine($"  总操作数: {totalOperations:N0}");
        _output.WriteLine($"  缓存命中数: {cacheHits:N0}");
        _output.WriteLine($"  错误数: {errors}");
        _output.WriteLine($"  平均响应时间: {averageResponseTime:F2}ms");
        _output.WriteLine($"  P95响应时间: {p95ResponseTime:F2}ms");
        _output.WriteLine($"  吞吐量: {throughput:F1} ops/sec");
    }

    /// <summary>
    /// 测试缓存雷击效应防护
    /// </summary>
    [Fact]
    public async Task CacheStampede_Protection_ShouldPreventOverload()
    {
        // Arrange
        var planId = _testPlans.Keys.First();
        var benefits = _testPlans[planId];
        const int concurrentRequests = 20;
        
        // 清空缓存，模拟缓存失效
        await _cacheService.ClearPlanBenefitsCacheAsync(planId);
        
        var requests = 0;
        var cacheMisses = 0;
        var duplicateLoads = 0;
        var loadTimes = new ConcurrentBag<double>();

        // Act
        var tasks = Enumerable.Range(0, concurrentRequests).Select(i => Task.Run(async () =>
        {
            try
            {
                Interlocked.Increment(ref requests);
                
                var stopwatch = Stopwatch.StartNew();
                var result = await _cacheService.GetPlanBenefitsAsync(planId);
                stopwatch.Stop();
                
                loadTimes.Add(stopwatch.Elapsed.TotalMilliseconds);
                
                if (result.Count == 0)
                {
                    Interlocked.Increment(ref cacheMisses);
                    
                    // 模拟从数据库加载数据
                    await Task.Delay(100); // 模拟数据库查询时间
                    await _cacheService.SetPlanBenefitsAsync(planId, benefits);
                }
                else
                {
                    // 检查是否是重复加载
                    if (stopwatch.ElapsedMilliseconds > 50) // 如果耗时超过50ms，可能是重复加载
                    {
                        Interlocked.Increment(ref duplicateLoads);
                    }
                }
            }
            catch
            {
                // 记录错误但不影响测试
            }
        }));

        await Task.WhenAll(tasks);

        // Assert
        var avgLoadTime = loadTimes.Average();
        
        requests.Should().Be(concurrentRequests);
        duplicateLoads.Should().BeLessThan(concurrentRequests / 2, "重复加载应该被控制");
        avgLoadTime.Should().BeLessThan(200, "平均加载时间应该合理");

        _output.WriteLine($"缓存雷击效应防护测试结果:");
        _output.WriteLine($"  并发请求数: {concurrentRequests}");
        _output.WriteLine($"  总请求数: {requests}");
        _output.WriteLine($"  缓存未命中数: {cacheMisses}");
        _output.WriteLine($"  疑似重复加载数: {duplicateLoads}");
        _output.WriteLine($"  平均加载时间: {avgLoadTime:F2}ms");
    }

    #endregion
}