using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Analytics;

/// <summary>
/// API访问日志实体
/// </summary>
public class ApiAccessLog : Entity
{
    /// <summary>
    /// 日志ID
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 请求时间戳
    /// </summary>
    public DateTime Timestamp { get; private set; }

    /// <summary>
    /// 用户ID（如果已登录）
    /// </summary>
    public Guid? UserId { get; private set; }

    /// <summary>
    /// API令牌ID（如果使用了API令牌）
    /// </summary>
    public Guid? ApiTokenId { get; private set; }

    /// <summary>
    /// API路径
    /// </summary>
    public string Path { get; private set; }

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string Method { get; private set; }

    /// <summary>
    /// 请求参数（序列化为JSON）
    /// </summary>
    public string RequestParams { get; private set; }

    /// <summary>
    /// 响应体（序列化为JSON）
    /// </summary>
    public string ResponseBody { get; private set; }

    /// <summary>
    /// 客户端IP地址
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string UserAgent { get; private set; }

    /// <summary>
    /// 国家代码
    /// </summary>
    public string CountryCode { get; private set; }

    /// <summary>
    /// HTTP状态码
    /// </summary>
    public int StatusCode { get; private set; }

    /// <summary>
    /// 是否成功请求
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// 响应时间（毫秒）
    /// </summary>
    public double ResponseTimeMs { get; private set; }

    /// <summary>
    /// 响应大小（字节）
    /// </summary>
    public long ResponseSizeBytes { get; private set; }

    /// <summary>
    /// 错误消息（如果有）
    /// </summary>
    public string ErrorMessage { get; private set; }

    /// <summary>
    /// 请求ID（用于跟踪）
    /// </summary>
    public string RequestId { get; private set; }

    /// <summary>
    /// 会话ID
    /// </summary>
    public string SessionId { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 私有构造函数，用于EF Core
    /// </summary>
    protected ApiAccessLog() { }

    /// <summary>
    /// 创建API访问日志
    /// </summary>
    /// <param name="requestPath">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="statusCode">状态码</param>
    /// <param name="responseTime">响应时间(毫秒)</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userId">用户ID</param>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="requestBody">请求体</param>
    /// <param name="responseBody">响应体</param>
    /// <param name="errorMessage">错误信息</param>
    /// <param name="countryCode">国家代码</param>
    /// <param name="timestamp">时间戳</param>
    public ApiAccessLog(
        string requestPath,
        string method,
        int statusCode,
        long responseTime,
        string userAgent = null,
        string ipAddress = null,
        Guid? userId = null,
        Guid? apiTokenId = null,
        string requestBody = null,
        string responseBody = null,
        string errorMessage = null,
        string countryCode = null,
        DateTime? timestamp = null)
    {
        if (string.IsNullOrWhiteSpace(requestPath))
            throw new ArgumentException("请求路径不能为空", nameof(requestPath));

        if (string.IsNullOrWhiteSpace(method))
            throw new ArgumentException("HTTP方法不能为空", nameof(method));

        Id = Guid.NewGuid();
        Path = requestPath;
        Method = method;
        StatusCode = statusCode;
        ResponseTimeMs = responseTime;
        UserAgent = userAgent;
        IpAddress = ipAddress;
        UserId = userId;
        ApiTokenId = apiTokenId;
        RequestParams = requestBody;
        ResponseBody = responseBody;
        ErrorMessage = errorMessage;
        CountryCode = countryCode;
        Timestamp = timestamp ?? DateTime.UtcNow;
        IsSuccess = statusCode >= 200 && statusCode < 400;
    }
}