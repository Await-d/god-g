using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Git;

namespace GodApi.Domain.Repositories.Git;

/// <summary>
/// Git认证配置仓储接口
/// </summary>
public interface IGitAuthConfigurationRepository : IRepository<GitAuthConfiguration>
{
    /// <summary>
    /// 根据用户ID获取活跃的Git认证配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>活跃的认证配置</returns>
    Task<GitAuthConfiguration?> GetActiveConfigurationByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据用户ID获取所有Git认证配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>认证配置列表</returns>
    Task<List<GitAuthConfiguration>> GetConfigurationsByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 停用用户的其他活跃配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="excludeConfigurationId">要排除的配置ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>停用的配置数量</returns>
    Task<int> DeactivateOtherConfigurationsAsync(
        Guid userId,
        Guid excludeConfigurationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新配置的最后使用时间
    /// </summary>
    /// <param name="configurationId">配置ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新结果</returns>
    Task<bool> UpdateLastUsedAsync(Guid configurationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查用户是否已有活跃配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有活跃配置</returns>
    Task<bool> HasActiveConfigurationAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}