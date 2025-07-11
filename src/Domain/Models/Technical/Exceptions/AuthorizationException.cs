using System;

namespace GodApi.Domain.Models.Technical.Exceptions;

/// <summary>
/// 授权异常
/// </summary>
public class AuthorizationException : DomainException
{
    /// <summary>
    /// 所需权限
    /// </summary>
    public string RequiredPermission { get; }
    
    /// <summary>
    /// 资源类型
    /// </summary>
    public string ResourceType { get; }
    
    /// <summary>
    /// 资源ID
    /// </summary>
    public object ResourceId { get; }
    
    /// <summary>
    /// 初始化授权异常
    /// </summary>
    /// <param name="message">异常消息</param>
    public AuthorizationException(string message)
        : base(message, "AUTHORIZATION_ERROR", false)
    {
    }
    
    /// <summary>
    /// 初始化授权异常
    /// </summary>
    /// <param name="requiredPermission">所需权限</param>
    /// <param name="resourceType">资源类型</param>
    /// <param name="resourceId">资源ID</param>
    public AuthorizationException(string requiredPermission, string resourceType, object resourceId)
        : base($"没有执行操作 '{requiredPermission}' 的权限，资源类型: {resourceType}, 资源ID: {resourceId}",
              "AUTHORIZATION_ERROR", false)
    {
        RequiredPermission = requiredPermission;
        ResourceType = resourceType;
        ResourceId = resourceId;
    }
    
    /// <summary>
    /// 创建授权异常
    /// </summary>
    /// <param name="resourceType">资源类型</param>
    /// <param name="resourceId">资源ID</param>
    /// <param name="requiredPermission">所需权限</param>
    /// <returns>授权异常</returns>
    public static AuthorizationException NoPermission(string resourceType, object resourceId, string requiredPermission)
    {
        return new AuthorizationException(requiredPermission, resourceType, resourceId);
    }
} 