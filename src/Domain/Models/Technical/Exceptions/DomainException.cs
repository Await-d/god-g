using System;

namespace GodApi.Domain.Models.Technical.Exceptions;

/// <summary>
/// 领域异常基类
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// 异常代码
    /// </summary>
    public string Code { get; }
    
    /// <summary>
    /// 是否可重试
    /// </summary>
    public bool IsRetryable { get; }

    /// <summary>
    /// 初始化领域异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="code">异常代码</param>
    /// <param name="isRetryable">是否可重试</param>
    protected DomainException(string message, string code = null, bool isRetryable = false)
        : base(message)
    {
        Code = code ?? GetType().Name;
        IsRetryable = isRetryable;
    }
    
    /// <summary>
    /// 初始化领域异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    /// <param name="code">异常代码</param>
    /// <param name="isRetryable">是否可重试</param>
    protected DomainException(string message, Exception innerException, string code = null, bool isRetryable = false)
        : base(message, innerException)
    {
        Code = code ?? GetType().Name;
        IsRetryable = isRetryable;
    }
} 