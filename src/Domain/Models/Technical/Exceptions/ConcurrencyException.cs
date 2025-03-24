using System;

namespace GodApi.Domain.Models.Technical.Exceptions;

/// <summary>
/// 并发异常
/// </summary>
public class ConcurrencyException : DomainException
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
    /// 初始化并发异常
    /// </summary>
    /// <param name="message">异常消息</param>
    public ConcurrencyException(string message)
        : base(message, "CONCURRENCY_ERROR", true)
    {
    }
    
    /// <summary>
    /// 初始化并发异常
    /// </summary>
    /// <param name="entityType">实体类型</param>
    /// <param name="entityId">实体ID</param>
    public ConcurrencyException(Type entityType, object entityId)
        : base($"实体{entityType.Name}(ID: {entityId})的数据已被其他用户修改，请重新获取最新数据后再进行操作", 
               "CONCURRENCY_ERROR", true)
    {
        EntityType = entityType;
        EntityId = entityId;
    }
    
    /// <summary>
    /// 创建并发异常
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <param name="entityId">实体ID</param>
    /// <returns>并发异常</returns>
    public static ConcurrencyException For<TEntity>(object entityId)
    {
        return new ConcurrencyException(typeof(TEntity), entityId);
    }
} 