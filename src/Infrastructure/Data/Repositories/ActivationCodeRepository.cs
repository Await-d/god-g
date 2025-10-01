using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using GodApi.Domain.Models.License;
using GodApi.Domain.Repositories.License;
using GodApi.Infrastructure.Data;
using GodApi.Infrastructure.Repositories;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 激活码仓储实现
/// 基于Entity Framework Core的激活码数据访问层实现
/// </summary>
public class ActivationCodeRepository : RepositoryBase<ActivationCode>, IActivationCodeRepository
{
    private readonly ILogger<ActivationCodeRepository> _logger;

    public ActivationCodeRepository(
        GodApiDbContext context,
        ILogger<ActivationCodeRepository> logger) : base(context)
    {
        _logger = logger;
    }

    /// <summary>
    /// 根据激活码值获取激活码
    /// </summary>
    public async Task<ActivationCode> GetByCodeValueAsync(string codeValue, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            return null;

        return await DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .FirstOrDefaultAsync(ac => ac.CodeValue == codeValue, cancellationToken);
    }

    /// <summary>
    /// 检查激活码是否存在
    /// </summary>
    public async Task<bool> ExistsByCodeValueAsync(string codeValue, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            return false;

        return await DbContext.ActivationCodes
            .AnyAsync(ac => ac.CodeValue == codeValue, cancellationToken);
    }

    /// <summary>
    /// 获取用户的激活码列表
    /// </summary>
    public async Task<List<ActivationCode>> GetUserActivationCodesAsync(
        Guid userId,
        bool includeExpired = false,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return new List<ActivationCode>();

        var query = DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .Where(ac => ac.ActivationRecords.Any(r => r.UserId == userId));

        if (!includeExpired)
        {
            var now = DateTime.UtcNow;
            query = query.Where(ac => !ac.ExpiresAt.HasValue || ac.ExpiresAt.Value > now);
        }

        return await query
            .OrderByDescending(ac => ac.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据类型获取激活码列表
    /// </summary>
    public async Task<List<ActivationCode>> GetByTypeAsync(
        ActivationCodeType codeType,
        bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var query = DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .Where(ac => ac.CodeType == codeType);

        if (onlyActive)
        {
            var now = DateTime.UtcNow;
            query = query.Where(ac => ac.IsActive &&
                                     (!ac.ExpiresAt.HasValue || ac.ExpiresAt.Value > now));
        }

        return await query
            .OrderByDescending(ac => ac.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据批次ID获取激活码列表
    /// </summary>
    public async Task<List<ActivationCode>> GetByBatchIdAsync(string batchId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(batchId))
            return new List<ActivationCode>();

        return await DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .Where(ac => ac.BatchId == batchId)
            .OrderBy(ac => ac.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 获取即将过期的激活码列表
    /// </summary>
    public async Task<List<ActivationCode>> GetExpiringCodesAsync(int days = 30, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var futureDate = now.AddDays(days);

        return await DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .Where(ac => ac.IsActive &&
                        ac.ExpiresAt.HasValue &&
                        ac.ExpiresAt.Value > now &&
                        ac.ExpiresAt.Value <= futureDate)
            .OrderBy(ac => ac.ExpiresAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 获取已过期但未处理的激活码列表
    /// </summary>
    public async Task<List<ActivationCode>> GetExpiredActiveCodesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        return await DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .Where(ac => ac.IsActive &&
                        ac.ExpiresAt.HasValue &&
                        ac.ExpiresAt.Value <= now)
            .OrderBy(ac => ac.ExpiresAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 获取激活码使用统计
    /// </summary>
    public async Task<ActivationCodeStatistics> GetUsageStatisticsAsync(
        DateTime startDate,
        DateTime endDate,
        ActivationCodeType? codeType = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbContext.ActivationCodes.AsQueryable();

        if (codeType.HasValue)
        {
            query = query.Where(ac => ac.CodeType == codeType.Value);
        }

        // 按日期范围筛选（创建时间）
        query = query.Where(ac => ac.CreatedAt >= startDate && ac.CreatedAt <= endDate);

        var codes = await query.Include(ac => ac.ActivationRecords).ToListAsync(cancellationToken);

        var statistics = new ActivationCodeStatistics
        {
            TotalCodes = codes.Count,
            UsedCodes = codes.Count(ac => ac.CurrentUsage > 0),
            ActiveCodes = codes.Count(ac => ac.IsActive),
            ExpiredCodes = codes.Count(ac => ac.ExpiresAt.HasValue && ac.ExpiresAt.Value <= DateTime.UtcNow),
            TotalActivations = codes.Sum(ac => ac.CurrentUsage),
            UniqueUsers = codes.SelectMany(ac => ac.ActivationRecords)
                              .Select(r => r.UserId)
                              .Distinct()
                              .Count(),
            UniqueDevices = codes.SelectMany(ac => ac.ActivationRecords)
                                .Select(r => r.DeviceFingerprint)
                                .Distinct()
                                .Count(),
            AverageUsageRate = codes.Count > 0 ? codes.Average(ac => ac.UsageLimit > 0 ? (decimal)ac.CurrentUsage / ac.UsageLimit : 0) : 0
        };

        // 按类型统计
        foreach (var typeGroup in codes.GroupBy(ac => ac.CodeType))
        {
            statistics.TypeStatistics[typeGroup.Key] = typeGroup.Count();
        }

        // 每日激活统计
        var dailyStats = codes.SelectMany(ac => ac.ActivationRecords)
                             .Where(r => r.ActivatedAt >= startDate && r.ActivatedAt <= endDate)
                             .GroupBy(r => r.ActivatedAt.Date)
                             .Select(g => new DailyActivationStats
                             {
                                 Date = g.Key,
                                 ActivationCount = g.Count(),
                                 NewUserCount = g.Select(r => r.UserId).Distinct().Count(),
                                 SuccessRate = 100m // 假设所有记录都是成功的
                             })
                             .OrderBy(s => s.Date)
                             .ToList();

        statistics.DailyStats = dailyStats;

        return statistics;
    }

    /// <summary>
    /// 批量创建激活码
    /// </summary>
    public async Task<int> BulkCreateAsync(IEnumerable<ActivationCode> activationCodes, CancellationToken cancellationToken = default)
    {
        if (activationCodes == null)
            return 0;

        var codeList = activationCodes.ToList();
        if (!codeList.Any())
            return 0;

        try
        {
            await DbContext.ActivationCodes.AddRangeAsync(codeList, cancellationToken);
            await DbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("批量创建激活码成功，数量：{Count}", codeList.Count);
            return codeList.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量创建激活码失败，数量：{Count}", codeList.Count);
            throw;
        }
    }

    /// <summary>
    /// 批量停用激活码
    /// </summary>
    public async Task<int> BulkDeactivateAsync(IEnumerable<Guid> codeIds, string reason = null, CancellationToken cancellationToken = default)
    {
        if (codeIds == null || !codeIds.Any())
            return 0;

        var idList = codeIds.ToList();

        try
        {
            var codes = await DbContext.ActivationCodes
                .Where(ac => idList.Contains(ac.Id))
                .ToListAsync(cancellationToken);

            foreach (var code in codes)
            {
                code.Deactivate(reason);
            }

            await DbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("批量停用激活码成功，数量：{Count}，原因：{Reason}", codes.Count, reason);
            return codes.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量停用激活码失败，数量：{Count}", idList.Count);
            throw;
        }
    }

    /// <summary>
    /// 清理过期的激活码
    /// </summary>
    public async Task<int> CleanupExpiredCodesAsync(int olderThanDays = 90, CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);

        try
        {
            var expiredCodes = await DbContext.ActivationCodes
                .Where(ac => ac.ExpiresAt.HasValue &&
                            ac.ExpiresAt.Value <= cutoffDate &&
                            !ac.IsActive)
                .ToListAsync(cancellationToken);

            if (!expiredCodes.Any())
                return 0;

            DbContext.ActivationCodes.RemoveRange(expiredCodes);
            await DbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("清理过期激活码成功，数量：{Count}，截止日期：{CutoffDate}", expiredCodes.Count, cutoffDate);
            return expiredCodes.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期激活码失败，截止日期：{CutoffDate}", cutoffDate);
            throw;
        }
    }

    /// <summary>
    /// 获取激活码的详细信息（包含激活记录）
    /// </summary>
    public async Task<ActivationCode> GetWithRecordsAsync(Guid codeId, CancellationToken cancellationToken = default)
    {
        if (codeId == Guid.Empty)
            return null;

        return await DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .FirstOrDefaultAsync(ac => ac.Id == codeId, cancellationToken);
    }

    /// <summary>
    /// 搜索激活码
    /// </summary>
    public async Task<(List<ActivationCode> Codes, int TotalCount)> SearchAsync(
        ActivationCodeSearchCriteria searchCriteria,
        CancellationToken cancellationToken = default)
    {
        var query = DbContext.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .AsQueryable();

        // 应用搜索条件
        if (!string.IsNullOrWhiteSpace(searchCriteria.CodeValue))
        {
            query = query.Where(ac => ac.CodeValue.Contains(searchCriteria.CodeValue));
        }

        if (searchCriteria.CodeType.HasValue)
        {
            query = query.Where(ac => ac.CodeType == searchCriteria.CodeType.Value);
        }

        if (searchCriteria.IsActive.HasValue)
        {
            query = query.Where(ac => ac.IsActive == searchCriteria.IsActive.Value);
        }

        if (searchCriteria.CreatedBy.HasValue)
        {
            query = query.Where(ac => ac.CreatedBy == searchCriteria.CreatedBy.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchCriteria.BatchId))
        {
            query = query.Where(ac => ac.BatchId == searchCriteria.BatchId);
        }

        if (searchCriteria.BenefitType.HasValue)
        {
            query = query.Where(ac => ac.BenefitType == searchCriteria.BenefitType.Value);
        }

        if (searchCriteria.CreatedFrom.HasValue)
        {
            query = query.Where(ac => ac.CreatedAt >= searchCriteria.CreatedFrom.Value);
        }

        if (searchCriteria.CreatedTo.HasValue)
        {
            query = query.Where(ac => ac.CreatedAt <= searchCriteria.CreatedTo.Value);
        }

        if (searchCriteria.ExpiresFrom.HasValue)
        {
            query = query.Where(ac => ac.ExpiresAt >= searchCriteria.ExpiresFrom.Value);
        }

        if (searchCriteria.ExpiresTo.HasValue)
        {
            query = query.Where(ac => ac.ExpiresAt <= searchCriteria.ExpiresTo.Value);
        }

        // 获取总数
        var totalCount = await query.CountAsync(cancellationToken);

        // 应用排序
        query = ApplySorting(query, searchCriteria.SortBy, searchCriteria.IsDescending);

        // 应用分页
        var codes = await query
            .Skip((searchCriteria.PageNumber - 1) * searchCriteria.PageSize)
            .Take(searchCriteria.PageSize)
            .ToListAsync(cancellationToken);

        return (codes, totalCount);
    }

    /// <summary>
    /// 获取用户设备的激活记录
    /// </summary>
    public async Task<List<ActivationRecord>> GetUserDeviceActivationsAsync(
        Guid userId,
        string deviceFingerprint,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty || string.IsNullOrWhiteSpace(deviceFingerprint))
            return new List<ActivationRecord>();

        return await DbContext.ActivationRecords
            .Where(r => r.UserId == userId && r.DeviceFingerprint == deviceFingerprint)
            .OrderByDescending(r => r.ActivatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 获取可疑的激活记录
    /// </summary>
    public async Task<List<ActivationRecord>> GetSuspiciousActivationsAsync(
        int days = 7,
        CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-days);

        var records = await DbContext.ActivationRecords
            .Where(r => r.ActivatedAt >= cutoffDate)
            .ToListAsync(cancellationToken);

        // 使用内存过滤可疑记录（因为IsSuspicious方法在C#中实现）
        return records.Where(r => r.IsSuspicious()).ToList();
    }

    /// <summary>
    /// 获取热门激活码类型统计
    /// </summary>
    public async Task<List<(ActivationCodeType Type, int Count)>> GetTopCodeTypesAsync(
        int topCount = 10,
        CancellationToken cancellationToken = default)
    {
        var typeStats = await DbContext.ActivationCodes
            .GroupBy(ac => ac.CodeType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(topCount)
            .ToListAsync(cancellationToken);

        return typeStats.Select(x => (x.Type, x.Count)).ToList();
    }

    /// <summary>
    /// 应用排序
    /// </summary>
    private static IQueryable<ActivationCode> ApplySorting(
        IQueryable<ActivationCode> query,
        string sortBy,
        bool isDescending)
    {
        return sortBy?.ToLower() switch
        {
            "codevalue" => isDescending ? query.OrderByDescending(ac => ac.CodeValue) : query.OrderBy(ac => ac.CodeValue),
            "codetype" => isDescending ? query.OrderByDescending(ac => ac.CodeType) : query.OrderBy(ac => ac.CodeType),
            "usagelimit" => isDescending ? query.OrderByDescending(ac => ac.UsageLimit) : query.OrderBy(ac => ac.UsageLimit),
            "currentusage" => isDescending ? query.OrderByDescending(ac => ac.CurrentUsage) : query.OrderBy(ac => ac.CurrentUsage),
            "expiresat" => isDescending ? query.OrderByDescending(ac => ac.ExpiresAt) : query.OrderBy(ac => ac.ExpiresAt),
            "isactive" => isDescending ? query.OrderByDescending(ac => ac.IsActive) : query.OrderBy(ac => ac.IsActive),
            "createdby" => isDescending ? query.OrderByDescending(ac => ac.CreatedBy) : query.OrderBy(ac => ac.CreatedBy),
            "updatedat" => isDescending ? query.OrderByDescending(ac => ac.UpdatedAt) : query.OrderBy(ac => ac.UpdatedAt),
            _ => isDescending ? query.OrderByDescending(ac => ac.CreatedAt) : query.OrderBy(ac => ac.CreatedAt)
        };
    }
}