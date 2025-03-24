using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 权限实体
/// </summary>
public class Permission : ValidationEntity
{
    /// <summary>
    /// 权限名称
    /// </summary>
    public string Name { get; private set; }
    
    /// <summary>
    /// 权限描述
    /// </summary>
    public string Description { get; private set; }
    
    /// <summary>
    /// 资源类型
    /// </summary>
    public string ResourceType { get; private set; }
    
    /// <summary>
    /// 操作类型
    /// </summary>
    public string ActionType { get; private set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// 创建权限（供ORM使用）
    /// </summary>
    protected Permission()
    {
    }
    
    /// <summary>
    /// 创建权限
    /// </summary>
    /// <param name="name">权限名称</param>
    /// <param name="description">权限描述</param>
    /// <param name="resourceType">资源类型</param>
    /// <param name="actionType">操作类型</param>
    public Permission(string name, string description, string resourceType, string actionType)
    {
        Name = name;
        Description = description;
        ResourceType = resourceType;
        ActionType = actionType;
        CreatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("创建权限失败，请检查输入数据");
    }

    /// <summary>
    /// 更新权限信息
    /// </summary>
    /// <param name="description">权限描述</param>
    public void Update(string description)
    {
        Description = description;
        UpdatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("更新权限信息失败，请检查输入数据");
    }

    /// <summary>
    /// 验证权限
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = new ValidationResult();
        
        // 验证权限名称
        if (string.IsNullOrEmpty(Name))
        {
            result.AddError(nameof(Name), "权限名称不能为空");
        }
        else if (Name.Length > 100)
        {
            result.AddError(nameof(Name), "权限名称不能超过100个字符");
        }
        
        // 验证权限描述
        if (string.IsNullOrEmpty(Description))
        {
            result.AddError(nameof(Description), "权限描述不能为空");
        }
        else if (Description.Length > 500)
        {
            result.AddError(nameof(Description), "权限描述不能超过500个字符");
        }
        
        // 验证资源类型
        if (string.IsNullOrEmpty(ResourceType))
        {
            result.AddError(nameof(ResourceType), "资源类型不能为空");
        }
        else if (ResourceType.Length > 50)
        {
            result.AddError(nameof(ResourceType), "资源类型不能超过50个字符");
        }
        
        // 验证操作类型
        if (string.IsNullOrEmpty(ActionType))
        {
            result.AddError(nameof(ActionType), "操作类型不能为空");
        }
        else if (ActionType.Length > 50)
        {
            result.AddError(nameof(ActionType), "操作类型不能超过50个字符");
        }
        
        return result;
    }
} 