using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Exceptions;
using GodApi.Domain.Models.Technical.Rules;
using GodApi.Domain.Repositories;

namespace GodApi.Domain.Services.Content;

/// <summary>
/// 内容管理领域服务实现
/// </summary>
public class ContentService : DomainServiceBase, IContentService
{
    private readonly IContentRepository _contentRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    /// <summary>
    /// 初始化内容服务
    /// </summary>
    /// <param name="domainEventService">领域事件服务</param>
    /// <param name="contentRepository">内容仓储</param>
    /// <param name="unitOfWork">工作单元</param>
    public ContentService(
        IDomainEventService domainEventService,
        IContentRepository contentRepository,
        IUnitOfWork unitOfWork) 
        : base(domainEventService)
    {
        _contentRepository = contentRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// 创建内容
    /// </summary>
    public async Task<Guid> CreateContentAsync(string title, string body, Guid authorId, IEnumerable<string> tags, CancellationToken cancellationToken = default)
    {
        // 检查标题是否已存在
        var titleExists = await _contentRepository.TitleExistsAsync(title, null, cancellationToken);
        if (titleExists)
        {
            throw new BusinessRuleViolationException("内容标题已存在");
        }
        
        // 创建内容
        var content = new Models.Content.Content(title, body, authorId, tags);
        
        // 保存内容
        await _contentRepository.AddAsync(content, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        // 创建并发布内容创建事件
        var contentCreatedEvent = new ContentCreatedEvent(content.Id, title, authorId);
        PublishDomainEvent(contentCreatedEvent);
        
        return content.Id;
    }
    
    /// <summary>
    /// 更新内容
    /// </summary>
    public async Task UpdateContentAsync(Guid contentId, string title, string body, IEnumerable<string> tags, CancellationToken cancellationToken = default)
    {
        // 获取内容
        var content = await _contentRepository.GetByIdAsync(contentId, cancellationToken);
        if (content == null)
        {
            throw new EntityNotFoundException(typeof(Models.Content.Content), contentId);
        }
        
        // 检查标题是否已存在
        var titleExists = await _contentRepository.TitleExistsAsync(title, contentId, cancellationToken);
        if (titleExists)
        {
            throw new BusinessRuleViolationException("内容标题已存在");
        }
        
        // 更新内容
        content.Update(title, body, tags);
        
        // 保存内容
        _contentRepository.Update(content);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        // 创建并发布内容更新事件
        var contentUpdatedEvent = new ContentUpdatedEvent(contentId, title);
        PublishDomainEvent(contentUpdatedEvent);
    }
    
    /// <summary>
    /// 发布内容
    /// </summary>
    public async Task PublishContentAsync(Guid contentId, DateTime publishDate, CancellationToken cancellationToken = default)
    {
        // 获取内容
        var content = await _contentRepository.GetByIdAsync(contentId, cancellationToken);
        if (content == null)
        {
            throw new EntityNotFoundException(typeof(Models.Content.Content), contentId);
        }
        
        // 发布内容
        content.Publish(publishDate);
        
        // 保存内容
        _contentRepository.Update(content);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        // 创建并发布内容发布事件
        var contentPublishedEvent = new ContentPublishedEvent(contentId, publishDate);
        PublishDomainEvent(contentPublishedEvent);
    }
    
    /// <summary>
    /// 撤回内容
    /// </summary>
    public async Task WithdrawContentAsync(Guid contentId, string reason, CancellationToken cancellationToken = default)
    {
        // 获取内容
        var content = await _contentRepository.GetByIdAsync(contentId, cancellationToken);
        if (content == null)
        {
            throw new EntityNotFoundException(typeof(Models.Content.Content), contentId);
        }
        
        // 撤回内容
        content.Withdraw(reason);
        
        // 保存内容
        _contentRepository.Update(content);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        // 处理领域事件
        PublishEntityEvents(content);
    }
}

/// <summary>
/// 内容创建事件
/// </summary>
public class ContentCreatedEvent : DomainEvent
{
    public Guid ContentId { get; }
    public string Title { get; }
    public Guid AuthorId { get; }
    
    public ContentCreatedEvent(Guid contentId, string title, Guid authorId)
    {
        ContentId = contentId;
        Title = title;
        AuthorId = authorId;
    }
}

/// <summary>
/// 内容更新事件
/// </summary>
public class ContentUpdatedEvent : DomainEvent
{
    public Guid ContentId { get; }
    public string Title { get; }
    
    public ContentUpdatedEvent(Guid contentId, string title)
    {
        ContentId = contentId;
        Title = title;
    }
}

/// <summary>
/// 内容发布事件
/// </summary>
public class ContentPublishedEvent : DomainEvent
{
    public Guid ContentId { get; }
    public DateTime PublishDate { get; }
    
    public ContentPublishedEvent(Guid contentId, DateTime publishDate)
    {
        ContentId = contentId;
        PublishDate = publishDate;
    }
} 