using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 路由结果DTO
/// </summary>
public class RouteResultDto
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string Path { get; set; } = null!;

    /// <summary>
    /// 响应类型
    /// </summary>
    public CustomRouteResponseType ResponseType { get; set; }

    /// <summary>
    /// 内容类型
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// 直接内容
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// 文件路径列表
    /// </summary>
    public List<string>? FilePaths { get; set; }

    /// <summary>
    /// 重定向URL
    /// </summary>
    public string? RedirectUrl { get; set; }

    /// <summary>
    /// 响应数据（JSON格式）
    /// </summary>
    public string? JsonData { get; set; }

    /// <summary>
    /// 模板数据
    /// </summary>
    public object? TemplateData { get; set; }

    /// <summary>
    /// 缓存时间（秒）
    /// </summary>
    public int CacheSeconds { get; set; }

    /// <summary>
    /// 自定义缓存键
    /// </summary>
    public string? CacheKey { get; set; }

    /// <summary>
    /// 访问参数（用于记录请求的参数）
    /// </summary>
    public Dictionary<string, string>? RequestParameters { get; set; }

    /// <summary>
    /// 是否从缓存获取
    /// </summary>
    public bool IsFromCache { get; set; }

    /// <summary>
    /// 执行时间（毫秒）
    /// </summary>
    public long ExecutionTimeMs { get; set; }
}