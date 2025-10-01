using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Security;
using GodApi.Domain.Repositories.Security;

namespace GodApi.Domain.Services.Security;

/// <summary>
/// IP访问控制服务实现
/// </summary>
public class IpAccessControlService : IIpAccessControlService
{
    private readonly IIpAccessControlRepository _ipAccessControlRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="ipAccessControlRepository">IP访问控制仓储</param>
    public IpAccessControlService(IIpAccessControlRepository ipAccessControlRepository)
    {
        _ipAccessControlRepository = ipAccessControlRepository ?? throw new ArgumentNullException(nameof(ipAccessControlRepository));
    }

    #region IP单地址控制

    /// <inheritdoc />
    public async Task<IpAccessControl> AddToWhitelistAsync(
        string ipAddress,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default)
    {
        // 检查IP地址是否已在白名单中
        var existingControl = await _ipAccessControlRepository.GetByIpAddressAsync(
            ipAddress,
            IpAccessControlType.Whitelist,
            false,
            cancellationToken);

        // 如果已存在且有效，则返回现有记录
        if (existingControl != null && existingControl.IsValid())
        {
            return existingControl;
        }

        // 如果已存在但已禁用或已过期，则重新启用并更新
        if (existingControl != null)
        {
            existingControl.Enable();

            if (reason != null)
            {
                existingControl.Update(reason, expiresAt);
            }
            else if (expiresAt.HasValue)
            {
                existingControl.Update(existingControl.Description, expiresAt);
            }

            await _ipAccessControlRepository.UpdateAsync(existingControl, cancellationToken);
            return existingControl;
        }

        // 创建新的白名单记录
        var whitelistRecord = IpAccessControl.CreateWhitelist(
            ipAddress,
            reason,
            expiresAt,
            createdById);

        return await _ipAccessControlRepository.AddAsync(whitelistRecord, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IpAccessControl> AddToBlacklistAsync(
        string ipAddress,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default)
    {
        // 检查IP地址是否已在黑名单中
        var existingControl = await _ipAccessControlRepository.GetByIpAddressAsync(
            ipAddress,
            IpAccessControlType.Blacklist,
            false,
            cancellationToken);

        // 如果已存在且有效，则返回现有记录
        if (existingControl != null && existingControl.IsValid())
        {
            return existingControl;
        }

        // 如果已存在但已禁用或已过期，则重新启用并更新
        if (existingControl != null)
        {
            existingControl.Enable();

            if (reason != null)
            {
                existingControl.Update(reason, expiresAt);
            }
            else if (expiresAt.HasValue)
            {
                existingControl.Update(existingControl.Description, expiresAt);
            }

            await _ipAccessControlRepository.UpdateAsync(existingControl, cancellationToken);
            return existingControl;
        }

        // 创建新的黑名单记录
        var blacklistRecord = IpAccessControl.CreateBlacklist(
            ipAddress,
            reason,
            expiresAt,
            createdById);

        return await _ipAccessControlRepository.AddAsync(blacklistRecord, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> RemoveFromWhitelistAsync(
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        // 检查IP地址是否在白名单中
        var whitelistRecord = await _ipAccessControlRepository.GetByIpAddressAsync(
            ipAddress,
            IpAccessControlType.Whitelist,
            false,
            cancellationToken);

        if (whitelistRecord == null)
        {
            return false; // IP不在白名单中
        }

        // 禁用记录
        whitelistRecord.Disable();
        await _ipAccessControlRepository.UpdateAsync(whitelistRecord, cancellationToken);

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> RemoveFromBlacklistAsync(
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        // 检查IP地址是否在黑名单中
        var blacklistRecord = await _ipAccessControlRepository.GetByIpAddressAsync(
            ipAddress,
            IpAccessControlType.Blacklist,
            false,
            cancellationToken);

        if (blacklistRecord == null)
        {
            return false; // IP不在黑名单中
        }

        // 禁用记录
        blacklistRecord.Disable();
        await _ipAccessControlRepository.UpdateAsync(blacklistRecord, cancellationToken);

        return true;
    }

    /// <inheritdoc />
    public async Task<IpAccessControl> GetIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _ipAccessControlRepository.GetByIdAsync(id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IpAccessControl> GetByIpAddressAsync(
        string ipAddress,
        IpAccessControlType? controlType = null,
        CancellationToken cancellationToken = default)
    {
        return await _ipAccessControlRepository.GetByIpAddressAsync(
            ipAddress,
            controlType,
            true,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<IpAccessControl>> GetAllIpAccessControlsAsync(
        IpAccessControlType? controlType = null,
        bool includeExpired = false,
        bool includeDisabled = false,
        CancellationToken cancellationToken = default)
    {
        var onlyValid = !includeExpired && !includeDisabled;
        var records = await _ipAccessControlRepository.GetAllIpControlsAsync (
            controlType,
            onlyValid,
            cancellationToken);

        if (!onlyValid)
        {
            // 如果需要包含已过期或已禁用的记录，需要手动筛选
            if (!includeExpired)
            {
                records = records.Where(r => !r.IsExpired()).ToList();
            }

            if (!includeDisabled)
            {
                records = records.Where(r => r.IsEnabled).ToList();
            }
        }

        return records;
    }

    /// <inheritdoc />
    public async Task<IpAccessControl> UpdateIpAccessControlAsync(
        Guid id,
        string reason = null,
        DateTime? expiresAt = null,
        CancellationToken cancellationToken = default)
    {
        var record = await _ipAccessControlRepository.GetByIdAsync(id, cancellationToken);
        if (record == null)
        {
            throw new ArgumentException($"找不到ID为{id}的IP访问控制记录", nameof(id));
        }

        record.Update(reason, expiresAt);
        await _ipAccessControlRepository.UpdateAsync(record, cancellationToken);
        return record;
    }

    /// <inheritdoc />
    public async Task<IpAccessControl> EnableIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var record = await _ipAccessControlRepository.GetByIdAsync(id, cancellationToken);
        if (record == null)
        {
            throw new ArgumentException($"找不到ID为{id}的IP访问控制记录", nameof(id));
        }

        record.Enable();
        await _ipAccessControlRepository.UpdateAsync(record, cancellationToken);
        return record;
    }

    /// <inheritdoc />
    public async Task<IpAccessControl> DisableIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var record = await _ipAccessControlRepository.GetByIdAsync(id, cancellationToken);
        if (record == null)
        {
            throw new ArgumentException($"找不到ID为{id}的IP访问控制记录", nameof(id));
        }

        record.Disable();
        await _ipAccessControlRepository.UpdateAsync(record, cancellationToken);
        return record;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _ipAccessControlRepository.DeleteAsync(id, cancellationToken);
    }

    #endregion

    #region IP段(CIDR)控制

    /// <inheritdoc />
    public async Task<IpCidrRange> AddCidrToWhitelistAsync(
        string cidrNotation,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default)
    {
        // 创建新的CIDR白名单记录
        var whitelistRecord = IpCidrRange.CreateWhitelist(
            cidrNotation,
            reason,
            expiresAt,
            createdById);

        return await _ipAccessControlRepository.AddCidrRangeAsync(whitelistRecord, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IpCidrRange> AddCidrToBlacklistAsync(
        string cidrNotation,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default)
    {
        // 创建新的CIDR黑名单记录
        var blacklistRecord = IpCidrRange.CreateBlacklist(
            cidrNotation,
            reason,
            expiresAt,
            createdById);

        return await _ipAccessControlRepository.AddCidrRangeAsync(blacklistRecord, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IpCidrRange> GetIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _ipAccessControlRepository.GetCidrRangeByIdAsync(id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<IpCidrRange>> GetAllIpCidrRangesAsync(
        IpAccessControlType? controlType = null,
        bool includeExpired = false,
        bool includeDisabled = false,
        CancellationToken cancellationToken = default)
    {
        var onlyValid = !includeExpired && !includeDisabled;
        var records = await _ipAccessControlRepository.GetAllCidrRangesAsync(
            controlType,
            onlyValid,
            cancellationToken);

        if (!onlyValid)
        {
            // 如果需要包含已过期或已禁用的记录，需要手动筛选
            if (!includeExpired)
            {
                records = records.Where(r => !r.IsExpired()).ToList();
            }

            if (!includeDisabled)
            {
                records = records.Where(r => r.IsEnabled).ToList();
            }
        }

        return records;
    }

    /// <inheritdoc />
    public async Task<IpCidrRange> UpdateIpCidrRangeAsync(
        Guid id,
        string reason = null,
        DateTime? expiresAt = null,
        CancellationToken cancellationToken = default)
    {
        var record = await _ipAccessControlRepository.GetCidrRangeByIdAsync(id, cancellationToken);
        if (record == null)
        {
            throw new ArgumentException($"找不到ID为{id}的IP CIDR范围访问控制记录", nameof(id));
        }

        record.Update(reason, expiresAt);
        return await _ipAccessControlRepository.UpdateCidrRangeAsync(record, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IpCidrRange> EnableIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var record = await _ipAccessControlRepository.GetCidrRangeByIdAsync(id, cancellationToken);
        if (record == null)
        {
            throw new ArgumentException($"找不到ID为{id}的IP CIDR范围访问控制记录", nameof(id));
        }

        record.Enable();
        return await _ipAccessControlRepository.UpdateCidrRangeAsync(record, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IpCidrRange> DisableIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var record = await _ipAccessControlRepository.GetCidrRangeByIdAsync(id, cancellationToken);
        if (record == null)
        {
            throw new ArgumentException($"找不到ID为{id}的IP CIDR范围访问控制记录", nameof(id));
        }

        record.Disable();
        return await _ipAccessControlRepository.UpdateCidrRangeAsync(record, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _ipAccessControlRepository.DeleteCidrRangeAsync(id, cancellationToken);
    }

    #endregion

    #region 访问检查

    /// <inheritdoc />
    public async Task<bool> IsIpWhitelistedAsync(
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        // 检查IP是否在单IP白名单中
        var isDirectlyWhitelisted = await _ipAccessControlRepository.IsIpWhitelistedAsync(ipAddress, cancellationToken);
        if (isDirectlyWhitelisted)
        {
            return true;
        }

        // 检查IP是否在CIDR白名单中
        var cidrRanges = await _ipAccessControlRepository.GetAllCidrRangesAsync(
            IpAccessControlType.Whitelist,
            true,
            cancellationToken);

        foreach (var range in cidrRanges)
        {
            if (range.ContainsIp(ipAddress))
            {
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public async Task<bool> IsIpBlacklistedAsync(
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        // 检查IP是否在单IP黑名单中
        var isDirectlyBlacklisted = await _ipAccessControlRepository.IsIpBlacklistedAsync(ipAddress, cancellationToken);
        if (isDirectlyBlacklisted)
        {
            return true;
        }

        // 检查IP是否在CIDR黑名单中
        var cidrRanges = await _ipAccessControlRepository.GetAllCidrRangesAsync(
            IpAccessControlType.Blacklist,
            true,
            cancellationToken);

        foreach (var range in cidrRanges)
        {
            if (range.ContainsIp(ipAddress))
            {
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public async Task<bool> IsIpAllowedAsync(
        string ipAddress,
        bool defaultAllow = true,
        CancellationToken cancellationToken = default)
    {
        // 白名单优先：如果IP在白名单中，则一定允许访问
        if (await IsIpWhitelistedAsync(ipAddress, cancellationToken))
        {
            return true;
        }

        // 黑名单次之：如果IP在黑名单中，则一定禁止访问
        if (await IsIpBlacklistedAsync(ipAddress, cancellationToken))
        {
            return false;
        }

        // 如果IP既不在白名单也不在黑名单中，则根据默认策略决定
        return defaultAllow;
    }

    #endregion

    #region 系统维护

    /// <inheritdoc />
    public async Task<int> CleanExpiredRecordsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _ipAccessControlRepository.CleanExpiredRecordsAsync(cancellationToken);
    }

    #endregion
}