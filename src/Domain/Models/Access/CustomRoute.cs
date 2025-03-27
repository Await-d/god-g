using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 自定义路由模型
/// </summary>
public class CustomRoute : ValidationEntity
{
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
    public string Description { get; private set; }
    
    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; private set; }
    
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
    private CustomRoute() { }
    
    /// <summary>
    /// 创建新的自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="name">路由名称</param>
    /// <param name="path">路由路径</param>
    /// <param name="target">目标URL或处理程序</param>
    /// <param name="description">路由描述</param>
    public CustomRoute(Guid userId, string name, string path, string target, string description = "")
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
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 更新路由信息
    /// </summary>
    /// <param name="name">路由名称</param>
    /// <param name="path">路由路径</param>
    /// <param name="target">目标URL或处理程序</param>
    /// <param name="description">路由描述</param>
    public void Update(string name, string path, string target, string description = "")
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
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 启用路由
    /// </summary>
    public void Activate()
    {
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
        
        return result;
    }
} 