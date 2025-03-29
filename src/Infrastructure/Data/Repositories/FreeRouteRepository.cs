using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 免费路由仓储实现
/// </summary>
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

    /// <inheritdoc/>
    public async Task<FreeRouteInfo> GetFreeRouteInfoByRouteIdAsync(Guid routeId)
    {
        return await _dbContext.FreeRouteInfos
            .Include(f => f.Quota)
            .Include("_ipWhitelists")
            .FirstOrDefaultAsync(f => f.RouteId == routeId);
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteInfo>> GetAllFreeRouteInfosAsync()
    {
        return await _dbContext.FreeRouteInfos
            .Include(f => f.Quota)
            .Include("_ipWhitelists")
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteInfo>> GetActiveFreeRouteInfosAsync()
    {
        var now = DateTime.UtcNow;
        return await _dbContext.FreeRouteInfos
            .Include(f => f.Quota)
            .Include("_ipWhitelists")
            .Where(f => f.IsFreeRoute)
            .Where(f => f.Quota.EffectiveFrom == null || f.Quota.EffectiveFrom <= now)
            .Where(f => f.Quota.EffectiveTo == null || f.Quota.EffectiveTo >= now)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> AddOrUpdateFreeRouteInfoAsync(FreeRouteInfo freeRouteInfo)
    {
        if (freeRouteInfo == null)
        {
            throw new ArgumentNullException(nameof(freeRouteInfo));
        }

        var existingInfo = await _dbContext.FreeRouteInfos.FindAsync(freeRouteInfo.Id);

        if (existingInfo == null)
        {
            _dbContext.FreeRouteInfos.Add(freeRouteInfo);
        }
        else
        {
            _dbContext.Entry(existingInfo).CurrentValues.SetValues(freeRouteInfo);
        }

        return await _dbContext.SaveChangesAsync() > 0;
    }

    /// <inheritdoc/>
    public async Task<FreeRouteQuota> GetFreeRouteQuotaAsync(Guid quotaId)
    {
        return await _dbContext.FreeRouteQuotas.FindAsync(quotaId);
    }

    /// <inheritdoc/>
    public async Task<bool> AddOrUpdateFreeRouteQuotaAsync(FreeRouteQuota quota)
    {
        if (quota == null)
        {
            throw new ArgumentNullException(nameof(quota));
        }

        var existingQuota = await _dbContext.FreeRouteQuotas.FindAsync(quota.Id);

        if (existingQuota == null)
        {
            _dbContext.FreeRouteQuotas.Add(quota);
        }
        else
        {
            _dbContext.Entry(existingQuota).CurrentValues.SetValues(quota);
        }

        return await _dbContext.SaveChangesAsync() > 0;
    }

    /// <inheritdoc/>
    public async Task<bool> AddFreeRouteUsageAsync(FreeRouteUsage usage)
    {
        if (usage == null)
        {
            throw new ArgumentNullException(nameof(usage));
        }

        _dbContext.FreeRouteUsages.Add(usage);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    /// <inheritdoc/>
    public async Task<int> GetTodayUsageCountAsync(Guid routeId)
    {
        var today = DateTime.UtcNow.Date;
        return await _dbContext.FreeRouteUsages
            .CountAsync(u => u.RouteId == routeId && u.CreatedAt >= today);
    }

    /// <inheritdoc/>
    public async Task<int> GetWeeklyUsageCountAsync(Guid routeId)
    {
        var startOfWeek = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
        return await _dbContext.FreeRouteUsages
            .CountAsync(u => u.RouteId == routeId && u.CreatedAt >= startOfWeek);
    }

    /// <inheritdoc/>
    public async Task<int> GetMonthlyUsageCountAsync(Guid routeId)
    {
        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        return await _dbContext.FreeRouteUsages
            .CountAsync(u => u.RouteId == routeId && u.CreatedAt >= startOfMonth);
    }

    /// <inheritdoc/>
    public async Task<int> GetTodayIpUsageCountAsync(Guid routeId, string ipAddress)
    {
        var today = DateTime.UtcNow.Date;
        return await _dbContext.FreeRouteUsages
            .CountAsync(u => u.RouteId == routeId && u.IpAddress == ipAddress && u.CreatedAt >= today);
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteIpWhitelist>> GetIpWhitelistAsync(Guid freeRouteInfoId)
    {
        return await _dbContext.FreeRouteIpWhitelists
            .Where(w => w.FreeRouteInfoId == freeRouteInfoId)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> AddIpWhitelistAsync(FreeRouteIpWhitelist whitelist)
    {
        if (whitelist == null)
        {
            throw new ArgumentNullException(nameof(whitelist));
        }

        _dbContext.FreeRouteIpWhitelists.Add(whitelist);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    /// <inheritdoc/>
    public async Task<bool> RemoveIpWhitelistAsync(Guid id)
    {
        var whitelist = await _dbContext.FreeRouteIpWhitelists.FindAsync(id);
        if (whitelist == null)
        {
            return false;
        }

        _dbContext.FreeRouteIpWhitelists.Remove(whitelist);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    /// <inheritdoc/>
    public async Task<bool> IsIpInWhitelistAsync(Guid freeRouteInfoId, string ipAddress)
    {
        return await _dbContext.FreeRouteIpWhitelists
            .AnyAsync(w => w.FreeRouteInfoId == freeRouteInfoId && w.IpAddress == ipAddress);
    }
}