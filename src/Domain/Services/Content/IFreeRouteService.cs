// // ******************************************************************
// //       /\ /|       @file       IFreeRouteService.cs
// //       \ V/        @brief      免费路由领域服务接口
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Common;
using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Services.Content;

/// <summary>
/// 免费路由领域服务接口
/// </summary>
/// <remarks>
/// 处理免费路由的核心业务逻辑，包括路由配置、配额管理和访问控制。
/// 服务涵盖免费路由生命周期的所有关键操作。
/// </remarks>
public interface IFreeRouteService : IDomainService
{
    #region 免费路由配置管理 (需求1)

    /// <summary>
    /// 配置路由为免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="dailyLimit">每日限制</param>
    /// <param name="weeklyLimit">每周限制</param>
    /// <param name="monthlyLimit">每月限制</param>
    /// <param name="ipDailyLimit">每IP每日限制</param>
    /// <param name="requireAuth">是否需要认证</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额配置实体</returns>
    Task<FreeRouteQuota> ConfigureFreeRouteAsync(
        Guid routeId,
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int ipDailyLimit,
        bool requireAuth = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新免费路由配额设置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="dailyLimit">每日限制</param>
    /// <param name="weeklyLimit">每周限制</param>
    /// <param name="monthlyLimit">每月限制</param>
    /// <param name="ipDailyLimit">每IP每日限制</param>
    /// <param name="requireAuth">是否需要认证</param>
    /// <param name="isActive">是否启用</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task UpdateFreeRouteQuotaAsync(
        Guid routeId,
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int ipDailyLimit,
        bool requireAuth,
        bool isActive,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 移除免费路由配置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RemoveFreeRouteConfigurationAsync(Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证路由是否可以配置为免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<bool> ValidateFreeRouteEligibilityAsync(Guid routeId, CancellationToken cancellationToken = default);

    #endregion

    #region 配额检查和管理 (需求2)

    /// <summary>
    /// 检查免费路由访问配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">访问IP地址</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额检查结果</returns>
    Task<QuotaCheckResult> CheckQuotaAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 记录免费路由使用情况
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">访问IP地址</param>
    /// <param name="requestMethod">请求方法</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="responseStatus">响应状态码</param>
    /// <param name="responseTime">响应时间（毫秒）</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RecordUsageAsync(
        Guid routeId,
        string ipAddress,
        string requestMethod,
        string requestPath,
        int responseStatus,
        long responseTime,
        string? userAgent = null,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由当前使用统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用统计信息</returns>
    Task<RouteUsageStatistics> GetUsageStatisticsAsync(Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 重置配额计数器
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="resetType">重置类型（日/周/月）</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ResetQuotaCountersAsync(Guid routeId, QuotaResetType resetType, CancellationToken cancellationToken = default);

    #endregion

    #region IP访问控制 (需求4)

    /// <summary>
    /// 检查IP访问权限
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问权限检查结果</returns>
    Task<IpAccessResult> CheckIpAccessAsync(Guid routeId, string ipAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加IP到白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址或CIDR范围</param>
    /// <param name="description">描述</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task AddIpToWhitelistAsync(Guid routeId, string ipAddress, string? description = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加IP到黑名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址或CIDR范围</param>
    /// <param name="description">描述</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task AddIpToBlacklistAsync(Guid routeId, string ipAddress, string? description = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 从IP访问控制列表中移除IP
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="listType">列表类型（白名单/黑名单）</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RemoveIpFromAccessListAsync(Guid routeId, string ipAddress, IpAccessListType listType, CancellationToken cancellationToken = default);

    #endregion

    #region 查询和监控方法

    /// <summary>
    /// 获取免费路由配置信息
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>免费路由配额配置</returns>
    Task<FreeRouteQuota?> GetFreeRouteConfigurationAsync(Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有免费路由列表
    /// </summary>
    /// <param name="isActive">是否仅查询激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>免费路由列表</returns>
    Task<IEnumerable<FreeRouteQuota>> GetAllFreeRoutesAsync(bool? isActive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由的使用历史记录
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="ipAddress">IP地址过滤（可选）</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="pageNumber">页号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用记录分页结果</returns>
    Task<PagedResult<FreeRouteUsage>> GetUsageHistoryAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        string? ipAddress = null,
        int pageSize = 100,
        int pageNumber = 1,
        CancellationToken cancellationToken = default);

    #endregion
}

/// <summary>
/// 配额检查结果
/// </summary>
public class QuotaCheckResult
{
    /// <summary>
    /// 是否允许访问
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 拒绝原因
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// 当前使用计数
    /// </summary>
    public int CurrentUsageCount { get; set; }

    /// <summary>
    /// 配额限制
    /// </summary>
    public int QuotaLimit { get; set; }

    /// <summary>
    /// 重置时间
    /// </summary>
    public DateTime? ResetTime { get; set; }

    /// <summary>
    /// 剩余配额
    /// </summary>
    public int RemainingQuota => Math.Max(0, QuotaLimit - CurrentUsageCount);
}

/// <summary>
/// 路由使用统计
/// </summary>
public class RouteUsageStatistics
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 今日使用次数
    /// </summary>
    public int TodayUsageCount { get; set; }

    /// <summary>
    /// 本周使用次数
    /// </summary>
    public int WeekUsageCount { get; set; }

    /// <summary>
    /// 本月使用次数
    /// </summary>
    public int MonthUsageCount { get; set; }

    /// <summary>
    /// 总使用次数
    /// </summary>
    public int TotalUsageCount { get; set; }

    /// <summary>
    /// 唯一IP数量
    /// </summary>
    public int UniqueIpCount { get; set; }

    /// <summary>
    /// 最后访问时间
    /// </summary>
    public DateTime? LastAccessTime { get; set; }
}

/// <summary>
/// IP访问检查结果
/// </summary>
public class IpAccessResult
{
    /// <summary>
    /// 是否允许访问
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 访问状态
    /// </summary>
    public IpAccessStatus AccessStatus { get; set; }

    /// <summary>
    /// 拒绝原因
    /// </summary>
    public string? RejectionReason { get; set; }
}


/// <summary>
/// 配额重置类型
/// </summary>
public enum QuotaResetType
{
    /// <summary>
    /// 每日重置
    /// </summary>
    Daily,

    /// <summary>
    /// 每周重置
    /// </summary>
    Weekly,

    /// <summary>
    /// 每月重置
    /// </summary>
    Monthly
}

/// <summary>
/// IP访问列表类型
/// </summary>
public enum IpAccessListType
{
    /// <summary>
    /// 白名单
    /// </summary>
    Whitelist,

    /// <summary>
    /// 黑名单
    /// </summary>
    Blacklist
}

/// <summary>
/// IP访问状态
/// </summary>
public enum IpAccessStatus
{
    /// <summary>
    /// 允许访问
    /// </summary>
    Allowed,

    /// <summary>
    /// 在白名单中
    /// </summary>
    Whitelisted,

    /// <summary>
    /// 在黑名单中
    /// </summary>
    Blacklisted,

    /// <summary>
    /// 未知IP
    /// </summary>
    Unknown
}