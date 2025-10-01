// // ******************************************************************
// //       /\ /|       @file       ApiAccessLogRepository.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 19:10
// //    *(__\_\        @Copyright  Copyright (c) , 2025-03-29 14:03 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Analytics;
using GodApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// API访问日志仓储实现
/// </summary>
public class ApiAccessLogRepository : RepositoryBase<ApiAccessLog>, IApiAccessLogRepository
{
    public ApiAccessLogRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ApiAccessLog>> GetLogsInTimeRangeAsync(DateTime startTime, DateTime endTime)
    {
        return await DbSet
            .Where(log => log.Timestamp >= startTime && log.Timestamp <= endTime)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ApiAccessLog>> GetLogsByEndpointAsync(string path, string method, DateTime startTime, DateTime endTime)
    {
        return await DbSet
            .Where(log => log.Path == path && log.Method == method && log.Timestamp >= startTime && log.Timestamp <= endTime)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ApiAccessLog>> GetLogsByIpAddressAsync(string ipAddress, DateTime startTime, DateTime endTime)
    {
        return await DbSet
            .Where(log => log.IpAddress == ipAddress && log.Timestamp >= startTime && log.Timestamp <= endTime)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Guid> AddAsync(ApiAccessLog apiAccessLog, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(apiAccessLog, cancellationToken);
        await DbContext.SaveChangesAsync(cancellationToken);
        return apiAccessLog.Id;
    }

    /// <inheritdoc />
    public async Task<int> AddRangeAsync(IEnumerable<ApiAccessLog> apiAccessLogs, CancellationToken cancellationToken = default)
    {
        await DbSet.AddRangeAsync(apiAccessLogs, cancellationToken);
        return await DbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<ApiAccessLog>> GetByDateRangeAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
            query = query.Where(log => log.Path == routePath);

        return await query.OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<ApiAccessLog>> GetByApiTokenIdAsync(
        Guid apiTokenId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.ApiTokenId == apiTokenId);

        if (startDate.HasValue)
            query = query.Where(log => log.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(log => log.Timestamp <= endDate.Value);

        return await query.OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<(int totalAccess, int successfulRequests, int failedRequests)> GetAccessCountsAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
            query = query.Where(log => log.Path == routePath);

        var total = await query.CountAsync(cancellationToken);
        var successful = await query.CountAsync(log => log.IsSuccess, cancellationToken);
        var failed = total - successful;

        return (total, successful, failed);
    }

    /// <inheritdoc />
    public async Task<(double average, long max, long min)> GetResponseTimeStatsAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
            query = query.Where(log => log.Path == routePath);

        if (!await query.AnyAsync(cancellationToken))
            return (0, 0, 0);

        var avg = await query.AverageAsync(log => log.ResponseTimeMs, cancellationToken);
        var max = await query.MaxAsync(log => (long)log.ResponseTimeMs, cancellationToken);
        var min = await query.MinAsync(log => (long)log.ResponseTimeMs, cancellationToken);

        return (avg, max, min);
    }

    /// <inheritdoc />
    public async Task<Dictionary<string, int>> GetGeographicalStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.CountryCode)
            .Select(g => new
            {
                Country = g.Key,
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        return query.ToDictionary(x => x.Country ?? "Unknown", x => x.Count);
    }

    /// <inheritdoc />
    public async Task<Dictionary<DateTime, int>> GetAccessCountsByTimeAsync(
        DateTime startDate,
        DateTime endDate,
        string groupBy = "day",
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
            query = query.Where(log => log.Path == routePath);

        if (groupBy.Equals("hour", StringComparison.OrdinalIgnoreCase))
        {
            return await query
                .GroupBy(log => new DateTime(log.Timestamp.Year, log.Timestamp.Month, log.Timestamp.Day, log.Timestamp.Hour, 0, 0))
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Date, x => x.Count, cancellationToken);
        }
        else if (groupBy.Equals("month", StringComparison.OrdinalIgnoreCase))
        {
            return await query
                .GroupBy(log => new DateTime(log.Timestamp.Year, log.Timestamp.Month, 1))
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Date, x => x.Count, cancellationToken);
        }
        else // default: day
        {
            return await query
                .GroupBy(log => new DateTime(log.Timestamp.Year, log.Timestamp.Month, log.Timestamp.Day))
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Date, x => x.Count, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task<int> GetUniqueUserCountAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate && log.UserId.HasValue);

        if (!string.IsNullOrEmpty(routePath))
            query = query.Where(log => log.Path == routePath);

        return await query
            .Select(log => log.UserId)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    public async Task<Dictionary<string, int>> GetHttpMethodStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.Method)
            .Select(g => new
            {
                Method = g.Key,
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        return query.ToDictionary(x => x.Method, x => x.Count);
    }

    public async Task<Dictionary<int, int>> GetStatusCodeStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.StatusCode)
            .Select(g => new
            {
                StatusCode = g.Key,
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        return query.ToDictionary(x => x.StatusCode, x => x.Count);
    }

    /// <inheritdoc />
    public async Task<List<IpAccessStatDto>> GetIpAccessStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.IpAddress)
            .Select(g => new IpAccessStatDto
            {
                IpAddress = g.Key,
                RequestCount = g.Count()
            })
            .OrderByDescending(x => x.RequestCount)
            .ToListAsync(cancellationToken);

        return query;
    }

    /// <inheritdoc />
    public async Task<List<HourlyAccessStatDto>> GetHourlyAccessStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.Timestamp.Hour)
            .Select(g => new HourlyAccessStatDto
            {
                Hour = g.Key,
                RequestCount = g.Count()
            })
            .OrderBy(x => x.Hour)
            .ToListAsync(cancellationToken);

        return query;
    }

    /// <inheritdoc />
    public async Task<List<UserAgentStatDto>> GetUserAgentStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.UserAgent)
            .Select(g => new UserAgentStatDto
            {
                UserAgent = g.Key ?? "Unknown",
                RequestCount = g.Count()
            })
            .OrderByDescending(x => x.RequestCount)
            .ToListAsync(cancellationToken);

        return query;
    }

    /// <inheritdoc />
    public async Task<List<ApiAccessLog>> GetFailedRequestsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(log => log.Timestamp >= startDate && 
                         log.Timestamp <= endDate && 
                         !log.IsSuccess)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }
}