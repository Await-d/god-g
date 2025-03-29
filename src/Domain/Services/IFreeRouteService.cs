using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;

namespace GodApi.Domain.Services;

/// <summary>
/// 免费路由服务接口
/// </summary>
public interface IFreeRouteService
{
    /// <summary>
    /// 将路由设置为免费路由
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
    /// 添加IP白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="description">描述</param>
    /// <returns>操作结果</returns>
    Task<bool> AddIpWhitelistAsync(Guid routeId, string ipAddress, string description = null);

    /// <summary>
    /// 移除IP白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>操作结果</returns>
    Task<bool> RemoveIpWhitelistAsync(Guid routeId, string ipAddress);

    /// <summary>
    /// 检查免费路由访问是否允许
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userId">用户ID (可选)</param>
    /// <returns>是否允许访问</returns>
    Task<bool> CheckFreeRouteAccessAllowedAsync(Guid routeId, string ipAddress, Guid? userId = null);

    /// <summary>
    /// 记录免费路由使用
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="requestId">请求ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="requestMethod">请求方法</param>
    /// <param name="userId">用户ID (可选)</param>
    /// <param name="statusCode">状态码</param>
    /// <returns>操作结果</returns>
    Task<bool> RecordFreeRouteUsageAsync(
        Guid routeId,
        string requestId,
        string ipAddress,
        string requestPath,
        string requestMethod,
        int statusCode,
        Guid? userId = null);

    /// <summary>
    /// 获取路由的免费访问统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>访问统计数据</returns>
    Task<(int today, int thisWeek, int thisMonth)> GetFreeRouteUsageStatisticsAsync(Guid routeId);

    /// <summary>
    /// 获取IP的免费路由访问次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>今日访问次数</returns>
    Task<int> GetIpDailyUsageCountAsync(Guid routeId, string ipAddress);

    /// <summary>
    /// 检查路由是否为免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>是否为免费路由</returns>
    Task<bool> IsFreeRouteAsync(Guid routeId);

    /// <summary>
    /// 获取免费路由信息
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>免费路由信息</returns>
    Task<FreeRouteInfo> GetFreeRouteInfoAsync(Guid routeId);

    /// <summary>
    /// 获取所有免费路由信息
    /// </summary>
    /// <returns>免费路由信息列表</returns>
    Task<List<FreeRouteInfo>> GetAllFreeRoutesAsync();

    /// <summary>
    /// 获取有效的免费路由列表
    /// </summary>
    /// <returns>有效的免费路由列表</returns>
    Task<List<FreeRouteInfo>> GetActiveFreeRoutesAsync();
}