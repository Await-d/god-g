using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Application.Routes.DTOs;
using GodApi.Application.Routes.Interfaces;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services;

namespace GodApi.Application.Routes.Services;

/// <summary>
/// 免费路由应用服务
/// </summary>
public class FreeRouteApplicationService : IFreeRouteApplicationService
{
    private readonly IFreeRouteService _freeRouteService;
    private readonly ICustomRouteRepository _customRouteRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="freeRouteService">免费路由领域服务</param>
    /// <param name="customRouteRepository">自定义路由仓储</param>
    public FreeRouteApplicationService(
        IFreeRouteService freeRouteService,
        ICustomRouteRepository customRouteRepository)
    {
        _freeRouteService = freeRouteService;
        _customRouteRepository = customRouteRepository;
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
        return await _freeRouteService.SetRouteAsFreeAsync(
            routeId,
            dailyLimit,
            weeklyLimit,
            monthlyLimit,
            dailyLimitPerIp,
            requireAuthentication,
            enableWhitelist,
            effectiveFrom,
            effectiveTo,
            remarks);
    }

    /// <inheritdoc/>
    public async Task<bool> CancelFreeRouteAsync(Guid routeId)
    {
        return await _freeRouteService.CancelFreeRouteAsync(routeId);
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
        return await _freeRouteService.UpdateFreeRouteQuotaAsync(
            routeId,
            dailyLimit,
            weeklyLimit,
            monthlyLimit,
            dailyLimitPerIp,
            requireAuthentication,
            enableWhitelist,
            effectiveFrom,
            effectiveTo);
    }

    /// <inheritdoc/>
    public async Task<FreeRouteDto> GetFreeRouteAsync(Guid routeId)
    {
        var freeRouteInfo = await _freeRouteService.GetFreeRouteInfoAsync(routeId);
        if (freeRouteInfo == null)
        {
            return null;
        }

        var route = await _customRouteRepository.GetByIdAsync(routeId);
        if (route == null)
        {
            return null;
        }

        var usageStats = await _freeRouteService.GetFreeRouteUsageStatisticsAsync(routeId);

        return new FreeRouteDto
        {
            RouteId = routeId,
            RouteName = route.Name,
            RoutePath = route.Path,
            DailyLimit = freeRouteInfo.Quota.DailyLimit,
            WeeklyLimit = freeRouteInfo.Quota.WeeklyLimit,
            MonthlyLimit = freeRouteInfo.Quota.MonthlyLimit,
            DailyLimitPerIp = freeRouteInfo.Quota.DailyLimitPerIp,
            RequireAuthentication = freeRouteInfo.Quota.RequireAuthentication,
            EnableWhitelist = freeRouteInfo.Quota.EnableWhitelist,
            EffectiveFrom = freeRouteInfo.Quota.EffectiveFrom,
            EffectiveTo = freeRouteInfo.Quota.EffectiveTo,
            CreatedAt = freeRouteInfo.CreatedAt,
            UpdatedAt = freeRouteInfo.UpdatedAt,
            Remarks = freeRouteInfo.Remarks,
            IsActive = freeRouteInfo.IsFreeRoute && freeRouteInfo.Quota.IsEffective(),
            TodayUsage = usageStats.today,
            ThisWeekUsage = usageStats.thisWeek,
            ThisMonthUsage = usageStats.thisMonth
        };
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteDto>> GetAllFreeRoutesAsync(bool includeInactive = false)
    {
        var freeRoutes = includeInactive
            ? await _freeRouteService.GetAllFreeRoutesAsync()
            : await _freeRouteService.GetActiveFreeRoutesAsync();

        if (freeRoutes == null || !freeRoutes.Any())
        {
            return new List<FreeRouteDto>();
        }

        var result = new List<FreeRouteDto>();
        foreach (var freeRouteInfo in freeRoutes)
        {
            var route = await _customRouteRepository.GetByIdAsync(freeRouteInfo.RouteId);
            if (route == null)
            {
                continue;
            }

            var usageStats = await _freeRouteService.GetFreeRouteUsageStatisticsAsync(freeRouteInfo.RouteId);

            result.Add(new FreeRouteDto
            {
                RouteId = freeRouteInfo.RouteId,
                RouteName = route.Name,
                RoutePath = route.Path,
                DailyLimit = freeRouteInfo.Quota.DailyLimit,
                WeeklyLimit = freeRouteInfo.Quota.WeeklyLimit,
                MonthlyLimit = freeRouteInfo.Quota.MonthlyLimit,
                DailyLimitPerIp = freeRouteInfo.Quota.DailyLimitPerIp,
                RequireAuthentication = freeRouteInfo.Quota.RequireAuthentication,
                EnableWhitelist = freeRouteInfo.Quota.EnableWhitelist,
                EffectiveFrom = freeRouteInfo.Quota.EffectiveFrom,
                EffectiveTo = freeRouteInfo.Quota.EffectiveTo,
                CreatedAt = freeRouteInfo.CreatedAt,
                UpdatedAt = freeRouteInfo.UpdatedAt,
                Remarks = freeRouteInfo.Remarks,
                IsActive = freeRouteInfo.IsFreeRoute && freeRouteInfo.Quota.IsEffective(),
                TodayUsage = usageStats.today,
                ThisWeekUsage = usageStats.thisWeek,
                ThisMonthUsage = usageStats.thisMonth
            });
        }

        return result;
    }

    /// <inheritdoc/>
    public async Task<FreeRouteUsageStatisticsDto> GetFreeRouteUsageStatisticsAsync(Guid routeId)
    {
        var freeRouteInfo = await _freeRouteService.GetFreeRouteInfoAsync(routeId);
        if (freeRouteInfo == null)
        {
            return null;
        }

        var route = await _customRouteRepository.GetByIdAsync(routeId);
        if (route == null)
        {
            return null;
        }

        var usageStats = await _freeRouteService.GetFreeRouteUsageStatisticsAsync(routeId);

        return new FreeRouteUsageStatisticsDto
        {
            RouteId = routeId,
            RouteName = route.Name,
            RoutePath = route.Path,
            DailyLimit = freeRouteInfo.Quota.DailyLimit,
            WeeklyLimit = freeRouteInfo.Quota.WeeklyLimit,
            MonthlyLimit = freeRouteInfo.Quota.MonthlyLimit,
            TodayUsage = usageStats.today,
            ThisWeekUsage = usageStats.thisWeek,
            ThisMonthUsage = usageStats.thisMonth
        };
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteUsageStatisticsDto>> GetAllFreeRouteUsageStatisticsAsync(bool includeInactive = false)
    {
        var freeRoutes = includeInactive
            ? await _freeRouteService.GetAllFreeRoutesAsync()
            : await _freeRouteService.GetActiveFreeRoutesAsync();

        if (freeRoutes == null || !freeRoutes.Any())
        {
            return new List<FreeRouteUsageStatisticsDto>();
        }

        var result = new List<FreeRouteUsageStatisticsDto>();
        foreach (var freeRouteInfo in freeRoutes)
        {
            var route = await _customRouteRepository.GetByIdAsync(freeRouteInfo.RouteId);
            if (route == null)
            {
                continue;
            }

            var usageStats = await _freeRouteService.GetFreeRouteUsageStatisticsAsync(freeRouteInfo.RouteId);

            result.Add(new FreeRouteUsageStatisticsDto
            {
                RouteId = freeRouteInfo.RouteId,
                RouteName = route.Name,
                RoutePath = route.Path,
                DailyLimit = freeRouteInfo.Quota.DailyLimit,
                WeeklyLimit = freeRouteInfo.Quota.WeeklyLimit,
                MonthlyLimit = freeRouteInfo.Quota.MonthlyLimit,
                TodayUsage = usageStats.today,
                ThisWeekUsage = usageStats.thisWeek,
                ThisMonthUsage = usageStats.thisMonth
            });
        }

        return result;
    }

    /// <inheritdoc/>
    public async Task<bool> AddIpToWhitelistAsync(Guid routeId, string ipAddress, string description = null)
    {
        return await _freeRouteService.AddIpWhitelistAsync(routeId, ipAddress, description);
    }

    /// <inheritdoc/>
    public async Task<bool> RemoveIpFromWhitelistAsync(Guid routeId, string ipAddress)
    {
        return await _freeRouteService.RemoveIpWhitelistAsync(routeId, ipAddress);
    }

    /// <inheritdoc/>
    public async Task<List<FreeRouteWhitelistDto>> GetWhitelistAsync(Guid routeId)
    {
        var freeRouteInfo = await _freeRouteService.GetFreeRouteInfoAsync(routeId);
        if (freeRouteInfo == null || freeRouteInfo.IpWhitelists == null || !freeRouteInfo.IpWhitelists.Any())
        {
            return new List<FreeRouteWhitelistDto>();
        }

        return freeRouteInfo.IpWhitelists.Select(wl => new FreeRouteWhitelistDto
        {
            Id = wl.Id,
            RouteId = freeRouteInfo.RouteId,
            IpAddress = wl.IpAddress,
            Description = wl.Description,
            CreatedAt = wl.CreatedAt,
            IsActive = true
        }).ToList();
    }

    /// <inheritdoc/>
    public async Task<bool> IsIpInWhitelistAsync(Guid routeId, string ipAddress)
    {
        var freeRouteInfo = await _freeRouteService.GetFreeRouteInfoAsync(routeId);
        if (freeRouteInfo == null || freeRouteInfo.IpWhitelists == null || !freeRouteInfo.IpWhitelists.Any())
        {
            return false;
        }

        return freeRouteInfo.IpWhitelists.Any(wl => wl.IpAddress == ipAddress);
    }

    /// <inheritdoc/>
    public async Task<(bool allowed, string reason)> CheckFreeRouteAccessAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null)
    {
        // 检查是否为免费路由
        var isFreeRoute = await _freeRouteService.IsFreeRouteAsync(routeId);
        if (!isFreeRoute)
        {
            return (false, "该路由不是免费路由");
        }

        // 获取免费路由信息
        var freeRouteInfo = await _freeRouteService.GetFreeRouteInfoAsync(routeId);
        if (freeRouteInfo == null)
        {
            return (false, "无法获取免费路由信息");
        }

        // 检查是否激活
        if (!freeRouteInfo.IsFreeRoute || !freeRouteInfo.Quota.IsEffective())
        {
            return (false, "该免费路由当前未激活");
        }

        // 检查是否需要认证
        if (freeRouteInfo.Quota.RequireAuthentication && userId == null)
        {
            return (false, "该免费路由需要用户认证");
        }

        // 检查是否启用白名单
        if (freeRouteInfo.Quota.EnableWhitelist)
        {
            bool isInWhitelist = false;
            if (freeRouteInfo.IpWhitelists != null && freeRouteInfo.IpWhitelists.Any())
            {
                isInWhitelist = freeRouteInfo.IpWhitelists.Any(wl => wl.IpAddress == ipAddress);
            }

            if (!isInWhitelist)
            {
                return (false, "该IP不在白名单中");
            }
        }

        // 检查配额
        var usageStats = await _freeRouteService.GetFreeRouteUsageStatisticsAsync(routeId);
        if (usageStats.today >= freeRouteInfo.Quota.DailyLimit)
        {
            return (false, "今日免费配额已用完");
        }

        if (usageStats.thisWeek >= freeRouteInfo.Quota.WeeklyLimit)
        {
            return (false, "本周免费配额已用完");
        }

        if (usageStats.thisMonth >= freeRouteInfo.Quota.MonthlyLimit)
        {
            return (false, "本月免费配额已用完");
        }

        // 检查IP限制
        int ipDailyUsage = await _freeRouteService.GetIpDailyUsageCountAsync(routeId, ipAddress);
        if (ipDailyUsage >= freeRouteInfo.Quota.DailyLimitPerIp)
        {
            return (false, "该IP今日免费配额已用完");
        }

        // 通过所有检查
        return (true, "允许访问");
    }
}