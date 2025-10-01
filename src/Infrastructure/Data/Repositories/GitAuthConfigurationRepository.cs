using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Git;
using GodApi.Domain.Repositories.Git;
using GodApi.Domain.Services.Git;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// Git认证配置仓储实现
/// </summary>
public class GitAuthConfigurationRepository : Repository<GitAuthConfiguration>, IGitAuthConfigurationRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="context">数据库上下文</param>
    public GitAuthConfigurationRepository(GodApiDbContext context) : base(context)
    {
    }

    /// <summary>
    /// 根据用户ID获取活跃的Git认证配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>活跃的认证配置</returns>
    public async Task<GitAuthConfiguration?> GetActiveConfigurationByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<GitAuthConfiguration>()
            .Where(c => c.UserId == userId && c.IsActive)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// 根据用户ID获取所有Git认证配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>认证配置列表</returns>
    public async Task<List<GitAuthConfiguration>> GetConfigurationsByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<GitAuthConfiguration>()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.IsActive)
            .ThenByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 停用用户的其他活跃配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="excludeConfigurationId">要排除的配置ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>停用的配置数量</returns>
    public async Task<int> DeactivateOtherConfigurationsAsync(
        Guid userId,
        Guid excludeConfigurationId,
        CancellationToken cancellationToken = default)
    {
        var configurations = await _dbContext.Set<GitAuthConfiguration>()
            .Where(c => c.UserId == userId && c.Id != excludeConfigurationId && c.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var config in configurations)
        {
            config.Deactivate();
        }

        return configurations.Count;
    }

    /// <summary>
    /// 更新配置的最后使用时间
    /// </summary>
    /// <param name="configurationId">配置ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新结果</returns>
    public async Task<bool> UpdateLastUsedAsync(Guid configurationId, CancellationToken cancellationToken = default)
    {
        var configuration = await _dbContext.Set<GitAuthConfiguration>()
            .FirstOrDefaultAsync(c => c.Id == configurationId, cancellationToken);

        if (configuration == null)
            return false;

        configuration.UpdateLastUsed();
        return true;
    }

    /// <summary>
    /// 检查用户是否已有活跃配置
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有活跃配置</returns>
    public async Task<bool> HasActiveConfigurationAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<GitAuthConfiguration>()
            .AnyAsync(c => c.UserId == userId && c.IsActive, cancellationToken);
    }
}