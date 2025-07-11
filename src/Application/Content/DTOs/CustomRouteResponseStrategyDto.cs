using System;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 自定义路由响应策略DTO
/// </summary>
public class CustomRouteResponseStrategyDto
{
    /// <summary>
    /// 策略ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 选择策略
    /// </summary>
    public ResponseSelectionStrategy SelectionStrategy { get; set; }

    /// <summary>
    /// 确保不重复
    /// </summary>
    public bool EnsureDistinct { get; set; }

    /// <summary>
    /// 使用加权随机
    /// </summary>
    public bool UseWeightedRandom { get; set; }

    /// <summary>
    /// 权重字段
    /// </summary>
    public string? WeightField { get; set; }

    /// <summary>
    /// 轮换间隔秒数
    /// </summary>
    public int RotationIntervalSeconds { get; set; }

    /// <summary>
    /// 缓存持续时间（0表示不缓存）
    /// </summary>
    public int CacheDurationSeconds { get; set; }

    /// <summary>
    /// 自定义缓存键
    /// </summary>
    public string? CacheKey { get; set; }

    /// <summary>
    /// 是否支持分页
    /// </summary>
    public bool SupportPagination { get; set; }

    /// <summary>
    /// 默认每页数量
    /// </summary>
    public int DefaultPageSize { get; set; }

    /// <summary>
    /// 是否基于热度
    /// </summary>
    public bool UsePopularityBased { get; set; }

    /// <summary>
    /// 热度字段
    /// </summary>
    public string? PopularityField { get; set; }

    /// <summary>
    /// 时间段特定规则 (JSON格式)
    /// </summary>
    public string? TimeSpecificRules { get; set; }

    /// <summary>
    /// 是否使用季节性规则
    /// </summary>
    public bool UseSeasonalRules { get; set; }

    /// <summary>
    /// 季节性规则配置 (JSON格式)
    /// </summary>
    public string? SeasonalRulesConfig { get; set; }

    /// <summary>
    /// 会话固定（同一会话内返回相同内容）
    /// </summary>
    public bool SessionSticky { get; set; }

    /// <summary>
    /// 用户固定（同一用户始终返回相同内容）
    /// </summary>
    public bool UserSticky { get; set; }
}