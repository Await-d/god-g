using GodApi.Domain.Models.Technical.Exceptions;

namespace GodApi.Domain.Models.Technical.Rules;

/// <summary>
/// 业务规则检查器
/// </summary>
public static class BusinessRuleChecker
{
    /// <summary>
    /// 检查业务规则
    /// </summary>
    /// <param name="rule">业务规则</param>
    /// <exception cref="BusinessRuleViolationException">业务规则违反异常</exception>
    public static void Check(IBusinessRule rule)
    {
        if (!rule.IsSatisfiedBy())
        {
            throw new BusinessRuleViolationException(rule.GetType().Name, rule.Message);
        }
    }
    
    /// <summary>
    /// 检查业务规则
    /// </summary>
    /// <param name="rule">业务规则</param>
    /// <param name="errorMessage">错误消息</param>
    /// <exception cref="BusinessRuleViolationException">业务规则违反异常</exception>
    public static void Check(IBusinessRule rule, string errorMessage)
    {
        if (!rule.IsSatisfiedBy())
        {
            throw new BusinessRuleViolationException(rule.GetType().Name, errorMessage);
        }
    }
} 