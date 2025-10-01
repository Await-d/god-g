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
/// Git凭据仓储实现
/// </summary>
/// <remarks>
/// 实现Git凭据的数据访问操作，包括加密存储、查询和管理功能
/// 提供用户级别和仓库级别的凭据管理
/// </remarks>
public class GitCredentialRepository : Repository<GitCredential>, IGitCredentialRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public GitCredentialRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <summary>
    /// 根据用户ID获取Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据用户ID和认证类型获取Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetByUserIdAndAuthTypeAsync(Guid userId, GitAuthType authType, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.UserId == userId && c.AuthType == authType)
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据用户ID和仓库URL获取Git凭据
    /// </summary>
    public async Task<GitCredential?> GetByUserIdAndRepositoryAsync(Guid userId, string repositoryUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(repositoryUrl))
            return null;

        // 首先查找特定仓库的凭据
        var specificCredential = await _dbSet
            .Where(c => c.UserId == userId && c.RepositoryUrl == repositoryUrl && c.IsActive)
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (specificCredential != null)
            return specificCredential;

        // 如果没有特定仓库的凭据，查找全局凭据
        return await _dbSet
            .Where(c => c.UserId == userId && c.RepositoryUrl == null && c.IsActive)
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// 根据用户ID获取全局Git凭据列表（不限定特定仓库）
    /// </summary>
    public async Task<List<GitCredential>> GetGlobalCredentialsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.UserId == userId && c.RepositoryUrl == null)
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据用户ID获取活跃的Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetActiveCredentialsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(c => c.UserId == userId &&
                       c.IsActive &&
                       (c.ExpiresAt == null || c.ExpiresAt > now))
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据用户ID、仓库URL和认证类型获取最佳匹配的Git凭据
    /// </summary>
    public async Task<GitCredential?> GetBestMatchCredentialAsync(Guid userId, string repositoryUrl, GitAuthType authType, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var query = _dbSet.Where(c => c.UserId == userId &&
                                     c.AuthType == authType &&
                                     c.IsActive &&
                                     (c.ExpiresAt == null || c.ExpiresAt > now));

        // 优先级：特定仓库 > 全局凭据
        var credentials = await query
            .OrderBy(c => c.RepositoryUrl == null ? 1 : 0) // 特定仓库优先
            .ThenByDescending(c => c.LastUsedAt ?? c.CreatedAt) // 最近使用优先
            .ToListAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(repositoryUrl))
        {
            // 查找精确匹配的仓库
            var exactMatch = credentials.FirstOrDefault(c => c.RepositoryUrl == repositoryUrl);
            if (exactMatch != null)
                return exactMatch;

            // 查找URL模式匹配的仓库
            var patternMatch = credentials.FirstOrDefault(c =>
                !string.IsNullOrWhiteSpace(c.RepositoryUrl) &&
                IsUrlPatternMatch(repositoryUrl, c.RepositoryUrl));
            if (patternMatch != null)
                return patternMatch;
        }

        // 返回全局凭据
        return credentials.FirstOrDefault(c => c.RepositoryUrl == null);
    }

    /// <summary>
    /// 获取即将过期的Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetExpiringSoonCredentialsAsync(int daysBeforeExpiry = 7, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var expiryThreshold = now.AddDays(daysBeforeExpiry);

        return await _dbSet
            .Where(c => c.IsActive &&
                       c.ExpiresAt != null &&
                       c.ExpiresAt <= expiryThreshold &&
                       c.ExpiresAt > now)
            .OrderBy(c => c.ExpiresAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 获取已过期的Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetExpiredCredentialsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        return await _dbSet
            .Where(c => c.ExpiresAt != null && c.ExpiresAt <= now)
            .OrderByDescending(c => c.ExpiresAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 根据使用次数获取最常用的Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetMostUsedCredentialsAsync(Guid userId, int topCount = 10, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.UsageCount)
            .ThenByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .Take(topCount)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 检查用户是否已存在指定认证类型的凭据
    /// </summary>
    public async Task<bool> ExistsCredentialAsync(Guid userId, GitAuthType authType, string? repositoryUrl = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(c => c.UserId == userId && c.AuthType == authType);

        if (repositoryUrl != null)
        {
            query = query.Where(c => c.RepositoryUrl == repositoryUrl);
        }

        return await query.AnyAsync(cancellationToken);
    }

    /// <summary>
    /// 获取用户Git凭据统计信息
    /// </summary>
    public async Task<GitCredentialStatistics> GetCredentialStatisticsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var credentials = await _dbSet
            .Where(c => c.UserId == userId)
            .ToListAsync(cancellationToken);

        var statistics = new GitCredentialStatistics
        {
            TotalCount = credentials.Count,
            ActiveCount = credentials.Count(c => c.IsActive && (c.ExpiresAt == null || c.ExpiresAt > now)),
            ExpiredCount = credentials.Count(c => c.ExpiresAt != null && c.ExpiresAt <= now),
            ExpiringSoonCount = credentials.Count(c => c.IsActive &&
                                                     c.ExpiresAt != null &&
                                                     c.ExpiresAt <= now.AddDays(7) &&
                                                     c.ExpiresAt > now),
            LastUsedAt = credentials.Max(c => c.LastUsedAt),
            TotalUsageCount = credentials.Sum(c => c.UsageCount)
        };

        // 按认证类型分组统计
        statistics.CountByAuthType = credentials
            .GroupBy(c => c.AuthType)
            .ToDictionary(g => g.Key, g => g.Count());

        // 最常用的认证类型
        statistics.MostUsedAuthType = credentials
            .GroupBy(c => c.AuthType)
            .OrderByDescending(g => g.Sum(c => c.UsageCount))
            .FirstOrDefault()?.Key;

        return statistics;
    }

    /// <summary>
    /// 批量停用用户的Git凭据
    /// </summary>
    public async Task<int> DeactivateUserCredentialsAsync(Guid userId, GitAuthType? authType = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(c => c.UserId == userId && c.IsActive);

        if (authType.HasValue)
        {
            query = query.Where(c => c.AuthType == authType.Value);
        }

        var credentials = await query.ToListAsync(cancellationToken);

        foreach (var credential in credentials)
        {
            credential.Deactivate();
        }

        return credentials.Count;
    }

    /// <summary>
    /// 清理过期的Git凭据
    /// </summary>
    public async Task<int> CleanupExpiredCredentialsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var expiredCredentials = await _dbSet
            .Where(c => c.ExpiresAt != null && c.ExpiresAt <= now.AddDays(-30)) // 过期超过30天的凭据
            .ToListAsync(cancellationToken);

        _dbSet.RemoveRange(expiredCredentials);

        return expiredCredentials.Count;
    }

    /// <summary>
    /// 根据仓库URL模式获取Git凭据列表
    /// </summary>
    public async Task<List<GitCredential>> GetCredentialsByUrlPatternAsync(Guid userId, string urlPattern, CancellationToken cancellationToken = default)
    {
        var allCredentials = await _dbSet
            .Where(c => c.UserId == userId && c.RepositoryUrl != null)
            .ToListAsync(cancellationToken);

        // 在内存中进行模式匹配（因为EF Core不支持复杂的正则表达式）
        return allCredentials
            .Where(c => IsUrlPatternMatch(c.RepositoryUrl!, urlPattern))
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .ToList();
    }

    /// <summary>
    /// 更新凭据的最后使用时间和使用次数
    /// </summary>
    public async Task<bool> UpdateUsageAsync(Guid credentialId, CancellationToken cancellationToken = default)
    {
        var credential = await _dbSet.FindAsync(new object[] { credentialId }, cancellationToken);
        if (credential == null)
            return false;

        credential.RecordUsage();
        return true;
    }

    /// <summary>
    /// 批量更新凭据状态
    /// </summary>
    public async Task<int> BatchUpdateStatusAsync(IEnumerable<Guid> credentialIds, bool isActive, CancellationToken cancellationToken = default)
    {
        var credentials = await _dbSet
            .Where(c => credentialIds.Contains(c.Id))
            .ToListAsync(cancellationToken);

        foreach (var credential in credentials)
        {
            if (isActive)
                credential.Activate();
            else
                credential.Deactivate();
        }

        return credentials.Count;
    }

    /// <summary>
    /// 搜索Git凭据
    /// </summary>
    public async Task<(List<GitCredential> Credentials, int TotalCount)> SearchCredentialsAsync(
        Guid userId,
        string? searchTerm = null,
        GitAuthType? authType = null,
        bool? isActive = null,
        int pageIndex = 0,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(c => c.UserId == userId);

        // 应用筛选条件
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.ToLower();
            query = query.Where(c =>
                c.Description.ToLower().Contains(lowerSearchTerm) ||
                (c.RepositoryUrl != null && c.RepositoryUrl.ToLower().Contains(lowerSearchTerm)));
        }

        if (authType.HasValue)
        {
            query = query.Where(c => c.AuthType == authType.Value);
        }

        if (isActive.HasValue)
        {
            if (isActive.Value)
            {
                var now = DateTime.UtcNow;
                query = query.Where(c => c.IsActive && (c.ExpiresAt == null || c.ExpiresAt > now));
            }
            else
            {
                query = query.Where(c => !c.IsActive);
            }
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var credentials = await query
            .OrderByDescending(c => c.LastUsedAt ?? c.CreatedAt)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (credentials, totalCount);
    }

    /// <summary>
    /// URL模式匹配
    /// </summary>
    private static bool IsUrlPatternMatch(string url, string pattern)
    {
        try
        {
            // 简单的通配符模式匹配
            var regexPattern = pattern.Replace("*", ".*").Replace("?", ".");
            return System.Text.RegularExpressions.Regex.IsMatch(url, regexPattern,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}