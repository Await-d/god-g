using System;
using System.Collections.Generic;
using System.Linq;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;
using GodApi.Domain.Models.Route;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 自定义路由模型
/// </summary>
public class CustomRoute : ValidationEntity
{
    private List<RouteParameter> _parameters;

    /// <summary>
    /// 唯一标识符
    /// </summary>
    public new Guid Id { get; private set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 路由名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string Path { get; private set; }

    /// <summary>
    /// 目标URL或处理程序
    /// </summary>
    public string Target { get; private set; }

    /// <summary>
    /// 路由描述
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 路由参数列表
    /// </summary>
    public IReadOnlyCollection<RouteParameter> Parameters => _parameters?.AsReadOnly();

    /// <summary>
    /// 响应类型
    /// </summary>
    public string ResponseType { get; private set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    public string? ResponseTemplate { get; private set; }

    /// <summary>
    /// 审核状态
    /// </summary>
    public RouteReviewStatus ReviewStatus { get; private set; }

    /// <summary>
    /// 是否已审核通过
    /// </summary>
    public bool IsApproved => ReviewStatus == RouteReviewStatus.Approved;

    /// <summary>
    /// 是否为免费路由
    /// </summary>
    public bool IsFreeRoute { get; private set; }

    /// <summary>
    /// 免费路由信息ID
    /// </summary>
    public Guid? FreeRouteInfoId { get; private set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private CustomRoute()
    {
        _parameters = new List<RouteParameter>();
    }

    /// <summary>
    /// 创建新的自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="name">路由名称</param>
    /// <param name="path">路由路径</param>
    /// <param name="target">目标URL或处理程序</param>
    /// <param name="description">路由描述</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="responseTemplate">响应模板</param>
    /// <param name="requiresReview">是否需要审核</param>
    public CustomRoute(
        Guid userId,
        string name,
        string path,
        string target,
        string description = "",
        string responseType = "JSON",
        string responseTemplate = "{}",
        bool requiresReview = true)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("路由名称不能为空", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("路由路径不能为空", nameof(path));
        }

        if (string.IsNullOrWhiteSpace(target))
        {
            throw new ArgumentException("目标URL或处理程序不能为空", nameof(target));
        }

        Id = Guid.NewGuid();
        UserId = userId;
        Name = name;
        Path = path;
        Target = target;
        Description = description ?? "";
        ResponseType = responseType;
        ResponseTemplate = responseTemplate;
        IsActive = false; // 默认禁用，等待审核通过后激活
        ReviewStatus = requiresReview ? RouteReviewStatus.Pending : RouteReviewStatus.Approved;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        _parameters = new List<RouteParameter>();
    }

    /// <summary>
    /// 更新路由信息
    /// </summary>
    /// <param name="name">路由名称</param>
    /// <param name="path">路由路径</param>
    /// <param name="target">目标URL或处理程序</param>
    /// <param name="description">路由描述</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="responseTemplate">响应模板</param>
    /// <param name="requiresReview">是否需要审核</param>
    public void Update(
        string name,
        string path,
        string target,
        string description = "",
        string responseType = "JSON",
        string responseTemplate = "{}",
        bool requiresReview = true)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("路由名称不能为空", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("路由路径不能为空", nameof(path));
        }

        if (string.IsNullOrWhiteSpace(target))
        {
            throw new ArgumentException("目标URL或处理程序不能为空", nameof(target));
        }

        Name = name;
        Path = path;
        Target = target;
        Description = description ?? "";
        ResponseType = responseType;
        ResponseTemplate = responseTemplate;
        UpdatedAt = DateTime.UtcNow;

        // 如果需要审核，则设置为待审核状态并禁用
        if (requiresReview)
        {
            ReviewStatus = RouteReviewStatus.Pending;
            IsActive = false;
        }
    }

    /// <summary>
    /// 添加路由参数
    /// </summary>
    /// <param name="name">参数名称</param>
    /// <param name="description">参数描述</param>
    /// <param name="isRequired">是否必需</param>
    /// <param name="defaultValue">默认值</param>
    /// <param name="validationRule">验证规则</param>
    public void AddParameter(string name, string description, bool isRequired, string defaultValue = null, string validationRule = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("参数名称不能为空", nameof(name));
        }

        // 检查参数名称是否已存在
        if (_parameters.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"参数 {name} 已存在");
        }

        var parameter = new RouteParameter(name, description, isRequired, defaultValue, validationRule);
        _parameters.Add(parameter);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 移除路由参数
    /// </summary>
    /// <param name="name">参数名称</param>
    public void RemoveParameter(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("参数名称不能为空", nameof(name));
        }

        var parameter = _parameters.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (parameter != null)
        {
            _parameters.Remove(parameter);
            UpdatedAt = DateTime.UtcNow;
        }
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
    /// 启用路由
    /// </summary>
    public void Activate()
    {
        if (ReviewStatus != RouteReviewStatus.Approved)
        {
            throw new InvalidOperationException("只有审核通过的路由才能启用");
        }

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用路由
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新审核状态
    /// </summary>
    /// <param name="status">审核状态</param>
    public void UpdateReviewStatus(RouteReviewStatus status)
    {
        ReviewStatus = status;

        // 如果审核拒绝，则禁用路由
        if (status == RouteReviewStatus.Rejected)
        {
            IsActive = false;
        }

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证请求参数
    /// </summary>
    /// <param name="parameters">请求参数字典</param>
    /// <returns>验证结果</returns>
    public Dictionary<string, string> ValidateRequestParameters(Dictionary<string, string> parameters)
    {
        var errors = new Dictionary<string, string>();

        foreach (var param in _parameters)
        {
            if (!parameters.TryGetValue(param.Name, out var value))
            {
                // 参数未提供
                if (param.IsRequired)
                {
                    errors[param.Name] = $"参数 {param.Name} 是必需的";
                }
                continue;
            }

            // 验证参数值
            if (!param.ValidateValue(value))
            {
                errors[param.Name] = $"参数 {param.Name} 的值无效";
            }
        }

        return errors;
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();

        if (Id == Guid.Empty)
        {
            result.AddError(nameof(Id), "ID不能为空");
        }

        if (UserId == Guid.Empty)
        {
            result.AddError(nameof(UserId), "用户ID不能为空");
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            result.AddError(nameof(Name), "路由名称不能为空");
        }
        else if (Name.Length > 100)
        {
            result.AddError(nameof(Name), "路由名称不能超过100个字符");
        }

        if (string.IsNullOrWhiteSpace(Path))
        {
            result.AddError(nameof(Path), "路由路径不能为空");
        }
        else if (Path.Length > 200)
        {
            result.AddError(nameof(Path), "路由路径不能超过200个字符");
        }

        if (string.IsNullOrWhiteSpace(Target))
        {
            result.AddError(nameof(Target), "目标URL或处理程序不能为空");
        }
        else if (Target.Length > 500)
        {
            result.AddError(nameof(Target), "目标URL或处理程序不能超过500个字符");
        }

        if (Description != null && Description.Length > 500)
        {
            result.AddError(nameof(Description), "路由描述不能超过500个字符");
        }

        if (string.IsNullOrWhiteSpace(ResponseType))
        {
            result.AddError(nameof(ResponseType), "响应类型不能为空");
        }

        if (ResponseTemplate != null && ResponseTemplate.Length > 10000)
        {
            result.AddError(nameof(ResponseTemplate), "响应模板不能超过10000个字符");
        }

        return result;
    }

    /// <summary>
    /// 设置为免费路由
    /// </summary>
    /// <param name="freeRouteInfoId">免费路由信息ID</param>
    public void SetAsFreeRoute(Guid freeRouteInfoId)
    {
        if (freeRouteInfoId == Guid.Empty)
        {
            throw new ArgumentException("免费路由信息ID不能为空", nameof(freeRouteInfoId));
        }

        IsFreeRoute = true;
        FreeRouteInfoId = freeRouteInfoId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 取消免费路由
    /// </summary>
    public void CancelFreeRoute()
    {
        IsFreeRoute = false;
        FreeRouteInfoId = null;
        UpdatedAt = DateTime.UtcNow;
    }
}