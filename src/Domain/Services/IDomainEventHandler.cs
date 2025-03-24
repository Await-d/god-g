using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Services;

/// <summary>
/// 领域事件处理程序接口
/// </summary>
/// <typeparam name="TDomainEvent">领域事件类型</typeparam>
public interface IDomainEventHandler<in TDomainEvent> where TDomainEvent : IDomainEvent
{
    /// <summary>
    /// 处理领域事件
    /// </summary>
    /// <param name="domainEvent">领域事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task HandleAsync(TDomainEvent domainEvent, CancellationToken cancellationToken = default);
} 