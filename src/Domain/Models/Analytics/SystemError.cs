using System;

namespace GodApi.Domain.Models.Analytics
{
    /// <summary>
    /// 系统错误数据
    /// </summary>
    public class SystemError
    {
        /// <summary>
        /// 错误ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 错误类型
        /// </summary>
        public string ErrorType { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 源
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// 堆栈跟踪
        /// </summary>
        public string StackTrace { get; set; }

        /// <summary>
        /// 用户ID（如果有）
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 会话ID（如果有）
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// 请求URL
        /// </summary>
        public string RequestUrl { get; set; }

        /// <summary>
        /// HTTP状态码
        /// </summary>
        public int? StatusCode { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        public string RequestPath { get; set; }

        /// <summary>
        /// 请求方法
        /// </summary>
        public string RequestMethod { get; set; }
    }
}