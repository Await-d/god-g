using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Content;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 路由参数模型
/// </summary>
public class RouteParameterVo
{
    /// <summary>
    /// 参数ID（更新时使用）
    /// </summary>
    public Guid? Id { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    [Required(ErrorMessage = "参数名称不能为空")]
    [StringLength(50, ErrorMessage = "参数名称不能超过50个字符")]
    [RegularExpression(@"^[a-zA-Z][a-zA-Z0-9_]*$", ErrorMessage = "参数名称必须以字母开头，且只能包含字母、数字和下划线")]
    public string Name { get; set; }

    /// <summary>
    /// 参数类型
    /// </summary>
    [Required(ErrorMessage = "参数类型不能为空")]
    public RouteParameterType Type { get; set; } = RouteParameterType.Query;

    /// <summary>
    /// 参数描述
    /// </summary>
    [StringLength(200, ErrorMessage = "参数描述不能超过200个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 是否必需
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    [StringLength(100, ErrorMessage = "默认值不能超过100个字符")]
    public string DefaultValue { get; set; }

    /// <summary>
    /// 验证规则
    /// </summary>
    [StringLength(200, ErrorMessage = "验证规则不能超过200个字符")]
    public string ValidationRule { get; set; }

    public int? SortOrder { get; set; }
}