using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 创建自定义路由参数请求DTO
/// </summary>
public class CreateCustomRouteParameterDto
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid? Id { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    [Required(ErrorMessage = "参数名称不能为空")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "参数名称长度应在1-50个字符之间")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "参数名称只能包含字母、数字和下划线")]
    public string Name { get; set; } = null!;

    /// <summary>
    /// 参数类型
    /// </summary>
    [Required(ErrorMessage = "参数类型不能为空")]
    public RouteParameterType Type { get; set; }

    /// <summary>
    /// 参数默认值
    /// </summary>
    [StringLength(1000, ErrorMessage = "参数默认值长度不能超过1000个字符")]
    public string? DefaultValue { get; set; }

    /// <summary>
    /// 是否必需
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// 验证规则
    /// </summary>
    [StringLength(500, ErrorMessage = "验证规则长度不能超过500个字符")]
    public string? ValidationRule { get; set; }

    /// <summary>
    /// 参数描述
    /// </summary>
    [StringLength(500, ErrorMessage = "参数描述长度不能超过500个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; set; }
}