using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.DomainEvents;

/// <summary>
/// 领域事件服务实现
/// </summary>
public class DomainEventService : IDomainEventService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DomainEventService> _logger;

    public DomainEventService(IServiceProvider serviceProvider, ILogger<DomainEventService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// 发布领域事件
    /// </summary>
    public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("领域事件 {EventType} 开始发布，事件ID: {EventId}", 
            domainEvent.GetType().Name, domainEvent.Id);

        // 获取所有实现了该事件处理器的处理程序
        var eventType = domainEvent.GetType();
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
        
        // 从依赖注入容器中解析所有处理程序
        var handlers = _serviceProvider.GetServices(handlerType);
        
        foreach (var handler in handlers)
        {
            try
            {
                // 调用处理程序的HandleAsync方法
                await (Task)handlerType
                    .GetMethod("HandleAsync")
                    .Invoke(handler, new object[] { domainEvent, cancellationToken });
                
                _logger.LogInformation("领域事件 {EventType} 被处理器 {HandlerType} 成功处理", 
                    eventType.Name, handler.GetType().Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理领域事件 {EventType} 发生错误，处理器: {HandlerType}",
                    eventType.Name, handler.GetType().Name);
            }
        }
    }

    /// <summary>
    /// 发布实体所有领域事件
    /// </summary>
    public async Task PublishAsync(Entity entity, CancellationToken cancellationToken = default)
    {
        if (entity?.DomainEvents == null || !entity.DomainEvents.Any())
        {
            return;
        }

        _logger.LogInformation("实体 {EntityType} ID: {EntityId} 开始发布领域事件，共 {EventCount} 个", 
            entity.GetType().Name, entity.Id, entity.DomainEvents.Count);
        
        // 处理每个领域事件
        foreach (var domainEvent in entity.DomainEvents)
        {
            await PublishAsync(domainEvent, cancellationToken);
        }
        
        // 清空已处理的领域事件
        entity.ClearDomainEvents();
    }
} 