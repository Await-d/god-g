using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Common;
using GodApi.Application.Content.Commands.CreateContent;
using GodApi.Application.Content.Commands.UpdateContent;
using GodApi.Application.Content.Queries.GetContent;
using GodApi.Application.Content.Queries.GetContent.Models;
using GodApi.Domain.Services.Content;

namespace GodApi.Application.Content;

/// <summary>
/// 内容应用服务实现
/// </summary>
public class ContentApplicationService : IContentApplicationService
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly IContentService _contentService;
    
    /// <summary>
    /// 初始化内容应用服务
    /// </summary>
    /// <param name="commandDispatcher">命令分发器</param>
    /// <param name="queryDispatcher">查询分发器</param>
    /// <param name="contentService">内容领域服务</param>
    public ContentApplicationService(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        IContentService contentService)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _contentService = contentService;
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
} 