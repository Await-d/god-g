using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services;

namespace GodApi.Domain.Services.Content;

/// <summary>
/// 随机内容选择服务实现
/// </summary>
public class RandomContentSelectionService : DomainServiceBase, IRandomContentSelectionService
{
    private readonly IContentRepository _contentRepository;
    private readonly Random _random;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="contentRepository">内容仓储</param>
    /// <param name="domainEventService">领域事件服务</param>
    public RandomContentSelectionService(
        IContentRepository contentRepository,
        IDomainEventService domainEventService)
        : base(domainEventService)
    {
        _contentRepository = contentRepository ?? throw new ArgumentNullException(nameof(contentRepository));
        _random = new Random();
    }

    /// <summary>
    /// 随机获取一个内容
    /// </summary>
    public async Task<Models.Content.Content> GetRandomContentAsync(
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default)
    {
        // 获取符合条件的所有内容
        var candidates = await GetCandidateContentsAsync(filter, excludedIds, cancellationToken);

        // 如果没有符合条件的内容，返回null
        if (candidates.Count == 0)
        {
            return null;
        }

        // 随机选择一个内容
        var randomIndex = _random.Next(candidates.Count);
        return candidates[randomIndex];
    }

    /// <summary>
    /// 加权随机获取一个内容
    /// </summary>
    public async Task<Models.Content.Content> GetWeightedRandomContentAsync(
        ContentWeightStrategy weightStrategy,
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default)
    {
        // 获取符合条件的所有内容
        var candidates = await GetCandidateContentsAsync(filter, excludedIds, cancellationToken);

        // 如果没有符合条件的内容，返回null
        if (candidates.Count == 0)
        {
            return null;
        }

        // 计算每个内容的权重
        var weightedCandidates = CalculateWeights(candidates, weightStrategy, filter);

        // 使用轮盘赌选择法选择内容
        return RouletteWheelSelection(weightedCandidates);
    }

    /// <summary>
    /// 随机获取多个内容
    /// </summary>
    public async Task<List<Models.Content.Content>> GetRandomContentsAsync(
        int count,
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default)
    {
        if (count <= 0)
        {
            return new List<Models.Content.Content>();
        }

        // 获取符合条件的所有内容
        var candidates = await GetCandidateContentsAsync(filter, excludedIds, cancellationToken);

        // 如果没有符合条件的内容，返回空列表
        if (candidates.Count == 0)
        {
            return new List<Models.Content.Content>();
        }

        // 如果要确保结果唯一，且请求数量大于候选数量，则返回所有候选
        if (ensureDistinct && count >= candidates.Count)
        {
            return candidates;
        }

        var result = new List<Models.Content.Content>();

        // 确保结果唯一
        if (ensureDistinct)
        {
            // 随机排序后取前count个
            var shuffled = candidates.OrderBy(x => _random.Next()).ToList();
            result.AddRange(shuffled.Take(count));
        }
        else
        {
            // 允许重复，直接随机选择count次
            for (int i = 0; i < count; i++)
            {
                var randomIndex = _random.Next(candidates.Count);
                result.Add(candidates[randomIndex]);
            }
        }

        return result;
    }

    /// <summary>
    /// 加权随机获取多个内容
    /// </summary>
    public async Task<List<Models.Content.Content>> GetWeightedRandomContentsAsync(
        int count,
        ContentWeightStrategy weightStrategy,
        ContentFilter filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default)
    {
        if (count <= 0)
        {
            return new List<Models.Content.Content>();
        }

        // 获取符合条件的所有内容
        var candidates = await GetCandidateContentsAsync(filter, excludedIds, cancellationToken);

        // 如果没有符合条件的内容，返回空列表
        if (candidates.Count == 0)
        {
            return new List<Models.Content.Content>();
        }

        // 如果要确保结果唯一，且请求数量大于候选数量，则返回所有候选
        if (ensureDistinct && count >= candidates.Count)
        {
            return candidates;
        }

        // 计算每个内容的权重
        var weightedCandidates = CalculateWeights(candidates, weightStrategy, filter);

        var result = new List<Models.Content.Content>();
        var remainingCandidates = new List<(Models.Content.Content Content, double Weight)>(weightedCandidates);

        // 确保结果唯一
        if (ensureDistinct)
        {
            for (int i = 0; i < count && remainingCandidates.Count > 0; i++)
            {
                var selected = RouletteWheelSelection(remainingCandidates);
                result.Add(selected);
                remainingCandidates.RemoveAll(c => c.Content.Id == selected.Id);
            }
        }
        else
        {
            // 允许重复，直接使用轮盘赌选择法选择count次
            for (int i = 0; i < count; i++)
            {
                result.Add(RouletteWheelSelection(weightedCandidates));
            }
        }

        return result;
    }

    /// <summary>
    /// 获取符合条件的内容列表
    /// </summary>
    private async Task<List<Models.Content.Content>> GetCandidateContentsAsync(
        ContentFilter filter,
        IEnumerable<Guid> excludedIds,
        CancellationToken cancellationToken)
    {
        // 获取所有内容
        var allContents = new List<Models.Content.Content>();

        // 判断过滤条件
        if (filter == null)
        {
            // 无过滤条件，获取所有已发布内容
            allContents = await _contentRepository.GetPublishedAsync(0, int.MaxValue, cancellationToken);
        }
        else
        {
            // 检查过滤条件是否有效
            if (!filter.IsValid())
            {
                throw new ArgumentException("内容过滤条件无效", nameof(filter));
            }

            // 根据作者ID获取内容
            if (filter.AuthorId.HasValue)
            {
                allContents = await _contentRepository.GetByAuthorAsync(filter.AuthorId.Value, 0, int.MaxValue, cancellationToken);
            }
            else if (filter.IncludeAnyTags.Count > 0)
            {
                // 根据标签获取内容
                allContents = await _contentRepository.GetByTagsAsync(filter.IncludeAnyTags, 0, int.MaxValue, cancellationToken);
            }
            else
            {
                // 获取所有内容
                allContents = filter.PublishedOnly
                    ? await _contentRepository.GetPublishedAsync(0, int.MaxValue, cancellationToken)
                    : (await _contentRepository.GetAllAsync()).ToList();
            }

            // 应用额外过滤条件
            allContents = ApplyAdditionalFilters(allContents, filter);
        }

        // 排除指定ID的内容
        if (excludedIds != null && excludedIds.Any())
        {
            var excludeSet = new HashSet<Guid>(excludedIds);
            allContents = allContents.Where(c => !excludeSet.Contains(c.Id)).ToList();
        }

        return allContents;
    }

    /// <summary>
    /// 应用额外的过滤条件
    /// </summary>
    private List<Models.Content.Content> ApplyAdditionalFilters(List<Models.Content.Content> contents, ContentFilter filter)
    {
        if (filter == null) return contents;

        var filtered = contents;

        // 仅已发布
        if (filter.PublishedOnly)
        {
            filtered = filtered.Where(c => c.IsPublished).ToList();
        }

        // 包含所有标签
        if (filter.IncludeAllTags.Count > 0)
        {
            var tagSet = new HashSet<string>(filter.IncludeAllTags, StringComparer.OrdinalIgnoreCase);
            filtered = filtered.Where(c => tagSet.IsSubsetOf(c.Tags)).ToList();
        }

        // 排除任一标签
        if (filter.ExcludeAnyTags.Count > 0)
        {
            var tagSet = new HashSet<string>(filter.ExcludeAnyTags, StringComparer.OrdinalIgnoreCase);
            filtered = filtered.Where(c => !c.Tags.Any(t => tagSet.Contains(t))).ToList();
        }

        // 创建日期范围
        if (filter.MinCreateDate.HasValue)
        {
            filtered = filtered.Where(c => c.CreatedAt >= filter.MinCreateDate.Value).ToList();
        }

        if (filter.MaxCreateDate.HasValue)
        {
            filtered = filtered.Where(c => c.CreatedAt <= filter.MaxCreateDate.Value).ToList();
        }

        // 关键词搜索
        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            filtered = filtered.Where(c =>
                c.Title.ToLower().Contains(keyword) ||
                c.Body.ToLower().Contains(keyword)).ToList();
        }

        // 内容长度范围
        if (filter.MinContentLength.HasValue)
        {
            filtered = filtered.Where(c => c.Body.Length >= filter.MinContentLength.Value).ToList();
        }

        if (filter.MaxContentLength.HasValue)
        {
            filtered = filtered.Where(c => c.Body.Length <= filter.MaxContentLength.Value).ToList();
        }

        return filtered;
    }

    /// <summary>
    /// 计算内容权重
    /// </summary>
    private List<(Models.Content.Content Content, double Weight)> CalculateWeights(
        List<Models.Content.Content> contents,
        ContentWeightStrategy strategy,
        ContentFilter filter)
    {
        var weightedContents = new List<(Models.Content.Content Content, double Weight)>(contents.Count);

        switch (strategy)
        {
            case ContentWeightStrategy.Equal:
                // 所有内容权重相等
                weightedContents = contents.Select(c => (c, 1.0)).ToList();
                break;

            case ContentWeightStrategy.CreationTimeNewer:
                // 新创建的内容权重更高
                var now = DateTime.UtcNow;
                weightedContents = contents.Select(c =>
                {
                    var age = (now - c.CreatedAt).TotalDays;
                    // 使用一个递减函数，如1/(1+age)
                    var weight = 1.0 / (1.0 + Math.Max(0, age));
                    return (c, weight);
                }).ToList();
                break;

            case ContentWeightStrategy.CreationTimeOlder:
                // 旧创建的内容权重更高
                var oldestDate = contents.Min(c => c.CreatedAt);
                weightedContents = contents.Select(c =>
                {
                    var age = (c.CreatedAt - oldestDate).TotalDays;
                    // 使用一个递减函数，如1/(1+age)
                    var weight = 1.0 / (1.0 + Math.Max(0, age));
                    return (c, weight);
                }).ToList();
                break;

            case ContentWeightStrategy.ContentLengthLonger:
                // 内容越长权重越高
                weightedContents = contents.Select(c => (c, Math.Max(0.1, c.Body.Length))).ToList();
                break;

            case ContentWeightStrategy.ContentLengthShorter:
                // 内容越短权重越高
                var maxLength = Math.Max(1, contents.Max(c => c.Body.Length));
                weightedContents = contents.Select(c => (c, maxLength / Math.Max(1.0, c.Body.Length))).ToList();
                break;

            case ContentWeightStrategy.TagMatches:
                // 标签匹配数量越多权重越高
                if (filter?.IncludeAnyTags?.Count > 0)
                {
                    var tagSet = new HashSet<string>(filter.IncludeAnyTags, StringComparer.OrdinalIgnoreCase);
                    weightedContents = contents.Select(c =>
                    {
                        var matchCount = c.Tags.Count(t => tagSet.Contains(t));
                        return (c, Math.Max(0.1, matchCount));
                    }).ToList();
                }
                else
                {
                    // 没有指定标签，所有内容权重相等
                    weightedContents = contents.Select(c => (c, 1.0)).ToList();
                }
                break;

            case ContentWeightStrategy.CustomWeight:
                // 实现自定义权重计算 
                // 根据内容创建时间和内容长度的组合权重
                var currentTime = DateTime.UtcNow;
                weightedContents = contents.Select(c =>
                {
                    // 计算时间因子（新内容权重高）
                    var timeFactor = 1.0 / (1.0 + Math.Max(0, (currentTime - c.CreatedAt).TotalDays) * 0.1);

                    // 计算长度因子（适中长度权重高：500-3000字）
                    double lengthFactor;
                    var length = c.Body.Length;
                    if (length < 500)
                    {
                        // 内容太短，权重较低
                        lengthFactor = length / 500.0;
                    }
                    else if (length <= 3000)
                    {
                        // 内容长度适中，权重高
                        lengthFactor = 1.0;
                    }
                    else
                    {
                        // 内容太长，权重随长度增加而降低
                        lengthFactor = 3000.0 / length;
                    }

                    // 考虑标签数量（标签数量适中的内容权重更高）
                    var tagCount = c.Tags.Count;
                    var tagFactor = tagCount > 0 ? Math.Min(1.0, tagCount / 5.0) : 0.1;

                    // 组合权重因子
                    var weight = timeFactor * 0.5 + lengthFactor * 0.3 + tagFactor * 0.2;

                    return (c, Math.Max(0.1, weight));
                }).ToList();
                break;

            default:
                // 默认所有内容权重相等
                weightedContents = contents.Select(c => (c, 1.0)).ToList();
                break;
        }

        return weightedContents;
    }

    /// <summary>
    /// 使用轮盘赌选择法随机选择内容
    /// </summary>
    private Models.Content.Content RouletteWheelSelection(List<(Models.Content.Content Content, double Weight)> weightedContents)
    {
        // 计算总权重
        var totalWeight = weightedContents.Sum(c => c.Weight);

        // 如果总权重为0，则使用平均权重
        if (totalWeight <= 0)
        {
            var randomIndex = _random.Next(weightedContents.Count);
            return weightedContents[randomIndex].Content;
        }

        // 生成一个0到总权重之间的随机数
        var randomValue = _random.NextDouble() * totalWeight;

        // 轮盘赌选择
        var cumulativeWeight = 0.0;
        foreach (var (content, weight) in weightedContents)
        {
            cumulativeWeight += weight;
            if (randomValue <= cumulativeWeight)
            {
                return content;
            }
        }

        // 这种情况理论上不应该发生，但为了安全起见，返回最后一个内容
        return weightedContents.Last().Content;
    }
}