using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Repositories;

namespace GodApi.Domain.Services;

/// <summary>
/// 免费路由服务实现
/// </summary>
public class FreeRouteService : IFreeRouteService
{
    private readonly IFreeRouteRepository _freeRouteRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="freeRouteRepository">免费路由仓储</param>
    public FreeRouteService(IFreeRouteRepository freeRouteRepository)
    {
        _freeRouteRepository = freeRouteRepository ?? throw new ArgumentNullException(nameof(freeRouteRepository));
    }

    /// <inheritdoc/>
    public async Task<bool> SetRouteAsFreeAsync(
        Guid routeId,
        int dailyLimit = 1000,
        int weeklyLimit = 5000,
        int monthlyLimit = 20000,
        int dailyLimitPerIp = 10,
        bool requireAuthentication = false,
        bool enableWhitelist = false,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null,
        string remarks = null)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        // 创建新的免费路由配额
        var quota = new FreeRouteQuota(
            routeId,
            dailyLimit,
            weeklyLimit,
            monthlyLimit,
            dailyLimitPerIp,
            requireAuthentication,
            enableWhitelist,
            effectiveFrom,
            effectiveTo);

        // 保存配额
        await _freeRouteRepository.AddOrUpdateFreeRouteQuotaAsync(quota);

        // 获取已有的免费路由信息
        var existingInfo = await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);

        if (existingInfo != null)
        {
            // 更新现有的免费路由信息
            existingInfo.SetAsFreeRoute(quota, remarks);
            return await _freeRouteRepository.AddOrUpdateFreeRouteInfoAsync(existingInfo);
        }
        else
        {
            // 创建新的免费路由信息
            var freeRouteInfo = new FreeRouteInfo(routeId, true, quota, remarks);
            return await _freeRouteRepository.AddOrUpdateFreeRouteInfoAsync(freeRouteInfo);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> CancelFreeRouteAsync(Guid routeId)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        var freeRouteInfo = await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);

        if (freeRouteInfo == null)
        {
            // 不存在免费路由信息，无需取消
            return true;
        }

        freeRouteInfo.CancelFreeRoute();
        return await _freeRouteRepository.AddOrUpdateFreeRouteInfoAsync(freeRouteInfo);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateFreeRouteQuotaAsync(
        Guid routeId,
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int dailyLimitPerIp,
        bool requireAuthentication,
        bool enableWhitelist,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        var freeRouteInfo = await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);

        if (freeRouteInfo == null || !freeRouteInfo.IsFreeRoute || freeRouteInfo.QuotaId == null)
        {
            // 不存在免费路由信息或不是免费路由，无法更新配额
            return false;
        }

        var quota = await _freeRouteRepository.GetFreeRouteQuotaAsync(freeRouteInfo.QuotaId.Value);

        if (quota == null)
        {
            // 配额不存在，无法更新
            return false;
        }

        quota.Update(
            dailyLimit,
            weeklyLimit,
            monthlyLimit,
            dailyLimitPerIp,
            requireAuthentication,
            enableWhitelist,
            effectiveFrom,
            effectiveTo);

        return await _freeRouteRepository.AddOrUpdateFreeRouteQuotaAsync(quota);
    }

    /// <inheritdoc/>
    public async Task<bool> AddIpWhitelistAsync(Guid routeId, string ipAddress, string description = null)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        var freeRouteInfo = await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);

        if (freeRouteInfo == null || !freeRouteInfo.IsFreeRoute)
        {
            // 不存在免费路由信息或不是免费路由，无法添加白名单
            return false;
        }

        // 检查IP是否已在白名单中
        if (await _freeRouteRepository.IsIpInWhitelistAsync(freeRouteInfo.Id, ipAddress))
        {
            // IP已在白名单中，无需再添加
            return true;
        }

        // 创建新的IP白名单
        var whitelist = new FreeRouteIpWhitelist(freeRouteInfo.Id, ipAddress, description);
        return await _freeRouteRepository.AddIpWhitelistAsync(whitelist);
    }

    /// <inheritdoc/>
    public async Task<bool> RemoveIpWhitelistAsync(Guid routeId, string ipAddress)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        var freeRouteInfo = await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);

        if (freeRouteInfo == null)
        {
            // 不存在免费路由信息，无法移除白名单
            return false;
        }

        // 获取白名单列表
        var whitelists = await _freeRouteRepository.GetIpWhitelistAsync(freeRouteInfo.Id);
        var whitelist = whitelists.FirstOrDefault(w => w.IpAddress == ipAddress);

        if (whitelist == null)
        {
            // IP不在白名单中，无需移除
            return true;
        }

        return await _freeRouteRepository.RemoveIpWhitelistAsync(whitelist.Id);
    }

    /// <inheritdoc/>
    public async Task<bool> CheckFreeRouteAccessAllowedAsync(Guid routeId, string ipAddress, Guid? userId = null)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        // 获取免费路由信息
        var freeRouteInfo = await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);

        if (freeRouteInfo == null || !freeRouteInfo.IsFreeRoute || freeRouteInfo.QuotaId == null)
        {
            // 不存在免费路由信息或不是免费路由，不允许访问
            return false;
        }

        // 获取配额信息
        var quota = await _freeRouteRepository.GetFreeRouteQuotaAsync(freeRouteInfo.QuotaId.Value);

        if (quota == null || !quota.IsEffective())
        {
            // 配额不存在或不在有效期内，不允许访问
            return false;
        }

        // 检查是否需要认证
        if (quota.RequireAuthentication && userId == null)
        {
            // 需要认证但未提供用户ID，不允许访问
            return false;
        }

        // 检查是否启用白名单且IP是否在白名单中
        if (quota.EnableWhitelist && !await _freeRouteRepository.IsIpInWhitelistAsync(freeRouteInfo.Id, ipAddress))
        {
            // 启用了白名单但IP不在白名单中，不允许访问
            return false;
        }

        // 检查每日总访问次数是否超过限制
        int todayCount = await _freeRouteRepository.GetTodayUsageCountAsync(routeId);
        if (todayCount >= quota.DailyLimit)
        {
            // 每日访问次数已达上限，不允许访问
            return false;
        }

        // 检查每周总访问次数是否超过限制
        int weeklyCount = await _freeRouteRepository.GetWeeklyUsageCountAsync(routeId);
        if (weeklyCount >= quota.WeeklyLimit)
        {
            // 每周访问次数已达上限，不允许访问
            return false;
        }

        // 检查每月总访问次数是否超过限制
        int monthlyCount = await _freeRouteRepository.GetMonthlyUsageCountAsync(routeId);
        if (monthlyCount >= quota.MonthlyLimit)
        {
            // 每月访问次数已达上限，不允许访问
            return false;
        }

        // 检查IP每日访问次数是否超过限制
        int ipDailyCount = await _freeRouteRepository.GetTodayIpUsageCountAsync(routeId, ipAddress);
        if (ipDailyCount >= quota.DailyLimitPerIp)
        {
            // IP每日访问次数已达上限，不允许访问
            return false;
        }

        // 通过所有检查，允许访问
        return true;
    }

    /// <inheritdoc/>
    public async Task<bool> RecordFreeRouteUsageAsync(
        Guid routeId,
        string requestId,
        string ipAddress,
        string requestPath,
        string requestMethod,
        int statusCode,
        Guid? userId = null)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (string.IsNullOrWhiteSpace(requestId))
        {
            throw new ArgumentException("请求ID不能为空", nameof(requestId));
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        // 创建使用记录
        var usage = new FreeRouteUsage(routeId, requestId, ipAddress, requestPath, requestMethod, userId);
        usage.SetStatusCode(statusCode);

        return await _freeRouteRepository.AddFreeRouteUsageAsync(usage);
    }

    /// <inheritdoc/>
    public async Task<(int today, int thisWeek, int thisMonth)> GetFreeRouteUsageStatisticsAsync(Guid routeId)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        int today = await _freeRouteRepository.GetTodayUsageCountAsync(routeId);
        int thisWeek = await _freeRouteRepository.GetWeeklyUsageCountAsync(routeId);
        int thisMonth = await _freeRouteRepository.GetMonthlyUsageCountAsync(routeId);

        return (today, thisWeek, thisMonth);
    }

    /// <inheritdoc/>
    public async Task<int> GetIpDailyUsageCountAsync(Guid routeId, string ipAddress)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        return await _freeRouteRepository.GetTodayIpUsageCountAsync(routeId, ipAddress);
    }

    /// <inheritdoc/>
    public async Task<bool> IsFreeRouteAsync(Guid routeId)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        var freeRouteInfo = await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);

        return freeRouteInfo != null && freeRouteInfo.IsFreeRoute;
    }

    /// <inheritdoc/>
    public async Task<FreeRouteInfo> GetFreeRouteInfoAsync(Guid routeId)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        return await _freeRouteRepository.GetFreeRouteInfoByRouteIdAsync(routeId);
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteInfo>> GetAllFreeRoutesAsync()
    {
        return await _freeRouteRepository.GetAllFreeRouteInfosAsync();
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteInfo>> GetActiveFreeRoutesAsync()
    {
        return await _freeRouteRepository.GetActiveFreeRouteInfosAsync();
    }
}