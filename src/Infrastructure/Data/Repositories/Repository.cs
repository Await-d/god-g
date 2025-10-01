using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 通用仓储实现
/// </summary>
/// <typeparam name="TEntity">实体类型</typeparam>
public class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
{
    protected readonly GodApiDbContext _dbContext;
    protected readonly DbSet<TEntity> _dbSet;
    
    /// <summary>
    /// 初始化仓储
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public Repository(GodApiDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<TEntity>();
    }

    public IQueryable<TEntity> Query()
    {
        return _dbContext.Set<TEntity>();
    }

    /// <summary>
    /// 获取实体查询接口（异步）
    /// </summary>
    public virtual async Task<IQueryable<TEntity>> GetQueryableAsync(CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(_dbContext.Set<TEntity>());
    }

    /// <summary>
    /// 获取实体
    /// </summary>
    public virtual async Task<TEntity> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
    }
    
    /// <summary>
    /// 获取满足条件的第一个实体
    /// </summary>
    public virtual async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
    }
    
    /// <summary>
    /// 获取所有实体
    /// </summary>
    public virtual async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 获取满足条件的实体列表
    /// </summary>
    public virtual async Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 新增实体
    /// </summary>
    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }
    
    /// <summary>
    /// 新增实体列表
    /// </summary>
    public virtual async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }
    
    /// <summary>
    /// 更新实体
    /// </summary>
    public virtual void Update(TEntity entity)
    {
        _dbContext.Entry(entity).State = EntityState.Modified;
    }
    
    /// <summary>
    /// 更新实体（异步）
    /// </summary>
    public virtual async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        _dbContext.Entry(entity).State = EntityState.Modified;
        await Task.CompletedTask;
    }
    
    /// <summary>
    /// 删除实体
    /// </summary>
    public virtual void Remove(TEntity entity)
    {
        // 如果是软删除实体，则设置IsDeleted为true
        if (entity is ISoftDeleteEntity softDeleteEntity)
        {
            softDeleteEntity.IsDeleted = true;
            Update(entity);
        }
        else
        {
            _dbSet.Remove(entity);
        }
    }
    
    /// <summary>
    /// 删除实体列表
    /// </summary>
    public virtual void RemoveRange(IEnumerable<TEntity> entities)
    {
        foreach (var entity in entities)
        {
            Remove(entity);
        }
    }
    
    /// <summary>
    /// 是否存在满足条件的实体
    /// </summary>
    public virtual async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
    
    /// <summary>
    /// 计算满足条件的实体数量
    /// </summary>
    public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(predicate, cancellationToken);
    }
} 