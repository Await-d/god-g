using System;

namespace GodApi.Api.Models.Responses.Routes;

/// <summary>
/// 路由参数响应模型
/// </summary>
public class RouteParameterResponseVo
{
    /// <summary>
    /// 参数ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 参数描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 是否必需
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    public string DefaultValue { get; set; }

    /// <summary>
    /// 验证规则
    /// </summary>
    public string ValidationRule { get; set; }
}