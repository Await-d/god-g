using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Access;

namespace GodApi.Api.Models.Requests.VipConfig;

/// <summary>
/// 批量创建VIP权益配置请求对象
/// </summary>
public class BatchCreateBenefitRequestVo
{
    /// <summary>
    /// 权益配置列表
    /// </summary>
    [Required(ErrorMessage = "权益配置列表不能为空")]
    [MinLength(1, ErrorMessage = "至少需要一个权益配置")]
    public List<BenefitConfigurationItem> Configurations { get; set; } = new List<BenefitConfigurationItem>();
}

/// <summary>
/// 权益配置项
/// </summary>
public class BenefitConfigurationItem
{
    /// <summary>
    /// 计划ID
    /// </summary>
    [Required(ErrorMessage = "计划ID不能为空")]
    public Guid PlanId { get; set; }

    /// <summary>
    /// 权益类型
    /// </summary>
    [Required(ErrorMessage = "权益类型不能为空")]
    public VipBenefitType BenefitType { get; set; }

    /// <summary>
    /// 权益名称
    /// </summary>
    [Required(ErrorMessage = "权益名称不能为空")]
    [StringLength(100, ErrorMessage = "权益名称不能超过100个字符")]
    public string Name { get; set; }

    /// <summary>
    /// 权益描述
    /// </summary>
    [StringLength(500, ErrorMessage = "权益描述不能超过500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 权益数值
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "权益数值必须大于等于0")]
    public int BenefitValue { get; set; }

    /// <summary>
    /// 权益单位
    /// </summary>
    [StringLength(20, ErrorMessage = "权益单位不能超过20个字符")]
    public string Unit { get; set; }

    /// <summary>
    /// 优先级
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "优先级必须大于等于0")]
    public int Priority { get; set; } = 0;
}