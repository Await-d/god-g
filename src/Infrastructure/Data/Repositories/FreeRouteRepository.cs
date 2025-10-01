// // ******************************************************************
// //       /\ /|       @file       FreeRouteRepository.cs
// //       \ V/        @brief      免费路由仓储实现
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data;
using GodApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 免费路由仓储实现
/// </summary>
/// <remarks>
/// 实现免费路由配额和使用记录的数据访问功能，
/// 优化配额查询和统计分析的性能。
/// </remarks>
public class FreeRouteRepository : IFreeRouteRepository
{
    private readonly GodApiDbContext _dbContext;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public FreeRouteRepository(GodApiDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    #region 免费路由配额管理

    /// <inheritdoc />
    public async Task AddQuotaAsync(FreeRouteQuota quota, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<FreeRouteQuota>().AddAsync(quota, cancellationToken);
    }

    /// <inheritdoc />
    public void UpdateQuota(FreeRouteQuota quota)
    {
        _dbContext.Set<FreeRouteQuota>().Update(quota);
    }

    /// <inheritdoc />
    public void RemoveQuota(FreeRouteQuota quota)
    {
        _dbContext.Set<FreeRouteQuota>().Remove(quota);
    }

    /// <inheritdoc />
    public async Task<FreeRouteQuota?> GetQuotaByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteQuota>()
            .Include(q => q.Route)
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<FreeRouteQuota?> GetQuotaByRouteIdAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteQuota>()
            .Include(q => q.Route)
            .FirstOrDefaultAsync(q => q.RouteId == routeId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<FreeRouteQuota>> GetAllQuotasAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Set<FreeRouteQuota>()
            .Include(q => q.Route)
            .AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(q => q.IsActive == isActive.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> HasQuotaConfigurationAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteQuota>()
            .AnyAsync(q => q.RouteId == routeId, cancellationToken);
    }

    #endregion

    #region 免费路由使用记录管理

    /// <inheritdoc />
    public async Task AddUsageAsync(FreeRouteUsage usage, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<FreeRouteUsage>().AddAsync(usage, cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddUsageRangeAsync(IEnumerable<FreeRouteUsage> usages, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<FreeRouteUsage>().AddRangeAsync(usages, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<FreeRouteUsage?> GetUsageByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteUsage>()
            .Include(u => u.Route)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<FreeRouteUsage>> GetUsageHistoryAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        string? ipAddress = null,
        int skip = 0,
        int take = 100,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime <= endTime);

        if (!string.IsNullOrEmpty(ipAddress))
        {
            query = query.Where(u => u.IpAddress == ipAddress);
        }

        return await query
            .OrderByDescending(u => u.AccessTime)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> GetUsageHistoryCountAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        string? ipAddress = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime <= endTime);

        if (!string.IsNullOrEmpty(ipAddress))
        {
            query = query.Where(u => u.IpAddress == ipAddress);
        }

        return await query.CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> DeleteUsageRecordsAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        var recordsToDelete = await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime <= endTime)
            .ToListAsync(cancellationToken);

        if (recordsToDelete.Any())
        {
            _dbContext.Set<FreeRouteUsage>().RemoveRange(recordsToDelete);
        }

        return recordsToDelete.Count;
    }

    #endregion

    #region 使用统计查询

    /// <inheritdoc />
    public async Task<int> GetUsageCountAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime < endTime)
            .CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> GetUsageCountByIpAsync(
        Guid routeId,
        string ipAddress,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.IpAddress == ipAddress && u.AccessTime >= startTime && u.AccessTime < endTime)
            .CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> GetUsageCountByUserAsync(
        Guid routeId,
        Guid userId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.UserId == userId && u.AccessTime >= startTime && u.AccessTime < endTime)
            .CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> GetTotalUsageCountAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId)
            .CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> GetUniqueIpCountAsync(
        Guid routeId,
        DateTime? startTime = null,
        DateTime? endTime = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId);

        if (startTime.HasValue)
        {
            query = query.Where(u => u.AccessTime >= startTime.Value);
        }

        if (endTime.HasValue)
        {
            query = query.Where(u => u.AccessTime <= endTime.Value);
        }

        return await query
            .Select(u => u.IpAddress)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> GetUniqueUserCountAsync(
        Guid routeId,
        DateTime? startTime = null,
        DateTime? endTime = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.UserId.HasValue);

        if (startTime.HasValue)
        {
            query = query.Where(u => u.AccessTime >= startTime.Value);
        }

        if (endTime.HasValue)
        {
            query = query.Where(u => u.AccessTime <= endTime.Value);
        }

        return await query
            .Select(u => u.UserId!.Value)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DateTime?> GetLastAccessTimeAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId)
            .OrderByDescending(u => u.AccessTime)
            .Select(u => u.AccessTime)
            .FirstOrDefaultAsync(cancellationToken);
    }

    #endregion

    #region 高级统计查询

    /// <inheritdoc />
    public async Task<IEnumerable<UsageTrendData>> GetUsageTrendAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        TimeGranularity granularity = TimeGranularity.Day,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime <= endTime);

        IQueryable<UsageTrendData> trendQuery = granularity switch
        {
            TimeGranularity.Hour => query
                .GroupBy(u => new { 
                    Year = u.AccessTime.Year, 
                    Month = u.AccessTime.Month, 
                    Day = u.AccessTime.Day, 
                    Hour = u.AccessTime.Hour 
                })
                .Select(g => new UsageTrendData
                {
                    TimePoint = new DateTime(g.Key.Year, g.Key.Month, g.Key.Day, g.Key.Hour, 0, 0),
                    UsageCount = g.Count(),
                    UniqueIpCount = g.Select(u => u.IpAddress).Distinct().Count(),
                    AverageResponseTime = g.Average(u => u.ResponseTime)
                }),
            
            TimeGranularity.Day => query
                .GroupBy(u => new { Year = u.AccessTime.Year, Month = u.AccessTime.Month, Day = u.AccessTime.Day })
                .Select(g => new UsageTrendData
                {
                    TimePoint = new DateTime(g.Key.Year, g.Key.Month, g.Key.Day),
                    UsageCount = g.Count(),
                    UniqueIpCount = g.Select(u => u.IpAddress).Distinct().Count(),
                    AverageResponseTime = g.Average(u => u.ResponseTime)
                }),
            
            TimeGranularity.Week => query
                .GroupBy(u => new { 
                    Year = u.AccessTime.Year, 
                    Week = (u.AccessTime.DayOfYear - 1) / 7 // 计算是第几周
                })
                .Select(g => new UsageTrendData
                {
                    TimePoint = new DateTime(g.Key.Year, 1, 1).AddDays(g.Key.Week * 7),
                    UsageCount = g.Count(),
                    UniqueIpCount = g.Select(u => u.IpAddress).Distinct().Count(),
                    AverageResponseTime = g.Average(u => u.ResponseTime)
                }),
            
            TimeGranularity.Month => query
                .GroupBy(u => new { Year = u.AccessTime.Year, Month = u.AccessTime.Month })
                .Select(g => new UsageTrendData
                {
                    TimePoint = new DateTime(g.Key.Year, g.Key.Month, 1),
                    UsageCount = g.Count(),
                    UniqueIpCount = g.Select(u => u.IpAddress).Distinct().Count(),
                    AverageResponseTime = g.Average(u => u.ResponseTime)
                }),
            
            _ => throw new ArgumentException($"不支持的时间粒度: {granularity}")
        };

        return await trendQuery
            .OrderBy(t => t.TimePoint)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<IpUsageStatistic>> GetTopIpStatisticsAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        int topCount = 10,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime <= endTime)
            .GroupBy(u => u.IpAddress)
            .Select(g => new IpUsageStatistic
            {
                IpAddress = g.Key,
                UsageCount = g.Count(),
                LastAccessTime = g.Max(u => u.AccessTime),
                TotalResponseTime = g.Sum(u => u.ResponseTime)
            })
            .OrderByDescending(s => s.UsageCount)
            .Take(topCount)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ResponseStatusStatistic>> GetResponseStatusStatisticsAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await GetUsageCountAsync(routeId, startTime, endTime, cancellationToken);

        var statistics = await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime <= endTime)
            .GroupBy(u => u.ResponseStatus)
            .Select(g => new ResponseStatusStatistic
            {
                StatusCode = g.Key,
                StatusCategory = g.Key >= 200 && g.Key < 300 ? "Success" :
                               g.Key >= 300 && g.Key < 400 ? "Redirection" :
                               g.Key >= 400 && g.Key < 500 ? "ClientError" :
                               g.Key >= 500 ? "ServerError" : "Unknown",
                Count = g.Count(),
                Percentage = 0 // 将在内存中计算
            })
            .ToListAsync(cancellationToken);

        // 计算百分比
        foreach (var stat in statistics)
        {
            stat.Percentage = totalCount > 0 ? (double)stat.Count / totalCount * 100 : 0;
        }

        return statistics.OrderByDescending(s => s.Count);
    }

    /// <inheritdoc />
    public async Task<double> GetAverageResponseTimeAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default)
    {
        var averageTime = await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.RouteId == routeId && u.AccessTime >= startTime && u.AccessTime <= endTime)
            .AverageAsync(u => (double?)u.ResponseTime, cancellationToken);

        return averageTime ?? 0;
    }

    #endregion

    #region 数据清理和维护

    /// <inheritdoc />
    public async Task<int> CleanupExpiredUsageRecordsAsync(int retentionDays = 90, CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-retentionDays);
        
        var expiredRecords = await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.CreatedAt < cutoffDate)
            .ToListAsync(cancellationToken);

        if (expiredRecords.Any())
        {
            _dbContext.Set<FreeRouteUsage>().RemoveRange(expiredRecords);
        }

        return expiredRecords.Count;
    }

    /// <inheritdoc />
    public async Task<int> ArchiveHistoricalDataAsync(DateTime archiveBeforeDate, CancellationToken cancellationToken = default)
    {
        // 这里可以实现将数据移动到归档表的逻辑
        // 目前只是删除旧数据作为示例
        var recordsToArchive = await _dbContext.Set<FreeRouteUsage>()
            .Where(u => u.AccessTime < archiveBeforeDate)
            .ToListAsync(cancellationToken);

        if (recordsToArchive.Any())
        {
            // 在实际实现中，这里应该先将数据复制到归档表
            // 然后再删除原始记录
            _dbContext.Set<FreeRouteUsage>().RemoveRange(recordsToArchive);
        }

        return recordsToArchive.Count;
    }

    #endregion
}