using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 路由审核仓储实现
/// </summary>
public class RouteReviewRepository : Repository<RouteReview>, IRouteReviewRepository
{
    /// <summary>
    /// 数据库上下文
    /// </summary>
    private readonly GodApiDbContext _dbContext;

    /// <summary>
    /// 初始化路由审核仓储
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public RouteReviewRepository(GodApiDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc/>
    public async Task<RouteReview> GetLatestByRouteIdAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        return await _dbContext.RouteReviews
            .Where(r => r.RouteId == routeId)
            .OrderByDescending(r => r.RequestedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<RouteReview>> GetByRouteIdAsync(Guid routeId, CancellationToken cancellationToken = default)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        return await _dbContext.RouteReviews
            .Where(r => r.RouteId == routeId)
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<RouteReview>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        }

        return await _dbContext.RouteReviews
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<RouteReview>> GetPendingReviewsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.RouteReviews
            .Where(r => r.Status == RouteReviewStatus.Pending)
            .OrderBy(r => r.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<RouteReview> AddAsync(RouteReview review, CancellationToken cancellationToken = default)
    {
        if (review == null)
        {
            throw new ArgumentNullException(nameof(review));
        }

        var validationResult = review.Validate();
        if (validationResult.HasErrors)
        {
            throw new ArgumentException(validationResult.ToString());
        }

        _dbContext.RouteReviews.Add(review);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return review;
    }

    /// <inheritdoc/>
    public async Task<RouteReview> UpdateAsync(RouteReview review, CancellationToken cancellationToken = default)
    {
        if (review == null)
        {
            throw new ArgumentNullException(nameof(review));
        }

        var validationResult = review.Validate();
        if (validationResult.HasErrors)
        {
            throw new ArgumentException(validationResult.ToString());
        }

        if (review.Id == Guid.Empty)
        {
            throw new ArgumentException("实体ID不能为空", nameof(review));
        }

        var existingReview = await _dbContext.RouteReviews.FindAsync(new object[] { review.Id }, cancellationToken);
        if (existingReview == null)
        {
            throw new InvalidOperationException($"找不到ID为{review.Id}的审核记录");
        }

        _dbContext.Entry(existingReview).CurrentValues.SetValues(review);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return review;
    }
}