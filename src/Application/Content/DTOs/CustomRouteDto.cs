// // ******************************************************************
// //       /\ /|       @file       CustomRouteDto.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 21:07
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-09 21:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 自定义路由DTO
/// </summary>
public class CustomRouteDto
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 路由路径
    /// </summary>
    public string Path { get; set; } = null!;

    /// <summary>
    /// 响应类型
    /// </summary>
    public CustomRouteResponseType ResponseType { get; set; }

    /// <summary>
    /// 目标类型
    /// </summary>
    public CustomRouteTargetType TargetType { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// 分类名称
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// 目标URL
    /// </summary>
    public string? TargetUrl { get; set; }

    // /// <summary>
    // /// 直接内容
    // /// </summary>
    // public string? Content { get; set; }

    /// <summary>
    /// 是否随机返回内容
    /// </summary>
    public bool IsRandom { get; set; }

    /// <summary>
    /// 缓存时间（秒）
    /// </summary>
    public int CacheSeconds { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 创建者名称
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 访问控制
    /// </summary>
    public RouteAccessControl AccessControl { get; set; }

    /// <summary>
    /// 访问密码（不返回原始密码，仅标记是否设置）
    /// </summary>
    public bool HasAccessPassword { get; set; }

    /// <summary>
    /// 访问次数限制
    /// </summary>
    public int AccessLimit { get; set; }

    /// <summary>
    /// 当前访问次数
    /// </summary>
    public int AccessCount { get; set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    public string? ResponseTemplate { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 自定义路由参数集合
    /// </summary>
    public List<CustomRouteParameterDto>? Parameters { get; set; } = new();

    /// <summary>
    /// 自定义路由过滤器
    /// </summary>
    public CustomRouteFilterDto? Filter { get; set; }

    /// <summary>
    /// 自定义路由响应策略
    /// </summary>
    public CustomRouteResponseStrategyDto? ResponseStrategy { get; set; }
}