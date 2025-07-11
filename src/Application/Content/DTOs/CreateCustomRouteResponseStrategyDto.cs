using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 创建自定义路由响应策略请求DTO
/// </summary>
public class CreateCustomRouteResponseStrategyDto
{
    /// <summary>
    /// 选择策略
    /// </summary>
    [Required(ErrorMessage = "选择策略不能为空")]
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
    [StringLength(50, ErrorMessage = "权重字段长度不能超过50个字符")]
    public string? WeightField { get; set; }

    /// <summary>
    /// 轮换间隔秒数
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "轮换间隔秒数不能为负数")]
    public int RotationIntervalSeconds { get; set; } = 300;

    /// <summary>
    /// 缓存持续时间（0表示不缓存）
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "缓存持续时间不能为负数")]
    public int CacheDurationSeconds { get; set; }

    /// <summary>
    /// 自定义缓存键
    /// </summary>
    [StringLength(100, ErrorMessage = "自定义缓存键长度不能超过100个字符")]
    public string? CacheKey { get; set; }

    /// <summary>
    /// 是否支持分页
    /// </summary>
    public bool SupportPagination { get; set; }

    /// <summary>
    /// 默认每页数量
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "默认每页数量必须大于0")]
    public int DefaultPageSize { get; set; } = 10;

    /// <summary>
    /// 是否基于热度
    /// </summary>
    public bool UsePopularityBased { get; set; }

    /// <summary>
    /// 热度字段
    /// </summary>
    [StringLength(50, ErrorMessage = "热度字段长度不能超过50个字符")]
    public string? PopularityField { get; set; }

    /// <summary>
    /// 时间段特定规则 (JSON格式)
    /// </summary>
    [StringLength(4000, ErrorMessage = "时间段特定规则长度不能超过4000个字符")]
    public string? TimeSpecificRules { get; set; }

    /// <summary>
    /// 是否使用季节性规则
    /// </summary>
    public bool UseSeasonalRules { get; set; }

    /// <summary>
    /// 季节性规则配置 (JSON格式)
    /// </summary>
    [StringLength(4000, ErrorMessage = "季节性规则配置长度不能超过4000个字符")]
    public string? SeasonalRulesConfig { get; set; }

    /// <summary>
    /// 会话固定（同一会话内返回相同内容）
    /// </summary>
    public bool SessionSticky { get; set; }

    /// <summary>
    /// 用户固定（同一用户始终返回相同内容）
    /// </summary>
    public bool UserSticky { get; set; }

    public Guid? Id { get; set; }
}