using System;

namespace GodApi.Domain.Models.Technical.Exceptions;

/// <summary>
/// 实体未找到异常
/// </summary>
public class EntityNotFoundException : DomainException
{
    /// <summary>
    /// 实体类型
    /// </summary>
    public Type EntityType { get; }
    
    /// <summary>
    /// 实体ID
    /// </summary>
    public object EntityId { get; }
    
    /// <summary>
    /// 初始化实体未找到异常
    /// </summary>
    /// <param name="entityType">实体类型</param>
    /// <param name="entityId">实体ID</param>
    public EntityNotFoundException(Type entityType, object entityId)
        : base($"未找到{entityType.Name}实体，ID: {entityId}", "ENTITY_NOT_FOUND", false)
    {
        EntityType = entityType;
        EntityId = entityId;
    }
    
    /// <summary>
    /// 初始化实体未找到异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="entityType">实体类型</param>
    /// <param name="entityId">实体ID</param>
    public EntityNotFoundException(string message, Type entityType, object entityId)
        : base(message, "ENTITY_NOT_FOUND", false)
    {
        EntityType = entityType;
        EntityId = entityId;
    }
    
    /// <summary>
    /// 创建实体未找到异常
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <param name="entityId">实体ID</param>
    /// <returns>实体未找到异常</returns>
    public static EntityNotFoundException For<TEntity>(object entityId)
    {
        return new EntityNotFoundException(typeof(TEntity), entityId);
    }
} 