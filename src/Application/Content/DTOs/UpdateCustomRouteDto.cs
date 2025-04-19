// // ******************************************************************
// //       /\ /|       @file       UpdateCustomRouteDto.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 20:51
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-09 21:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 更新自定义路由请求DTO
/// </summary>
public class UpdateCustomRouteDto
{
    /// <summary>
    /// 路由名称
    /// </summary>
    [Required(ErrorMessage = "路由名称不能为空")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "路由名称长度应在1-100个字符之间")]
    public string Name { get; set; } = null!;

    /// <summary>
    /// 路由路径
    /// </summary>
    [Required(ErrorMessage = "路由路径不能为空")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "路由路径长度应在1-200个字符之间")]
    [RegularExpression(@"^[a-zA-Z0-9\-_\/]+$", ErrorMessage = "路由路径只能包含字母、数字、短横线、下划线和斜杠")]
    public string Path { get; set; } = null!;

    /// <summary>
    /// 响应类型
    /// </summary>
    [Required(ErrorMessage = "响应类型不能为空")]
    public CustomRouteResponseType ResponseType { get; set; }

    /// <summary>
    /// 目标类型
    /// </summary>
    [Required(ErrorMessage = "目标类型不能为空")]
    public CustomRouteTargetType TargetType { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// 目标URL
    /// </summary>
    [StringLength(500, ErrorMessage = "目标URL长度不能超过500个字符")]
    [Url(ErrorMessage = "目标URL格式不正确")]
    public string? TargetUrl { get; set; }


    /// <summary>
    /// 是否随机返回内容
    /// </summary>
    public bool IsRandom { get; set; }

    /// <summary>
    /// 缓存时间（秒）
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "缓存时间不能为负数")]
    public int CacheSeconds { get; set; }

    /// <summary>
    /// 访问控制
    /// </summary>
    [Required(ErrorMessage = "访问控制不能为空")]
    public RouteAccessControl AccessControl { get; set; }

    /// <summary>
    /// 访问密码
    /// </summary>
    [StringLength(100, ErrorMessage = "访问密码长度不能超过100个字符")]
    public string? AccessPassword { get; set; }

    /// <summary>
    /// 访问次数限制
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "访问次数限制不能为负数")]
    public int AccessLimit { get; set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    [StringLength(4000, ErrorMessage = "响应模板长度不能超过4000个字符")]
    public string? ResponseTemplate { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 自定义路由参数集合
    /// </summary>
    public List<CreateCustomRouteParameterDto> Parameters { get; set; } = new();

    /// <summary>
    /// 自定义路由过滤器
    /// </summary>
    public CreateCustomRouteFilterDto? Filter { get; set; }

    /// <summary>
    /// 自定义路由响应策略
    /// </summary>
    public CreateCustomRouteResponseStrategyDto? ResponseStrategy { get; set; }
}