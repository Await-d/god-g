// // ******************************************************************
// //       /\ /|       @file       CustomRoute.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-09 21:04 Await
// // ******************************************************************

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
    protected CustomRoute()
    {
    }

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
    public RouteAccessControl AccessControl { get; private set; } = RouteAccessControl.Public;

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

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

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

    /// <summary>
    /// 清除所有参数
    /// </summary>
    public void ClearParameters()
    {
        Parameters.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 添加路由参数
    /// </summary>
    /// <param name="name">参数名称</param>
    /// <param name="type">参数类型</param>
    /// <param name="defaultValue">参数默认值</param>
    /// <param name="isRequired">是否必需</param>
    /// <param name="validationRule">验证规则</param>
    /// <param name="description">参数描述</param>
    /// <param name="sortOrder">排序序号</param>
    /// <returns>已创建的参数对象</returns>
    public CustomRouteParameter AddParameter(
        string name,
        RouteParameterType type,
        string? defaultValue = null,
        bool isRequired = false,
        string? validationRule = null,
        string? description = null,
        int sortOrder = 0)
    {
        var parameter = new CustomRouteParameter(
            Id,
            name,
            type,
            defaultValue,
            isRequired,
            validationRule,
            description,
            sortOrder);

        Parameters.Add(parameter);
        UpdatedAt = DateTime.UtcNow;
        return parameter;
    }

    /// <summary>
    /// 设置路由过滤器
    /// </summary>
    /// <param name="fileTypeFilter">文件类型过滤器</param>
    /// <param name="fileNameFilter">文件名过滤器</param>
    /// <param name="tagFilter">标签过滤器</param>
    /// <param name="minSize">最小文件大小</param>
    /// <param name="maxSize">最大文件大小</param>
    /// <param name="minCreatedAt">最早创建时间</param>
    /// <param name="maxCreatedAt">最晚创建时间</param>
    /// <param name="maxResults">最大返回数量</param>
    /// <param name="orderBy">排序字段</param>
    /// <param name="isAscending">排序方向</param>
    /// <returns>已创建的过滤器对象</returns>
    public CustomRouteFilter SetFilter(
        string? fileTypeFilter = null,
        string? fileNameFilter = null,
        string? tagFilter = null,
        long? minSize = null,
        long? maxSize = null,
        DateTime? minCreatedAt = null,
        DateTime? maxCreatedAt = null,
        int? maxResults = null,
        string? orderBy = null,
        bool isAscending = true)
    {
        CustomRouteFilter filter;

        if (Filter == null)
        {
            filter = new CustomRouteFilter(
                Id,
                fileTypeFilter,
                fileNameFilter,
                tagFilter,
                minSize,
                maxSize,
                minCreatedAt,
                maxCreatedAt,
                maxResults,
                orderBy,
                isAscending);
            Filter = filter;
        }
        else
        {
            Filter.Update(
                fileTypeFilter,
                fileNameFilter,
                tagFilter,
                minSize,
                maxSize,
                minCreatedAt,
                maxCreatedAt,
                maxResults,
                orderBy,
                isAscending);
            filter = Filter;
        }

        UpdatedAt = DateTime.UtcNow;
        return filter;
    }

    /// <summary>
    /// 设置路由响应策略
    /// </summary>
    /// <param name="selectionStrategy">选择策略</param>
    /// <param name="ensureDistinct">确保不重复</param>
    /// <param name="useWeightedRandom">使用加权随机</param>
    /// <param name="weightField">权重字段</param>
    /// <param name="rotationIntervalSeconds">轮换间隔秒数</param>
    /// <param name="cacheDurationSeconds">缓存持续时间</param>
    /// <param name="cacheKey">自定义缓存键</param>
    /// <param name="supportPagination">是否支持分页</param>
    /// <param name="defaultPageSize">默认每页数量</param>
    /// <param name="usePopularityBased">是否基于热度</param>
    /// <param name="popularityField">热度字段</param>
    /// <param name="timeSpecificRules">时间段特定规则</param>
    /// <param name="useSeasonalRules">是否使用季节性规则</param>
    /// <param name="seasonalRulesConfig">季节性规则配置</param>
    /// <param name="sessionSticky">会话固定</param>
    /// <param name="userSticky">用户固定</param>
    /// <returns>已创建的响应策略对象</returns>
    public CustomRouteResponseStrategy SetResponseStrategy(
        ResponseSelectionStrategy selectionStrategy,
        bool ensureDistinct = false,
        bool useWeightedRandom = false,
        string? weightField = null,
        int rotationIntervalSeconds = 300,
        int cacheDurationSeconds = 0,
        string? cacheKey = null,
        bool supportPagination = false,
        int defaultPageSize = 10,
        bool usePopularityBased = false,
        string? popularityField = null,
        string? timeSpecificRules = null,
        bool useSeasonalRules = false,
        string? seasonalRulesConfig = null,
        bool sessionSticky = false,
        bool userSticky = false)
    {
        CustomRouteResponseStrategy strategy;

        if (ResponseStrategy == null)
        {
            strategy = new CustomRouteResponseStrategy(
                Id,
                selectionStrategy,
                ensureDistinct,
                useWeightedRandom,
                weightField,
                rotationIntervalSeconds,
                cacheDurationSeconds,
                cacheKey,
                supportPagination,
                defaultPageSize,
                usePopularityBased,
                popularityField,
                timeSpecificRules,
                useSeasonalRules,
                seasonalRulesConfig,
                sessionSticky,
                userSticky);
            ResponseStrategy = strategy;
        }
        else
        {
            ResponseStrategy.Update(
                selectionStrategy,
                ensureDistinct,
                useWeightedRandom,
                weightField,
                rotationIntervalSeconds,
                cacheDurationSeconds,
                cacheKey,
                supportPagination,
                defaultPageSize,
                usePopularityBased,
                popularityField,
                timeSpecificRules,
                useSeasonalRules,
                seasonalRulesConfig,
                sessionSticky,
                userSticky);
            strategy = ResponseStrategy;
        }

        UpdatedAt = DateTime.UtcNow;
        return strategy;
    }
}