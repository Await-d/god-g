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
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories.Analytics;
using GodApi.Infrastructure.Data.Persistence;
using Microsoft.EntityFrameworkCore;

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
        // 获取API调用类型活动的平均响应时间
        // 假设Duration字段记录了响应时间（单位：秒），转换为毫秒
        var avgResponseTime = await _dbContext.UserActivities
            .Where(a => a.ActivityType == "ApiCall" &&
                        a.Timestamp >= startDate && a.Timestamp <= endDate &&
                        a.Duration.HasValue)
            .AverageAsync(a => a.Duration.Value * 1000.0); // 转换为毫秒

        return avgResponseTime;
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
    /// 获取活跃连接数
    /// </summary>
    public Task<int> GetActiveConnectionsCountAsync()
    {
        // 在实际实现中，应从连接管理器或应用状态服务获取活跃连接数
        // 这里仅返回一个模拟值，实际应用中应替换为真实实现
        var random = new Random();
        return Task.FromResult(random.Next(1, 1000));
    }

    /// <summary>
    /// 获取队列中的请求数
    /// </summary>
    public Task<int> GetQueuedRequestsCountAsync()
    {
        // 在实际实现中，应从请求队列或任务调度器获取排队请求数
        // 这里仅返回一个模拟值，实际应用中应替换为真实实现
        var random = new Random();
        return Task.FromResult(random.Next(0, 100));
    }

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
    /// 获取每日访问数据
    /// </summary>
    public async Task<List<DailyAccessData>> GetDailyAccessDataAsync(DateTime startDate, DateTime endDate)
    {
        var result = new List<DailyAccessData>();
        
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
                UniqueVisitors = g.Select(a => a.UserId).Where(id => id != null).Distinct().Count()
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
                // 以下字段在实际项目中应从相关统计中获取
                AverageResponseTime = 0,
                ErrorRate = 0
            };
            
            result.Add(dailyData);
        }
        
        return result;
    }

    /// <summary>
    /// 获取热门路由数据
    /// </summary>
    public async Task<List<PopularRoute>> GetPopularRoutesAsync(DateTime startDate, DateTime endDate, int limit)
    {
        // 由于UserActivity可能不包含Route属性，我们使用PageUrl作为路由路径
        var routes = await _dbContext.UserActivities
            .Where(a => a.Timestamp >= startDate && a.Timestamp <= endDate && !string.IsNullOrEmpty(a.PageUrl))
            .GroupBy(a => a.PageUrl)
            .Select(g => new
            {
                Route = g.Key,
                Count = g.Count(),
                UniqueVisitors = g.Select(a => a.UserId).Where(id => id != null).Distinct().Count(),
                // 以下统计数据在实际项目中应该根据业务需求计算
                ErrorRate = g.Count(a => a.IsSuccessful == false) * 100.0 / g.Count(),
                // 假设我们使用Duration字段计算平均响应时间
                AverageResponseTime = g.Average(a => a.Duration ?? 0) * 1000 // 转换为毫秒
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

    /// <summary>
    /// 获取系统CPU使用率
    /// </summary>
    public Task<int> GetSystemCpuUsageAsync()
    {
        // 在实际实现中，应从系统监控服务或性能计数器获取CPU使用率
        // 这里仅返回一个模拟值，实际应用中应替换为真实实现
        var random = new Random();
        return Task.FromResult(random.Next(0, 100));
    }

    /// <summary>
    /// 获取系统内存使用率
    /// </summary>
    public Task<int> GetSystemMemoryUsageAsync()
    {
        // 在实际实现中，应从系统监控服务或性能计数器获取内存使用率
        // 这里仅返回一个模拟值，实际应用中应替换为真实实现
        var random = new Random();
        return Task.FromResult(random.Next(0, 100));
    }

    /// <summary>
    /// 获取系统磁盘使用率
    /// </summary>
    public Task<int> GetSystemDiskUsageAsync()
    {
        // 在实际实现中，应从系统监控服务或性能计数器获取磁盘使用率
        // 这里仅返回一个模拟值，实际应用中应替换为真实实现
        var random = new Random();
        return Task.FromResult(random.Next(0, 100));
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
}