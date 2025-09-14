using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using FluentAssertions;
using GodApi.Domain.Models.Access;
using GodApi.Infrastructure.Cache;
using GodApi.Tests.Shared;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using Xunit.Abstractions;

namespace GodApi.Tests.Performance;

/// <summary>
/// VIP权益验证性能测试
/// 验证VIP权益验证性能达到100ms要求，测试缓存效果和并发性能
/// </summary>
[Collection("Performance Tests")]
public class VipBenefitCachePerformanceTests : IntegrationTestBase<Program>, IAsyncLifetime
{
    private readonly ITestOutputHelper _output;
    private VipBenefitCacheService _cacheService;
    private List<VipBenefit> _testBenefits;
    private readonly Dictionary<Guid, List<VipBenefit>> _planBenefits = new();

    public VipBenefitCachePerformanceTests(TestWebApplicationFactory<Program> factory, ITestOutputHelper output) 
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
        
        // 准备测试数据
        await PreparePerformanceTestDataAsync();
        
        _output.WriteLine("VIP权益性能测试初始化完成");
    }

    /// <summary>
    /// 测试清理
    /// </summary>
    public async Task DisposeAsync()
    {
        await ((IAsyncDisposable)this).DisposeAsync();
    }

    /// <summary>
    /// 准备性能测试数据
    /// </summary>
    private async Task PreparePerformanceTestDataAsync()
    {
        await ExecuteDbOperationAsync(async context =>
        {
            // 创建多个计划和权益配置用于测试
            for (int planIndex = 0; planIndex < 10; planIndex++)
            {
                var planId = Guid.NewGuid();
                var benefits = TestDataFactory.CreateTestVipBenefits(planId, 20); // 每个计划20个权益
                
                context.VipBenefits.AddRange(benefits);
                _planBenefits[planId] = benefits;
            }
            
            await context.SaveChangesAsync();
            
            _testBenefits = _planBenefits.Values.SelectMany(b => b).ToList();
        });
    }

    #region 基础性能测试

    /// <summary>
    /// 测试VIP权益验证的响应时间 - 应小于100ms
    /// </summary>
    [Fact]
    public async Task VipBenefitValidation_ResponseTime_ShouldBeLessThan100ms()
    {
        // Arrange
        var planId = _planBenefits.Keys.First();
        var userId = TestData.VipUserId;
        var iterations = 100;
        var responseTimes = new List<double>();

        // Warm up cache
        await _cacheService.GetPlanBenefitsAsync(planId);
        await _cacheService.GetUserVipStatusAsync(userId);

        // Act & Assert
        for (int i = 0; i < iterations; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            
            // 测试完整的权益验证流程
            var isVip = await _cacheService.GetUserVipStatusAsync(userId);
            var benefits = await _cacheService.GetPlanBenefitsAsync(planId);
            var validBenefits = benefits.Where(b => b.IsValidAt()).ToList();
            
            stopwatch.Stop();
            responseTimes.Add(stopwatch.Elapsed.TotalMilliseconds);
        }

        // Assert
        var averageResponseTime = responseTimes.Average();
        var maxResponseTime = responseTimes.Max();
        var p95ResponseTime = responseTimes.OrderBy(x => x).Skip((int)(iterations * 0.95)).First();

        averageResponseTime.Should().BeLessThan(100, "平均响应时间应小于100ms");
        p95ResponseTime.Should().BeLessThan(150, "95%响应时间应小于150ms");

        _output.WriteLine($"VIP权益验证性能指标:");
        _output.WriteLine($"  平均响应时间: {averageResponseTime:F2}ms");
        _output.WriteLine($"  最大响应时间: {maxResponseTime:F2}ms");
        _output.WriteLine($"  P95 响应时间: {p95ResponseTime:F2}ms");
        _output.WriteLine($"  迭代次数: {iterations}");
    }

    /// <summary>
    /// 测试缓存命中率和性能提升
    /// </summary>
    [Fact]
    public async Task CacheHitRatio_ShouldImprovePerformance()
    {
        // Arrange
        var planId = _planBenefits.Keys.First();
        var userId = TestData.VipUserId;
        const int testRounds = 50;
        
        // 清理缓存
        await _cacheService.ClearPlanBenefitsCacheAsync(planId);
        await _cacheService.ClearUserVipCacheAsync(userId);

        // Act - 测试冷缓存性能
        var coldCacheStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < testRounds; i++)
        {
            await _cacheService.GetPlanBenefitsAsync(planId);
            await _cacheService.GetUserVipStatusAsync(userId);
        }
        coldCacheStopwatch.Stop();

        // 预热缓存
        await _cacheService.SetPlanBenefitsAsync(planId, _planBenefits[planId]);
        await _cacheService.SetUserVipStatusAsync(userId, true);

        // 测试热缓存性能
        var hotCacheStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < testRounds; i++)
        {
            await _cacheService.GetPlanBenefitsAsync(planId);
            await _cacheService.GetUserVipStatusAsync(userId);
        }
        hotCacheStopwatch.Stop();

        // Assert
        var coldCacheTime = coldCacheStopwatch.ElapsedMilliseconds;
        var hotCacheTime = hotCacheStopwatch.ElapsedMilliseconds;
        var performanceImprovement = (double)(coldCacheTime - hotCacheTime) / coldCacheTime * 100;

        hotCacheTime.Should().BeLessThan(coldCacheTime, "热缓存应该比冷缓存更快");
        performanceImprovement.Should().BeGreaterThan(50, "缓存应该至少提升50%的性能");

        _output.WriteLine($"缓存性能提升测试结果:");
        _output.WriteLine($"  冷缓存时间: {coldCacheTime}ms");
        _output.WriteLine($"  热缓存时间: {hotCacheTime}ms");
        _output.WriteLine($"  性能提升: {performanceImprovement:F1}%");
    }

    #endregion

    #region 并发性能测试

    /// <summary>
    /// 测试高并发场景下的VIP权益验证性能
    /// </summary>
    [Fact]
    public async Task VipBenefitValidation_HighConcurrency_ShouldMaintainPerformance()
    {
        // Arrange
        const int concurrentUsers = 50;
        const int operationsPerUser = 20;
        var planIds = _planBenefits.Keys.Take(5).ToList();
        var userIds = Enumerable.Range(0, concurrentUsers).Select(_ => Guid.NewGuid()).ToList();
        
        // 预热缓存
        foreach (var planId in planIds)
        {
            await _cacheService.SetPlanBenefitsAsync(planId, _planBenefits[planId]);
        }
        
        foreach (var userId in userIds)
        {
            await _cacheService.SetUserVipStatusAsync(userId, true);
        }

        var results = new ConcurrentBag<double>();
        var overallStopwatch = Stopwatch.StartNew();

        // Act
        var tasks = userIds.Select(userId => Task.Run(async () =>
        {
            var localResults = new List<double>();
            
            for (int i = 0; i < operationsPerUser; i++)
            {
                var stopwatch = Stopwatch.StartNew();
                var planId = planIds[i % planIds.Count];
                
                var isVip = await _cacheService.GetUserVipStatusAsync(userId);
                var benefits = await _cacheService.GetPlanBenefitsAsync(planId);
                var validBenefits = benefits.Where(b => b.IsValidAt()).ToList();
                
                stopwatch.Stop();
                localResults.Add(stopwatch.Elapsed.TotalMilliseconds);
            }
            
            foreach (var result in localResults)
            {
                results.Add(result);
            }
        }));

        await Task.WhenAll(tasks);
        overallStopwatch.Stop();

        // Assert
        var allResults = results.ToList();
        var averageTime = allResults.Average();
        var p95Time = allResults.OrderBy(x => x).Skip((int)(allResults.Count * 0.95)).First();
        var totalOperations = concurrentUsers * operationsPerUser;
        var throughput = totalOperations * 1000.0 / overallStopwatch.ElapsedMilliseconds;

        averageTime.Should().BeLessThan(200, "高并发下平均响应时间应小于200ms");
        p95Time.Should().BeLessThan(500, "高并发下P95响应时间应小于500ms");
        throughput.Should().BeGreaterThan(100, "吞吐量应该大于100 ops/sec");

        _output.WriteLine($"高并发性能测试结果:");
        _output.WriteLine($"  并发用户数: {concurrentUsers}");
        _output.WriteLine($"  每用户操作数: {operationsPerUser}");
        _output.WriteLine($"  总操作数: {totalOperations}");
        _output.WriteLine($"  总耗时: {overallStopwatch.ElapsedMilliseconds}ms");
        _output.WriteLine($"  平均响应时间: {averageTime:F2}ms");
        _output.WriteLine($"  P95 响应时间: {p95Time:F2}ms");
        _output.WriteLine($"  吞吐量: {throughput:F1} ops/sec");
    }

    /// <summary>
    /// 测试缓存一致性在并发环境下的表现
    /// </summary>
    [Fact]
    public async Task CacheConsistency_UnderConcurrentAccess_ShouldMaintainIntegrity()
    {
        // Arrange
        const int concurrentOperations = 30;
        var planId = _planBenefits.Keys.First();
        var testBenefits = _planBenefits[planId];
        
        var readOperations = 0;
        var writeOperations = 0;
        var consistencyErrors = 0;

        // Act
        var tasks = Enumerable.Range(0, concurrentOperations).Select(i => Task.Run(async () =>
        {
            try
            {
                if (i % 3 == 0) // 写操作
                {
                    await _cacheService.SetPlanBenefitsAsync(planId, testBenefits);
                    Interlocked.Increment(ref writeOperations);
                }
                else // 读操作
                {
                    var cachedBenefits = await _cacheService.GetPlanBenefitsAsync(planId);
                    
                    // 验证数据一致性
                    if (cachedBenefits.Count != testBenefits.Count)
                    {
                        Interlocked.Increment(ref consistencyErrors);
                    }
                    
                    Interlocked.Increment(ref readOperations);
                }
            }
            catch (Exception)
            {
                Interlocked.Increment(ref consistencyErrors);
            }
        }));

        await Task.WhenAll(tasks);

        // Assert
        consistencyErrors.Should().Be(0, "并发访问下不应该出现一致性错误");
        
        _output.WriteLine($"缓存一致性测试结果:");
        _output.WriteLine($"  并发操作数: {concurrentOperations}");
        _output.WriteLine($"  读操作数: {readOperations}");
        _output.WriteLine($"  写操作数: {writeOperations}");
        _output.WriteLine($"  一致性错误数: {consistencyErrors}");
    }

    #endregion

    #region 压力测试

    /// <summary>
    /// 测试系统在持续高负载下的稳定性
    /// </summary>
    [Fact]
    public async Task SustainedLoad_ShouldMaintainStability()
    {
        // Arrange
        const int durationMinutes = 1; // 1分钟压力测试
        const int concurrentWorkers = 10;
        var endTime = DateTime.UtcNow.AddMinutes(durationMinutes);
        
        var totalOperations = 0;
        var errors = 0;
        var responseTimes = new ConcurrentBag<double>();

        _output.WriteLine($"开始 {durationMinutes} 分钟压力测试，并发数: {concurrentWorkers}");

        // Act
        var workers = Enumerable.Range(0, concurrentWorkers).Select(workerId => Task.Run(async () =>
        {
            var random = new Random(workerId);
            var planIds = _planBenefits.Keys.ToList();
            var operationCount = 0;
            
            while (DateTime.UtcNow < endTime)
            {
                try
                {
                    var stopwatch = Stopwatch.StartNew();
                    var planId = planIds[random.Next(planIds.Count)];
                    var userId = Guid.NewGuid();
                    
                    await _cacheService.GetUserVipStatusAsync(userId);
                    var benefits = await _cacheService.GetPlanBenefitsAsync(planId);
                    var validBenefits = benefits.Where(b => b.IsValidAt()).ToList();
                    
                    stopwatch.Stop();
                    responseTimes.Add(stopwatch.Elapsed.TotalMilliseconds);
                    
                    operationCount++;
                    
                    // 适当延迟避免过度消耗资源
                    await Task.Delay(10);
                }
                catch
                {
                    Interlocked.Increment(ref errors);
                }
            }
            
            Interlocked.Add(ref totalOperations, operationCount);
        }));

        await Task.WhenAll(workers);

        // Assert
        var allResponseTimes = responseTimes.ToList();
        var averageResponseTime = allResponseTimes.Average();
        var errorRate = (double)errors / totalOperations * 100;

        totalOperations.Should().BeGreaterThan(0);
        errorRate.Should().BeLessThan(1, "错误率应该小于1%");
        averageResponseTime.Should().BeLessThan(150, "持续压力下平均响应时间应小于150ms");

        _output.WriteLine($"压力测试结果:");
        _output.WriteLine($"  测试时长: {durationMinutes} 分钟");
        _output.WriteLine($"  总操作数: {totalOperations:N0}");
        _output.WriteLine($"  错误数: {errors}");
        _output.WriteLine($"  错误率: {errorRate:F2}%");
        _output.WriteLine($"  平均响应时间: {averageResponseTime:F2}ms");
        _output.WriteLine($"  吞吐量: {totalOperations / (durationMinutes * 60.0):F1} ops/sec");
    }

    /// <summary>
    /// 测试内存使用情况和垃圾回收影响
    /// </summary>
    [Fact]
    public async Task MemoryUsage_ShouldBeReasonable()
    {
        // Arrange
        const int iterations = 1000;
        var initialMemory = GC.GetTotalMemory(true);
        
        // Act
        for (int i = 0; i < iterations; i++)
        {
            var planId = _planBenefits.Keys.ElementAt(i % _planBenefits.Keys.Count);
            var userId = Guid.NewGuid();
            
            await _cacheService.SetUserVipStatusAsync(userId, true);
            await _cacheService.GetUserVipStatusAsync(userId);
            await _cacheService.GetPlanBenefitsAsync(planId);
            
            // 每100次操作检查一次内存
            if (i % 100 == 0)
            {
                var currentMemory = GC.GetTotalMemory(false);
                var memoryIncrease = currentMemory - initialMemory;
                
                // 如果内存增长过快，触发垃圾回收
                if (memoryIncrease > 50 * 1024 * 1024) // 50MB
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            }
        }

        // Force GC and measure final memory
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        
        var finalMemory = GC.GetTotalMemory(false);
        var memoryIncrease = finalMemory - initialMemory;

        // Assert
        memoryIncrease.Should().BeLessThan(20 * 1024 * 1024, "内存增长应该小于20MB");

        _output.WriteLine($"内存使用测试结果:");
        _output.WriteLine($"  初始内存: {initialMemory / 1024.0 / 1024.0:F2} MB");
        _output.WriteLine($"  最终内存: {finalMemory / 1024.0 / 1024.0:F2} MB");
        _output.WriteLine($"  内存增长: {memoryIncrease / 1024.0 / 1024.0:F2} MB");
        _output.WriteLine($"  操作次数: {iterations:N0}");
    }

    #endregion

    #region BenchmarkDotNet基准测试

    /// <summary>
    /// 运行BenchmarkDotNet基准测试
    /// </summary>
    [Fact]
    public void RunBenchmarkTests()
    {
        _output.WriteLine("开始运行BenchmarkDotNet基准测试...");
        
        // 注意：这在实际CI/CD中可能需要条件执行
        // var summary = BenchmarkRunner.Run<VipBenefitBenchmarks>();
        // _output.WriteLine($"基准测试完成，结果已保存到: {summary.ResultsDirectoryPath}");
        
        _output.WriteLine("BenchmarkDotNet测试已跳过（在CI/CD中运行）");
    }

    #endregion
}

/// <summary>
/// VIP权益基准测试类
/// 用于BenchmarkDotNet性能基准测试
/// </summary>
[MemoryDiagnoser]
[SimpleJob(launchCount: 1, warmupCount: 3, targetCount: 10)]
public class VipBenefitBenchmarks
{
    private VipBenefitCacheService _cacheService;
    private IMemoryCache _memoryCache;
    private ILogger<VipBenefitCacheService> _logger;
    private List<VipBenefit> _testBenefits;
    private Guid _planId;
    private Guid _userId;

    [GlobalSetup]
    public void Setup()
    {
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _logger = new LoggerFactory().CreateLogger<VipBenefitCacheService>();
        _cacheService = new VipBenefitCacheService(_memoryCache, _logger);
        
        _planId = Guid.NewGuid();
        _userId = Guid.NewGuid();
        _testBenefits = TestDataFactory.CreateTestVipBenefits(_planId, 10);
    }

    [Benchmark]
    public async Task<bool> GetUserVipStatus()
    {
        return await _cacheService.GetUserVipStatusAsync(_userId);
    }

    [Benchmark]
    public async Task<List<VipBenefit>> GetPlanBenefits()
    {
        return await _cacheService.GetPlanBenefitsAsync(_planId);
    }

    [Benchmark]
    public async Task SetUserVipStatus()
    {
        await _cacheService.SetUserVipStatusAsync(_userId, true);
    }

    [Benchmark]
    public async Task SetPlanBenefits()
    {
        await _cacheService.SetPlanBenefitsAsync(_planId, _testBenefits);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _memoryCache?.Dispose();
    }
}