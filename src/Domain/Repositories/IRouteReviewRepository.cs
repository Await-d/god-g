using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 路由审核仓储接口
/// </summary>
public interface IRouteReviewRepository : IRepository<RouteReview>
{
    /// <summary>
    /// 根据路由ID获取最新的审核记录
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>审核记录</returns>
    Task<RouteReview> GetLatestByRouteIdAsync(Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由的所有审核记录
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>审核记录列表</returns>
    Task<IEnumerable<RouteReview>> GetByRouteIdAsync(Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户的所有审核记录
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>审核记录列表</returns>
    Task<IEnumerable<RouteReview>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取待审核的路由列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>审核记录列表</returns>
    Task<IEnumerable<RouteReview>> GetPendingReviewsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加审核记录
    /// </summary>
    /// <param name="review">审核记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的审核记录</returns>
    Task<RouteReview> AddAsync(RouteReview review, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新审核记录
    /// </summary>
    /// <param name="review">审核记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的审核记录</returns>
    Task<RouteReview> UpdateAsync(RouteReview review, CancellationToken cancellationToken = default);
}