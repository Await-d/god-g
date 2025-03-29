using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Application.Routes.DTOs;

namespace GodApi.Application.Routes.Interfaces;

/// <summary>
/// 免费路由应用服务接口
/// </summary>
public interface IFreeRouteApplicationService
{
    /// <summary>
    /// 设置路由为免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="dailyLimit">每日访问限制</param>
    /// <param name="weeklyLimit">每周访问限制</param>
    /// <param name="monthlyLimit">每月访问限制</param>
    /// <param name="dailyLimitPerIp">每个IP每日访问限制</param>
    /// <param name="requireAuthentication">是否需要用户认证</param>
    /// <param name="enableWhitelist">是否启用白名单</param>
    /// <param name="effectiveFrom">开始生效时间</param>
    /// <param name="effectiveTo">结束生效时间</param>
    /// <param name="remarks">备注</param>
    /// <returns>操作结果</returns>
    Task<bool> SetRouteAsFreeAsync(
        Guid routeId,
        int dailyLimit = 1000,
        int weeklyLimit = 5000,
        int monthlyLimit = 20000,
        int dailyLimitPerIp = 10,
        bool requireAuthentication = false,
        bool enableWhitelist = false,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null,
        string remarks = null);

    /// <summary>
    /// 取消免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>操作结果</returns>
    Task<bool> CancelFreeRouteAsync(Guid routeId);

    /// <summary>
    /// 更新免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="dailyLimit">每日访问限制</param>
    /// <param name="weeklyLimit">每周访问限制</param>
    /// <param name="monthlyLimit">每月访问限制</param>
    /// <param name="dailyLimitPerIp">每个IP每日访问限制</param>
    /// <param name="requireAuthentication">是否需要用户认证</param>
    /// <param name="enableWhitelist">是否启用白名单</param>
    /// <param name="effectiveFrom">开始生效时间</param>
    /// <param name="effectiveTo">结束生效时间</param>
    /// <returns>操作结果</returns>
    Task<bool> UpdateFreeRouteQuotaAsync(
        Guid routeId,
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int dailyLimitPerIp,
        bool requireAuthentication,
        bool enableWhitelist,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null);

    /// <summary>
    /// 获取免费路由信息
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>免费路由信息</returns>
    Task<FreeRouteDto> GetFreeRouteAsync(Guid routeId);

    /// <summary>
    /// 获取所有免费路由
    /// </summary>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <returns>免费路由列表</returns>
    Task<List<FreeRouteDto>> GetAllFreeRoutesAsync(bool includeInactive = false);

    /// <summary>
    /// 获取免费路由使用统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>使用统计</returns>
    Task<FreeRouteUsageStatisticsDto> GetFreeRouteUsageStatisticsAsync(Guid routeId);

    /// <summary>
    /// 获取所有免费路由使用统计
    /// </summary>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <returns>使用统计列表</returns>
    Task<List<FreeRouteUsageStatisticsDto>> GetAllFreeRouteUsageStatisticsAsync(bool includeInactive = false);

    /// <summary>
    /// 添加IP白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="description">描述</param>
    /// <returns>操作结果</returns>
    Task<bool> AddIpToWhitelistAsync(Guid routeId, string ipAddress, string description = null);

    /// <summary>
    /// 移除IP白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>操作结果</returns>
    Task<bool> RemoveIpFromWhitelistAsync(Guid routeId, string ipAddress);

    /// <summary>
    /// 获取IP白名单列表
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>IP白名单列表</returns>
    Task<List<FreeRouteWhitelistDto>> GetWhitelistAsync(Guid routeId);

    /// <summary>
    /// 检查IP是否在白名单中
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>是否在白名单中</returns>
    Task<bool> IsIpInWhitelistAsync(Guid routeId, string ipAddress);

    /// <summary>
    /// 检查免费路由访问是否允许
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userId">用户ID (可选)</param>
    /// <returns>访问检查结果</returns>
    Task<(bool allowed, string reason)> CheckFreeRouteAccessAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null);
}