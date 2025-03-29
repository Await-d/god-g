using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 路由模板仓储实现
/// </summary>
public class RouteTemplateRepository : Repository<RouteTemplate>, IRouteTemplateRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public RouteTemplateRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <inheritdoc/>
    public async Task<RouteTemplate> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("模板名称不能为空", nameof(name));
        }

        return await _dbContext.RouteTemplates
            .Include("_parameters")
            .FirstOrDefaultAsync(t => t.Name == name, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<RouteTemplate>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.RouteTemplates
            .Include("_parameters")
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<RouteTemplate> AddAsync(RouteTemplate template, CancellationToken cancellationToken = default)
    {
        if (template == null)
        {
            throw new ArgumentNullException(nameof(template));
        }

        await _dbContext.RouteTemplates.AddAsync(template, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return template;
    }

    /// <inheritdoc/>
    public async Task<RouteTemplate> UpdateAsync(RouteTemplate template, CancellationToken cancellationToken = default)
    {
        if (template == null)
        {
            throw new ArgumentNullException(nameof(template));
        }

        _dbContext.RouteTemplates.Update(template);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return template;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var template = await _dbContext.RouteTemplates.FindAsync(new object[] { id }, cancellationToken);
        if (template == null)
        {
            return false;
        }

        _dbContext.RouteTemplates.Remove(template);
        var result = await _dbContext.SaveChangesAsync(cancellationToken);
        return result > 0;
    }

    /// <inheritdoc/>
    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("模板名称不能为空", nameof(name));
        }

        IQueryable<RouteTemplate> query = _dbContext.RouteTemplates.Where(t => t.Name == name);

        if (excludeId.HasValue)
        {
            query = query.Where(t => t.Id != excludeId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }
}