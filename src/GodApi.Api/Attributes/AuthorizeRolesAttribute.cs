using Microsoft.AspNetCore.Authorization;
using System;

namespace GodApi.Api.Attributes;

/// <summary>
/// 授权角色特性，用于控制器或操作方法的角色访问权限
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class AuthorizeRolesAttribute : AuthorizeAttribute
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="roles">角色列表</param>
    public AuthorizeRolesAttribute(params string[] roles)
    {
        Roles = string.Join(",", roles);
    }
}