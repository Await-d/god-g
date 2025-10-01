// // ******************************************************************
// //       /\ /|       @file       IFreeRouteRepository.cs
// //       \ V/        @brief      免费路由仓储接口
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 免费路由仓储接口
/// </summary>
/// <remarks>
/// 定义免费路由配额和使用记录的数据访问契约，
/// 支持配额管理、使用统计和历史记录查询功能。
/// </remarks>
public interface IFreeRouteRepository
{
    #region 免费路由配额管理

    /// <summary>
    /// 添加免费路由配额配置
    /// </summary>
    /// <param name="quota">配额配置</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task AddQuotaAsync(FreeRouteQuota quota, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新免费路由配额配置
    /// </summary>
    /// <param name="quota">配额配置</param>
    void UpdateQuota(FreeRouteQuota quota);

    /// <summary>
    /// 删除免费路由配额配置
    /// </summary>
    /// <param name="quota">配额配置</param>
    void RemoveQuota(FreeRouteQuota quota);

    /// <summary>
    /// 根据ID获取配额配置
    /// </summary>
    /// <param name="id">配额ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额配置</returns>
    Task<FreeRouteQuota?> GetQuotaByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据路由ID获取配额配置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额配置</returns>
    Task<FreeRouteQuota?> GetQuotaByRouteIdAsync(Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有免费路由配额配置
    /// </summary>
    /// <param name="isActive">是否仅查询激活的配额</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额配置列表</returns>
    Task<IEnumerable<FreeRouteQuota>> GetAllQuotasAsync(bool? isActive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查路由是否已配置免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否已配置</returns>
    Task<bool> HasQuotaConfigurationAsync(Guid routeId, CancellationToken cancellationToken = default);

    #endregion

    #region 免费路由使用记录管理

    /// <summary>
    /// 添加使用记录
    /// </summary>
    /// <param name="usage">使用记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task AddUsageAsync(FreeRouteUsage usage, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量添加使用记录
    /// </summary>
    /// <param name="usages">使用记录列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task AddUsageRangeAsync(IEnumerable<FreeRouteUsage> usages, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取使用记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用记录</returns>
    Task<FreeRouteUsage?> GetUsageByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由的使用历史记录
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="ipAddress">IP地址过滤</param>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用记录列表</returns>
    Task<IEnumerable<FreeRouteUsage>> GetUsageHistoryAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        string? ipAddress = null,
        int skip = 0,
        int take = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取使用历史记录数量
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="ipAddress">IP地址过滤</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>记录数量</returns>
    Task<int> GetUsageHistoryCountAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        string? ipAddress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除指定时间范围内的使用记录
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除的记录数量</returns>
    Task<int> DeleteUsageRecordsAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    #endregion

    #region 使用统计查询

    /// <summary>
    /// 获取指定时间段内的使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用次数</returns>
    Task<int> GetUsageCountAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定IP在时间段内的使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用次数</returns>
    Task<int> GetUsageCountByIpAsync(
        Guid routeId,
        string ipAddress,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定用户在时间段内的使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用次数</returns>
    Task<int> GetUsageCountByUserAsync(
        Guid routeId,
        Guid userId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由的总使用次数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>总使用次数</returns>
    Task<int> GetTotalUsageCountAsync(Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由的唯一IP访问数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间（可选）</param>
    /// <param name="endTime">结束时间（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>唯一IP数量</returns>
    Task<int> GetUniqueIpCountAsync(
        Guid routeId,
        DateTime? startTime = null,
        DateTime? endTime = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由的唯一用户访问数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间（可选）</param>
    /// <param name="endTime">结束时间（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>唯一用户数量</returns>
    Task<int> GetUniqueUserCountAsync(
        Guid routeId,
        DateTime? startTime = null,
        DateTime? endTime = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由的最后访问时间
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最后访问时间</returns>
    Task<DateTime?> GetLastAccessTimeAsync(Guid routeId, CancellationToken cancellationToken = default);

    #endregion

    #region 高级统计查询

    /// <summary>
    /// 获取路由使用趋势数据
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="granularity">时间粒度（小时/天/周/月）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用趋势数据</returns>
    Task<IEnumerable<UsageTrendData>> GetUsageTrendAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        TimeGranularity granularity = TimeGranularity.Day,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由热门IP统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="topCount">返回前N个</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP使用统计</returns>
    Task<IEnumerable<IpUsageStatistic>> GetTopIpStatisticsAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        int topCount = 10,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由响应状态统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应状态统计</returns>
    Task<IEnumerable<ResponseStatusStatistic>> GetResponseStatusStatisticsAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由平均响应时间统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>平均响应时间（毫秒）</returns>
    Task<double> GetAverageResponseTimeAsync(
        Guid routeId,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken = default);

    #endregion

    #region 数据清理和维护

    /// <summary>
    /// 清理过期的使用记录
    /// </summary>
    /// <param name="retentionDays">保留天数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理的记录数量</returns>
    Task<int> CleanupExpiredUsageRecordsAsync(int retentionDays = 90, CancellationToken cancellationToken = default);

    /// <summary>
    /// 归档历史使用数据
    /// </summary>
    /// <param name="archiveBeforeDate">归档此日期之前的数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>归档的记录数量</returns>
    Task<int> ArchiveHistoricalDataAsync(DateTime archiveBeforeDate, CancellationToken cancellationToken = default);

    #endregion
}

/// <summary>
/// 使用趋势数据
/// </summary>
public class UsageTrendData
{
    /// <summary>
    /// 时间点
    /// </summary>
    public DateTime TimePoint { get; set; }

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 唯一IP数
    /// </summary>
    public int UniqueIpCount { get; set; }

    /// <summary>
    /// 平均响应时间（毫秒）
    /// </summary>
    public double AverageResponseTime { get; set; }
}

/// <summary>
/// IP使用统计
/// </summary>
public class IpUsageStatistic
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 最后访问时间
    /// </summary>
    public DateTime LastAccessTime { get; set; }

    /// <summary>
    /// 总响应时间
    /// </summary>
    public long TotalResponseTime { get; set; }

    /// <summary>
    /// 平均响应时间
    /// </summary>
    public double AverageResponseTime => UsageCount > 0 ? (double)TotalResponseTime / UsageCount : 0;
}

/// <summary>
/// 响应状态统计
/// </summary>
public class ResponseStatusStatistic
{
    /// <summary>
    /// 响应状态码
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// 状态码类别
    /// </summary>
    public string StatusCategory { get; set; } = string.Empty;

    /// <summary>
    /// 出现次数
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 占比
    /// </summary>
    public double Percentage { get; set; }
}

/// <summary>
/// 时间粒度
/// </summary>
public enum TimeGranularity
{
    /// <summary>
    /// 小时
    /// </summary>
    Hour,

    /// <summary>
    /// 天
    /// </summary>
    Day,

    /// <summary>
    /// 周
    /// </summary>
    Week,

    /// <summary>
    /// 月
    /// </summary>
    Month
}