using System;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 资源未找到异常
/// </summary>
public class ResourceNotFoundException : ApplicationException
{
    /// <summary>
    /// 资源类型
    /// </summary>
    public string ResourceType { get; }
    
    /// <summary>
    /// 资源ID
    /// </summary>
    public object ResourceId { get; }
    
    /// <summary>
    /// 初始化资源未找到异常
    /// </summary>
    /// <param name="resourceType">资源类型</param>
    /// <param name="resourceId">资源ID</param>
    public ResourceNotFoundException(string resourceType, object resourceId)
        : base($"资源未找到: {resourceType} (ID: {resourceId})", "RESOURCE_NOT_FOUND")
    {
        ResourceType = resourceType;
        ResourceId = resourceId;
    }
    
    /// <summary>
    /// 从领域实体未找到异常创建资源未找到异常
    /// </summary>
    /// <param name="entityNotFoundException">领域实体未找到异常</param>
    /// <returns>资源未找到异常</returns>
    public static ResourceNotFoundException FromEntityNotFoundException(
        GodApi.Domain.Models.Technical.Exceptions.EntityNotFoundException entityNotFoundException)
    {
        return new ResourceNotFoundException(
            entityNotFoundException.EntityType?.Name ?? "未知",
            entityNotFoundException.EntityId?.ToString() ?? "未知");
    }
} 