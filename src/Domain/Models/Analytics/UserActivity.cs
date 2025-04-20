using System;
using System.Collections.Generic;
using System.Text.Json;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Auth;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Models.Analytics;

/// <summary>
/// 用户活动实体，用于追踪用户行为
/// </summary>
public class UserActivity : Entity
{
    /// <summary>
    /// 活动ID
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 用户ID（如果已登录）
    /// </summary>
    public Guid? UserId { get; private set; }

    /// <summary>
    /// 用户（如果已登录）
    /// </summary>
    public virtual User User { get; private set; }

    /// <summary>
    /// 会话ID
    /// </summary>
    public string SessionId { get; private set; }

    /// <summary>
    /// 活动类型
    /// </summary>
    public string ActivityType { get; private set; }

    /// <summary>
    /// 活动描述
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 活动发生时间
    /// </summary>
    public DateTime Timestamp { get; private set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string UserAgent { get; private set; }

    /// <summary>
    /// 页面URL
    /// </summary>
    public string PageUrl { get; private set; }

    /// <summary>
    /// 页面标题
    /// </summary>
    public string PageTitle { get; private set; }

    /// <summary>
    /// 引荐URL
    /// </summary>
    public string ReferrerUrl { get; private set; }

    /// <summary>
    /// 资源ID（如适用）
    /// </summary>
    public Guid? ResourceId { get; private set; }

    /// <summary>
    /// 资源类型（如适用）
    /// </summary>
    public string ResourceType { get; private set; }

    /// <summary>
    /// 设备类型
    /// </summary>
    public string DeviceType { get; private set; }

    /// <summary>
    /// 浏览器
    /// </summary>
    public string Browser { get; private set; }

    /// <summary>
    /// 操作系统
    /// </summary>
    public string OperatingSystem { get; private set; }

    /// <summary>
    /// 地理位置
    /// </summary>
    public string Location { get; private set; }

    /// <summary>
    /// 持续时间（秒）
    /// </summary>
    public int? Duration { get; private set; }

    /// <summary>
    /// 事件数据（JSON格式）
    /// </summary>
    public string EventData { get; private set; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool? IsSuccessful { get; private set; }

    /// <summary>
    /// 错误消息（如果有）
    /// </summary>
    public string ErrorMessage { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 私有构造函数，用于EF Core
    /// </summary>
    protected UserActivity() { }

    /// <summary>
    /// 创建用户活动
    /// </summary>
    public UserActivity(
        string sessionId,
        string activityType,
        string description,
        DateTime timestamp,
        string ipAddress,
        string userAgent,
        Guid? userId = null,
        string pageUrl = null,
        string pageTitle = null,
        string referrerUrl = null,
        Guid? resourceId = null,
        string resourceType = null,
        string deviceType = null,
        string browser = null,
        string operatingSystem = null,
        string location = null,
        int? duration = null,
        string eventData = null,
        bool? isSuccessful = null,
        string errorMessage = null)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            throw new ArgumentException("会话ID不能为空", nameof(sessionId));

        if (string.IsNullOrWhiteSpace(activityType))
            throw new ArgumentException("活动类型不能为空", nameof(activityType));

        Id = Guid.NewGuid();
        SessionId = sessionId;
        ActivityType = activityType;
        Description = description;
        Timestamp = timestamp;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        UserId = userId;
        PageUrl = pageUrl;
        PageTitle = pageTitle;
        ReferrerUrl = referrerUrl;
        ResourceId = resourceId;
        ResourceType = resourceType;
        DeviceType = deviceType;
        Browser = browser;
        OperatingSystem = operatingSystem;
        Location = location;
        Duration = duration;
        EventData = eventData;
        IsSuccessful = isSuccessful;
        ErrorMessage = errorMessage;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新活动持续时间
    /// </summary>
    public void UpdateDuration(int duration)
    {
        if (duration < 0)
            throw new ArgumentException("持续时间不能为负数", nameof(duration));

        Duration = duration;
    }

    /// <summary>
    /// 设置活动结果
    /// </summary>
    public void SetResult(bool isSuccessful, string errorMessage = null)
    {
        IsSuccessful = isSuccessful;
        ErrorMessage = isSuccessful ? null : errorMessage;
    }

    /// <summary>
    /// 更新事件数据
    /// </summary>
    public void UpdateEventData(string eventData)
    {
        EventData = eventData;
    }

    /// <summary>
    /// 创建页面访问活动
    /// </summary>
    public static UserActivity CreatePageView(
        string sessionId,
        string targetUrl,
        Guid? userId = null,
        string ipAddress = null,
        string userAgent = null,
        string geoLocation = null,
        string referrerUrl = null,
        string platform = null)
    {
        return new UserActivity(
            sessionId,
            "PageView",
            $"访问页面: {targetUrl}",
            DateTime.UtcNow,
            ipAddress,
            userAgent,
            userId,
            targetUrl,
            null, // pageTitle
            referrerUrl,
            null, // resourceId
            null, // resourceType
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            geoLocation
        );
    }

    /// <summary>
    /// 创建用户登录活动
    /// </summary>
    public static UserActivity CreateLogin(
        string sessionId,
        Guid userId,
        bool isSuccess,
        string ipAddress = null,
        string userAgent = null,
        string geoLocation = null,
        string referrerUrl = null,
        string targetUrl = null,
        string platform = null,
        string errorMessage = null)
    {
        return new UserActivity(
            sessionId,
            "Login",
            isSuccess ? "用户登录成功" : "用户登录失败",
            DateTime.UtcNow,
            ipAddress,
            userAgent,
            userId,
            targetUrl,
            null, // pageTitle
            referrerUrl,
            null, // resourceId
            null, // resourceType
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            geoLocation,
            null, // duration
            null, // eventData
            isSuccess,
            errorMessage
        );
    }

    /// <summary>
    /// 创建用户注册活动
    /// </summary>
    public static UserActivity CreateRegistration(
        string sessionId,
        Guid userId,
        bool isSuccess,
        string ipAddress = null,
        string userAgent = null,
        string geoLocation = null,
        string referrerUrl = null,
        string targetUrl = null,
        string platform = null,
        string errorMessage = null)
    {
        return new UserActivity(
            sessionId,
            "Registration",
            isSuccess ? "用户注册成功" : "用户注册失败",
            DateTime.UtcNow,
            ipAddress,
            userAgent,
            userId,
            targetUrl,
            null, // pageTitle
            referrerUrl,
            null, // resourceId
            null, // resourceType
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            geoLocation,
            null, // duration
            null, // eventData
            isSuccess,
            errorMessage
        );
    }

    /// <summary>
    /// 创建资源访问活动
    /// </summary>
    public static UserActivity CreateResourceAccess(
        string sessionId,
        Guid resourceId,
        string resourceType,
        Guid? userId = null,
        string ipAddress = null,
        string userAgent = null,
        string platform = null)
    {
        return new UserActivity(
            sessionId,
            "ResourceAccess",
            $"访问{resourceType}: {resourceId}",
            DateTime.UtcNow,
            ipAddress,
            userAgent,
            userId,
            null, // pageUrl
            null, // pageTitle
            null, // referrerUrl
            resourceId,
            resourceType,
            platform // deviceType
        );
    }

    /// <summary>
    /// 创建内容创建活动
    /// </summary>
    public static UserActivity CreateContentCreation(
        string sessionId,
        Guid userId,
        Guid resourceId,
        string resourceType,
        bool isSuccess,
        string ipAddress = null,
        string platform = null,
        string errorMessage = null)
    {
        return new UserActivity(
            sessionId,
            "ContentCreation",
            isSuccess ? $"创建{resourceType}: {resourceId}" : $"创建{resourceType}失败",
            DateTime.UtcNow,
            ipAddress,
            null, // userAgent
            userId,
            null, // pageUrl
            null, // pageTitle
            null, // referrerUrl
            resourceId,
            resourceType,
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            null, // location
            null, // duration
            null, // eventData
            isSuccess,
            errorMessage
        );
    }

    /// <summary>
    /// 创建内容更新活动
    /// </summary>
    public static UserActivity CreateContentUpdate(
        string sessionId,
        Guid userId,
        Guid resourceId,
        string resourceType,
        bool isSuccess,
        string ipAddress = null,
        string platform = null,
        string errorMessage = null)
    {
        return new UserActivity(
            sessionId,
            "ContentUpdate",
            isSuccess ? $"更新{resourceType}: {resourceId}" : $"更新{resourceType}失败",
            DateTime.UtcNow,
            ipAddress,
            null, // userAgent
            userId,
            null, // pageUrl
            null, // pageTitle
            null, // referrerUrl
            resourceId,
            resourceType,
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            null, // location
            null, // duration
            null, // eventData
            isSuccess,
            errorMessage
        );
    }

    /// <summary>
    /// 创建内容删除活动
    /// </summary>
    public static UserActivity CreateContentDeletion(
        string sessionId,
        Guid userId,
        Guid resourceId,
        string resourceType,
        bool isSuccess,
        string ipAddress = null,
        string platform = null,
        string errorMessage = null)
    {
        return new UserActivity(
            sessionId,
            "ContentDeletion",
            isSuccess ? $"删除{resourceType}: {resourceId}" : $"删除{resourceType}失败",
            DateTime.UtcNow,
            ipAddress,
            null, // userAgent
            userId,
            null, // pageUrl
            null, // pageTitle
            null, // referrerUrl
            resourceId,
            resourceType,
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            null, // location
            null, // duration
            null, // eventData
            isSuccess,
            errorMessage
        );
    }

    /// <summary>
    /// 创建API调用活动
    /// </summary>
    public static UserActivity CreateApiCall(
        string sessionId,
        string endpoint,
        string method,
        bool isSuccess,
        Guid? userId = null,
        string ipAddress = null,
        long? durationMs = null,
        string errorMessage = null)
    {
        return new UserActivity(
            sessionId,
            "ApiCall",
            isSuccess ? $"{method} {endpoint}" : $"{method} {endpoint} 失败",
            DateTime.UtcNow,
            ipAddress,
            null, // userAgent
            userId,
            null, // pageUrl
            null, // pageTitle
            null, // referrerUrl
            null, // resourceId
            "API", // resourceType
            null, // deviceType
            null, // browser
            null, // operatingSystem
            null, // location
            durationMs.HasValue ? (int?)durationMs.Value : null, // duration (convert from long? to int?)
            null, // eventData
            isSuccess,
            errorMessage
        );
    }

    /// <summary>
    /// 创建搜索活动
    /// </summary>
    public static UserActivity CreateSearch(
        string sessionId,
        string searchQuery,
        int resultsCount,
        Guid? userId = null,
        string ipAddress = null,
        string platform = null,
        long? durationMs = null)
    {
        var additionalData = new Dictionary<string, object>
        {
            { "searchQuery", searchQuery },
            { "resultsCount", resultsCount }
        };

        string serializedData = JsonSerializer.Serialize(additionalData);

        return new UserActivity(
            sessionId,
            "Search",
            $"搜索: {searchQuery}",
            DateTime.UtcNow,
            ipAddress,
            null, // userAgent
            userId,
            null, // pageUrl
            null, // pageTitle
            null, // referrerUrl
            null, // resourceId
            null, // resourceType
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            null, // location
            durationMs.HasValue ? (int?)durationMs.Value : null, // duration (convert from long? to int?)
            serializedData, // eventData
            true, // isSuccessful
            null // errorMessage
        );
    }

    /// <summary>
    /// 创建自定义活动
    /// </summary>
    public static UserActivity CreateCustomActivity(
        string activityType,
        string sessionId,
        string description,
        Guid? userId = null,
        string ipAddress = null,
        string platform = null,
        Guid? resourceId = null,
        string resourceType = null,
        bool isSuccess = true,
        string errorMessage = null,
        Dictionary<string, object> additionalData = null)
    {
        string serializedData = null;
        if (additionalData != null && additionalData.Count > 0)
        {
            serializedData = JsonSerializer.Serialize(additionalData);
        }

        return new UserActivity(
            sessionId,
            activityType,
            description,
            DateTime.UtcNow,
            ipAddress,
            null, // userAgent
            userId,
            null, // pageUrl
            null, // pageTitle
            null, // referrerUrl
            resourceId,
            resourceType,
            platform, // deviceType
            null, // browser
            null, // operatingSystem
            null, // location
            null, // duration
            serializedData, // eventData
            isSuccess,
            errorMessage
        );
    }

    /// <summary>
    /// 添加额外数据
    /// </summary>
    /// <param name="key">数据键</param>
    /// <param name="value">数据值</param>
    public void AddAdditionalData(string key, object value)
    {
        if (string.IsNullOrEmpty(key)) return;

        try
        {
            var data = string.IsNullOrEmpty(EventData) || EventData == "{}"
                ? new Dictionary<string, object>()
                : JsonSerializer.Deserialize<Dictionary<string, object>>(EventData);

            data[key] = value;
            EventData = JsonSerializer.Serialize(data);
        }
        catch
        {
            // 如果解析失败，则创建新的额外数据
            EventData = $"{{\"{key}\":{JsonSerializer.Serialize(value)}}}";
        }
    }
}