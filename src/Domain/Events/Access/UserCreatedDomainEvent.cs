using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Events.Access
{
    /// <summary>
    /// 用户创建领域事件
    /// </summary>
    public class UserCreatedDomainEvent : DomainEvent
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userId">用户ID</param>
        public UserCreatedDomainEvent(Guid userId)
        {
            UserId = userId;
        }
    }
}