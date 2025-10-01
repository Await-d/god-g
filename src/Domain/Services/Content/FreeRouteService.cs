// // ******************************************************************
// //       /\ /|       @file       FreeRouteService.cs
// //       \ V/        @brief      免费路由领域服务实现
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
using GodApi.Domain.Common;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Security;

namespace GodApi.Domain.Services.Content;

/// <summary>
/// 免费路由领域服务实现
/// </summary>
/// <remarks>
/// 实现免费路由的核心业务逻辑，包括配额管理、访问控制和使用记录。
/// 集成IP访问控制服务，确保免费路由的安全性和合规性。
/// </remarks>
public class FreeRouteService : DomainServiceBase, IFreeRouteService
{
    private readonly ICustomRouteRepository _customRouteRepository;
    private readonly IFreeRouteRepository _freeRouteRepository;
    private readonly IIpAccessControlService _ipAccessControlService;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="customRouteRepository">自定义路由仓储</param>
    /// <param name="freeRouteRepository">免费路由仓储</param>
    /// <param name="ipAccessControlService">IP访问控制服务</param>
    /// <param name="unitOfWork">工作单元</param>
    /// <param name="domainEventService">领域事件服务</param>
    public FreeRouteService(
        ICustomRouteRepository customRouteRepository,
        IFreeRouteRepository freeRouteRepository,
        IIpAccessControlService ipAccessControlService,
        IUnitOfWork unitOfWork,
        IDomainEventService domainEventService)
        : base(domainEventService)
    {
        _customRouteRepository = customRouteRepository ?? throw new ArgumentNullException(nameof(customRouteRepository));
        _freeRouteRepository = freeRouteRepository ?? throw new ArgumentNullException(nameof(freeRouteRepository));
        _ipAccessControlService = ipAccessControlService ?? throw new ArgumentNullException(nameof(ipAccessControlService));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    #region 免费路由配置管理 (需求1)

    /// <inheritdoc />
    public async Task<FreeRouteQuota> ConfigureFreeRouteAsync(
        Guid routeId,
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int ipDailyLimit,
        bool requireAuth = false,
        CancellationToken cancellationToken = default)
    {
        // 验证路由存在性和资格
        var route = await _customRouteRepository.GetByIdAsync(routeId, cancellationToken);
        if (route == null)
        {
            throw new ArgumentException($"路由ID {routeId} 不存在", nameof(routeId));
        }

        if (!await ValidateFreeRouteEligibilityAsync(routeId, cancellationToken))
        {
            throw new InvalidOperationException("该路由不符合免费路由配置条件");
        }

        // 检查是否已存在配额配置
        var existingQuota = await _freeRouteRepository.GetQuotaByRouteIdAsync(routeId, cancellationToken);
        if (existingQuota != null)
        {
            throw new InvalidOperationException($"路由 {routeId} 已存在免费路由配额配置");
        }

        // 创建新的配额配置
        var quota = new FreeRouteQuota(
            routeId,
            dailyLimit,
            weeklyLimit,
            monthlyLimit,
            ipDailyLimit,
            requireAuth,
            isActive: true);

        await _freeRouteRepository.AddQuotaAsync(quota, cancellationToken);

        // 更新路由的免费路由状态
        route.SetFreeRouteStatus(true);
        _customRouteRepository.Update(route);

        // 保存更改
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return quota;
    }

    /// <inheritdoc />
    public async Task UpdateFreeRouteQuotaAsync(
        Guid routeId,
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int ipDailyLimit,
        bool requireAuth,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var quota = await _freeRouteRepository.GetQuotaByRouteIdAsync(routeId, cancellationToken);
        if (quota == null)
        {
            throw new ArgumentException($"路由 {routeId} 不存在免费路由配额配置", nameof(routeId));
        }

        quota.UpdateQuota(
            dailyLimit,
            weeklyLimit,
            monthlyLimit,
            ipDailyLimit,
            requireAuth,
            isActive);

        _freeRouteRepository.UpdateQuota(quota);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveFreeRouteConfigurationAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        var quota = await _freeRouteRepository.GetQuotaByRouteIdAsync(routeId, cancellationToken);
        if (quota == null)
        {
            return; // 配额不存在，无需操作
        }

        // 删除配额配置
        _freeRouteRepository.RemoveQuota(quota);

        // 更新路由状态
        var route = await _customRouteRepository.GetByIdAsync(routeId, cancellationToken);
        if (route != null)
        {
            route.SetFreeRouteStatus(false);
            _customRouteRepository.Update(route);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ValidateFreeRouteEligibilityAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        var route = await _customRouteRepository.GetByIdAsync(routeId, cancellationToken);
        if (route == null)
        {
            return false;
        }

        // 验证免费路由配置规则
        return route.ValidateFreeRouteConfiguration();
    }

    #endregion

    #region 配额检查和管理 (需求2)

    /// <inheritdoc />
    public async Task<QuotaCheckResult> CheckQuotaAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var quota = await _freeRouteRepository.GetQuotaByRouteIdAsync(routeId, cancellationToken);
        if (quota == null)
        {
            return new QuotaCheckResult
            {
                IsAllowed = false,
                RejectionReason = "该路由没有配置免费访问配额",
                CurrentUsageCount = 0,
                QuotaLimit = 0
            };
        }

        if (!quota.IsActive)
        {
            return new QuotaCheckResult
            {
                IsAllowed = false,
                RejectionReason = "免费路由配额已禁用",
                CurrentUsageCount = 0,
                QuotaLimit = 0
            };
        }

        // 检查认证要求
        if (quota.RequireAuth && !userId.HasValue)
        {
            return new QuotaCheckResult
            {
                IsAllowed = false,
                RejectionReason = "此免费路由需要用户认证",
                CurrentUsageCount = 0,
                QuotaLimit = 0
            };
        }

        var now = DateTime.UtcNow;
        var today = now.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var startOfMonth = new DateTime(today.Year, today.Month, 1);

        // 获取使用统计
        var dailyUsage = await _freeRouteRepository.GetUsageCountAsync(
            routeId, today, today.AddDays(1), cancellationToken);

        var weeklyUsage = await _freeRouteRepository.GetUsageCountAsync(
            routeId, startOfWeek, startOfWeek.AddDays(7), cancellationToken);

        var monthlyUsage = await _freeRouteRepository.GetUsageCountAsync(
            routeId, startOfMonth, startOfMonth.AddMonths(1), cancellationToken);

        var ipDailyUsage = await _freeRouteRepository.GetUsageCountByIpAsync(
            routeId, ipAddress, today, today.AddDays(1), cancellationToken);

        // 检查各项限制
        if (dailyUsage >= quota.DailyLimit)
        {
            return new QuotaCheckResult
            {
                IsAllowed = false,
                RejectionReason = "已超过每日访问限制",
                CurrentUsageCount = dailyUsage,
                QuotaLimit = quota.DailyLimit,
                ResetTime = today.AddDays(1)
            };
        }

        if (weeklyUsage >= quota.WeeklyLimit)
        {
            return new QuotaCheckResult
            {
                IsAllowed = false,
                RejectionReason = "已超过每周访问限制",
                CurrentUsageCount = weeklyUsage,
                QuotaLimit = quota.WeeklyLimit,
                ResetTime = startOfWeek.AddDays(7)
            };
        }

        if (monthlyUsage >= quota.MonthlyLimit)
        {
            return new QuotaCheckResult
            {
                IsAllowed = false,
                RejectionReason = "已超过每月访问限制",
                CurrentUsageCount = monthlyUsage,
                QuotaLimit = quota.MonthlyLimit,
                ResetTime = startOfMonth.AddMonths(1)
            };
        }

        if (ipDailyUsage >= quota.IpDailyLimit)
        {
            return new QuotaCheckResult
            {
                IsAllowed = false,
                RejectionReason = "该IP已超过每日访问限制",
                CurrentUsageCount = ipDailyUsage,
                QuotaLimit = quota.IpDailyLimit,
                ResetTime = today.AddDays(1)
            };
        }

        return new QuotaCheckResult
        {
            IsAllowed = true,
            CurrentUsageCount = dailyUsage,
            QuotaLimit = quota.DailyLimit,
            ResetTime = today.AddDays(1)
        };
    }

    /// <inheritdoc />
    public async Task RecordUsageAsync(
        Guid routeId,
        string ipAddress,
        string requestMethod,
        string requestPath,
        int responseStatus,
        long responseTime,
        string? userAgent = null,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var usage = FreeRouteUsage.CreateUsageRecord(
            routeId,
            ipAddress,
            requestMethod,
            requestPath,
            responseStatus,
            responseTime,
            userAgent,
            userId);

        await _freeRouteRepository.AddUsageAsync(usage, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<RouteUsageStatistics> GetUsageStatisticsAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var today = now.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var startOfMonth = new DateTime(today.Year, today.Month, 1);

        var todayUsage = await _freeRouteRepository.GetUsageCountAsync(
            routeId, today, today.AddDays(1), cancellationToken);

        var weekUsage = await _freeRouteRepository.GetUsageCountAsync(
            routeId, startOfWeek, startOfWeek.AddDays(7), cancellationToken);

        var monthUsage = await _freeRouteRepository.GetUsageCountAsync(
            routeId, startOfMonth, startOfMonth.AddMonths(1), cancellationToken);

        var totalUsage = await _freeRouteRepository.GetTotalUsageCountAsync(routeId, cancellationToken);

        var uniqueIpCount = await _freeRouteRepository.GetUniqueIpCountAsync(routeId, null, null, cancellationToken);

        var lastAccess = await _freeRouteRepository.GetLastAccessTimeAsync(routeId, cancellationToken);

        return new RouteUsageStatistics
        {
            RouteId = routeId,
            TodayUsageCount = todayUsage,
            WeekUsageCount = weekUsage,
            MonthUsageCount = monthUsage,
            TotalUsageCount = totalUsage,
            UniqueIpCount = uniqueIpCount,
            LastAccessTime = lastAccess
        };
    }

    /// <inheritdoc />
    public async Task ResetQuotaCountersAsync(Guid routeId, QuotaResetType resetType, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        DateTime startTime;

        switch (resetType)
        {
            case QuotaResetType.Daily:
                startTime = now.Date;
                break;
            case QuotaResetType.Weekly:
                startTime = now.Date.AddDays(-(int)now.DayOfWeek);
                break;
            case QuotaResetType.Monthly:
                startTime = new DateTime(now.Year, now.Month, 1);
                break;
            default:
                throw new ArgumentException($"不支持的重置类型: {resetType}", nameof(resetType));
        }

        await _freeRouteRepository.DeleteUsageRecordsAsync(routeId, startTime, now, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region IP访问控制 (需求4)

    /// <inheritdoc />
    public async Task<IpAccessResult> CheckIpAccessAsync(Guid routeId, string ipAddress, CancellationToken cancellationToken = default)
    {
        try
        {
            // 使用现有的IP访问控制服务进行检查
            var isAllowed = await _ipAccessControlService.IsIpAllowedAsync(ipAddress, true, cancellationToken);
            
            if (!isAllowed)
            {
                var isBlacklisted = await _ipAccessControlService.IsIpBlacklistedAsync(ipAddress, cancellationToken);
                if (isBlacklisted)
                {
                    return new IpAccessResult
                    {
                        IsAllowed = false,
                        AccessStatus = IpAccessStatus.Blacklisted,
                        RejectionReason = "IP地址在黑名单中"
                    };
                }
            }

            var isWhitelisted = await _ipAccessControlService.IsIpWhitelistedAsync(ipAddress, cancellationToken);
            
            return new IpAccessResult
            {
                IsAllowed = isAllowed,
                AccessStatus = isWhitelisted ? IpAccessStatus.Whitelisted : 
                              isAllowed ? IpAccessStatus.Allowed : IpAccessStatus.Unknown,
                RejectionReason = isAllowed ? null : "IP访问被拒绝"
            };
        }
        catch (Exception ex)
        {
            return new IpAccessResult
            {
                IsAllowed = false,
                AccessStatus = IpAccessStatus.Unknown,
                RejectionReason = $"IP访问检查失败: {ex.Message}"
            };
        }
    }

    /// <inheritdoc />
    public async Task AddIpToWhitelistAsync(Guid routeId, string ipAddress, string? description = null, CancellationToken cancellationToken = default)
    {
        await _ipAccessControlService.AddToWhitelistAsync(
            ipAddress, 
            description ?? $"免费路由 {routeId} 的白名单IP", 
            null, 
            null, 
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddIpToBlacklistAsync(Guid routeId, string ipAddress, string? description = null, CancellationToken cancellationToken = default)
    {
        await _ipAccessControlService.AddToBlacklistAsync(
            ipAddress, 
            description ?? $"免费路由 {routeId} 的黑名单IP", 
            null, 
            null, 
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveIpFromAccessListAsync(Guid routeId, string ipAddress, IpAccessListType listType, CancellationToken cancellationToken = default)
    {
        switch (listType)
        {
            case IpAccessListType.Whitelist:
                await _ipAccessControlService.RemoveFromWhitelistAsync(ipAddress, cancellationToken);
                break;
            case IpAccessListType.Blacklist:
                await _ipAccessControlService.RemoveFromBlacklistAsync(ipAddress, cancellationToken);
                break;
            default:
                throw new ArgumentException($"不支持的访问列表类型: {listType}", nameof(listType));
        }
    }

    #endregion

    #region 查询和监控方法

    /// <inheritdoc />
    public async Task<FreeRouteQuota?> GetFreeRouteConfigurationAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        return await _freeRouteRepository.GetQuotaByRouteIdAsync(routeId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<FreeRouteQuota>> GetAllFreeRoutesAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        return await _freeRouteRepository.GetAllQuotasAsync(isActive, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResult<FreeRouteUsage>> GetUsageHistoryAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        string? ipAddress = null,
        int pageSize = 100,
        int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 100;
        if (pageSize > 1000) pageSize = 1000; // 限制最大页面大小

        var skip = (pageNumber - 1) * pageSize;

        var usageRecords = await _freeRouteRepository.GetUsageHistoryAsync(
            routeId, startTime, endTime, ipAddress, skip, pageSize, cancellationToken);

        var totalCount = await _freeRouteRepository.GetUsageHistoryCountAsync(
            routeId, startTime, endTime, ipAddress, cancellationToken);

        return new PagedResult<FreeRouteUsage>
        {
            Items = usageRecords,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    #endregion
}