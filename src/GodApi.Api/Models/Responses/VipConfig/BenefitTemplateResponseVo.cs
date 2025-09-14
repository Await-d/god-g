using System;

namespace GodApi.Api.Models.Responses.VipConfig;

/// <summary>
/// VIP权益模板响应对象
/// </summary>
public class BenefitTemplateResponseVo
{
    /// <summary>
    /// 模板ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 模板名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 模板描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 模板类别
    /// </summary>
    public string Category { get; set; }

    /// <summary>
    /// 是否为默认模板
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 版本号
    /// </summary>
    public string Version { get; set; }

    /// <summary>
    /// 模板标签
    /// </summary>
    public string Tags { get; set; }

    /// <summary>
    /// 模板配置JSON
    /// </summary>
    public string ConfigurationJson { get; set; }

    /// <summary>
    /// 排序顺序
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// 更新人ID
    /// </summary>
    public Guid? UpdatedBy { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 使用该模板的权益配置数量
    /// </summary>
    public int UsageCount { get; set; }
}