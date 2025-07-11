using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Security;

namespace GodApi.Domain.Services.Security;

/// <summary>
/// IP访问控制服务接口
/// </summary>
public interface IIpAccessControlService : IDomainService
{
    #region IP单地址控制

    /// <summary>
    /// 将IP地址添加到白名单
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="reason">原因（可选）</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的IP访问控制记录</returns>
    Task<IpAccessControl> AddToWhitelistAsync(
        string ipAddress,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 将IP地址添加到黑名单
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="reason">原因（可选）</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的IP访问控制记录</returns>
    Task<IpAccessControl> AddToBlacklistAsync(
        string ipAddress,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 从白名单中移除IP地址
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功移除</returns>
    Task<bool> RemoveFromWhitelistAsync(
        string ipAddress,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 从黑名单中移除IP地址
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功移除</returns>
    Task<bool> RemoveFromBlacklistAsync(
        string ipAddress,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取IP访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP访问控制记录</returns>
    Task<IpAccessControl> GetIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据IP地址获取访问控制记录
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="controlType">访问控制类型（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP访问控制记录</returns>
    Task<IpAccessControl> GetByIpAddressAsync(
        string ipAddress,
        IpAccessControlType? controlType = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有IP访问控制记录
    /// </summary>
    /// <param name="controlType">访问控制类型（可选）</param>
    /// <param name="includeExpired">是否包含已过期记录</param>
    /// <param name="includeDisabled">是否包含已禁用记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP访问控制记录列表</returns>
    Task<List<IpAccessControl>> GetAllIpAccessControlsAsync(
        IpAccessControlType? controlType = null,
        bool includeExpired = false,
        bool includeDisabled = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新IP访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="reason">新的原因（可选）</param>
    /// <param name="expiresAt">新的过期时间（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的记录</returns>
    Task<IpAccessControl> UpdateIpAccessControlAsync(
        Guid id,
        string reason = null,
        DateTime? expiresAt = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 启用IP访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的记录</returns>
    Task<IpAccessControl> EnableIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 禁用IP访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的记录</returns>
    Task<IpAccessControl> DisableIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除IP访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功删除</returns>
    Task<bool> DeleteIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    #endregion

    #region IP段(CIDR)控制

    /// <summary>
    /// 将IP段添加到白名单
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    /// <param name="reason">原因（可选）</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的IP CIDR范围访问控制记录</returns>
    Task<IpCidrRange> AddCidrToWhitelistAsync(
        string cidrNotation,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 将IP段添加到黑名单
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    /// <param name="reason">原因（可选）</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的IP CIDR范围访问控制记录</returns>
    Task<IpCidrRange> AddCidrToBlacklistAsync(
        string cidrNotation,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP CIDR范围访问控制记录</returns>
    Task<IpCidrRange> GetIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="controlType">访问控制类型（可选）</param>
    /// <param name="includeExpired">是否包含已过期记录</param>
    /// <param name="includeDisabled">是否包含已禁用记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP CIDR范围访问控制记录列表</returns>
    Task<List<IpCidrRange>> GetAllIpCidrRangesAsync(
        IpAccessControlType? controlType = null,
        bool includeExpired = false,
        bool includeDisabled = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="reason">新的原因（可选）</param>
    /// <param name="expiresAt">新的过期时间（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的记录</returns>
    Task<IpCidrRange> UpdateIpCidrRangeAsync(
        Guid id,
        string reason = null,
        DateTime? expiresAt = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 启用IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的记录</returns>
    Task<IpCidrRange> EnableIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 禁用IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的记录</returns>
    Task<IpCidrRange> DisableIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功删除</returns>
    Task<bool> DeleteIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    #endregion

    #region 访问检查

    /// <summary>
    /// 检查IP地址是否在白名单中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否在白名单中</returns>
    Task<bool> IsIpWhitelistedAsync(
        string ipAddress,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查IP地址是否在黑名单中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否在黑名单中</returns>
    Task<bool> IsIpBlacklistedAsync(
        string ipAddress,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查IP地址是否允许访问
    /// 如果IP在白名单中则允许访问，如果在黑名单中则禁止访问
    /// 如果既不在白名单也不在黑名单中，则根据默认策略决定
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="defaultAllow">默认是否允许访问</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否允许访问</returns>
    Task<bool> IsIpAllowedAsync(
        string ipAddress,
        bool defaultAllow = true,
        CancellationToken cancellationToken = default);

    #endregion

    #region 系统维护

    /// <summary>
    /// 清理过期的IP访问控制记录
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理的记录数</returns>
    Task<int> CleanExpiredRecordsAsync(
        CancellationToken cancellationToken = default);

    #endregion
}