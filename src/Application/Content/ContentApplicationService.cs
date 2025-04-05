using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Common;
using GodApi.Application.Content.Commands.CreateContent;
using GodApi.Application.Content.Commands.UpdateContent;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Queries.GetContent;
using GodApi.Application.Content.Queries.GetContent.Models;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Services.Content;
using GodApi.Infrastructure.Common.Exceptions;
using GodApi.Infrastructure.CQRS;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Content;

/// <summary>
/// 内容应用服务实现
/// </summary>
public class ContentApplicationService : IContentApplicationService
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly IContentService _contentService;
    private readonly IRandomContentSelectionService _randomContentSelectionService;
    private readonly IMapper _mapper;
    private readonly ILogger<ContentApplicationService> _logger;

    /// <summary>
    /// 初始化内容应用服务
    /// </summary>
    /// <param name="commandDispatcher">命令分发器</param>
    /// <param name="queryDispatcher">查询分发器</param>
    /// <param name="contentService">内容领域服务</param>
    /// <param name="randomContentSelectionService">随机内容选择服务</param>
    /// <param name="mapper">对象映射器</param>
    /// <param name="logger">日志记录器</param>
    public ContentApplicationService(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        IContentService contentService,
        IRandomContentSelectionService randomContentSelectionService,
        IMapper mapper,
        ILogger<ContentApplicationService> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _contentService = contentService;
        _randomContentSelectionService = randomContentSelectionService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// 创建内容
    /// </summary>
    public async Task<Guid> CreateContentAsync(string title, string body, Guid authorId, List<string> tags = null, CancellationToken cancellationToken = default)
    {
        var command = new CreateContentCommand
        {
            Title = title,
            Body = body,
            AuthorId = authorId,
            Tags = tags ?? new List<string>()
        };

        return await _commandDispatcher.DispatchAsync(command, cancellationToken);
    }

    /// <summary>
    /// 更新内容
    /// </summary>
    public async Task UpdateContentAsync(Guid contentId, string title, string body, List<string> tags = null, CancellationToken cancellationToken = default)
    {
        var command = new UpdateContentCommand
        {
            ContentId = contentId,
            Title = title,
            Body = body,
            Tags = tags ?? new List<string>()
        };

        await _commandDispatcher.DispatchAsync(command, cancellationToken);
    }

    /// <summary>
    /// 发布内容
    /// </summary>
    public async Task PublishContentAsync(Guid contentId, DateTime? publishDate = null, CancellationToken cancellationToken = default)
    {
        // 直接调用领域服务
        await _contentService.PublishContentAsync(contentId, publishDate ?? DateTime.UtcNow, cancellationToken);
    }

    /// <summary>
    /// 撤回内容
    /// </summary>
    public async Task WithdrawContentAsync(Guid contentId, string reason, CancellationToken cancellationToken = default)
    {
        // 直接调用领域服务
        await _contentService.WithdrawContentAsync(contentId, reason, cancellationToken);
    }

    /// <summary>
    /// 获取内容
    /// </summary>
    public async Task<ContentDto> GetContentAsync(Guid contentId, CancellationToken cancellationToken = default)
    {
        var query = new GetContentQuery
        {
            ContentId = contentId
        };

        return await _queryDispatcher.DispatchAsync(query, cancellationToken);
    }

    /// <summary>
    /// 获取内容列表
    /// </summary>
    public async Task<List<ContentDto>> GetContentListAsync(Guid? authorId = null, List<string> tags = null, bool publishedOnly = false, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        // 这里应该使用查询对象，为了简化示例，我们直接返回一个空列表
        return await Task.FromResult(new List<ContentDto>());
    }

    /// <summary>
    /// 随机获取一个内容
    /// </summary>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容或null</returns>
    public async Task<ContentDto> GetRandomContentAsync(
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var contentFilter = filter == null ? null : new ContentFilter
            {
                PublishedOnly = filter.PublishedOnly,
                AuthorId = filter.AuthorId,
                IncludeAnyTags = filter.IncludeAnyTags?.ToList() ?? new List<string>(),
                IncludeAllTags = filter.IncludeAllTags?.ToList() ?? new List<string>(),
                ExcludeAnyTags = filter.ExcludeAnyTags?.ToList() ?? new List<string>(),
                MinCreateDate = filter.MinCreateDate,
                MaxCreateDate = filter.MaxCreateDate,
                Keyword = filter.Keyword,
                MinContentLength = filter.MinContentLength,
                MaxContentLength = filter.MaxContentLength
            };

            var randomContent = await _randomContentSelectionService.GetRandomContentAsync(
                contentFilter, excludedIds, cancellationToken);

            return randomContent == null ? null : _mapper.Map<ContentDto>(randomContent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "随机获取内容时发生错误");
            throw new ContentProcessingException("随机获取内容时发生错误", ex);
        }
    }

    /// <summary>
    /// 加权随机获取一个内容
    /// </summary>
    /// <param name="weightStrategy">权重策略</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容或null</returns>
    public async Task<ContentDto> GetWeightedRandomContentAsync(
        ContentWeightStrategyDto weightStrategy,
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var contentFilter = filter == null ? null : new ContentFilter
            {
                PublishedOnly = filter.PublishedOnly,
                AuthorId = filter.AuthorId,
                IncludeAnyTags = filter.IncludeAnyTags?.ToList() ?? new List<string>(),
                IncludeAllTags = filter.IncludeAllTags?.ToList() ?? new List<string>(),
                ExcludeAnyTags = filter.ExcludeAnyTags?.ToList() ?? new List<string>(),
                MinCreateDate = filter.MinCreateDate,
                MaxCreateDate = filter.MaxCreateDate,
                Keyword = filter.Keyword,
                MinContentLength = filter.MinContentLength,
                MaxContentLength = filter.MaxContentLength
            };

            var domainWeightStrategy = (ContentWeightStrategy)weightStrategy;

            var randomContent = await _randomContentSelectionService.GetWeightedRandomContentAsync(
                domainWeightStrategy, contentFilter, excludedIds, cancellationToken);

            return randomContent == null ? null : _mapper.Map<ContentDto>(randomContent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加权随机获取内容时发生错误");
            throw new ContentProcessingException("加权随机获取内容时发生错误", ex);
        }
    }

    /// <summary>
    /// 随机获取多个内容
    /// </summary>
    /// <param name="count">获取数量</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="ensureDistinct">确保结果唯一</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容列表</returns>
    public async Task<IEnumerable<ContentDto>> GetRandomContentsAsync(
        int count,
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (count <= 0)
            {
                return Enumerable.Empty<ContentDto>();
            }

            var contentFilter = filter == null ? null : new ContentFilter
            {
                PublishedOnly = filter.PublishedOnly,
                AuthorId = filter.AuthorId,
                IncludeAnyTags = filter.IncludeAnyTags?.ToList() ?? new List<string>(),
                IncludeAllTags = filter.IncludeAllTags?.ToList() ?? new List<string>(),
                ExcludeAnyTags = filter.ExcludeAnyTags?.ToList() ?? new List<string>(),
                MinCreateDate = filter.MinCreateDate,
                MaxCreateDate = filter.MaxCreateDate,
                Keyword = filter.Keyword,
                MinContentLength = filter.MinContentLength,
                MaxContentLength = filter.MaxContentLength
            };

            var randomContents = await _randomContentSelectionService.GetRandomContentsAsync(
                count, contentFilter, excludedIds, ensureDistinct, cancellationToken);

            return randomContents.Select(c => _mapper.Map<ContentDto>(c));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "随机获取多个内容时发生错误");
            throw new ContentProcessingException("随机获取多个内容时发生错误", ex);
        }
    }

    /// <summary>
    /// 加权随机获取多个内容
    /// </summary>
    /// <param name="count">获取数量</param>
    /// <param name="weightStrategy">权重策略</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="ensureDistinct">确保结果唯一</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容列表</returns>
    public async Task<IEnumerable<ContentDto>> GetWeightedRandomContentsAsync(
        int count,
        ContentWeightStrategyDto weightStrategy,
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (count <= 0)
            {
                return Enumerable.Empty<ContentDto>();
            }

            var contentFilter = filter == null ? null : new ContentFilter
            {
                PublishedOnly = filter.PublishedOnly,
                AuthorId = filter.AuthorId,
                IncludeAnyTags = filter.IncludeAnyTags?.ToList() ?? new List<string>(),
                IncludeAllTags = filter.IncludeAllTags?.ToList() ?? new List<string>(),
                ExcludeAnyTags = filter.ExcludeAnyTags?.ToList() ?? new List<string>(),
                MinCreateDate = filter.MinCreateDate,
                MaxCreateDate = filter.MaxCreateDate,
                Keyword = filter.Keyword,
                MinContentLength = filter.MinContentLength,
                MaxContentLength = filter.MaxContentLength
            };

            var domainWeightStrategy = (ContentWeightStrategy)weightStrategy;

            var randomContents = await _randomContentSelectionService.GetWeightedRandomContentsAsync(
                count, domainWeightStrategy, contentFilter, excludedIds, ensureDistinct, cancellationToken);

            return randomContents.Select(c => _mapper.Map<ContentDto>(c));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加权随机获取多个内容时发生错误");
            throw new ContentProcessingException("加权随机获取多个内容时发生错误", ex);
        }
    }
}