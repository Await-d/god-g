using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 用户实体
/// </summary>
public class User : ValidationEntity
{
    private List<Role> _roles;
    
    /// <summary>
    /// 用户名
    /// </summary>
    public string Username { get; private set; }
    
    /// <summary>
    /// 邮箱
    /// </summary>
    public string Email { get; private set; }
    
    /// <summary>
    /// 是否已验证邮箱
    /// </summary>
    public bool IsEmailVerified { get; private set; }
    
    /// <summary>
    /// 密码哈希
    /// </summary>
    public string PasswordHash { get; private set; }
    
    /// <summary>
    /// 角色列表
    /// </summary>
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();
    
    /// <summary>
    /// 最后登录时间
    /// </summary>
    public DateTime? LastLoginAt { get; private set; }
    
    /// <summary>
    /// 用户状态
    /// </summary>
    public UserStatus Status { get; private set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// 创建用户（供ORM使用）
    /// </summary>
    protected User()
    {
        _roles = new List<Role>();
    }
    
    /// <summary>
    /// 创建用户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="email">邮箱</param>
    /// <param name="passwordHash">密码哈希</param>
    /// <param name="roles">角色列表</param>
    public User(string username, string email, string passwordHash, IEnumerable<Role> roles = null)
    {
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        _roles = roles?.ToList() ?? new List<Role>();
        IsEmailVerified = false;
        Status = UserStatus.Active;
        CreatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("创建用户失败，请检查输入数据");
    }

    /// <summary>
    /// 更新用户信息
    /// </summary>
    /// <param name="email">邮箱</param>
    public void Update(string email)
    {
        if (Status != UserStatus.Active)
        {
            throw new InvalidOperationException("用户状态不是活跃状态，无法更新信息");
        }
        
        Email = email;
        UpdatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("更新用户信息失败，请检查输入数据");
    }

    /// <summary>
    /// 更新密码
    /// </summary>
    /// <param name="passwordHash">密码哈希</param>
    public void UpdatePassword(string passwordHash)
    {
        if (Status != UserStatus.Active)
        {
            throw new InvalidOperationException("用户状态不是活跃状态，无法更新密码");
        }
        
        if (string.IsNullOrEmpty(passwordHash))
        {
            throw new ArgumentException("密码哈希不能为空", nameof(passwordHash));
        }
        
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证邮箱
    /// </summary>
    public void VerifyEmail()
    {
        IsEmailVerified = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 添加角色
    /// </summary>
    /// <param name="role">角色</param>
    public void AddRole(Role role)
    {
        if (role == null)
        {
            throw new ArgumentNullException(nameof(role));
        }
        
        if (!_roles.Any(r => r.Name == role.Name))
        {
            _roles.Add(role);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 移除角色
    /// </summary>
    /// <param name="roleName">角色名称</param>
    public void RemoveRole(string roleName)
    {
        var role = _roles.FirstOrDefault(r => r.Name == roleName);
        if (role != null)
        {
            _roles.Remove(role);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 禁用用户
    /// </summary>
    /// <param name="reason">禁用原因</param>
    public void Disable(string reason)
    {
        if (string.IsNullOrEmpty(reason))
        {
            throw new ArgumentException("禁用原因不能为空", nameof(reason));
        }
        
        Status = UserStatus.Disabled;
        UpdatedAt = DateTime.UtcNow;
        
        // 添加用户禁用事件
        var userDisabledEvent = new UserDisabledEvent(Id, reason);
        AddDomainEvent(userDisabledEvent);
    }

    /// <summary>
    /// 启用用户
    /// </summary>
    public void Enable()
    {
        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;
        
        // 添加用户启用事件
        var userEnabledEvent = new UserEnabledEvent(Id);
        AddDomainEvent(userEnabledEvent);
    }

    /// <summary>
    /// 记录登录
    /// </summary>
    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证用户
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = new ValidationResult();
        
        // 验证用户名
        if (string.IsNullOrEmpty(Username))
        {
            result.AddError(nameof(Username), "用户名不能为空");
        }
        else if (Username.Length < 3)
        {
            result.AddError(nameof(Username), "用户名不能少于3个字符");
        }
        else if (Username.Length > 50)
        {
            result.AddError(nameof(Username), "用户名不能超过50个字符");
        }
        else if (!Regex.IsMatch(Username, @"^[a-zA-Z0-9_-]+$"))
        {
            result.AddError(nameof(Username), "用户名只能包含字母、数字、下划线和连字符");
        }
        
        // 验证邮箱
        if (string.IsNullOrEmpty(Email))
        {
            result.AddError(nameof(Email), "邮箱不能为空");
        }
        else if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            result.AddError(nameof(Email), "邮箱格式不正确");
        }
        
        // 验证密码哈希
        if (string.IsNullOrEmpty(PasswordHash))
        {
            result.AddError(nameof(PasswordHash), "密码哈希不能为空");
        }
        
        return result;
    }
}

/// <summary>
/// 用户禁用事件
/// </summary>
public class UserDisabledEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }
    
    /// <summary>
    /// 禁用原因
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// 初始化用户禁用事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="reason">禁用原因</param>
    public UserDisabledEvent(Guid userId, string reason)
    {
        UserId = userId;
        Reason = reason;
    }
}

/// <summary>
/// 用户启用事件
/// </summary>
public class UserEnabledEvent : DomainEvent
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// 初始化用户启用事件
    /// </summary>
    /// <param name="userId">用户ID</param>
    public UserEnabledEvent(Guid userId)
    {
        UserId = userId;
    }
}

/// <summary>
/// 用户状态
/// </summary>
public enum UserStatus
{
    /// <summary>
    /// 活跃
    /// </summary>
    Active = 0,
    
    /// <summary>
    /// 禁用
    /// </summary>
    Disabled = 1,
    
    /// <summary>
    /// 已删除
    /// </summary>
    Deleted = 2
} 