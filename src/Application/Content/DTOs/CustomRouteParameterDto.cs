using System;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 自定义路由参数DTO
/// </summary>
public class CustomRouteParameterDto
{
    /// <summary>
    /// 参数ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 参数类型
    /// </summary>
    public RouteParameterType Type { get; set; }

    /// <summary>
    /// 参数默认值
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// 是否必需
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// 验证规则
    /// </summary>
    public string? ValidationRule { get; set; }

    /// <summary>
    /// 参数描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; set; }
}