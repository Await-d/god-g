using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Events.Access
{
    /// <summary>
    /// 用户VIP等级变更领域事件
    /// </summary>
    public class UserVipLevelChangedDomainEvent : DomainEvent
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; }

        /// <summary>
        /// 新的VIP等级
        /// </summary>
        public int NewVipLevel { get; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="newVipLevel">新的VIP等级</param>
        public UserVipLevelChangedDomainEvent(Guid userId, int newVipLevel)
        {
            UserId = userId;
            NewVipLevel = newVipLevel;
        }
    }
}