using System;
using System.Collections.Generic;
using System.Linq;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 角色实体
/// </summary>
public class Role : ValidationEntity
{
    private List<Permission> _permissions;
    
    /// <summary>
    /// 角色名称
    /// </summary>
    public string Name { get; private set; }
    
    /// <summary>
    /// 角色描述
    /// </summary>
    public string Description { get; private set; }
    
    /// <summary>
    /// 是否为系统角色
    /// </summary>
    public bool IsSystem { get; private set; }
    
    /// <summary>
    /// 权限列表
    /// </summary>
    public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// 创建角色（供ORM使用）
    /// </summary>
    protected Role()
    {
        _permissions = new List<Permission>();
    }
    
    /// <summary>
    /// 创建角色
    /// </summary>
    /// <param name="name">角色名称</param>
    /// <param name="description">角色描述</param>
    /// <param name="isSystem">是否为系统角色</param>
    /// <param name="permissions">权限列表</param>
    public Role(string name, string description, bool isSystem = false, IEnumerable<Permission> permissions = null)
    {
        Name = name;
        Description = description;
        IsSystem = isSystem;
        _permissions = permissions?.ToList() ?? new List<Permission>();
        CreatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("创建角色失败，请检查输入数据");
    }

    /// <summary>
    /// 更新角色信息
    /// </summary>
    /// <param name="description">角色描述</param>
    public void Update(string description)
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("系统角色不能被修改");
        }
        
        Description = description;
        UpdatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("更新角色信息失败，请检查输入数据");
    }

    /// <summary>
    /// 添加权限
    /// </summary>
    /// <param name="permission">权限</param>
    public void AddPermission(Permission permission)
    {
        if (permission == null)
        {
            throw new ArgumentNullException(nameof(permission));
        }
        
        if (!_permissions.Any(p => p.Name == permission.Name))
        {
            _permissions.Add(permission);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 移除权限
    /// </summary>
    /// <param name="permissionName">权限名称</param>
    public void RemovePermission(string permissionName)
    {
        var permission = _permissions.FirstOrDefault(p => p.Name == permissionName);
        if (permission != null)
        {
            _permissions.Remove(permission);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 检查是否拥有权限
    /// </summary>
    /// <param name="permissionName">权限名称</param>
    /// <returns>是否拥有权限</returns>
    public bool HasPermission(string permissionName)
    {
        return _permissions.Any(p => p.Name == permissionName);
    }

    /// <summary>
    /// 验证角色
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = new ValidationResult();
        
        // 验证角色名称
        if (string.IsNullOrEmpty(Name))
        {
            result.AddError(nameof(Name), "角色名称不能为空");
        }
        else if (Name.Length > 50)
        {
            result.AddError(nameof(Name), "角色名称不能超过50个字符");
        }
        
        // 验证角色描述
        if (string.IsNullOrEmpty(Description))
        {
            result.AddError(nameof(Description), "角色描述不能为空");
        }
        else if (Description.Length > 500)
        {
            result.AddError(nameof(Description), "角色描述不能超过500个字符");
        }
        
        return result;
    }
} 