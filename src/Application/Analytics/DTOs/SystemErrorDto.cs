using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 系统错误DTO
    /// </summary>
    public class SystemErrorDto
    {
        /// <summary>
        /// 错误ID
        /// </summary>
        public Guid ErrorId { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 错误发生时间
        /// </summary>
        public DateTime ErrorTime { get; set; }

        /// <summary>
        /// 错误严重程度：Info, Warning, Error, Critical
        /// </summary>
        public string Severity { get; set; }

        /// <summary>
        /// 错误来源
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// 用户ID（如果适用）
        /// </summary>
        public Guid? UserId { get; set; }
    }
}