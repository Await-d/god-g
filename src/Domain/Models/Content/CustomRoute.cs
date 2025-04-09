using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 自定义路由
/// </summary>
public class CustomRoute : Entity, IAuditableEntity
{
    /// <summary>
    /// 路由名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    public string Path { get; private set; }

    /// <summary>
    /// 响应类型
    /// </summary>
    public CustomRouteResponseType ResponseType { get; private set; }

    /// <summary>
    /// 目标类型
    /// </summary>
    public CustomRouteTargetType TargetType { get; private set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; private set; }

    /// <summary>
    /// 分类
    /// </summary>
    public MediaCategory? Category { get; private set; }

    /// <summary>
    /// 目标URL
    /// </summary>
    public string? TargetUrl { get; private set; }

    /// <summary>
    /// 直接内容
    /// </summary>
    public string? Content { get; private set; }

    /// <summary>
    /// 是否随机返回内容
    /// </summary>
    public bool IsRandom { get; private set; }

    /// <summary>
    /// 缓存时间（秒）
    /// </summary>
    public int CacheSeconds { get; private set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 创建者
    /// </summary>
    public User? User { get; private set; }

    /// <summary>
    /// 访问控制
    /// </summary>
    public RouteAccessControl AccessControl { get; private set; }

    /// <summary>
    /// 访问密码
    /// </summary>
    public string? AccessPassword { get; private set; }

    /// <summary>
    /// 访问次数限制
    /// </summary>
    public int AccessLimit { get; private set; }

    /// <summary>
    /// 当前访问次数
    /// </summary>
    public int AccessCount { get; private set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    public string? ResponseTemplate { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 自定义路由参数集合
    /// </summary>
    public ICollection<CustomRouteParameter> Parameters { get; private set; } = new List<CustomRouteParameter>();

    /// <summary>
    /// 自定义路由过滤器
    /// </summary>
    public CustomRouteFilter? Filter { get; private set; }

    /// <summary>
    /// 自定义路由响应策略
    /// </summary>
    public CustomRouteResponseStrategy? ResponseStrategy { get; private set; }

    protected CustomRoute() { }

    public CustomRoute(
        string name,
        string path,
        CustomRouteResponseType responseType,
        CustomRouteTargetType targetType,
        Guid userId,
        RouteAccessControl accessControl = RouteAccessControl.Public,
        Guid? categoryId = null,
        string? targetUrl = null,
        string? content = null,
        string? responseTemplate = null,
        bool isRandom = false,
        int cacheSeconds = 0,
        string? accessPassword = null,
        int accessLimit = 0,
        bool isActive = true)
    {
        Id = Guid.NewGuid();
        Name = name;
        Path = path;
        ResponseType = responseType;
        TargetType = targetType;
        UserId = userId;
        AccessControl = accessControl;
        CategoryId = categoryId;
        TargetUrl = targetUrl;
        Content = content;
        ResponseTemplate = responseTemplate;
        IsRandom = isRandom;
        CacheSeconds = cacheSeconds;
        AccessPassword = accessPassword;
        AccessLimit = accessLimit;
        AccessCount = 0;
        IsActive = isActive;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新路由信息
    /// </summary>
    public void Update(
        string name,
        string path,
        CustomRouteResponseType responseType,
        CustomRouteTargetType targetType,
        RouteAccessControl accessControl,
        Guid? categoryId,
        string? targetUrl,
        string? content,
        string? responseTemplate,
        bool isRandom,
        int cacheSeconds,
        string? accessPassword,
        int accessLimit,
        bool isActive)
    {
        Name = name;
        Path = path;
        ResponseType = responseType;
        TargetType = targetType;
        AccessControl = accessControl;
        CategoryId = categoryId;
        TargetUrl = targetUrl;
        Content = content;
        ResponseTemplate = responseTemplate;
        IsRandom = isRandom;
        CacheSeconds = cacheSeconds;
        AccessPassword = accessPassword;
        AccessLimit = accessLimit;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 增加访问次数
    /// </summary>
    public void IncrementAccessCount()
    {
        AccessCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 重置访问次数
    /// </summary>
    public void ResetAccessCount()
    {
        AccessCount = 0;
        UpdatedAt = DateTime.UtcNow;
    }
}