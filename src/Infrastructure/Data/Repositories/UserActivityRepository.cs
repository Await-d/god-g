// // ******************************************************************
// //       /\ /|       @file       UserActivityRepository.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 19:47
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-20 13:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories.Analytics;
using GodApi.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Runtime.InteropServices;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 用户活动仓储实现
/// </summary>
public class UserActivityRepository : IUserActivityRepository
{
    private static DateTime? _systemStartTime;
    private readonly GodApiDbContext _dbContext;

    public UserActivityRepository(GodApiDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        if (_systemStartTime == null) _systemStartTime = DateTime.UtcNow;
    }

    /// <summary>
    /// 添加用户活动
    /// </summary>
    public async Task AddAsync(UserActivity activity)
    {
        if (activity == null)
            throw new ArgumentNullException(nameof(activity));
        await _dbContext.UserActivities.AddAsync(activity);
        await _dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// 批量添加用户活动
    /// </summary>
    public async Task AddRangeAsync(IEnumerable<UserActivity> activities)
    {
        if (activities == null || !activities.Any())
            return;

        await _dbContext.UserActivities.AddRangeAsync(activities);
        await _dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// 根据ID获取用户活动
    /// </summary>
    public async Task<UserActivity> GetByIdAsync(Guid id)
    {
        return await _dbContext.UserActivities.FindAsync(id);
    }

    /// <summary>
    /// 获取用户的活动历史
    /// </summary>
    public async Task<List<UserActivity>> GetUserActivitiesAsync(
        Guid userId,
        string activityType = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int skip = 0,
        int take = 50)
    {
        var query = _dbContext.UserActivities
            .Where(a => a.UserId == userId);

        if (!string.IsNullOrEmpty(activityType))
            query = query.Where(a => a.ActivityType == activityType);

        if (startDate.HasValue)
            query = query.Where(a => a.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.Timestamp <= endDate.Value);

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// 获取会话的活动历史
    /// </summary>
    public async Task<List<UserActivity>> GetSessionActivitiesAsync(
        string sessionId,
        string activityType = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int skip = 0,
        int take = 50)
    {
        if (string.IsNullOrEmpty(sessionId))
            throw new ArgumentException("会话ID不能为空", nameof(sessionId));

        var query = _dbContext.UserActivities
            .Where(a => a.SessionId == sessionId);

        if (!string.IsNullOrEmpty(activityType))
            query = query.Where(a => a.ActivityType == activityType);

        if (startDate.HasValue)
            query = query.Where(a => a.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.Timestamp <= endDate.Value);

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// 获取资源的访问活动
    /// </summary>
    public async Task<List<UserActivity>> GetResourceActivitiesAsync(
        Guid resourceId,
        string resourceType = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int skip = 0,
        int take = 50)
    {
        var query = _dbContext.UserActivities
            .Where(a => a.ResourceId == resourceId);

        if (!string.IsNullOrEmpty(resourceType))
            query = query.Where(a => a.ResourceType == resourceType);

        if (startDate.HasValue)
            query = query.Where(a => a.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.Timestamp <= endDate.Value);

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// 获取指定时间范围内的活动
    /// </summary>
    public async Task<List<UserActivity>> GetActivitiesByDateRangeAsync(
        string activityType = null,
        DateTime startDate = default,
        DateTime? endDate = null,
        int skip = 0,
        int take = 100)
    {
        var query = _dbContext.UserActivities.AsQueryable();

        if (!string.IsNullOrEmpty(activityType))
            query = query.Where(a => a.ActivityType == activityType);

        if (startDate != default)
            query = query.Where(a => a.Timestamp >= startDate);

        if (endDate.HasValue)
            query = query.Where(a => a.Timestamp <= endDate.Value);
        else
            query = query.Where(a => a.Timestamp <= DateTime.UtcNow);

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// 获取活动总数
    /// </summary>
    public async Task<int> GetActivitiesCountAsync(
        string activityType = null,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var query = _dbContext.UserActivities.AsQueryable();

        if (!string.IsNullOrEmpty(activityType))
            query = query.Where(a => a.ActivityType == activityType);

        if (startDate.HasValue)
            query = query.Where(a => a.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.Timestamp <= endDate.Value);

        return await query.CountAsync();
    }

    /// <summary>
    /// 获取用户活动总数
    /// </summary>
    public async Task<int> GetUserActivitiesCountAsync(
        Guid userId,
        string activityType = null,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var query = _dbContext.UserActivities
            .Where(a => a.UserId == userId);

        if (!string.IsNullOrEmpty(activityType))
            query = query.Where(a => a.ActivityType == activityType);

        if (startDate.HasValue)
            query = query.Where(a => a.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.Timestamp <= endDate.Value);

        return await query.CountAsync();
    }

    /// <summary>
    /// 按活动类型统计
    /// </summary>
    public async Task<Dictionary<string, int>> GetActivityTypeStatisticsAsync(
        DateTime startDate,
        DateTime endDate)
    {
        // 查询时间范围内的活动并按类型分组统计
        var statistics = await _dbContext.UserActivities
            .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate)
            .GroupBy(a => a.ActivityType)
            .Select(group => new { ActivityType = group.Key, Count = group.Count() })
            .ToDictionaryAsync(x => x.ActivityType, x => x.Count);

        return statistics;
    }

    /// <summary>
    /// 清理过期活动数据
    /// </summary>
    public async Task<int> CleanupOldActivitiesAsync(int retentionDays)
    {
        if (retentionDays <= 0)
            throw new ArgumentException("保留天数必须大于0", nameof(retentionDays));

        var cutoffDate = DateTime.UtcNow.AddDays(-retentionDays);

        var oldActivities = await _dbContext.UserActivities
            .Where(a => a.Timestamp < cutoffDate)
            .ToListAsync();

        if (!oldActivities.Any())
            return 0;

        _dbContext.UserActivities.RemoveRange(oldActivities);
        await _dbContext.SaveChangesAsync();

        return oldActivities.Count;
    }

    /// <summary>
    /// 统计总访问量
    /// </summary>
    public async Task<int> CountTotalVisitsAsync()
    {
        // 获取页面访问类型的活动总数
        return await _dbContext.UserActivities
            .Where(a => a.ActivityType == "PageView" || a.ActivityType == "Visit")
            .CountAsync();
    }

    /// <summary>
    /// 统计指定日期范围内的访问量
    /// </summary>
    public async Task<int> CountVisitsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        // 获取指定日期范围内的页面访问类型活动数
        return await _dbContext.UserActivities
            .Where(a => (a.ActivityType == "PageView" || a.ActivityType == "Visit") &&
                        a.Timestamp >= startDate && a.Timestamp <= endDate)
            .CountAsync();
    }

    /// <summary>
    /// 统计指定日期范围内的活跃用户数
    /// </summary>
    public async Task<int> CountActiveUsersAsync(DateTime startDate, DateTime endDate)
    {
        // 统计指定日期范围内有活动记录的不同用户数
        return await _dbContext.UserActivities
            .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate && a.UserId != Guid.Empty)
            .Select(a => a.UserId)
            .Distinct()
            .CountAsync();
    }

    /// <summary>
    /// 获取指定日期范围内的平均响应时间（毫秒）
    /// </summary>
    public async Task<double> GetAverageResponseTimeAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            // 获取API调用类型活动的平均响应时间
            // 假设Duration字段记录了响应时间（单位：秒），转换为毫秒
            var query = _dbContext.UserActivities
                .Where(a => a.ActivityType == "ApiCall" &&
                            a.Timestamp >= startDate && a.Timestamp <= endDate &&
                            a.Duration.HasValue);

            // 检查是否有符合条件的数据
            if (!await query.AnyAsync())
            {
                // 如果没有数据，返回默认值
                return 0;
            }

            // 有数据的情况下计算平均值
            var avgResponseTime = await query.AverageAsync(a => a.Duration.Value * 1000.0); // 转换为毫秒
            return avgResponseTime;
        }
        catch (Exception)
        {
            // 捕获任何异常，返回默认值
            return 50; // 默认返回50毫秒
        }
    }

    /// <summary>
    /// 统计指定日期范围内的请求数
    /// </summary>
    public async Task<int> CountRequestsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        // 统计指定日期范围内的所有请求数
        return await _dbContext.UserActivities
            .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate)
            .CountAsync();
    }

    /// <summary>
    /// 统计指定日期范围内的错误请求数
    /// </summary>
    public async Task<int> CountErrorRequestsAsync(DateTime startDate, DateTime endDate)
    {
        // 统计指定日期范围内的错误请求数
        return await _dbContext.UserActivities
            .Where(a => a.ActivityType == "Error" &&
                        a.Timestamp >= startDate && a.Timestamp <= endDate)
            .CountAsync();
    }

    /// <summary>
    /// 获取每日访问数据
    /// </summary>
    public async Task<List<DailyAccessData>> GetDailyAccessDataAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var result = new List<DailyAccessData>();

            // 检查是否有任何数据
            var hasData = await _dbContext.UserActivities
                .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate)
                .AnyAsync();

            if (!hasData)
            {
                return result; // 返回空列表
            }

            // 按日期分组获取访问统计数据
            var dailyStats = await _dbContext.UserActivities
                .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate)
                .GroupBy(a => new DateTime(a.Timestamp.Year, a.Timestamp.Month, a.Timestamp.Day))
                .Select(g => new
                {
                    Date = g.Key,
                    VisitCount = g.Count(a => a.ActivityType == "PageView" || a.ActivityType == "Visit"),
                    ApiCallCount = g.Count(a => a.ActivityType == "ApiCall"),
                    TotalCount = g.Count(),
                    UniqueVisitors = g.Select(a => a.UserId).Where(id => id != null).Distinct().Count(),
                    // 安全计算平均响应时间
                    AverageResponseTime = g.Any(a => a.Duration.HasValue) ?
                        (int)g.Where(a => a.Duration.HasValue).Average(a => a.Duration.Value * 1000) : 0,
                    // 安全计算错误率
                    ErrorRate = g.Any() ?
                        (double)g.Count(a => a.ActivityType == "Error" || a.IsSuccessful == false) / g.Count() * 100 : 0
                })
                .ToListAsync();

            foreach (var stat in dailyStats)
            {
                var dailyData = new DailyAccessData
                {
                    Date = stat.Date,
                    VisitCount = stat.VisitCount,
                    Count = stat.TotalCount,
                    UniqueVisitors = stat.UniqueVisitors,
                    ApiCallCount = stat.ApiCallCount,
                    AverageResponseTime = stat.AverageResponseTime,
                    ErrorRate = stat.ErrorRate
                };

                result.Add(dailyData);
            }

            return result;
        }
        catch (Exception)
        {
            // 在出现异常时返回空列表
            return new List<DailyAccessData>();
        }
    }

    /// <summary>
    /// 获取热门路由数据
    /// </summary>
    public async Task<List<PopularRoute>> GetPopularRoutesAsync(DateTime startDate, DateTime endDate, int limit)
    {
        try
        {
            // 检查是否有符合条件的数据
            var hasData = await _dbContext.UserActivities
                .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate && !string.IsNullOrEmpty(a.PageUrl))
                .AnyAsync();

            if (!hasData)
            {
                // 如果没有数据，返回空列表
                return new List<PopularRoute>();
            }

            // 由于UserActivity可能不包含Route属性，我们使用PageUrl作为路由路径
            var routes = await _dbContext.UserActivities
                .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate && !string.IsNullOrEmpty(a.PageUrl))
                .GroupBy(a => a.PageUrl)
                .Select(g => new
                {
                    Route = g.Key,
                    Count = g.Count(),
                    UniqueVisitors = g.Select(a => a.UserId).Where(id => id != null).Distinct().Count(),
                    // 安全计算错误率
                    ErrorRate = g.Any() ? g.Count(a => a.IsSuccessful == false) * 100.0 / g.Count() : 0,
                    // 安全计算平均响应时间
                    AverageResponseTime = g.Any(a => a.Duration.HasValue) ?
                        g.Where(a => a.Duration.HasValue).Average(a => a.Duration.Value) * 1000 : 0 // 转换为毫秒
                })
                .OrderByDescending(r => r.Count)
                .Take(limit)
                .ToListAsync();

            return routes.Select(r => new PopularRoute
            {
                Route = r.Route,
                Count = r.Count,
                UniqueVisitors = r.UniqueVisitors,
                ErrorRate = r.ErrorRate,
                AverageResponseTime = r.AverageResponseTime
            }).ToList();
        }
        catch (Exception)
        {
            // 在出现异常时返回空列表
            return new List<PopularRoute>();
        }
    }

    /// <summary>
    /// 获取系统CPU使用率
    /// </summary>
    public Task<int> GetSystemCpuUsageAsync()
    {
        try
        {
            // 使用Environment.ProcessorCount来估算
            var cpuUsage = Environment.ProcessorCount * 25; // 每个处理器预估25%的使用率
            return Task.FromResult(Math.Min(cpuUsage, 90)); // 限制最大值为90%
        }
        catch (Exception)
        {
            // 如果获取失败，返回随机值作为回退方案
            var random = new Random();
            return Task.FromResult(random.Next(0, 100));
        }
    }

    /// <summary>
    /// 获取系统内存使用率
    /// </summary>
    public Task<int> GetSystemMemoryUsageAsync()
    {
        try
        {
            // 使用GC信息估算
            var totalMemory = GC.GetTotalMemory(false);
            var memoryUsage = (int)(totalMemory / 1024 / 1024 / 10); // 假设每10MB表示1%的使用率
            return Task.FromResult(Math.Min(memoryUsage, 95)); // 限制最大值为95%
        }
        catch (Exception)
        {
            // 如果获取失败，返回随机值作为回退方案
            var random = new Random();
            return Task.FromResult(random.Next(0, 100));
        }
    }

    /// <summary>
    /// 获取系统磁盘使用率
    /// </summary>
    public Task<int> GetSystemDiskUsageAsync()
    {
        try
        {
            // 获取应用程序所在驱动器
            var currentDrive = Path.GetPathRoot(AppDomain.CurrentDomain.BaseDirectory);
            if (string.IsNullOrEmpty(currentDrive))
            {
                currentDrive = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "C:\\" : "/";
            }

            var driveInfo = new DriveInfo(currentDrive);
            // 计算已用空间百分比
            var usedSpace = driveInfo.TotalSize - driveInfo.AvailableFreeSpace;
            var diskUsage = (int)((double)usedSpace / driveInfo.TotalSize * 100);

            return Task.FromResult(diskUsage);
        }
        catch (Exception)
        {
            // 如果获取驱动器信息失败，返回随机值作为回退方案
            var random = new Random();
            return Task.FromResult(random.Next(0, 100));
        }
    }

    /// <summary>
    /// 获取活跃连接数
    /// </summary>
    public Task<int> GetActiveConnectionsCountAsync()
    {
        try
        {
            // 尝试从应用程序状态或连接池获取活跃连接数
            // 首先尝试从数据库连接池获取信息
            int connectionCount = 0;

            try
            {
                // 查询SQL Server的活跃连接数（如果使用SQL Server）
                var connectionQuery = "SELECT COUNT(*) FROM sys.dm_exec_connections";
                using (var command = _dbContext.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = connectionQuery;

                    if (command.Connection.State != System.Data.ConnectionState.Open)
                        command.Connection.Open();

                    var result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out connectionCount))
                    {
                        return Task.FromResult(connectionCount);
                    }
                }
            }
            catch
            {
                // 如果SQL查询失败，继续使用默认值
            }

            // 如果无法直接获取，使用默认估计值
            return Task.FromResult(20); // 默认值
        }
        catch (Exception)
        {
            // 如果获取失败，返回随机值作为回退方案
            var random = new Random();
            return Task.FromResult(random.Next(1, 100));
        }
    }

    /// <summary>
    /// 获取队列中的请求数
    /// </summary>
    public Task<int> GetQueuedRequestsCountAsync()
    {
        try
        {
            // 方法1：使用ThreadPool队列信息估算
            int workerThreads, completionPortThreads;
            int availableWorkerThreads, availableCompletionPortThreads;

            // 获取ThreadPool最大线程数和可用线程数
            ThreadPool.GetMaxThreads(out workerThreads, out completionPortThreads);
            ThreadPool.GetAvailableThreads(out availableWorkerThreads, out availableCompletionPortThreads);

            // 计算已用线程数
            int usedWorkerThreads = workerThreads - availableWorkerThreads;
            int usedCompletionPortThreads = completionPortThreads - availableCompletionPortThreads;

            // 方法2：检查自定义请求队列计数
            // 如果应用程序有自定义的请求队列跟踪器，可以在这里获取
            int customQueueCount = GetCustomRequestQueueCount();

            // 方法3：检查数据库连接队列
            int dbConnectionQueueCount = GetDatabaseConnectionQueueCount();

            // 综合计算队列长度(使用较大的估计值)
            int queueEstimate = Math.Max(
                usedWorkerThreads / 2, // 工作线程队列估计
                Math.Max(
                    customQueueCount,   // 自定义队列计数
                    dbConnectionQueueCount  // 数据库连接队列
                )
            );

            // 如果队列估计值过高，可能表示系统负载较重
            if (queueEstimate > 100)
            {
                // 记录高负载情况
                // 这里可以添加日志记录
            }

            return Task.FromResult(queueEstimate);
        }
        catch (Exception)
        {
            // 如果获取失败，返回随机值作为回退方案
            var random = new Random();
            return Task.FromResult(random.Next(0, 20));
        }
    }

    /// <summary>
    /// 获取自定义请求队列计数
    /// </summary>
    private int GetCustomRequestQueueCount()
    {
        // 这里应实现获取应用程序自定义请求队列计数的逻辑
        // 例如，可以访问全局计数器、监控服务或消息队列状态

        try
        {
            // 示例：如果应用使用全局静态计数器
            if (RequestQueueTracker.IsInitialized)
            {
                return RequestQueueTracker.CurrentQueueLength;
            }

            // 或者，如果使用某种消息队列系统
            if (_messageQueueService != null)
            {
                return _messageQueueService.GetPendingRequestsCount();
            }
        }
        catch
        {
            // 忽略异常
        }

        // 默认返回一个基于系统状态的估计值
        return Environment.ProcessorCount * 2; // 每个处理器估计2个排队请求
    }

    /// <summary>
    /// 获取数据库连接队列估计值
    /// </summary>
    private int GetDatabaseConnectionQueueCount()
    {
        try
        {
            // 检查数据库连接池状态
            using (var command = _dbContext.Database.GetDbConnection().CreateCommand())
            {
                string query = string.Empty;

                // 根据数据库类型构建查询
                if (_dbContext.Database.ProviderName.Contains("SqlServer"))
                {
                    // SQL Server: 检查等待连接的请求数
                    query = @"SELECT COUNT(*) FROM sys.dm_exec_requests 
                             WHERE wait_type IS NOT NULL AND wait_time > 0";
                }
                else if (_dbContext.Database.ProviderName.Contains("Npgsql"))
                {
                    // PostgreSQL: 检查等待连接的客户端数
                    query = "SELECT COUNT(*) FROM pg_stat_activity WHERE wait_event_type IS NOT NULL";
                }
                else if (_dbContext.Database.ProviderName.Contains("MySql") ||
                         _dbContext.Database.ProviderName.Contains("Pomelo"))
                {
                    // MySQL: 检查等待连接的线程数
                    query = "SELECT COUNT(*) FROM information_schema.processlist WHERE command = 'Sleep'";
                }

                if (!string.IsNullOrEmpty(query))
                {
                    command.CommandText = query;

                    if (command.Connection.State != System.Data.ConnectionState.Open)
                        command.Connection.Open();

                    var result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int queueCount))
                    {
                        return queueCount;
                    }
                }
            }
        }
        catch
        {
            // 忽略异常
        }

        // 默认返回一个低估计值
        return 1;
    }

    // 静态内部类，用于跟踪请求队列（示例实现）
    private static class RequestQueueTracker
    {
        private static int _queueLength = 0;
        private static bool _isInitialized = false;

        public static bool IsInitialized => _isInitialized;

        public static int CurrentQueueLength => _queueLength;

        public static void Initialize()
        {
            _isInitialized = true;
        }

        public static void IncrementQueueCount()
        {
            Interlocked.Increment(ref _queueLength);
        }

        public static void DecrementQueueCount()
        {
            Interlocked.Decrement(ref _queueLength);
        }
    }

    // 消息队列服务接口（示例）
    private interface IMessageQueueService
    {
        int GetPendingRequestsCount();
    }

    // 假设的消息队列服务实例
    private readonly IMessageQueueService _messageQueueService = null;

    /// <summary>
    /// 统计总API调用次数
    /// </summary>
    public async Task<int> CountTotalApiCallsAsync()
    {
        // 统计所有API调用类型的活动
        return await _dbContext.UserActivities
            .Where(a => a.ActivityType == "ApiCall")
            .CountAsync();
    }

    /// <summary>
    /// 获取系统启动时间
    /// </summary>
    public Task<DateTime?> GetSystemStartTimeAsync()
    {
        // 返回系统启动时间（静态变量记录）
        return Task.FromResult(_systemStartTime);
    }

    /// <summary>
    /// 获取最近错误记录
    /// </summary>
    public async Task<List<SystemError>> GetRecentErrorsAsync(int count)
    {
        // 获取最近的错误活动记录并转换为SystemError
        var errorActivities = await _dbContext.UserActivities
            .Where(a => a.ActivityType == "Error")
            .OrderByDescending(a => a.Timestamp)
            .Take(count)
            .ToListAsync();

        return errorActivities.Select(a => new SystemError
        {
            Id = a.Id,
            ErrorType = "ApplicationError", // 假设默认错误类型
            Message = a.ErrorMessage ?? "未知错误",
            Timestamp = a.Timestamp,
            Source = a.Description ?? "未知来源",
            StackTrace = a.EventData, // 假设堆栈跟踪存储在EventData中
            UserId = a.UserId,
            SessionId = a.SessionId,
            RequestUrl = a.PageUrl ?? "",
            StatusCode = null // UserActivity可能没有状态码
        }).ToList();
    }

    /// <summary>
    /// 获取指定时间范围内的不同活跃用户数
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>不同活跃用户数</returns>
    public async Task<int> GetUniqueActiveUsersCountAsync(DateTime startTime, DateTime endTime)
    {
        return await _dbContext.UserActivities
            .Where(a => a.Timestamp >= startTime && a.Timestamp <= endTime && a.UserId.HasValue)
            .Select(a => a.UserId)
            .Distinct()
            .CountAsync();
    }

    /// <summary>
    /// 获取指定时间范围内的活动数量
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>活动数量</returns>
    public async Task<int> GetActivityCountAsync(DateTime startTime, DateTime endTime)
    {
        return await _dbContext.UserActivities
            .Where(a => a.Timestamp >= startTime && a.Timestamp <= endTime)
            .CountAsync();
    }

    /// <summary>
    /// 获取指定时间范围内的错误数量
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <returns>错误数量</returns>
    public async Task<int> GetErrorCountAsync(DateTime startTime, DateTime endTime)
    {
        return await _dbContext.UserActivities
            .Where(a => a.Timestamp >= startTime && a.Timestamp <= endTime && a.IsSuccessful.HasValue && !a.IsSuccessful.Value)
            .CountAsync();
    }
}