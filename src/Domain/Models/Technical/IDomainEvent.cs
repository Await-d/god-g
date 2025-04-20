// // ******************************************************************
// //       /\ /|       @file       IDomainEvent.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-20 16:22
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-20 16:04 Await
// // ******************************************************************

using System;

namespace GodApi.Domain.Models.Technical;

/// <summary>
/// 表示领域事件的接口
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// 获取事件的唯一标识符
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// 获取事件发生的时间
    /// </summary>
    DateTime OccurredOn { get; }
}