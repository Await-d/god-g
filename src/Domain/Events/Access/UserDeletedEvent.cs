using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Events.Access;

/// <summary>
/// 用户删除事件
/// </summary>
public class UserDeletedEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// 删除原因
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// 初始化用户删除事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="reason">删除原因</param>
    public UserDeletedEvent(Guid userId, string reason = null)
    {
        UserId = userId;
        Reason = reason;
    }
}