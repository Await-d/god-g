using Microsoft.EntityFrameworkCore;
using GodApi.Domain.Models.Security;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Repositories.Security;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Cache;
using GodApi.Infrastructure.Data;
using GodApi.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// IP访问控制仓储实现 - 支持CIDR网段匹配和高性能缓存
/// </summary>
public class IpAccessControlRepository : RepositoryBase<IpAccessControl>, IIpAccessControlRepository
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<IpAccessControlRepository> _logger;
    
    private const string IpControlsCacheKey = "IpAccessControls:All";
    private const string CidrRangesCacheKey = "IpCidrRanges:All";
    private const string IpWhitelistCacheKey = "IpAccessControl:Whitelist";
    private const string IpBlacklistCacheKey = "IpAccessControl:Blacklist";
    private static readonly TimeSpan DefaultCacheExpiration = TimeSpan.FromMinutes(10);

    /// <summary>
    /// 构造函数 - 集成RepositoryBase和缓存服务
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <param name="cacheService">缓存服务</param>
    /// <param name="logger">日志记录器</param>
    public IpAccessControlRepository(
        GodApiDbContext context,
        ICacheService cacheService,
        ILogger<IpAccessControlRepository> logger) 
        : base(context)
    {
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region IpAccessControl 实现

    /// <summary>
    /// 添加IP访问控制记录 - 增强缓存一致性
    /// </summary>
    public async Task<IpAccessControl> AddAsync(IpAccessControl entity, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("添加IP访问控制记录 IP: {IpAddress}, Type: {ControlType}", 
                entity.IpAddress, entity.ControlType);
            
            await DbSet.AddAsync(entity, cancellationToken);
            await DbContext.SaveChangesAsync(cancellationToken);

            // 清除相关缓存
            await InvalidateIpAccessControlCaches(cancellationToken);
            
            _logger.LogInformation("成功添加IP访问控制记录 IP: {IpAddress}, Type: {ControlType}, ID: {Id}",
                entity.IpAddress, entity.ControlType, entity.Id);
                
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加IP访问控制记录失败 IP: {IpAddress}", entity.IpAddress);
            throw;
        }
    }

    /// <summary>
    /// 更新IP访问控制记录 - 确保缓存一致性
    /// </summary>
    public async Task UpdateAsync(IpAccessControl entity, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("更新IP访问控制记录 IP: {IpAddress}, ID: {Id}", 
                entity.IpAddress, entity.Id);
            
            DbContext.Entry(entity).State = EntityState.Modified;
            await DbContext.SaveChangesAsync(cancellationToken);

            // 清除相关缓存
            await InvalidateIpAccessControlCaches(cancellationToken);
            
            _logger.LogInformation("成功更新IP访问控制记录 IP: {IpAddress}, ID: {Id}", 
                entity.IpAddress, entity.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新IP访问控制记录失败 IP: {IpAddress}, ID: {Id}", 
                entity.IpAddress, entity.Id);
            throw;
        }
    }

    /// <summary>
    /// 删除IP访问控制记录 - 确保缓存一致性
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("删除IP访问控制记录 ID: {Id}", id);
            
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity == null)
            {
                _logger.LogWarning("要删除的IP访问控制记录不存在 ID: {Id}", id);
                return false;
            }

            DbSet.Remove(entity);
            var affected = await DbContext.SaveChangesAsync(cancellationToken);

            if (affected > 0)
            {
                // 清除相关缓存
                await InvalidateIpAccessControlCaches(cancellationToken);
                _logger.LogInformation("成功删除IP访问控制记录 IP: {IpAddress}, ID: {Id}", 
                    entity.IpAddress, id);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除IP访问控制记录失败 ID: {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// 根据ID获取IP访问控制记录 - 优化查询性能
    /// </summary>
    public async Task<IpAccessControl> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取IP访问控制记录 ID: {Id}", id);
            
            return await DbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取IP访问控制记录失败 ID: {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// 获取所有IP访问控制记录 - 缓存优化
    /// </summary>
    public async Task<List<IpAccessControl>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取所有IP访问控制记录");
            
            return await DbSet
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有IP访问控制记录失败");
            throw;
        }
    }

    /// <summary>
    /// 根据IP地址获取访问控制记录 - 支持CIDR网段匹配
    /// </summary>
    public async Task<IpAccessControl> GetByIpAddressAsync(
        string ipAddress, 
        IpAccessControlType? controlType = null, 
        bool onlyValid = true, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("根据IP地址获取访问控制记录 IP: {IpAddress}, Type: {ControlType}", 
                ipAddress, controlType);

            // 首先检查精确IP匹配
            var query = DbSet.AsNoTracking()
                .Where(x => x.IpAddress == ipAddress);

            if (controlType.HasValue)
            {
                query = query.Where(x => x.ControlType == controlType.Value);
            }

            if (onlyValid)
            {
                query = query.Where(x => x.IsEnabled && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow));
            }

            var exactMatch = await query.FirstOrDefaultAsync(cancellationToken);
            if (exactMatch != null)
            {
                _logger.LogDebug("找到精确IP匹配记录 IP: {IpAddress}", ipAddress);
                return exactMatch;
            }

            // 如果没有精确匹配，检查CIDR网段匹配
            var cidrMatch = await CheckCidrRangeMatchAsync(ipAddress, controlType, onlyValid, cancellationToken);
            if (cidrMatch != null)
            {
                _logger.LogDebug("找到CIDR网段匹配记录 IP: {IpAddress}, CIDR: {CidrNotation}", 
                    ipAddress, cidrMatch.CidrNotation);
                
                // 将CIDR匹配转换为IpAccessControl格式返回
                var accessControl = new IpAccessControl(
                    ipAddress,
                    cidrMatch.ControlType,
                    $"CIDR范围匹配: {cidrMatch.CidrNotation}",
                    cidrMatch.ExpiresAt);
                
                // 通过反射设置ID以保持一致性
                typeof(Entity).GetProperty("Id")?.SetValue(accessControl, cidrMatch.Id);
                
                return accessControl;
            }

            _logger.LogDebug("未找到IP访问控制记录 IP: {IpAddress}", ipAddress);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "根据IP地址获取访问控制记录失败 IP: {IpAddress}", ipAddress);
            throw;
        }
    }

    /// <summary>
    /// 获取所有IP访问控制记录 - 支持缓存和过滤
    /// </summary>
    public async Task<List<IpAccessControl>> GetAllIpControlsAsync(
        IpAccessControlType? controlType = null, 
        bool onlyValid = true, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取所有IP访问控制记录 Type: {ControlType}, OnlyValid: {OnlyValid}", 
                controlType, onlyValid);

            // 尝试从缓存获取
            var cacheKey = $"{IpControlsCacheKey}:{controlType}:{onlyValid}";
            var cachedControls = await _cacheService.GetAsync<List<IpAccessControl>>(cacheKey, cancellationToken);
            if (cachedControls != null)
            {
                _logger.LogDebug("从缓存获取到 {Count} 条IP访问控制记录", cachedControls.Count);
                return cachedControls;
            }

            var query = DbSet.AsNoTracking();

            if (controlType.HasValue)
            {
                query = query.Where(x => x.ControlType == controlType.Value);
            }

            if (onlyValid)
            {
                query = query.Where(x => x.IsEnabled && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow));
            }

            var controls = await query.ToListAsync(cancellationToken);

            // 缓存结果
            await _cacheService.SetAsync(cacheKey, controls, DefaultCacheExpiration, cancellationToken);
            
            _logger.LogDebug("从数据库获取到 {Count} 条IP访问控制记录", controls.Count);
            return controls;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有IP访问控制记录失败");
            throw;
        }
    }

    /// <summary>
    /// 检查IP地址是否在白名单中 - 支持CIDR网段匹配
    /// </summary>
    public async Task<bool> IsIpWhitelistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("检查IP是否在白名单中 IP: {IpAddress}", ipAddress);

            // 首先检查精确匹配
            var exactMatch = await DbSet
                .AsNoTracking()
                .AnyAsync(x => x.IpAddress == ipAddress 
                            && x.ControlType == IpAccessControlType.Whitelist 
                            && x.IsEnabled 
                            && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow), 
                          cancellationToken);

            if (exactMatch)
            {
                _logger.LogDebug("IP在白名单中 (精确匹配) IP: {IpAddress}", ipAddress);
                return true;
            }

            // 检查CIDR网段匹配
            var cidrMatch = await CheckCidrRangeMatchAsync(ipAddress, IpAccessControlType.Whitelist, true, cancellationToken);
            if (cidrMatch != null)
            {
                _logger.LogDebug("IP在白名单中 (CIDR匹配) IP: {IpAddress}, CIDR: {CidrNotation}", 
                    ipAddress, cidrMatch.CidrNotation);
                return true;
            }

            _logger.LogDebug("IP不在白名单中 IP: {IpAddress}", ipAddress);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查IP白名单状态失败 IP: {IpAddress}", ipAddress);
            return false; // 安全起见，出错时返回false
        }
    }

    /// <summary>
    /// 检查IP地址是否在黑名单中 - 支持CIDR网段匹配
    /// </summary>
    public async Task<bool> IsIpBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("检查IP是否在黑名单中 IP: {IpAddress}", ipAddress);

            // 首先检查精确匹配
            var exactMatch = await DbSet
                .AsNoTracking()
                .AnyAsync(x => x.IpAddress == ipAddress 
                            && x.ControlType == IpAccessControlType.Blacklist 
                            && x.IsEnabled 
                            && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow), 
                          cancellationToken);

            if (exactMatch)
            {
                _logger.LogWarning("IP在黑名单中 (精确匹配) IP: {IpAddress}", ipAddress);
                return true;
            }

            // 检查CIDR网段匹配
            var cidrMatch = await CheckCidrRangeMatchAsync(ipAddress, IpAccessControlType.Blacklist, true, cancellationToken);
            if (cidrMatch != null)
            {
                _logger.LogWarning("IP在黑名单中 (CIDR匹配) IP: {IpAddress}, CIDR: {CidrNotation}", 
                    ipAddress, cidrMatch.CidrNotation);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查IP黑名单状态失败 IP: {IpAddress}", ipAddress);
            return false; // 安全起见，出错时返回false
        }
    }

    #endregion

    #region CIDR网段匹配功能

    /// <summary>
    /// 检查IP地址是否匹配CIDR网段
    /// </summary>
    private async Task<IpCidrRange> CheckCidrRangeMatchAsync(
        string ipAddress,
        IpAccessControlType? controlType = null,
        bool onlyValid = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取所有CIDR范围
            var query = DbContext.Set<IpCidrRange>().AsNoTracking();

            if (controlType.HasValue)
            {
                query = query.Where(x => x.ControlType == controlType.Value);
            }

            if (onlyValid)
            {
                query = query.Where(x => x.IsEnabled && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow));
            }

            var cidrRanges = await query.ToListAsync(cancellationToken);

            // 解析目标IP地址
            if (!IPAddress.TryParse(ipAddress, out var targetIp))
            {
                _logger.LogWarning("无效的IP地址格式 IP: {IpAddress}", ipAddress);
                return null;
            }

            // 检查每个CIDR范围
            foreach (var cidrRange in cidrRanges)
            {
                if (IsIpInCidrRange(targetIp, cidrRange.CidrNotation))
                {
                    return cidrRange;
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查CIDR网段匹配失败 IP: {IpAddress}", ipAddress);
            return null;
        }
    }

    /// <summary>
    /// 检查IP地址是否在CIDR网段范围内
    /// </summary>
    private bool IsIpInCidrRange(IPAddress targetIp, string cidrNotation)
    {
        try
        {
            if (string.IsNullOrEmpty(cidrNotation) || !cidrNotation.Contains('/'))
            {
                return false;
            }

            var parts = cidrNotation.Split('/');
            if (parts.Length != 2)
            {
                return false;
            }

            if (!IPAddress.TryParse(parts[0], out var networkIp) || !int.TryParse(parts[1], out var prefixLength))
            {
                return false;
            }

            // 确保IP地址版本一致
            if (targetIp.AddressFamily != networkIp.AddressFamily)
            {
                return false;
            }

            // IPv4处理
            if (targetIp.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return IsIpV4InCidrRange(targetIp, networkIp, prefixLength);
            }

            // IPv6处理
            if (targetIp.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
            {
                return IsIpV6InCidrRange(targetIp, networkIp, prefixLength);
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "CIDR网段匹配计算失败 IP: {TargetIp}, CIDR: {CidrNotation}", 
                targetIp, cidrNotation);
            return false;
        }
    }

    /// <summary>
    /// 检查IPv4地址是否在CIDR范围内
    /// </summary>
    private bool IsIpV4InCidrRange(IPAddress targetIp, IPAddress networkIp, int prefixLength)
    {
        if (prefixLength < 0 || prefixLength > 32)
        {
            return false;
        }

        var targetBytes = targetIp.GetAddressBytes();
        var networkBytes = networkIp.GetAddressBytes();

        // 创建子网掩码
        uint mask = prefixLength == 0 ? 0 : ~((uint)0xFFFFFFFF >> prefixLength);
        
        // 转换为uint进行比较
        var targetInt = BitConverter.ToUInt32(targetBytes.Reverse().ToArray(), 0);
        var networkInt = BitConverter.ToUInt32(networkBytes.Reverse().ToArray(), 0);

        return (targetInt & mask) == (networkInt & mask);
    }

    /// <summary>
    /// 检查IPv6地址是否在CIDR范围内
    /// </summary>
    private bool IsIpV6InCidrRange(IPAddress targetIp, IPAddress networkIp, int prefixLength)
    {
        if (prefixLength < 0 || prefixLength > 128)
        {
            return false;
        }

        var targetBytes = targetIp.GetAddressBytes();
        var networkBytes = networkIp.GetAddressBytes();

        int bytesToCheck = prefixLength / 8;
        int bitsInLastByte = prefixLength % 8;

        // 检查完整的字节
        for (int i = 0; i < bytesToCheck; i++)
        {
            if (targetBytes[i] != networkBytes[i])
            {
                return false;
            }
        }

        // 检查最后一个部分字节
        if (bitsInLastByte > 0 && bytesToCheck < 16)
        {
            byte mask = (byte)(0xFF << (8 - bitsInLastByte));
            if ((targetBytes[bytesToCheck] & mask) != (networkBytes[bytesToCheck] & mask))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 清除IP访问控制相关缓存
    /// </summary>
    private async Task InvalidateIpAccessControlCaches(CancellationToken cancellationToken)
    {
        try
        {
            var cacheKeys = new[]
            {
                IpControlsCacheKey,
                CidrRangesCacheKey,
                IpWhitelistCacheKey,
                IpBlacklistCacheKey,
                $"{IpControlsCacheKey}:{IpAccessControlType.Whitelist}:True",
                $"{IpControlsCacheKey}:{IpAccessControlType.Blacklist}:True",
                $"{IpControlsCacheKey}:{IpAccessControlType.Whitelist}:False",
                $"{IpControlsCacheKey}:{IpAccessControlType.Blacklist}:False"
            };

            foreach (var key in cacheKeys)
            {
                await _cacheService.RemoveAsync(key, cancellationToken);
            }

            _logger.LogDebug("已清除IP访问控制相关缓存");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "清除IP访问控制缓存失败");
        }
    }

    #endregion

    #region IRepository<IpAccessControl> 实现

    IQueryable<IpAccessControl> IRepository<IpAccessControl>.Query() => DbContext.Set<IpAccessControl>();

    async Task<IpAccessControl> IRepository<IpAccessControl>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await GetByIdAsync(id, cancellationToken);

    async Task<IpAccessControl> IRepository<IpAccessControl>.FirstOrDefaultAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpAccessControl>().FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<IpAccessControl>> IRepository<IpAccessControl>.GetAllAsync(CancellationToken cancellationToken)
        => await DbContext.Set<IpAccessControl>().ToListAsync(cancellationToken);

    async Task<List<IpAccessControl>> IRepository<IpAccessControl>.FindAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpAccessControl>().Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<IpAccessControl>.AddAsync(IpAccessControl entity, CancellationToken cancellationToken)
    {
        await DbContext.Set<IpAccessControl>().AddAsync(entity, cancellationToken);
    }

    async Task IRepository<IpAccessControl>.AddRangeAsync(IEnumerable<IpAccessControl> entities, CancellationToken cancellationToken)
        => await DbContext.Set<IpAccessControl>().AddRangeAsync(entities, cancellationToken);

    void IRepository<IpAccessControl>.Update(IpAccessControl entity)
        => DbContext.Set<IpAccessControl>().Update(entity);

    void IRepository<IpAccessControl>.Remove(IpAccessControl entity)
        => DbContext.Set<IpAccessControl>().Remove(entity);

    void IRepository<IpAccessControl>.RemoveRange(IEnumerable<IpAccessControl> entities)
        => DbContext.Set<IpAccessControl>().RemoveRange(entities);

    async Task<bool> IRepository<IpAccessControl>.ExistsAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpAccessControl>().AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<IpAccessControl>.CountAsync(Expression<Func<IpAccessControl, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpAccessControl>().CountAsync(predicate, cancellationToken);

    async Task<IQueryable<IpAccessControl>> IRepository<IpAccessControl>.GetQueryableAsync(CancellationToken cancellationToken)
        => await Task.FromResult(DbContext.Set<IpAccessControl>().AsQueryable());

    async Task IRepository<IpAccessControl>.UpdateAsync(IpAccessControl entity, CancellationToken cancellationToken)
    {
        DbContext.Entry(entity).State = EntityState.Modified;
        await DbContext.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region IRepository<IpCidrRange> 实现

    IQueryable<IpCidrRange> IRepository<IpCidrRange>.Query() => DbContext.Set<IpCidrRange>();

    async Task<IpCidrRange> IRepository<IpCidrRange>.GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await GetCidrRangeByIdAsync(id, cancellationToken);

    async Task<IpCidrRange> IRepository<IpCidrRange>.FirstOrDefaultAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpCidrRange>().FirstOrDefaultAsync(predicate, cancellationToken);

    async Task<List<IpCidrRange>> IRepository<IpCidrRange>.GetAllAsync(CancellationToken cancellationToken)
        => await DbContext.Set<IpCidrRange>().ToListAsync(cancellationToken);

    async Task<List<IpCidrRange>> IRepository<IpCidrRange>.FindAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpCidrRange>().Where(predicate).ToListAsync(cancellationToken);

    async Task IRepository<IpCidrRange>.AddAsync(IpCidrRange entity, CancellationToken cancellationToken)
    {
        await DbContext.Set<IpCidrRange>().AddAsync(entity, cancellationToken);
    }

    async Task IRepository<IpCidrRange>.AddRangeAsync(IEnumerable<IpCidrRange> entities, CancellationToken cancellationToken)
        => await DbContext.Set<IpCidrRange>().AddRangeAsync(entities, cancellationToken);

    void IRepository<IpCidrRange>.Update(IpCidrRange entity)
        => DbContext.Set<IpCidrRange>().Update(entity);

    void IRepository<IpCidrRange>.Remove(IpCidrRange entity)
        => DbContext.Set<IpCidrRange>().Remove(entity);

    void IRepository<IpCidrRange>.RemoveRange(IEnumerable<IpCidrRange> entities)
        => DbContext.Set<IpCidrRange>().RemoveRange(entities);

    async Task<bool> IRepository<IpCidrRange>.ExistsAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpCidrRange>().AnyAsync(predicate, cancellationToken);

    async Task<int> IRepository<IpCidrRange>.CountAsync(Expression<Func<IpCidrRange, bool>> predicate, CancellationToken cancellationToken)
        => await DbContext.Set<IpCidrRange>().CountAsync(predicate, cancellationToken);

    async Task<IQueryable<IpCidrRange>> IRepository<IpCidrRange>.GetQueryableAsync(CancellationToken cancellationToken)
        => await Task.FromResult(DbContext.Set<IpCidrRange>().AsQueryable());

    async Task IRepository<IpCidrRange>.UpdateAsync(IpCidrRange entity, CancellationToken cancellationToken)
    {
        DbContext.Entry(entity).State = EntityState.Modified;
        await DbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 添加IP CIDR范围访问控制记录 - 增强缓存一致性
    /// </summary>
    public async Task<IpCidrRange> AddCidrRangeAsync(IpCidrRange entity, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("添加IP CIDR范围记录 CIDR: {CidrNotation}, Type: {ControlType}", 
                entity.CidrNotation, entity.ControlType);
            
            // 验证CIDR格式
            if (!IsValidCidrNotation(entity.CidrNotation))
            {
                throw new ArgumentException($"无效的CIDR格式: {entity.CidrNotation}");
            }
            
            DbContext.Set<IpCidrRange>().Add(entity);
            await DbContext.SaveChangesAsync(cancellationToken);

            // 清除相关缓存
            await InvalidateIpAccessControlCaches(cancellationToken);
            
            _logger.LogInformation("成功添加IP CIDR范围记录 CIDR: {CidrNotation}, Type: {ControlType}, ID: {Id}",
                entity.CidrNotation, entity.ControlType, entity.Id);
                
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加IP CIDR范围记录失败 CIDR: {CidrNotation}", entity.CidrNotation);
            throw;
        }
    }

    /// <summary>
    /// 更新IP CIDR范围访问控制记录 - 确保缓存一致性
    /// </summary>
    public async Task<IpCidrRange> UpdateCidrRangeAsync(IpCidrRange entity, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("更新IP CIDR范围记录 CIDR: {CidrNotation}, ID: {Id}", 
                entity.CidrNotation, entity.Id);
            
            // 验证CIDR格式
            if (!IsValidCidrNotation(entity.CidrNotation))
            {
                throw new ArgumentException($"无效的CIDR格式: {entity.CidrNotation}");
            }
            
            DbContext.Entry(entity).State = EntityState.Modified;
            await DbContext.SaveChangesAsync(cancellationToken);

            // 清除相关缓存
            await InvalidateIpAccessControlCaches(cancellationToken);
            
            _logger.LogInformation("成功更新IP CIDR范围记录 CIDR: {CidrNotation}, ID: {Id}", 
                entity.CidrNotation, entity.Id);
                
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新IP CIDR范围记录失败 CIDR: {CidrNotation}, ID: {Id}", 
                entity.CidrNotation, entity.Id);
            throw;
        }
    }

    /// <summary>
    /// 删除IP CIDR范围访问控制记录 - 确保缓存一致性
    /// </summary>
    public async Task<bool> DeleteCidrRangeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("删除IP CIDR范围记录 ID: {Id}", id);
            
            var entity = await GetCidrRangeByIdAsync(id, cancellationToken);
            if (entity == null)
            {
                _logger.LogWarning("要删除的IP CIDR范围记录不存在 ID: {Id}", id);
                return false;
            }

            DbContext.Set<IpCidrRange>().Remove(entity);
            var affected = await DbContext.SaveChangesAsync(cancellationToken);

            if (affected > 0)
            {
                // 清除相关缓存
                await InvalidateIpAccessControlCaches(cancellationToken);
                _logger.LogInformation("成功删除IP CIDR范围记录 CIDR: {CidrNotation}, ID: {Id}", 
                    entity.CidrNotation, id);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除IP CIDR范围记录失败 ID: {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// 根据ID获取IP CIDR范围记录 - 优化查询性能
    /// </summary>
    public async Task<IpCidrRange> GetCidrRangeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取IP CIDR范围记录 ID: {Id}", id);
            
            return await DbContext.Set<IpCidrRange>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取IP CIDR范围记录失败 ID: {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// 获取所有IP CIDR范围记录 - 支持缓存和过滤
    /// </summary>
    public async Task<List<IpCidrRange>> GetAllCidrRangesAsync(
        IpAccessControlType? controlType = null, 
        bool onlyValid = true, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取所有IP CIDR范围记录 Type: {ControlType}, OnlyValid: {OnlyValid}", 
                controlType, onlyValid);

            // 尝试从缓存获取
            var cacheKey = $"{CidrRangesCacheKey}:{controlType}:{onlyValid}";
            var cachedRanges = await _cacheService.GetAsync<List<IpCidrRange>>(cacheKey, cancellationToken);
            if (cachedRanges != null)
            {
                _logger.LogDebug("从缓存获取到 {Count} 条IP CIDR范围记录", cachedRanges.Count);
                return cachedRanges;
            }

            var query = DbContext.Set<IpCidrRange>().AsNoTracking();

            if (controlType.HasValue)
            {
                query = query.Where(x => x.ControlType == controlType.Value);
            }

            if (onlyValid)
            {
                query = query.Where(x => x.IsEnabled && (x.ExpiresAt == null || x.ExpiresAt > DateTime.UtcNow));
            }

            var ranges = await query.ToListAsync(cancellationToken);

            // 缓存结果
            await _cacheService.SetAsync(cacheKey, ranges, DefaultCacheExpiration, cancellationToken);
            
            _logger.LogDebug("从数据库获取到 {Count} 条IP CIDR范围记录", ranges.Count);
            return ranges;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有IP CIDR范围记录失败");
            throw;
        }
    }

    /// <summary>
    /// 验证CIDR格式是否正确
    /// </summary>
    private bool IsValidCidrNotation(string cidrNotation)
    {
        try
        {
            if (string.IsNullOrEmpty(cidrNotation) || !cidrNotation.Contains('/'))
            {
                return false;
            }

            var parts = cidrNotation.Split('/');
            if (parts.Length != 2)
            {
                return false;
            }

            if (!IPAddress.TryParse(parts[0], out var ip) || !int.TryParse(parts[1], out var prefixLength))
            {
                return false;
            }

            // 验证前缀长度范围
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return prefixLength >= 0 && prefixLength <= 32;
            }
            else if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
            {
                return prefixLength >= 0 && prefixLength <= 128;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    #endregion

    #region 系统维护

    /// <summary>
    /// 清理过期的IP访问控制记录 - 优化批量清理性能
    /// </summary>
    public async Task<int> CleanExpiredRecordsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var now = DateTime.UtcNow;
            _logger.LogDebug("开始清理过期的IP访问控制记录，截止时间: {CutoffTime}", now);
            
            // 清理过期的IP访问控制记录
            var expiredIpControls = await DbContext.Set<IpAccessControl>()
                .Where(x => x.ExpiresAt.HasValue && x.ExpiresAt.Value <= now)
                .ToListAsync(cancellationToken);

            // 清理过期的CIDR范围记录
            var expiredCidrRanges = await DbContext.Set<IpCidrRange>()
                .Where(x => x.ExpiresAt.HasValue && x.ExpiresAt.Value <= now)
                .ToListAsync(cancellationToken);

            var totalCount = expiredIpControls.Count + expiredCidrRanges.Count;

            if (totalCount > 0)
            {
                _logger.LogInformation("发现 {Count} 条过期记录需要清理 (IP控制: {IpCount}, CIDR范围: {CidrCount})", 
                    totalCount, expiredIpControls.Count, expiredCidrRanges.Count);

                DbContext.Set<IpAccessControl>().RemoveRange(expiredIpControls);
                DbContext.Set<IpCidrRange>().RemoveRange(expiredCidrRanges);
                await DbContext.SaveChangesAsync(cancellationToken);

                // 清除相关缓存
                await InvalidateIpAccessControlCaches(cancellationToken);

                _logger.LogInformation("成功清理 {Count} 条过期的IP访问控制记录", totalCount);
            }
            else
            {
                _logger.LogDebug("未发现过期的IP访问控制记录");
            }

            return totalCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期IP访问控制记录失败");
            throw;
        }
    }

    #endregion
}