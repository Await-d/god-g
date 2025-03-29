using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;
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

    public async Task<List<ApiAccessLog>> GetByDateRangeAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
        {
            query = query.Where(log => log.RoutePath == routePath);
        }

        return await query.OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ApiAccessLog>> GetByApiTokenIdAsync(
        Guid apiTokenId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.ApiTokenId == apiTokenId);

        if (startDate.HasValue)
        {
            query = query.Where(log => log.Timestamp >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(log => log.Timestamp <= endDate.Value);
        }

        return await query.OrderByDescending(log => log.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<DateTime, int>> GetAccessCountsAsync(
        DateTime startDate,
        DateTime endDate,
        string groupBy = "day",
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
        {
            query = query.Where(log => log.RoutePath == routePath);
        }

        var result = new Dictionary<DateTime, int>();

        if (groupBy.ToLower() == "hour")
        {
            var hourlyData = await query
                .GroupBy(log => new
                {
                    Year = log.Timestamp.Year,
                    Month = log.Timestamp.Month,
                    Day = log.Timestamp.Day,
                    Hour = log.Timestamp.Hour
                })
                .Select(g => new
                {
                    Date = new DateTime(g.Key.Year, g.Key.Month, g.Key.Day, g.Key.Hour, 0, 0),
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            foreach (var data in hourlyData)
            {
                result.Add(data.Date, data.Count);
            }
        }
        else // default: day
        {
            var dailyData = await query
                .GroupBy(log => new
                {
                    Year = log.Timestamp.Year,
                    Month = log.Timestamp.Month,
                    Day = log.Timestamp.Day
                })
                .Select(g => new
                {
                    Date = new DateTime(g.Key.Year, g.Key.Month, g.Key.Day),
                    Count = g.Count()
                })
                .ToListAsync(cancellationToken);

            foreach (var data in dailyData)
            {
                result.Add(data.Date, data.Count);
            }
        }

        return result;
    }

    public async Task<(long Average, long Max, long Min)> GetResponseTimeStatsAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
        {
            query = query.Where(log => log.RoutePath == routePath);
        }

        if (!await query.AnyAsync(cancellationToken))
        {
            return (0, 0, 0);
        }

        var avg = await query.AverageAsync(log => log.ResponseTime, cancellationToken);
        var max = await query.MaxAsync(log => log.ResponseTime, cancellationToken);
        var min = await query.MinAsync(log => log.ResponseTime, cancellationToken);

        return ((long)avg, max, min);
    }

    public async Task<(int Total, int Success, int Failed, double ErrorRate)> GetErrorRateAsync(
        DateTime startDate,
        DateTime endDate,
        string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(routePath))
        {
            query = query.Where(log => log.RoutePath == routePath);
        }

        var total = await query.CountAsync(cancellationToken);

        if (total == 0)
        {
            return (0, 0, 0, 0);
        }

        var success = await query
            .CountAsync(log => log.StatusCode >= 200 && log.StatusCode < 400, cancellationToken);

        var failed = total - success;
        var errorRate = (double)failed / total;

        return (total, success, failed, errorRate);
    }

    public async Task<Dictionary<string, int>> GetGeographicalStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.Country)
            .Select(g => new
            {
                Country = g.Key,
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        return query.ToDictionary(x => x.Country ?? "Unknown", x => x.Count);
    }

    public async Task<Dictionary<string, int>> GetHttpMethodStatsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var query = await DbSet
            .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
            .GroupBy(log => log.HttpMethod)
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
}