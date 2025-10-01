// // ******************************************************************
// //       /\ /|       @file       ICacheStatistics.cs
// //       \ V/        @brief      缓存统计信息接口
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 23:58
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 23:58 Await
// // ******************************************************************

namespace GodApi.Domain.Services.Cache;

/// <summary>
/// 缓存统计信息接口
/// </summary>
/// <remarks>
/// 定义缓存服务统计信息的契约，用于监控缓存性能和状态。
/// </remarks>
public interface ICacheStatistics
{
    /// <summary>
    /// 配额缓存大小
    /// </summary>
    int QuotaCacheSize { get; }

    /// <summary>
    /// 使用计数器缓存大小
    /// </summary>
    int UsageCounterCacheSize { get; }

    /// <summary>
    /// 总缓存大小
    /// </summary>
    int TotalCacheSize { get; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    DateTime LastUpdated { get; }
}