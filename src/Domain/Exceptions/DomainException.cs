using System;

namespace Domain.Exceptions
{
    /// <summary>
    /// 领域异常基类
    /// </summary>
    public class DomainException : Exception
    {
        /// <summary>
        /// 获取异常代码
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// 是否可重试
        /// </summary>
        public bool IsRetryable { get; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="message">异常消息</param>
        /// <param name="code">异常代码</param>
        /// <param name="isRetryable">是否可重试</param>
        public DomainException(string message, string code = "DOMAIN_ERROR", bool isRetryable = false)
            : base(message)
        {
            Code = code;
            IsRetryable = isRetryable;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="message">异常消息</param>
        /// <param name="innerException">内部异常</param>
        /// <param name="code">异常代码</param>
        /// <param name="isRetryable">是否可重试</param>
        public DomainException(string message, Exception innerException, string code = "DOMAIN_ERROR", bool isRetryable = false)
            : base(message, innerException)
        {
            Code = code;
            IsRetryable = isRetryable;
        }
    }
}