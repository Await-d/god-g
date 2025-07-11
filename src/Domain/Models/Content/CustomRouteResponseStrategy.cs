using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 自定义路由响应策略
/// </summary>
public class CustomRouteResponseStrategy : Entity
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 路由
    /// </summary>
    public CustomRoute? Route { get; private set; }

    /// <summary>
    /// 选择策略
    /// </summary>
    public ResponseSelectionStrategy SelectionStrategy { get; private set; }

    /// <summary>
    /// 确保不重复
    /// </summary>
    public bool EnsureDistinct { get; private set; }

    /// <summary>
    /// 使用加权随机
    /// </summary>
    public bool UseWeightedRandom { get; private set; }

    /// <summary>
    /// 权重字段
    /// </summary>
    public string? WeightField { get; private set; }

    /// <summary>
    /// 轮换间隔秒数
    /// </summary>
    public int RotationIntervalSeconds { get; private set; }

    /// <summary>
    /// 缓存持续时间（0表示不缓存）
    /// </summary>
    public int CacheDurationSeconds { get; private set; }

    /// <summary>
    /// 自定义缓存键
    /// </summary>
    public string? CacheKey { get; private set; }

    /// <summary>
    /// 是否支持分页
    /// </summary>
    public bool SupportPagination { get; private set; }

    /// <summary>
    /// 默认每页数量
    /// </summary>
    public int DefaultPageSize { get; private set; }

    /// <summary>
    /// 是否基于热度
    /// </summary>
    public bool UsePopularityBased { get; private set; }

    /// <summary>
    /// 热度字段
    /// </summary>
    public string? PopularityField { get; private set; }

    /// <summary>
    /// 时间段特定规则 (JSON格式)
    /// </summary>
    public string? TimeSpecificRules { get; private set; }

    /// <summary>
    /// 是否使用季节性规则
    /// </summary>
    public bool UseSeasonalRules { get; private set; }

    /// <summary>
    /// 季节性规则配置 (JSON格式)
    /// </summary>
    public string? SeasonalRulesConfig { get; private set; }

    /// <summary>
    /// 会话固定（同一会话内返回相同内容）
    /// </summary>
    public bool SessionSticky { get; private set; }

    /// <summary>
    /// 用户固定（同一用户始终返回相同内容）
    /// </summary>
    public bool UserSticky { get; private set; }

    protected CustomRouteResponseStrategy() { }

    public CustomRouteResponseStrategy(
        Guid routeId,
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
        Id = Guid.NewGuid();
        RouteId = routeId;
        SelectionStrategy = selectionStrategy;
        EnsureDistinct = ensureDistinct;
        UseWeightedRandom = useWeightedRandom;
        WeightField = weightField;
        RotationIntervalSeconds = rotationIntervalSeconds;
        CacheDurationSeconds = cacheDurationSeconds;
        CacheKey = cacheKey;
        SupportPagination = supportPagination;
        DefaultPageSize = defaultPageSize;
        UsePopularityBased = usePopularityBased;
        PopularityField = popularityField;
        TimeSpecificRules = timeSpecificRules;
        UseSeasonalRules = useSeasonalRules;
        SeasonalRulesConfig = seasonalRulesConfig;
        SessionSticky = sessionSticky;
        UserSticky = userSticky;
    }

    /// <summary>
    /// 更新响应策略信息
    /// </summary>
    public void Update(
        ResponseSelectionStrategy selectionStrategy,
        bool ensureDistinct,
        bool useWeightedRandom,
        string? weightField,
        int rotationIntervalSeconds,
        int cacheDurationSeconds,
        string? cacheKey,
        bool supportPagination,
        int defaultPageSize,
        bool usePopularityBased,
        string? popularityField,
        string? timeSpecificRules,
        bool useSeasonalRules,
        string? seasonalRulesConfig,
        bool sessionSticky,
        bool userSticky)
    {
        SelectionStrategy = selectionStrategy;
        EnsureDistinct = ensureDistinct;
        UseWeightedRandom = useWeightedRandom;
        WeightField = weightField;
        RotationIntervalSeconds = rotationIntervalSeconds;
        CacheDurationSeconds = cacheDurationSeconds;
        CacheKey = cacheKey;
        SupportPagination = supportPagination;
        DefaultPageSize = defaultPageSize;
        UsePopularityBased = usePopularityBased;
        PopularityField = popularityField;
        TimeSpecificRules = timeSpecificRules;
        UseSeasonalRules = useSeasonalRules;
        SeasonalRulesConfig = seasonalRulesConfig;
        SessionSticky = sessionSticky;
        UserSticky = userSticky;
    }
}