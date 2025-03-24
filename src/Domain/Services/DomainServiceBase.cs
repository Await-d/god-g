using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Services;

/// <summary>
/// 领域服务基类
/// </summary>
public abstract class DomainServiceBase : IDomainService
{
    protected readonly IDomainEventService _domainEventService;
    
    protected DomainServiceBase(IDomainEventService domainEventService)
    {
        _domainEventService = domainEventService;
    }
    
    /// <summary>
    /// 发布领域事件
    /// </summary>
    /// <param name="domainEvent">领域事件</param>
    protected void PublishDomainEvent(IDomainEvent domainEvent)
    {
        _domainEventService.PublishAsync(domainEvent).GetAwaiter().GetResult();
    }
    
    /// <summary>
    /// 发布实体所有领域事件
    /// </summary>
    /// <param name="entity">领域实体</param>
    protected void PublishEntityEvents(Entity entity)
    {
        _domainEventService.PublishAsync(entity).GetAwaiter().GetResult();
    }
} 