using System;
using GodApi.Domain.Models.Access;

namespace GodApi.Api.Models.Responses.VipConfig;

/// <summary>
/// VIP权益配置响应对象
/// </summary>
public class BenefitConfigurationResponseVo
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
    public string BenefitType { get; set; }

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
    /// 图标URL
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
    /// 配置JSON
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
    /// 是否为模板
    /// </summary>
    public bool IsTemplate { get; set; }

    /// <summary>
    /// 条件表达式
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
    /// 是否在指定时间有效
    /// </summary>
    public bool IsValidNow { get; set; }
}