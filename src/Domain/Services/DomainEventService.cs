using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Services;

/// <summary>
/// 领域事件处理服务接口
/// </summary>
public interface IDomainEventService
{
    /// <summary>
    /// 发布领域事件
    /// </summary>
    /// <param name="domainEvent">领域事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 发布多个领域事件
    /// </summary>
    /// <param name="entity">拥有领域事件的实体</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task PublishAsync(Entity entity, CancellationToken cancellationToken = default);
} 