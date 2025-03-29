using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 免费路由仓储接口
/// </summary>
public interface IFreeRouteRepository
{
    /// <summary>
    /// 根据路由ID获取免费路由信息
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>免费路由信息</returns>
    Task<FreeRouteInfo> GetFreeRouteInfoByRouteIdAsync(Guid routeId);

    /// <summary>
    /// 获取所有免费路由信息
    /// </summary>
    /// <returns>免费路由信息列表</returns>
    Task<List<FreeRouteInfo>> GetAllFreeRouteInfosAsync();

    /// <summary>
    /// 获取有效的免费路由信息列表
    /// </summary>
    /// <returns>有效的免费路由信息列表</returns>
    Task<List<FreeRouteInfo>> GetActiveFreeRouteInfosAsync();

    /// <summary>
    /// 添加或更新免费路由信息
    /// </summary>
    /// <param name="freeRouteInfo">免费路由信息</param>
    /// <returns>操作结果</returns>
    Task<bool> AddOrUpdateFreeRouteInfoAsync(FreeRouteInfo freeRouteInfo);

    /// <summary>
    /// 获取免费路由配额
    /// </summary>
    /// <param name="quotaId">配额ID</param>
    /// <returns>免费路由配额</returns>
    Task<FreeRouteQuota> GetFreeRouteQuotaAsync(Guid quotaId);

    /// <summary>
    /// 添加或更新免费路由配额
    /// </summary>
    /// <param name="quota">免费路由配额</param>
    /// <returns>操作结果</returns>
    Task<bool> AddOrUpdateFreeRouteQuotaAsync(FreeRouteQuota quota);

    /// <summary>
    /// 添加免费路由使用记录
    /// </summary>
    /// <param name="usage">使用记录</param>
    /// <returns>操作结果</returns>
    Task<bool> AddFreeRouteUsageAsync(FreeRouteUsage usage);

    /// <summary>
    /// 获取指定路由的今日使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>今日使用次数</returns>
    Task<int> GetTodayUsageCountAsync(Guid routeId);

    /// <summary>
    /// 获取指定路由的本周使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>本周使用次数</returns>
    Task<int> GetWeeklyUsageCountAsync(Guid routeId);

    /// <summary>
    /// 获取指定路由的本月使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>本月使用次数</returns>
    Task<int> GetMonthlyUsageCountAsync(Guid routeId);

    /// <summary>
    /// 获取指定IP今日对特定路由的使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>今日使用次数</returns>
    Task<int> GetTodayIpUsageCountAsync(Guid routeId, string ipAddress);

    /// <summary>
    /// 获取IP白名单列表
    /// </summary>
    /// <param name="freeRouteInfoId">免费路由信息ID</param>
    /// <returns>IP白名单列表</returns>
    Task<List<FreeRouteIpWhitelist>> GetIpWhitelistAsync(Guid freeRouteInfoId);

    /// <summary>
    /// 添加IP白名单
    /// </summary>
    /// <param name="whitelist">IP白名单</param>
    /// <returns>操作结果</returns>
    Task<bool> AddIpWhitelistAsync(FreeRouteIpWhitelist whitelist);

    /// <summary>
    /// 删除IP白名单
    /// </summary>
    /// <param name="id">白名单ID</param>
    /// <returns>操作结果</returns>
    Task<bool> RemoveIpWhitelistAsync(Guid id);

    /// <summary>
    /// 检查IP是否在白名单中
    /// </summary>
    /// <param name="freeRouteInfoId">免费路由信息ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>是否在白名单中</returns>
    Task<bool> IsIpInWhitelistAsync(Guid freeRouteInfoId, string ipAddress);
}