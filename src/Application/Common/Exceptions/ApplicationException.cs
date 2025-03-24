using System;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 应用层异常基类
/// </summary>
public abstract class ApplicationException : Exception
{
    /// <summary>
    /// 异常代码
    /// </summary>
    public string Code { get; }
    
    /// <summary>
    /// 初始化应用层异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="code">异常代码</param>
    protected ApplicationException(string message, string code = null)
        : base(message)
    {
        Code = code ?? GetType().Name;
    }
    
    /// <summary>
    /// 初始化应用层异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    /// <param name="code">异常代码</param>
    protected ApplicationException(string message, Exception innerException, string code = null)
        : base(message, innerException)
    {
        Code = code ?? GetType().Name;
    }
} 