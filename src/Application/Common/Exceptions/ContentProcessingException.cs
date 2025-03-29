using System;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 内容处理异常
/// </summary>
public class ContentProcessingException : ApplicationException
{
    /// <summary>
    /// 初始化内容处理异常
    /// </summary>
    /// <param name="message">异常消息</param>
    public ContentProcessingException(string message)
        : base(message, "CONTENT_PROCESSING_ERROR")
    {
    }

    /// <summary>
    /// 初始化内容处理异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="innerException">内部异常</param>
    public ContentProcessingException(string message, Exception innerException)
        : base(message, innerException, "CONTENT_PROCESSING_ERROR")
    {
    }
}