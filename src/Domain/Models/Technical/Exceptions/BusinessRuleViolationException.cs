using System;

namespace GodApi.Domain.Models.Technical.Exceptions;

/// <summary>
/// 业务规则违反异常
/// </summary>
public class BusinessRuleViolationException : DomainException
{
    /// <summary>
    /// 规则名称
    /// </summary>
    public string RuleName { get; }
    
    /// <summary>
    /// 初始化业务规则违反异常
    /// </summary>
    /// <param name="message">异常消息</param>
    public BusinessRuleViolationException(string message)
        : base(message, "BUSINESS_RULE_VIOLATION", false)
    {
    }
    
    /// <summary>
    /// 初始化业务规则违反异常
    /// </summary>
    /// <param name="ruleName">规则名称</param>
    /// <param name="message">异常消息</param>
    public BusinessRuleViolationException(string ruleName, string message)
        : base(message, "BUSINESS_RULE_VIOLATION", false)
    {
        RuleName = ruleName;
    }
    
    /// <summary>
    /// 初始化业务规则违反异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    public BusinessRuleViolationException(string message, Exception innerException)
        : base(message, innerException, "BUSINESS_RULE_VIOLATION", false)
    {
    }
} 