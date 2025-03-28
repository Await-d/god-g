using System;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Events.Access
{
    /// <summary>
    /// 用户状态变更领域事件
    /// </summary>
    public class UserStatusChangedDomainEvent : DomainEvent
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; }

        /// <summary>
        /// 变更后的状态
        /// </summary>
        public UserStatus NewStatus { get; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="newStatus">变更后的状态</param>
        public UserStatusChangedDomainEvent(Guid userId, UserStatus newStatus)
        {
            UserId = userId;
            NewStatus = newStatus;
        }
    }
}