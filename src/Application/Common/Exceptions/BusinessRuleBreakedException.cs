using System;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 业务规则违反异常
/// </summary>
public class BusinessRuleBreakedException : ApplicationException
{
    /// <summary>
    /// 规则名称
    /// </summary>
    public string RuleName { get; }
    
    /// <summary>
    /// 初始化业务规则违反异常
    /// </summary>
    /// <param name="message">异常消息</param>
    public BusinessRuleBreakedException(string message)
        : base(message, "BUSINESS_RULE_BROKEN")
    {
    }
    
    /// <summary>
    /// 初始化业务规则违反异常
    /// </summary>
    /// <param name="ruleName">规则名称</param>
    /// <param name="message">异常消息</param>
    public BusinessRuleBreakedException(string ruleName, string message)
        : base(message, "BUSINESS_RULE_BROKEN")
    {
        RuleName = ruleName;
    }
    
    /// <summary>
    /// 从领域业务规则违反异常创建业务规则违反异常
    /// </summary>
    /// <param name="domainException">领域业务规则违反异常</param>
    /// <returns>业务规则违反异常</returns>
    public static BusinessRuleBreakedException FromDomainException(
        GodApi.Domain.Models.Technical.Exceptions.BusinessRuleViolationException domainException)
    {
        return new BusinessRuleBreakedException(
            domainException.RuleName,
            domainException.Message);
    }
} 