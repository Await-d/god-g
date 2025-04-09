using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 自定义路由参数
/// </summary>
public class CustomRouteParameter : Entity
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 路由
    /// </summary>
    public CustomRoute? Route { get; private set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 参数类型
    /// </summary>
    public RouteParameterType Type { get; private set; }

    /// <summary>
    /// 参数默认值
    /// </summary>
    public string? DefaultValue { get; private set; }

    /// <summary>
    /// 是否必需
    /// </summary>
    public bool IsRequired { get; private set; }

    /// <summary>
    /// 验证规则
    /// </summary>
    public string? ValidationRule { get; private set; }

    /// <summary>
    /// 参数描述
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; private set; }

    protected CustomRouteParameter() { }

    public CustomRouteParameter(
        Guid routeId,
        string name,
        RouteParameterType type,
        string? defaultValue = null,
        bool isRequired = false,
        string? validationRule = null,
        string? description = null,
        int sortOrder = 0)
    {
        Id = Guid.NewGuid();
        RouteId = routeId;
        Name = name;
        Type = type;
        DefaultValue = defaultValue;
        IsRequired = isRequired;
        ValidationRule = validationRule;
        Description = description;
        SortOrder = sortOrder;
    }

    /// <summary>
    /// 更新参数信息
    /// </summary>
    public void Update(
        string name,
        RouteParameterType type,
        string? defaultValue,
        bool isRequired,
        string? validationRule,
        string? description,
        int sortOrder)
    {
        Name = name;
        Type = type;
        DefaultValue = defaultValue;
        IsRequired = isRequired;
        ValidationRule = validationRule;
        Description = description;
        SortOrder = sortOrder;
    }
}