using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Analytics.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.BackgroundServices;

/// <summary>
/// 系统指标收集后台服务
/// </summary>
public class SystemMetricsCollectorService : BackgroundService
{
    private readonly ILogger<SystemMetricsCollectorService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);

    public SystemMetricsCollectorService(
        ILogger<SystemMetricsCollectorService> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("系统指标收集服务已启动");

        using var timer = new PeriodicTimer(_interval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await CollectSystemMetricsAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("系统指标收集服务已停止");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "系统指标收集服务发生错误");
        }
    }

    private async Task CollectSystemMetricsAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var analyticsService = scope.ServiceProvider.GetRequiredService<IAnalyticsService>();

            // 收集CPU使用率
            await CollectCpuUsageAsync(analyticsService, cancellationToken);

            // 收集内存使用情况
            await CollectMemoryUsageAsync(analyticsService, cancellationToken);

            // 收集线程数
            await CollectThreadCountAsync(analyticsService, cancellationToken);

            // 收集GC信息
            await CollectGCInfoAsync(analyticsService, cancellationToken);

            // 收集处理请求数
            await CollectRequestCountAsync(analyticsService, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "收集系统指标时发生错误");
        }
    }

    private async Task CollectCpuUsageAsync(IAnalyticsService analyticsService, CancellationToken cancellationToken)
    {
        try
        {
            var process = Process.GetCurrentProcess();

            // 更新CPU时间信息
            process.Refresh();
            // 计算进程运行时间（替代UpTime属性）
            var upTime = (DateTime.Now - process.StartTime).TotalMilliseconds;
            var cpuUsage = process.TotalProcessorTime.TotalMilliseconds /
                           (Environment.ProcessorCount * upTime) * 100;

            await analyticsService.LogSystemMetricAsync(
                "CPU使用率",
                cpuUsage.ToString("F2"),
                "%",
                "资源使用",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "收集CPU使用率时发生错误");
        }
    }

    private async Task CollectMemoryUsageAsync(IAnalyticsService analyticsService, CancellationToken cancellationToken)
    {
        try
        {
            var process = Process.GetCurrentProcess();
            process.Refresh();

            // 工作集(MB)
            var workingSetMB = process.WorkingSet64 / (1024 * 1024);
            await analyticsService.LogSystemMetricAsync(
                "工作集内存",
                workingSetMB.ToString(),
                "MB",
                "资源使用",
                cancellationToken);

            // 专用内存(MB)
            var privateMemoryMB = process.PrivateMemorySize64 / (1024 * 1024);
            await analyticsService.LogSystemMetricAsync(
                "专用内存",
                privateMemoryMB.ToString(),
                "MB",
                "资源使用",
                cancellationToken);

            // 托管内存(MB)
            var managedMemoryMB = GC.GetTotalMemory(false) / (1024 * 1024);
            await analyticsService.LogSystemMetricAsync(
                "托管内存",
                managedMemoryMB.ToString(),
                "MB",
                "资源使用",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "收集内存使用情况时发生错误");
        }
    }

    private async Task CollectThreadCountAsync(IAnalyticsService analyticsService, CancellationToken cancellationToken)
    {
        try
        {
            var process = Process.GetCurrentProcess();
            process.Refresh();

            var threadCount = process.Threads.Count;
            await analyticsService.LogSystemMetricAsync(
                "线程数",
                threadCount.ToString(),
                "个",
                "资源使用",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "收集线程数时发生错误");
        }
    }

    private async Task CollectGCInfoAsync(IAnalyticsService analyticsService, CancellationToken cancellationToken)
    {
        try
        {
            // GC收集次数(各代)
            var gen0Collections = GC.CollectionCount(0);
            var gen1Collections = GC.CollectionCount(1);
            var gen2Collections = GC.CollectionCount(2);

            await analyticsService.LogSystemMetricAsync(
                "GC收集次数(Gen0)",
                gen0Collections.ToString(),
                "次",
                "垃圾回收",
                cancellationToken);

            await analyticsService.LogSystemMetricAsync(
                "GC收集次数(Gen1)",
                gen1Collections.ToString(),
                "次",
                "垃圾回收",
                cancellationToken);

            await analyticsService.LogSystemMetricAsync(
                "GC收集次数(Gen2)",
                gen2Collections.ToString(),
                "次",
                "垃圾回收",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "收集GC信息时发生错误");
        }
    }

    private async Task CollectRequestCountAsync(IAnalyticsService analyticsService, CancellationToken cancellationToken)
    {
        // 在实际应用中，应该从请求计数器中获取
        // 这里只是一个示例实现
        try
        {
            // 此处应该从某个全局计数器中获取当前请求数
            // 以下是一个模拟实现
            var requestCount = new Random().Next(10, 100);  // 模拟数据

            await analyticsService.LogSystemMetricAsync(
                "请求数/分钟",
                requestCount.ToString(),
                "个",
                "性能指标",
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "收集请求数时发生错误");
        }
    }
}