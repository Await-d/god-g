using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Security;

namespace GodApi.Domain.Repositories.Security;

/// <summary>
/// IP访问控制仓储接口
/// </summary>
public interface IIpAccessControlRepository : IRepository<IpAccessControl>, IRepository<IpCidrRange>
{
    /// <summary>
    /// 获取单个IP访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP访问控制记录</returns>
    Task<IpAccessControl> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据IP地址获取访问控制记录
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="controlType">访问控制类型（可选）</param>
    /// <param name="onlyValid">是否只返回有效记录（已启用且未过期）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP访问控制记录</returns>
    Task<IpAccessControl> GetByIpAddressAsync(
        string ipAddress,
        IpAccessControlType? controlType = null,
        bool onlyValid = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有IP访问控制记录
    /// </summary>
    /// <param name="controlType">访问控制类型（可选）</param>
    /// <param name="onlyValid">是否只返回有效记录（已启用且未过期）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP访问控制记录列表</returns>
    Task<List<IpAccessControl>> GetAllIpControlsAsync(
        IpAccessControlType? controlType = null,
        bool onlyValid = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加IP访问控制记录
    /// </summary>
    /// <param name="ipAccessControl">IP访问控制记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的记录</returns>
    Task<IpAccessControl> AddAsync(IpAccessControl ipAccessControl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新IP访问控制记录
    /// </summary>
    /// <param name="ipAccessControl">IP访问控制记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的记录</returns>
    Task<IpAccessControl> UpdateAsync(IpAccessControl ipAccessControl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除IP访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功删除</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP CIDR范围访问控制记录</returns>
    Task<IpCidrRange> GetCidrRangeByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="controlType">访问控制类型（可选）</param>
    /// <param name="onlyValid">是否只返回有效记录（已启用且未过期）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP CIDR范围访问控制记录列表</returns>
    Task<List<IpCidrRange>> GetAllCidrRangesAsync(
        IpAccessControlType? controlType = null,
        bool onlyValid = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="ipCidrRange">IP CIDR范围访问控制记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的记录</returns>
    Task<IpCidrRange> AddCidrRangeAsync(IpCidrRange ipCidrRange, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="ipCidrRange">IP CIDR范围访问控制记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的记录</returns>
    Task<IpCidrRange> UpdateCidrRangeAsync(IpCidrRange ipCidrRange, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除IP CIDR范围访问控制记录
    /// </summary>
    /// <param name="id">记录ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功删除</returns>
    Task<bool> DeleteCidrRangeAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查IP地址是否在白名单中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否在白名单中</returns>
    Task<bool> IsIpWhitelistedAsync(string ipAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查IP地址是否在黑名单中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否在黑名单中</returns>
    Task<bool> IsIpBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// 清理过期的IP访问控制记录
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理的记录数</returns>
    Task<int> CleanExpiredRecordsAsync(CancellationToken cancellationToken = default);
}