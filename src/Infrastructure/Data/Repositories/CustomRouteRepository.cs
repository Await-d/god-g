using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 自定义路由仓储实现
/// </summary>
public class CustomRouteRepository : Repository<CustomRoute>, ICustomRouteRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public CustomRouteRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <summary>
    /// 添加自定义路由
    /// </summary>
    /// <param name="route">自定义路由实体</param>
    /// <returns>添加后的实体</returns>
    public async Task<CustomRoute> AddAsync(CustomRoute route)
    {
        await _dbSet.AddAsync(route);
        await _dbContext.SaveChangesAsync();
        return route;
    }

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    /// <param name="route">自定义路由实体</param>
    /// <returns>更新后的实体</returns>
    public async Task<CustomRoute> UpdateAsync(CustomRoute route)
    {
        _dbContext.Entry(route).State = EntityState.Modified;
        await _dbContext.SaveChangesAsync();
        return route;
    }

    /// <summary>
    /// 获取自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <returns>自定义路由实体</returns>
    public async Task<CustomRoute> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Include(r => r.Parameters)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <summary>
    /// 获取用户的所有自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的所有自定义路由</returns>
    public async Task<IEnumerable<CustomRoute>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(r => r.Parameters)
            .Where(r => r.UserId == userId)
            .ToListAsync();
    }

    /// <summary>
    /// 根据路径获取用户的自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="path">路由路径</param>
    /// <returns>自定义路由实体</returns>
    public async Task<CustomRoute> GetByPathAsync(Guid userId, string path)
    {
        return await _dbSet
            .Include(r => r.Parameters)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.Path == path);
    }

    /// <summary>
    /// 获取用户的路由数量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的路由数量</returns>
    public async Task<int> GetCountByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Where(r => r.UserId == userId)
            .CountAsync();
    }

    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="path">路由路径</param>
    /// <returns>路径是否已存在</returns>
    public async Task<bool> PathExistsAsync(Guid userId, string path)
    {
        return await _dbSet
            .AnyAsync(r => r.UserId == userId && r.Path == path);
    }

    /// <summary>
    /// 获取所有活跃的自定义路由
    /// </summary>
    /// <returns>所有活跃的自定义路由</returns>
    public async Task<IEnumerable<CustomRoute>> GetAllActiveAsync()
    {
        return await _dbSet
            .Include(r => r.Parameters)
            .Where(r => r.IsActive && r.ReviewStatus == RouteReviewStatus.Approved)
            .ToListAsync();
    }

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <returns>操作是否成功</returns>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var route = await _dbSet.FindAsync(id);
        if (route == null)
        {
            return false;
        }

        _dbSet.Remove(route);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}