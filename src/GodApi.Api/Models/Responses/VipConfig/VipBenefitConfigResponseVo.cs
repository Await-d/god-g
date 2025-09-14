using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Access;

namespace GodApi.Api.Models.Responses.VipConfig;

/// <summary>
/// VIP权益配置响应对象
/// </summary>
public class VipBenefitConfigResponseVo
{
    /// <summary>
    /// 权益配置ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 计划ID
    /// </summary>
    public Guid PlanId { get; set; }

    /// <summary>
    /// 权益类型
    /// </summary>
    public VipBenefitType BenefitType { get; set; }

    /// <summary>
    /// 权益类型显示名称
    /// </summary>
    public string BenefitTypeName { get; set; }

    /// <summary>
    /// 权益名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 权益描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 权益数值
    /// </summary>
    public int BenefitValue { get; set; }

    /// <summary>
    /// 权益单位
    /// </summary>
    public string Unit { get; set; }

    /// <summary>
    /// 优先级
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// 排序顺序
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// 权益图标URL
    /// </summary>
    public string IconUrl { get; set; }

    /// <summary>
    /// 模板ID
    /// </summary>
    public Guid? TemplateId { get; set; }

    /// <summary>
    /// 生效开始时间
    /// </summary>
    public DateTime? ValidFrom { get; set; }

    /// <summary>
    /// 生效结束时间
    /// </summary>
    public DateTime? ValidTo { get; set; }

    /// <summary>
    /// 高级配置JSON
    /// </summary>
    public string ConfigurationJson { get; set; }

    /// <summary>
    /// 标签
    /// </summary>
    public string Tags { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 是否为模板配置
    /// </summary>
    public bool IsTemplate { get; set; }

    /// <summary>
    /// 条件表达式（JSON格式）
    /// </summary>
    public string ConditionExpression { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 当前时间是否有效
    /// </summary>
    public bool IsValidNow { get; set; }

    /// <summary>
    /// 权益状态描述
    /// </summary>
    public string StatusDescription { get; set; }

    /// <summary>
    /// 剩余有效天数（如果设置了有效期）
    /// </summary>
    public int? RemainingValidDays { get; set; }
}

/// <summary>
/// VIP权益配置列表响应对象
/// </summary>
public class VipBenefitConfigListResponseVo
{
    /// <summary>
    /// 总数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 权益配置列表
    /// </summary>
    public List<VipBenefitConfigResponseVo> Configurations { get; set; } = new List<VipBenefitConfigResponseVo>();

    /// <summary>
    /// 分页信息
    /// </summary>
    public PaginationInfo Pagination { get; set; }

    /// <summary>
    /// 统计信息
    /// </summary>
    public VipBenefitConfigStatistics Statistics { get; set; }
}

/// <summary>
/// 分页信息
/// </summary>
public class PaginationInfo
{
    /// <summary>
    /// 当前页码
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// 每页数量
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 总页数
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// 是否有下一页
    /// </summary>
    public bool HasNextPage { get; set; }

    /// <summary>
    /// 是否有上一页
    /// </summary>
    public bool HasPreviousPage { get; set; }
}

/// <summary>
/// VIP权益配置统计信息
/// </summary>
public class VipBenefitConfigStatistics
{
    /// <summary>
    /// 总配置数
    /// </summary>
    public int TotalConfigurations { get; set; }

    /// <summary>
    /// 活跃配置数
    /// </summary>
    public int ActiveConfigurations { get; set; }

    /// <summary>
    /// 非活跃配置数
    /// </summary>
    public int InactiveConfigurations { get; set; }

    /// <summary>
    /// 模板配置数
    /// </summary>
    public int TemplateConfigurations { get; set; }

    /// <summary>
    /// 按权益类型分组的统计
    /// </summary>
    public Dictionary<string, int> ConfigurationsByType { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// 按计划分组的统计
    /// </summary>
    public Dictionary<Guid, int> ConfigurationsByPlan { get; set; } = new Dictionary<Guid, int>();

    /// <summary>
    /// 即将过期的配置数（7天内）
    /// </summary>
    public int ExpiringConfigurations { get; set; }

    /// <summary>
    /// 已过期的配置数
    /// </summary>
    public int ExpiredConfigurations { get; set; }
}

/// <summary>
/// 批量操作响应对象
/// </summary>
public class BatchVipBenefitConfigResponseVo
{
    /// <summary>
    /// 成功处理的数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 失败处理的数量
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// 跳过的数量
    /// </summary>
    public int SkippedCount { get; set; }

    /// <summary>
    /// 成功创建的配置列表
    /// </summary>
    public List<VipBenefitConfigResponseVo> SuccessfulConfigurations { get; set; } = new List<VipBenefitConfigResponseVo>();

    /// <summary>
    /// 失败的配置及错误信息
    /// </summary>
    public List<BatchOperationError> Errors { get; set; } = new List<BatchOperationError>();

    /// <summary>
    /// 操作摘要信息
    /// </summary>
    public string Summary { get; set; }

    /// <summary>
    /// 处理耗时（毫秒）
    /// </summary>
    public long ProcessingTimeMs { get; set; }
}

/// <summary>
/// 批量操作错误信息
/// </summary>
public class BatchOperationError
{
    /// <summary>
    /// 错误索引（在请求列表中的位置）
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 权益名称
    /// </summary>
    public string BenefitName { get; set; }

    /// <summary>
    /// 错误消息
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// 错误详情
    /// </summary>
    public string ErrorDetails { get; set; }

    /// <summary>
    /// 错误类型
    /// </summary>
    public string ErrorType { get; set; }
}