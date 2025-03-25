using System.Collections.Generic;

namespace GodApi.Api.Models.Responses;

/// <summary>
/// 用户信息
/// </summary>
public class UserInfoVo
{
    /// <summary>
    /// 用户名
    /// </summary>
    public string Username { get; set; }
    
    /// <summary>
    /// 邮箱
    /// </summary>
    public string Email { get; set; }
    
    /// <summary>
    /// 角色列表
    /// </summary>
    public List<string> Roles { get; set; } = new List<string>();
} 