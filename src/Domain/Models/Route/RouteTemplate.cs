using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Route;

/// <summary>
/// 路由模板实体
/// </summary>
public class RouteTemplate : ValidationEntity
{
    private List<RouteParameter> _parameters;

    /// <summary>
    /// 模板名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 模板描述
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 路径模式
    /// </summary>
    public string PathPattern { get; private set; }

    /// <summary>
    /// 目标类型
    /// </summary>
    public string TargetType { get; private set; }

    /// <summary>
    /// 默认响应类型
    /// </summary>
    public string DefaultResponseType { get; private set; }

    /// <summary>
    /// 默认响应模板
    /// </summary>
    public string DefaultResponseTemplate { get; private set; }

    /// <summary>
    /// 参数列表
    /// </summary>
    public IReadOnlyCollection<RouteParameter> Parameters => _parameters.AsReadOnly();

    /// <summary>
    /// 是否需要审核
    /// </summary>
    public bool RequiresReview { get; private set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private RouteTemplate()
    {
        _parameters = new List<RouteParameter>();
    }

    /// <summary>
    /// 创建路由模板
    /// </summary>
    public RouteTemplate(
        string name,
        string description,
        string pathPattern,
        string targetType,
        string defaultResponseType,
        string defaultResponseTemplate,
        bool requiresReview = false)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("模板名称不能为空", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(pathPattern))
        {
            throw new ArgumentException("路径模式不能为空", nameof(pathPattern));
        }

        if (string.IsNullOrWhiteSpace(targetType))
        {
            throw new ArgumentException("目标类型不能为空", nameof(targetType));
        }

        if (string.IsNullOrWhiteSpace(defaultResponseType))
        {
            throw new ArgumentException("默认响应类型不能为空", nameof(defaultResponseType));
        }

        Name = name;
        Description = description ?? "";
        PathPattern = pathPattern;
        TargetType = targetType;
        DefaultResponseType = defaultResponseType;
        DefaultResponseTemplate = defaultResponseTemplate ?? "";
        RequiresReview = requiresReview;
        CreatedAt = DateTime.UtcNow;
        _parameters = new List<RouteParameter>();
    }

    /// <summary>
    /// 添加参数
    /// </summary>
    public void AddParameter(string name, string description, bool isRequired, string defaultValue = null, string validationRule = null)
    {
        var parameter = new RouteParameter(name, description, isRequired, defaultValue);
        _parameters.Add(parameter);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新模板
    /// </summary>
    public void Update(
        string name,
        string description,
        string pathPattern,
        string targetType,
        string defaultResponseType,
        string defaultResponseTemplate,
        bool requiresReview)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("模板名称不能为空", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(pathPattern))
        {
            throw new ArgumentException("路径模式不能为空", nameof(pathPattern));
        }

        if (string.IsNullOrWhiteSpace(targetType))
        {
            throw new ArgumentException("目标类型不能为空", nameof(targetType));
        }

        if (string.IsNullOrWhiteSpace(defaultResponseType))
        {
            throw new ArgumentException("默认响应类型不能为空", nameof(defaultResponseType));
        }

        Name = name;
        Description = description ?? "";
        PathPattern = pathPattern;
        TargetType = targetType;
        DefaultResponseType = defaultResponseType;
        DefaultResponseTemplate = defaultResponseTemplate ?? "";
        RequiresReview = requiresReview;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 清空所有参数
    /// </summary>
    public void ClearParameters()
    {
        _parameters.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();

        if (string.IsNullOrWhiteSpace(Name))
        {
            result.AddError(nameof(Name), "模板名称不能为空");
        }
        else if (Name.Length > 100)
        {
            result.AddError(nameof(Name), "模板名称不能超过100个字符");
        }

        if (string.IsNullOrWhiteSpace(PathPattern))
        {
            result.AddError(nameof(PathPattern), "路径模式不能为空");
        }
        else if (PathPattern.Length > 200)
        {
            result.AddError(nameof(PathPattern), "路径模式不能超过200个字符");
        }

        if (string.IsNullOrWhiteSpace(TargetType))
        {
            result.AddError(nameof(TargetType), "目标类型不能为空");
        }
        else if (TargetType.Length > 50)
        {
            result.AddError(nameof(TargetType), "目标类型不能超过50个字符");
        }

        if (string.IsNullOrWhiteSpace(DefaultResponseType))
        {
            result.AddError(nameof(DefaultResponseType), "默认响应类型不能为空");
        }
        else if (DefaultResponseType.Length > 20)
        {
            result.AddError(nameof(DefaultResponseType), "默认响应类型不能超过20个字符");
        }

        if (DefaultResponseTemplate != null && DefaultResponseTemplate.Length > 10000)
        {
            result.AddError(nameof(DefaultResponseTemplate), "默认响应模板不能超过10000个字符");
        }

        return result;
    }
}