// // ******************************************************************
// //       /\ /|       @file       RouteExecuteResponseVo.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 21:02
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-19 21:04 Await
// // ******************************************************************

using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.VOs;

/// <summary>
/// 路由执行响应模型
/// </summary>
public class RouteExecuteResponseVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string Path { get; set; }

    /// <summary>
    /// 响应类型
    /// </summary>
    public CustomRouteResponseType ResponseType { get; set; }

    /// <summary>
    /// 响应类型名称
    /// </summary>
    public string ResponseTypeName { get; set; }

    /// <summary>
    /// 内容类型
    /// </summary>
    public string ContentType { get; set; }

    /// <summary>
    /// 直接内容
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// 文件路径列表
    /// </summary>
    public List<string> FilePaths { get; set; }

    /// <summary>
    /// 重定向URL
    /// </summary>
    public string? RedirectUrl { get; set; }

    /// <summary>
    /// 响应数据（JSON格式）
    /// </summary>
    public object? JsonData { get; set; }

    /// <summary>
    /// 是否从缓存获取
    /// </summary>
    public bool IsFromCache { get; set; }

    /// <summary>
    /// 执行时间（毫秒）
    /// </summary>
    public long ExecutionTimeMs { get; set; }
}