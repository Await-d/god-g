// // ******************************************************************
// //       /\ /|       @file       DomainEvent.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 16:22
// //    *(__\_\        @Copyright  Copyright (c) , 2025-03-24 20:03 Await
// // ******************************************************************

using System;

namespace GodApi.Domain.Models.Technical;

/// <summary>
/// 领域事件基类
/// </summary>
public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
    }

    public Guid     Id         { get; }
    public DateTime OccurredOn { get; }
}