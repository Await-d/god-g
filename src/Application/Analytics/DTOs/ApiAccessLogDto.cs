using System;

namespace GodApi.Application.Analytics.DTOs;

/// <summary>
/// API访问日志DTO
/// </summary>
public class ApiAccessLogDto
{
    /// <summary>
    /// 日志ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 请求时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// 用户ID（如果已登录）
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// API路径
    /// </summary>
    public string Path { get; set; }

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string Method { get; set; }

    /// <summary>
    /// 请求参数（序列化为JSON）
    /// </summary>
    public string RequestParams { get; set; }

    /// <summary>
    /// 客户端IP地址
    /// </summary>
    public string IpAddress { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string UserAgent { get; set; }

    /// <summary>
    /// HTTP状态码
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// 响应时间（毫秒）
    /// </summary>
    public double ResponseTimeMs { get; set; }

    /// <summary>
    /// 响应大小（字节）
    /// </summary>
    public long ResponseSizeBytes { get; set; }

    /// <summary>
    /// 错误消息（如果有）
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// 请求ID（用于跟踪）
    /// </summary>
    public string RequestId { get; set; }

    /// <summary>
    /// 会话ID
    /// </summary>
    public string SessionId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}