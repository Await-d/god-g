using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical.Rules;

namespace GodApi.Domain.Models.Technical;

/// <summary>
/// 实体基类
/// </summary>
public abstract class Entity
{
    private List<IDomainEvent> _domainEvents;
    
    /// <summary>
    /// 实体标识
    /// </summary>
    public Guid Id { get; protected set; }
    
    /// <summary>
    /// 领域事件集合
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents?.AsReadOnly();

    protected Entity()
    {
        Id = Guid.NewGuid();
    }

    /// <summary>
    /// 添加领域事件
    /// </summary>
    /// <param name="domainEvent">领域事件</param>
    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents ??= new List<IDomainEvent>();
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// 移除领域事件
    /// </summary>
    /// <param name="domainEvent">领域事件</param>
    protected void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents?.Remove(domainEvent);
    }

    /// <summary>
    /// 清除所有领域事件
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents?.Clear();
    }
    
    /// <summary>
    /// 检查业务规则
    /// </summary>
    /// <param name="rule">业务规则</param>
    protected static void CheckRule(IBusinessRule rule)
    {
        BusinessRuleChecker.Check(rule);
    }
    
    /// <summary>
    /// 实体相等性比较
    /// </summary>
    /// <param name="obj">比较对象</param>
    /// <returns>是否相等</returns>
    public override bool Equals(object obj)
    {
        if (obj is null)
            return false;

        if (obj is not Entity other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (Id == Guid.Empty || other.Id == Guid.Empty)
            return false;

        return Id == other.Id;
    }

    /// <summary>
    /// 重写GetHashCode方法
    /// </summary>
    /// <returns>哈希码</returns>
    public override int GetHashCode()
    {
        return (GetType().ToString() + Id).GetHashCode();
    }
    
    /// <summary>
    /// 重写ToString方法
    /// </summary>
    /// <returns>字符串表示</returns>
    public override string ToString()
    {
        return $"{GetType().Name} [Id={Id}]";
    }
    
    /// <summary>
    /// 实体相等性比较
    /// </summary>
    /// <param name="left">左操作数</param>
    /// <param name="right">右操作数</param>
    /// <returns>是否相等</returns>
    public static bool operator ==(Entity left, Entity right)
    {
        if (ReferenceEquals(left, null))
            return ReferenceEquals(right, null);
        
        return left.Equals(right);
    }
    
    /// <summary>
    /// 实体不等性比较
    /// </summary>
    /// <param name="left">左操作数</param>
    /// <param name="right">右操作数</param>
    /// <returns>是否不等</returns>
    public static bool operator !=(Entity left, Entity right)
    {
        return !(left == right);
    }
} 