using Microsoft.EntityFrameworkCore;
using GodApi.Domain.Models.Security;
using GodApi.Domain.Repositories.Security;
using GodApi.Infrastructure.Data;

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

    #region IpCidrRange 实现

    async Task<IpCidrRange> IRepository<IpCidrRange>.AddAsync(IpCidrRange entity, CancellationToken cancellationToken)
    {
        return await AddCidrRangeAsync(entity, cancellationToken);
    }

    async Task<IpCidrRange> IRepository<IpCidrRange>.UpdateAsync(IpCidrRange entity, CancellationToken cancellationToken)
    {
        return await UpdateCidrRangeAsync(entity, cancellationToken);
    }

    async Task<bool> IRepository<IpCidrRange>.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return await DeleteCidrRangeAsync(id, cancellationToken);
    }

    async Task<IpCidrRange> IRepository<IpCidrRange>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetCidrRangeByIdAsync(id, cancellationToken);
    }

    async Task<List<IpCidrRange>> IRepository<IpCidrRange>.GetAllAsync(CancellationToken cancellationToken)
    {
        return await GetAllCidrRangesAsync(cancellationToken: cancellationToken);
    }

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