using Microsoft.EntityFrameworkCore;
using GodApi.Domain.Models.Security;
using GodApi.Domain.Repositories.Security;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// IP访问控制仓储实现
/// </summary>
public class IpAccessControlRepository : IIpAccessControlRepository
{
    private readonly GodApiDbContext _context;

    public IpAccessControlRepository(GodApiDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    #region IpAccessControl 实现

    public async Task<IpAccessControl> AddAsync(IpAccessControl entity, CancellationToken cancellationToken = default)
    {
        _context.Set<IpAccessControl>().Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<IpAccessControl> UpdateAsync(IpAccessControl entity, CancellationToken cancellationToken = default)
    {
        _context.Set<IpAccessControl>().Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity == null)
            return false;

        _context.Set<IpAccessControl>().Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IpAccessControl> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<IpAccessControl>()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<IpAccessControl>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<IpAccessControl>()
            .ToListAsync(cancellationToken);
    }

    public async Task<IpAccessControl> GetByIpAddressAsync(
        string ipAddress, 
        IpAccessControlType? controlType = null, 
        bool onlyValid = true, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<IpAccessControl>()
            .Where(x => x.IpAddress == ipAddress);

        if (controlType.HasValue)
        {
            query = query.Where(x => x.ControlType == controlType.Value);
        }

        if (onlyValid)
        {
            query = query.Where(x => x.IsEnabled && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow));
        }

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<IpAccessControl>> GetAllIpControlsAsync(
        IpAccessControlType? controlType = null, 
        bool onlyValid = true, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<IpAccessControl>().AsQueryable();

        if (controlType.HasValue)
        {
            query = query.Where(x => x.ControlType == controlType.Value);
        }

        if (onlyValid)
        {
            query = query.Where(x => x.IsEnabled && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<bool> IsIpWhitelistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        return await _context.Set<IpAccessControl>()
            .AnyAsync(x => x.IpAddress == ipAddress 
                        && x.ControlType == IpAccessControlType.Whitelist 
                        && x.IsEnabled 
                        && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow), 
                      cancellationToken);
    }

    public async Task<bool> IsIpBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        return await _context.Set<IpAccessControl>()
            .AnyAsync(x => x.IpAddress == ipAddress 
                        && x.ControlType == IpAccessControlType.Blacklist 
                        && x.IsEnabled 
                        && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow), 
                      cancellationToken);
    }

    #endregion

    #region IRepository<IpAccessControl> 实现

    IQueryable<IpAccessControl> IRepository<IpAccessControl>.Query() => _context.Set<IpAccessControl>();

    async Task<IpAccessControl> IRepository<IpAccessControl>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await GetByIdAsync(id, cancellationToken);

    async Task<IpAccessControl> IRepository<IpAccessControl>.FirstOrDefaultAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpAccessControl>().FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<IpAccessControl>> IRepository<IpAccessControl>.GetAllAsync(CancellationToken cancellationToken)
        => await _context.Set<IpAccessControl>().ToListAsync(cancellationToken);

    async Task<List<IpAccessControl>> IRepository<IpAccessControl>.FindAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpAccessControl>().Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<IpAccessControl>.AddAsync(IpAccessControl entity, CancellationToken cancellationToken)
    {
        await _context.Set<IpAccessControl>().AddAsync(entity, cancellationToken);
    }

    async Task IRepository<IpAccessControl>.AddRangeAsync(IEnumerable<IpAccessControl> entities, CancellationToken cancellationToken)
        => await _context.Set<IpAccessControl>().AddRangeAsync(entities, cancellationToken);

    void IRepository<IpAccessControl>.Update(IpAccessControl entity)
        => _context.Set<IpAccessControl>().Update(entity);

    void IRepository<IpAccessControl>.Remove(IpAccessControl entity)
        => _context.Set<IpAccessControl>().Remove(entity);

    void IRepository<IpAccessControl>.RemoveRange(IEnumerable<IpAccessControl> entities)
        => _context.Set<IpAccessControl>().RemoveRange(entities);

    async Task<bool> IRepository<IpAccessControl>.ExistsAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpAccessControl>().AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<IpAccessControl>.CountAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpAccessControl>().CountAsync(predicate, cancellationToken);

    #endregion

    #region IRepository<IpCidrRange> 实现

    IQueryable<IpCidrRange> IRepository<IpCidrRange>.Query() => _context.Set<IpCidrRange>();

    async Task<IpCidrRange> IRepository<IpCidrRange>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await GetCidrRangeByIdAsync(id, cancellationToken);

    async Task<IpCidrRange> IRepository<IpCidrRange>.FirstOrDefaultAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpCidrRange>().FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<IpCidrRange>> IRepository<IpCidrRange>.GetAllAsync(CancellationToken cancellationToken)
        => await _context.Set<IpCidrRange>().ToListAsync(cancellationToken);

    async Task<List<IpCidrRange>> IRepository<IpCidrRange>.FindAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpCidrRange>().Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<IpCidrRange>.AddAsync(IpCidrRange entity, CancellationToken cancellationToken)
    {
        await _context.Set<IpCidrRange>().AddAsync(entity, cancellationToken);
    }

    async Task IRepository<IpCidrRange>.AddRangeAsync(IEnumerable<IpCidrRange> entities, CancellationToken cancellationToken)
        => await _context.Set<IpCidrRange>().AddRangeAsync(entities, cancellationToken);

    void IRepository<IpCidrRange>.Update(IpCidrRange entity)
        => _context.Set<IpCidrRange>().Update(entity);

    void IRepository<IpCidrRange>.Remove(IpCidrRange entity)
        => _context.Set<IpCidrRange>().Remove(entity);

    void IRepository<IpCidrRange>.RemoveRange(IEnumerable<IpCidrRange> entities)
        => _context.Set<IpCidrRange>().RemoveRange(entities);

    async Task<bool> IRepository<IpCidrRange>.ExistsAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpCidrRange>().AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<IpCidrRange>.CountAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await _context.Set<IpCidrRange>().CountAsync(predicate, cancellationToken);

    public async Task<IpCidrRange> AddCidrRangeAsync(IpCidrRange entity, CancellationToken cancellationToken = default)
    {
        _context.Set<IpCidrRange>().Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<IpCidrRange> UpdateCidrRangeAsync(IpCidrRange entity, CancellationToken cancellationToken = default)
    {
        _context.Set<IpCidrRange>().Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> DeleteCidrRangeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetCidrRangeByIdAsync(id, cancellationToken);
        if (entity == null)
            return false;

        _context.Set<IpCidrRange>().Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IpCidrRange> GetCidrRangeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<IpCidrRange>()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<IpCidrRange>> GetAllCidrRangesAsync(
        IpAccessControlType? controlType = null, 
        bool onlyValid = true, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Set<IpCidrRange>().AsQueryable();

        if (controlType.HasValue)
        {
            query = query.Where(x => x.ControlType == controlType.Value);
        }

        if (onlyValid)
        {
            query = query.Where(x => x.IsEnabled && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow));
        }

        return await query.ToListAsync(cancellationToken);
    }

    #endregion

    #region 系统维护

    public async Task<int> CleanExpiredRecordsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        
        // 清理过期的IP访问控制记录
        var expiredIpControls = await _context.Set<IpAccessControl>()
            .Where(x => x.ExpiresAt.HasValue && x.ExpiresAt.Value <= now)
            .ToListAsync(cancellationToken);

        // 清理过期的CIDR范围记录
        var expiredCidrRanges = await _context.Set<IpCidrRange>()
            .Where(x => x.ExpiresAt.HasValue && x.ExpiresAt.Value <= now)
            .ToListAsync(cancellationToken);

        var totalCount = expiredIpControls.Count + expiredCidrRanges.Count;

        if (totalCount > 0)
        {
            _context.Set<IpAccessControl>().RemoveRange(expiredIpControls);
            _context.Set<IpCidrRange>().RemoveRange(expiredCidrRanges);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return totalCount;
    }

    #endregion
}