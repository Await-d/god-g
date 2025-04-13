using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Content;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 路由响应策略请求模型
/// </summary>
public class RouteResponseStrategyVo
{
    /// <summary>
    /// 响应选择策略
    /// </summary>
    [Required(ErrorMessage = "响应选择策略不能为空")]
    public ResponseSelectionStrategy selectionStrategy { get; set; } = ResponseSelectionStrategy.Random;

    /// <summary>
    /// 是否保证不重复
    /// </summary>
    public bool ensureDistinct { get; set; }

    /// <summary>
    /// 是否使用加权随机
    /// </summary>
    public bool useWeightedRandom { get; set; }

    /// <summary>
    /// 权重字段
    /// </summary>
    [StringLength(50, ErrorMessage = "权重字段长度不能超过50个字符")]
    public string weightField { get; set; }

    /// <summary>
    /// 轮换间隔秒数
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "轮换间隔秒数不能为负数")]
    public int rotationIntervalSeconds { get; set; } = 300;

    /// <summary>
    /// 缓存持续时间（0表示不缓存）
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "缓存持续时间不能为负数")]
    public int cacheDurationSeconds { get; set; }

    /// <summary>
    /// 自定义缓存键
    /// </summary>
    [StringLength(100, ErrorMessage = "自定义缓存键长度不能超过100个字符")]
    public string cacheKey { get; set; }

    /// <summary>
    /// 是否支持分页
    /// </summary>
    public bool supportPagination { get; set; }

    /// <summary>
    /// 默认页大小
    /// </summary>
    [Range(1, 1000, ErrorMessage = "默认页大小必须在1到1000之间")]
    public int? defaultPageSize { get; set; }

    /// <summary>
    /// 模板
    /// </summary>
    [StringLength(10000, ErrorMessage = "模板长度不能超过10000个字符")]
    public string? template { get; set; }

    /// <summary>
    /// 数据 (JSON格式)
    /// </summary>
    [StringLength(100000, ErrorMessage = "数据长度不能超过100000个字符")]
    public string? data { get; set; }

    /// <summary>
    /// 内容类型
    /// </summary>
    [StringLength(100, ErrorMessage = "内容类型长度不能超过100个字符")]
    public string? contentType { get; set; }

    /// <summary>
    /// 是否基于热度
    /// </summary>
    public bool usePopularityBased { get; set; }

    /// <summary>
    /// 热度字段
    /// </summary>
    [StringLength(50, ErrorMessage = "热度字段长度不能超过50个字符")]
    public string popularityField { get; set; }

    /// <summary>
    /// 时间段特定规则 (JSON格式)
    /// </summary>
    [StringLength(4000, ErrorMessage = "时间段特定规则长度不能超过4000个字符")]
    public string timeSpecificRules { get; set; }

    /// <summary>
    /// 是否使用季节性规则
    /// </summary>
    public bool useSeasonalRules { get; set; }

    /// <summary>
    /// 季节性规则配置 (JSON格式)
    /// </summary>
    [StringLength(4000, ErrorMessage = "季节性规则配置长度不能超过4000个字符")]
    public string seasonalRulesConfig { get; set; }

    /// <summary>
    /// 会话固定（同一会话内返回相同内容）
    /// </summary>
    public bool sessionSticky { get; set; }

    /// <summary>
    /// 用户固定（同一用户始终返回相同内容）
    /// </summary>
    public bool userSticky { get; set; }
}