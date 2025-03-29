using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Repositories;

/// <summary>
/// 系统指标仓储实现
/// </summary>
public class SystemMetricRepository : RepositoryBase<SystemMetric>, ISystemMetricRepository
{
    public SystemMetricRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<SystemMetric>> GetByDateRangeAsync(
        DateTime startDate,
        DateTime endDate,
        string category = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(metric => metric.Timestamp >= startDate && metric.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(metric => metric.Category == category);
        }

        return await query.OrderByDescending(metric => metric.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<DateTime, string>> GetMetricHistoryAsync(
        string name,
        string category,
        DateTime startDate,
        DateTime endDate,
        string groupBy = "day",
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Where(metric => metric.Name == name && metric.Category == category)
            .Where(metric => metric.Timestamp >= startDate && metric.Timestamp <= endDate);

        var result = new Dictionary<DateTime, string>();

        if (groupBy.ToLower() == "hour")
        {
            var hourlyData = await query
                .GroupBy(metric => new
                {
                    Year = metric.Timestamp.Year,
                    Month = metric.Timestamp.Month,
                    Day = metric.Timestamp.Day,
                    Hour = metric.Timestamp.Hour
                })
                .Select(g => new
                {
                    Date = new DateTime(g.Key.Year, g.Key.Month, g.Key.Day, g.Key.Hour, 0, 0),
                    Value = g.OrderByDescending(m => m.Timestamp).First().Value
                })
                .ToListAsync(cancellationToken);

            foreach (var data in hourlyData)
            {
                result.Add(data.Date, data.Value);
            }
        }
        else // default: day
        {
            var dailyData = await query
                .GroupBy(metric => new
                {
                    Year = metric.Timestamp.Year,
                    Month = metric.Timestamp.Month,
                    Day = metric.Timestamp.Day
                })
                .Select(g => new
                {
                    Date = new DateTime(g.Key.Year, g.Key.Month, g.Key.Day),
                    Value = g.OrderByDescending(m => m.Timestamp).First().Value
                })
                .ToListAsync(cancellationToken);

            foreach (var data in dailyData)
            {
                result.Add(data.Date, data.Value);
            }
        }

        return result;
    }

    public async Task<List<SystemMetric>> GetLatestMetricsAsync(
        string category = null,
        CancellationToken cancellationToken = default)
    {
        // 获取每个指标名称的最新记录
        var query = DbSet.AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(m => m.Category == category);
        }

        // 使用分组获取每个指标名称的最新记录
        var latestMetricDates = await query
            .GroupBy(m => m.Name)
            .Select(g => new
            {
                Name = g.Key,
                MaxDate = g.Max(m => m.Timestamp)
            })
            .ToListAsync(cancellationToken);

        var result = new List<SystemMetric>();

        foreach (var item in latestMetricDates)
        {
            var metric = await query
                .Where(m => m.Name == item.Name && m.Timestamp == item.MaxDate)
                .FirstOrDefaultAsync(cancellationToken);

            if (metric != null)
            {
                result.Add(metric);
            }
        }

        return result;
    }

    public async Task<List<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Select(m => m.Category)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<SystemMetric> GetLatestByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(m => m.Name == name)
            .OrderByDescending(m => m.Timestamp)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<SystemMetric>> GetLatestByCategoryAsync(
        string category,
        CancellationToken cancellationToken = default)
    {
        // 获取每个指标名称的最新记录
        var query = DbSet.Where(m => m.Category == category);

        // 使用分组获取每个指标名称的最新记录
        var latestMetricDates = await query
            .GroupBy(m => m.Name)
            .Select(g => new
            {
                Name = g.Key,
                MaxDate = g.Max(m => m.Timestamp)
            })
            .ToListAsync(cancellationToken);

        var result = new List<SystemMetric>();

        foreach (var item in latestMetricDates)
        {
            var metric = await query
                .Where(m => m.Name == item.Name && m.Timestamp == item.MaxDate)
                .FirstOrDefaultAsync(cancellationToken);

            if (metric != null)
            {
                result.Add(metric);
            }
        }

        return result;
    }

    public async Task<List<SystemMetric>> GetHistoryByNameAsync(
        string name,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(m => m.Name == name)
            .Where(m => m.Timestamp >= startDate && m.Timestamp <= endDate)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<(string Average, string Max, string Min)> GetMetricStatisticsAsync(
        string name,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var metrics = await DbSet
            .Where(m => m.Name == name)
            .Where(m => m.Timestamp >= startDate && m.Timestamp <= endDate)
            .ToListAsync(cancellationToken);

        if (!metrics.Any())
        {
            return ("N/A", "N/A", "N/A");
        }

        // 尝试将值解析为数字，如果无法解析则返回原值
        List<double> numericValues = new List<double>();
        foreach (var metric in metrics)
        {
            if (double.TryParse(metric.Value, out double value))
            {
                numericValues.Add(value);
            }
        }

        if (numericValues.Any())
        {
            // 如果可以解析为数字，则计算数字统计值
            return (
                numericValues.Average().ToString("F2"),
                numericValues.Max().ToString(),
                numericValues.Min().ToString()
            );
        }
        else
        {
            // 如果无法解析为数字，则返回文本值
            var values = metrics.Select(m => m.Value).ToList();
            return (
                "N/A (非数值型)",
                values.FirstOrDefault() ?? "N/A",
                values.FirstOrDefault() ?? "N/A"
            );
        }
    }

    public async Task<List<string>> GetAllCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Select(m => m.Category)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<string>> GetAllMetricNamesAsync(
        string category = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(m => m.Category == category);
        }

        return await query
            .Select(m => m.Name)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}