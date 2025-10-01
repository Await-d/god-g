using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Git;
using GodApi.Domain.Services.Git;

namespace GodApi.Domain.Repositories.Git;

/// <summary>
/// Git凭据仓储接口
/// </summary>
/// <remarks>
/// 提供Git凭据的数据访问操作，包括加密存储、查询和管理功能
/// 支持用户级别和仓库级别的凭据管理
/// </remarks>
public interface IGitCredentialRepository : IRepository<GitCredential>
{
    /// <summary>
    /// 根据用户ID获取Git凭据列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Git凭据列表</returns>
    Task<List<GitCredential>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据用户ID和认证类型获取Git凭据列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="authType">认证类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Git凭据列表</returns>
    Task<List<GitCredential>> GetByUserIdAndAuthTypeAsync(Guid userId, GitAuthType authType, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据用户ID和仓库URL获取Git凭据
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Git凭据</returns>
    Task<GitCredential?> GetByUserIdAndRepositoryAsync(Guid userId, string repositoryUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据用户ID获取全局Git凭据列表（不限定特定仓库）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>全局Git凭据列表</returns>
    Task<List<GitCredential>> GetGlobalCredentialsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据用户ID获取活跃的Git凭据列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>活跃的Git凭据列表</returns>
    Task<List<GitCredential>> GetActiveCredentialsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据用户ID、仓库URL和认证类型获取最佳匹配的Git凭据
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="repositoryUrl">仓库URL</param>
    /// <param name="authType">认证类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最佳匹配的Git凭据</returns>
    Task<GitCredential?> GetBestMatchCredentialAsync(Guid userId, string repositoryUrl, GitAuthType authType, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取即将过期的Git凭据列表（指定天数内过期）
    /// </summary>
    /// <param name="daysBeforeExpiry">过期前天数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>即将过期的Git凭据列表</returns>
    Task<List<GitCredential>> GetExpiringSoonCredentialsAsync(int daysBeforeExpiry = 7, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取已过期的Git凭据列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>已过期的Git凭据列表</returns>
    Task<List<GitCredential>> GetExpiredCredentialsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据使用次数获取最常用的Git凭据列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="topCount">返回数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最常用的Git凭据列表</returns>
    Task<List<GitCredential>> GetMostUsedCredentialsAsync(Guid userId, int topCount = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查用户是否已存在指定认证类型的凭据
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="authType">认证类型</param>
    /// <param name="repositoryUrl">仓库URL（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在凭据</returns>
    Task<bool> ExistsCredentialAsync(Guid userId, GitAuthType authType, string? repositoryUrl = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户Git凭据统计信息
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>凭据统计信息</returns>
    Task<GitCredentialStatistics> GetCredentialStatisticsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量停用用户的Git凭据
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="authType">认证类型（可选，不指定则停用所有类型）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>停用的凭据数量</returns>
    Task<int> DeactivateUserCredentialsAsync(Guid userId, GitAuthType? authType = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 清理过期的Git凭据
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理的凭据数量</returns>
    Task<int> CleanupExpiredCredentialsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据仓库URL模式获取Git凭据列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="urlPattern">仓库URL模式（支持通配符）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>匹配的Git凭据列表</returns>
    Task<List<GitCredential>> GetCredentialsByUrlPatternAsync(Guid userId, string urlPattern, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新凭据的最后使用时间和使用次数
    /// </summary>
    /// <param name="credentialId">凭据ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新是否成功</returns>
    Task<bool> UpdateUsageAsync(Guid credentialId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量更新凭据状态
    /// </summary>
    /// <param name="credentialIds">凭据ID列表</param>
    /// <param name="isActive">新的活跃状态</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的凭据数量</returns>
    Task<int> BatchUpdateStatusAsync(IEnumerable<Guid> credentialIds, bool isActive, CancellationToken cancellationToken = default);

    /// <summary>
    /// 搜索Git凭据
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="searchTerm">搜索词（匹配描述或仓库URL）</param>
    /// <param name="authType">认证类型筛选（可选）</param>
    /// <param name="isActive">活跃状态筛选（可选）</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    Task<(List<GitCredential> Credentials, int TotalCount)> SearchCredentialsAsync(
        Guid userId,
        string? searchTerm = null,
        GitAuthType? authType = null,
        bool? isActive = null,
        int pageIndex = 0,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Git凭据统计信息
/// </summary>
public class GitCredentialStatistics
{
    /// <summary>
    /// 总凭据数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 活跃凭据数量
    /// </summary>
    public int ActiveCount { get; set; }

    /// <summary>
    /// 过期凭据数量
    /// </summary>
    public int ExpiredCount { get; set; }

    /// <summary>
    /// 即将过期凭据数量（7天内）
    /// </summary>
    public int ExpiringSoonCount { get; set; }

    /// <summary>
    /// 按认证类型分组的统计信息
    /// </summary>
    public Dictionary<GitAuthType, int> CountByAuthType { get; set; } = new();

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// 总使用次数
    /// </summary>
    public int TotalUsageCount { get; set; }

    /// <summary>
    /// 最常用的认证类型
    /// </summary>
    public GitAuthType? MostUsedAuthType { get; set; }
}