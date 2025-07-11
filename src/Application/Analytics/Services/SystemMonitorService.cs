// // ******************************************************************
// //       /\ /|       @file       SystemMonitorService.cs
// //       \ V/        @brief      系统监控服务实现
// //       | "")       @author     Claude
// //       /  |
// //      /  \\        @Modified   2023-07-20 10:30
// //    *(__\_\        @Copyright  Copyright (c) 2023
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Domain.Repositories.Analytics;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Analytics.Services
{
    /// <summary>
    /// 系统监控服务实现
    /// </summary>
    public class SystemMonitorService : ISystemMonitorService
    {
        private readonly IUserActivityRepository _activityRepository;
        private readonly ILogger<SystemMonitorService> _logger;

        // 性能数据缓存，减少重复计算
        private SystemPerformanceOverviewDto _cachedPerformance;
        private DateTime _lastPerformanceUpdate = DateTime.MinValue;

        // 性能历史数据缓存
        private readonly Dictionary<string, PerformanceHistoryDto> _performanceHistoryCache = new();
        private readonly Dictionary<string, DateTime> _performanceHistoryCacheTime = new();

        /// <summary>
        /// 构造函数
        /// </summary>
        public SystemMonitorService(
            IUserActivityRepository activityRepository,
            ILogger<SystemMonitorService> logger)
        {
            _activityRepository = activityRepository ?? throw new ArgumentNullException(nameof(activityRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 获取系统性能概览
        /// </summary>
        public async Task<SystemPerformanceOverviewDto> GetSystemPerformanceOverviewAsync(
            CancellationToken cancellationToken = default)
        {
            // 缓存5秒，避免频繁获取
            if (_cachedPerformance != null &&
                (DateTime.UtcNow - _lastPerformanceUpdate).TotalSeconds < 5)
            {
                return _cachedPerformance;
            }

            _logger.LogInformation("获取系统性能概览数据");

            try
            {
                // 创建结果对象
                var result = new SystemPerformanceOverviewDto
                {
                    LastUpdateTime = DateTime.UtcNow
                };

                // 获取CPU使用率
                var cpuUsage = await _activityRepository.GetSystemCpuUsageAsync();
                result.Cpu.Usage = cpuUsage;
                result.Cpu.CoreCount = Environment.ProcessorCount;

                // 获取内存使用率
                var memoryUsage = await _activityRepository.GetSystemMemoryUsageAsync();
                result.Memory.Usage = memoryUsage;

                // 获取总内存和已用内存
                result.Memory.Total = GetTotalMemory();
                result.Memory.Used = (long)(result.Memory.Total * (result.Memory.Usage / 100.0));

                // 设置交换空间信息
                result.Memory.Swap.Total = GetTotalSwapMemory();
                result.Memory.Swap.Usage = 60; // 示例值，实际应从系统获取
                result.Memory.Swap.Used = (long)(result.Memory.Swap.Total * (result.Memory.Swap.Usage / 100.0));

                // 获取磁盘使用率
                var diskUsage = await _activityRepository.GetSystemDiskUsageAsync();
                result.Disk.Usage = diskUsage;

                // 获取总磁盘空间和已用空间
                (result.Disk.Total, result.Disk.Used) = GetDiskSpace();

                // 设置磁盘IO信息
                result.Disk.Iops = 120; // 示例值，实际应从系统获取
                result.Disk.ReadSpeed = 25.5; // 示例值，实际应从系统获取
                result.Disk.WriteSpeed = 15.2; // 示例值，实际应从系统获取

                // 获取网络信息
                var connections = await _activityRepository.GetActiveConnectionsCountAsync();
                result.Network.Connections = connections;
                result.Network.Inbound = 2.5; // 示例值，实际应从系统获取
                result.Network.Outbound = 1.8; // 示例值，实际应从系统获取

                // 获取系统运行时间
                var startTime = await _activityRepository.GetSystemStartTimeAsync();
                if (startTime.HasValue)
                {
                    result.Uptime = (long)(DateTime.UtcNow - startTime.Value).TotalSeconds;
                }

                // 更新缓存
                _cachedPerformance = result;
                _lastPerformanceUpdate = DateTime.UtcNow;

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统性能概览数据失败");
                throw;
            }
        }

        /// <summary>
        /// 获取性能历史数据
        /// </summary>
        public async Task<PerformanceHistoryDto> GetPerformanceHistoryAsync(
            string metric,
            string timespan,
            string interval,
            CancellationToken cancellationToken = default)
        {
            // 生成缓存键
            string cacheKey = $"{metric}_{timespan}_{interval}";

            // 缓存30秒，避免频繁获取
            if (_performanceHistoryCache.TryGetValue(cacheKey, out var cachedData) &&
                _performanceHistoryCacheTime.TryGetValue(cacheKey, out var cacheTime) &&
                (DateTime.UtcNow - cacheTime).TotalSeconds < 30)
            {
                return cachedData;
            }

            _logger.LogInformation("获取性能历史数据，指标：{Metric}，时间范围：{Timespan}，间隔：{Interval}",
                metric, timespan, interval);

            try
            {
                // 计算开始和结束时间
                var endTime = DateTime.UtcNow;
                var startTime = GetStartTimeFromTimespan(endTime, timespan);

                // 创建结果对象
                var result = new PerformanceHistoryDto
                {
                    Metric = metric,
                    Timespan = timespan,
                    Interval = interval,
                    Unit = GetMetricUnit(metric)
                };

                // 生成时间点
                var timePoints = GenerateTimePoints(startTime, endTime, interval);
                result.Timestamps = timePoints;

                // 根据指标类型获取相应的数据
                switch (metric.ToLower())
                {
                    case "cpu":
                        result.Values = await GetCpuHistoryDataAsync(timePoints);
                        break;
                    case "memory":
                        result.Values = await GetMemoryHistoryDataAsync(timePoints);
                        break;
                    case "disk":
                        result.Values = await GetDiskHistoryDataAsync(timePoints);
                        break;
                    case "network":
                        result.Values = await GetNetworkHistoryDataAsync(timePoints);
                        break;
                    default:
                        throw new ArgumentException($"不支持的指标类型: {metric}");
                }

                // 更新缓存
                _performanceHistoryCache[cacheKey] = result;
                _performanceHistoryCacheTime[cacheKey] = DateTime.UtcNow;

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取性能历史数据失败");
                throw;
            }
        }

        #region 辅助方法

        /// <summary>
        /// 获取总内存(MB)
        /// </summary>
        private long GetTotalMemory()
        {
            try
            {
                // 实际实现应该从系统获取
                // 这里返回示例值
                return 8 * 1024; // 8GB
            }
            catch
            {
                return 4 * 1024; // 默认4GB
            }
        }

        /// <summary>
        /// 获取总交换空间(MB)
        /// </summary>
        private long GetTotalSwapMemory()
        {
            try
            {
                // 实际实现应该从系统获取
                // 这里返回示例值
                return 4 * 1024; // 4GB
            }
            catch
            {
                return 2 * 1024; // 默认2GB
            }
        }

        /// <summary>
        /// 获取磁盘空间
        /// </summary>
        /// <returns>(总空间MB, 已用空间MB)</returns>
        private (long Total, long Used) GetDiskSpace()
        {
            try
            {
                // 实际实现应该从系统获取
                // 这里返回示例值
                long total = 512 * 1024; // 512GB
                long used = 256 * 1024; // 256GB
                return (total, used);
            }
            catch
            {
                return (256 * 1024, 128 * 1024); // 默认值
            }
        }

        /// <summary>
        /// 根据时间范围计算开始时间
        /// </summary>
        private DateTime GetStartTimeFromTimespan(DateTime endTime, string timespan)
        {
            return timespan.ToLower() switch
            {
                "hour" => endTime.AddHours(-1),
                "day" => endTime.AddDays(-1),
                "week" => endTime.AddDays(-7),
                "month" => endTime.AddMonths(-1),
                _ => endTime.AddDays(-1) // 默认为一天
            };
        }

        /// <summary>
        /// 获取指标单位
        /// </summary>
        private string GetMetricUnit(string metric)
        {
            return metric.ToLower() switch
            {
                "cpu" => "%",
                "memory" => "%",
                "disk" => "%",
                "network" => "MB/s",
                _ => ""
            };
        }

        /// <summary>
        /// 生成时间点列表
        /// </summary>
        private List<DateTime> GenerateTimePoints(DateTime startTime, DateTime endTime, string interval)
        {
            var result = new List<DateTime>();
            DateTime current = startTime;

            while (current <= endTime)
            {
                result.Add(current);
                current = interval.ToLower() switch
                {
                    "minute" => current.AddMinutes(1),
                    "hour" => current.AddHours(1),
                    "day" => current.AddDays(1),
                    _ => current.AddHours(1) // 默认为小时
                };
            }

            return result;
        }

        /// <summary>
        /// 获取CPU历史数据
        /// </summary>
        private async Task<List<double>> GetCpuHistoryDataAsync(List<DateTime> timePoints)
        {
            // 此处应该查询历史数据
            // 由于没有实际的历史数据存储，这里模拟生成一些数据
            var result = new List<double>();
            var random = new Random();

            foreach (var time in timePoints)
            {
                // 生成40%-80%之间的随机值，并添加一些波动
                var baseValue = 60.0;
                var hoursEffect = Math.Sin(time.Hour * Math.PI / 12) * 10; // 模拟一天内的波动
                var randomEffect = random.NextDouble() * 10 - 5; // 添加随机波动

                var value = baseValue + hoursEffect + randomEffect;
                value = Math.Max(0, Math.Min(100, value)); // 确保在0-100范围内

                result.Add(Math.Round(value, 2));
            }

            return result;
        }

        /// <summary>
        /// 获取内存历史数据
        /// </summary>
        private async Task<List<double>> GetMemoryHistoryDataAsync(List<DateTime> timePoints)
        {
            // 此处应该查询历史数据
            // 由于没有实际的历史数据存储，这里模拟生成一些数据
            var result = new List<double>();
            var random = new Random();

            foreach (var time in timePoints)
            {
                // 生成50%-85%之间的随机值，并添加一些波动
                var baseValue = 65.0;
                var hoursEffect = Math.Sin(time.Hour * Math.PI / 12) * 5; // 模拟一天内的波动
                var randomEffect = random.NextDouble() * 10 - 5; // 添加随机波动

                var value = baseValue + hoursEffect + randomEffect;
                value = Math.Max(0, Math.Min(100, value)); // 确保在0-100范围内

                result.Add(Math.Round(value, 2));
            }

            return result;
        }

        /// <summary>
        /// 获取磁盘历史数据
        /// </summary>
        private async Task<List<double>> GetDiskHistoryDataAsync(List<DateTime> timePoints)
        {
            // 此处应该查询历史数据
            // 由于没有实际的历史数据存储，这里模拟生成一些数据
            var result = new List<double>();
            var random = new Random();
            var diskUsage = await _activityRepository.GetSystemDiskUsageAsync();

            foreach (var time in timePoints)
            {
                // 基于当前磁盘使用率生成历史数据，添加轻微波动
                var randomEffect = random.NextDouble() * 6 - 3; // 添加随机波动

                var value = diskUsage + randomEffect;
                value = Math.Max(0, Math.Min(100, value)); // 确保在0-100范围内

                result.Add(Math.Round(value, 2));
            }

            return result;
        }

        /// <summary>
        /// 获取网络历史数据
        /// </summary>
        private async Task<List<double>> GetNetworkHistoryDataAsync(List<DateTime> timePoints)
        {
            // 此处应该查询历史数据
            // 由于没有实际的历史数据存储，这里模拟生成一些数据
            var result = new List<double>();
            var random = new Random();

            foreach (var time in timePoints)
            {
                // 生成0-10MB/s之间的随机值，并添加一些波动
                var baseValue = 4.0;
                var hoursEffect = Math.Sin(time.Hour * Math.PI / 6) * 2; // 模拟一天内的波动
                var randomEffect = random.NextDouble() * 2 - 1; // 添加随机波动

                var value = baseValue + hoursEffect + randomEffect;
                value = Math.Max(0, value); // 确保不小于0

                result.Add(Math.Round(value, 2));
            }

            return result;
        }

        #endregion
    }
}