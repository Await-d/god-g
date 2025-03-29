using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Services.Content;

/// <summary>
/// 随机内容选择服务接口
/// </summary>
public interface IRandomContentSelectionService : IDomainService
{
    /// <summary>
    /// 随机获取一个内容
    /// </summary>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">排除的内容ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机选择的内容</returns>
    Task<Models.Content.Content> GetRandomContentAsync(
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 加权随机获取一个内容
    /// </summary>
    /// <param name="weightStrategy">权重策略</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">排除的内容ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机选择的内容</returns>
    Task<Models.Content.Content> GetWeightedRandomContentAsync(
        ContentWeightStrategy weightStrategy,
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 随机获取多个内容
    /// </summary>
    /// <param name="count">获取数量</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">排除的内容ID列表</param>
    /// <param name="ensureDistinct">确保结果唯一</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机选择的内容列表</returns>
    Task<List<Models.Content.Content>> GetRandomContentsAsync(
        int count,
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 加权随机获取多个内容
    /// </summary>
    /// <param name="count">获取数量</param>
    /// <param name="weightStrategy">权重策略</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">排除的内容ID列表</param>
    /// <param name="ensureDistinct">确保结果唯一</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机选择的内容列表</returns>
    Task<List<Models.Content.Content>> GetWeightedRandomContentsAsync(
        int count,
        ContentWeightStrategy weightStrategy,
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default);
}