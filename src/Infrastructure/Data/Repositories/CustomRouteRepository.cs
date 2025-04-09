using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Repositories;

/// <summary>
/// 自定义路由仓储实现
/// </summary>
public class CustomRouteRepository : RepositoryBase<CustomRoute>, ICustomRouteRepository
{
    private readonly ILogger<CustomRouteRepository> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="logger">日志记录器</param>
    public CustomRouteRepository(GodApiDbContext dbContext, ILogger<CustomRouteRepository> logger)
        : base(dbContext)
    {
        _logger = logger;
    }

    /// <summary>
    /// 根据路径获取自定义路由
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由对象</returns>
    public async Task<CustomRoute> GetByPathAsync(string path, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbSet.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            return await query
                .Include(r => r.Parameters)
                .Include(r => r.Filter)
                .Include(r => r.ResponseStrategy)
                .Include(r => r.Category)
                .FirstOrDefaultAsync(r => r.Path == path, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由失败：{Path}", path);
            throw;
        }
    }

    /// <summary>
    /// 获取用户的所有自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    public async Task<List<CustomRoute>> GetByUserIdAsync(Guid userId, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbSet.Where(r => r.UserId == userId);

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            return await query
                .Include(r => r.Parameters)
                .Include(r => r.Filter)
                .Include(r => r.ResponseStrategy)
                .Include(r => r.Category)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取用户路由失败：{UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 获取分类下的所有自定义路由
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    public async Task<List<CustomRoute>> GetByCategoryIdAsync(Guid categoryId, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbSet.Where(r => r.CategoryId == categoryId);

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            return await query
                .Include(r => r.Parameters)
                .Include(r => r.Filter)
                .Include(r => r.ResponseStrategy)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取分类路由失败：{CategoryId}", categoryId);
            throw;
        }
    }

    /// <summary>
    /// 获取指定类型的所有自定义路由
    /// </summary>
    /// <param name="responseType">响应类型</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    public async Task<List<CustomRoute>> GetByResponseTypeAsync(CustomRouteResponseType responseType, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbSet.Where(r => r.ResponseType == responseType);

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            return await query
                .Include(r => r.Parameters)
                .Include(r => r.Filter)
                .Include(r => r.ResponseStrategy)
                .Include(r => r.Category)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取类型路由失败：{ResponseType}", responseType);
            throw;
        }
    }

    /// <summary>
    /// 获取完整的自定义路由（包含所有关联）
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>完整路由对象</returns>
    public async Task<CustomRoute> GetCompleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await DbSet
                .Include(r => r.Parameters)
                .Include(r => r.Filter)
                .Include(r => r.ResponseStrategy)
                .Include(r => r.Category)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取完整路由失败：{Id}", id);
            throw;
        }
    }

    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="excludeId">排除的路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    public async Task<bool> PathExistsAsync(string path, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbSet.Where(r => r.Path == path);

            if (excludeId.HasValue)
            {
                query = query.Where(r => r.Id != excludeId.Value);
            }

            return await query.AnyAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查路径存在失败：{Path}", path);
            throw;
        }
    }

    /// <summary>
    /// 搜索自定义路由
    /// </summary>
    /// <param name="searchTerm">搜索词</param>
    /// <param name="userId">用户ID</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    public async Task<List<CustomRoute>> SearchAsync(
        string searchTerm = null,
        Guid? userId = null,
        CustomRouteResponseType? responseType = null,
        CustomRouteTargetType? targetType = null,
        Guid? categoryId = null,
        bool includeInactive = false,
        int skip = 0,
        int take = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbSet.AsQueryable();

            // 应用过滤条件
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                    r.Name.Contains(searchTerm) ||
                    r.Path.Contains(searchTerm) ||
                    r.Content.Contains(searchTerm));
            }

            if (userId.HasValue)
            {
                query = query.Where(r => r.UserId == userId.Value);
            }

            if (responseType.HasValue)
            {
                query = query.Where(r => r.ResponseType == responseType.Value);
            }

            if (targetType.HasValue)
            {
                query = query.Where(r => r.TargetType == targetType.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(r => r.CategoryId == categoryId.Value);
            }

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            // 应用分页
            return await query
                .Include(r => r.Parameters)
                .Include(r => r.Filter)
                .Include(r => r.ResponseStrategy)
                .Include(r => r.Category)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "搜索路由失败：{SearchTerm}", searchTerm);
            throw;
        }
    }

    /// <summary>
    /// 统计自定义路由数量
    /// </summary>
    /// <param name="searchTerm">搜索词</param>
    /// <param name="userId">用户ID</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由数量</returns>
    public async Task<int> CountAsync(
        string searchTerm = null,
        Guid? userId = null,
        CustomRouteResponseType? responseType = null,
        CustomRouteTargetType? targetType = null,
        Guid? categoryId = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = DbSet.AsQueryable();

            // 应用过滤条件
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(r =>
                    r.Name.Contains(searchTerm) ||
                    r.Path.Contains(searchTerm) ||
                    r.Content.Contains(searchTerm));
            }

            if (userId.HasValue)
            {
                query = query.Where(r => r.UserId == userId.Value);
            }

            if (responseType.HasValue)
            {
                query = query.Where(r => r.ResponseType == responseType.Value);
            }

            if (targetType.HasValue)
            {
                query = query.Where(r => r.TargetType == targetType.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(r => r.CategoryId == categoryId.Value);
            }

            if (!includeInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            return await query.CountAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "统计路由数量失败");
            throw;
        }
    }
}