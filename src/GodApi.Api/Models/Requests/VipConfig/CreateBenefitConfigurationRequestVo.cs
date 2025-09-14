using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Access;

namespace GodApi.Api.Models.Requests.VipConfig;

/// <summary>
/// 创建VIP权益配置请求对象
/// </summary>
public class CreateBenefitConfigurationRequestVo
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
    [StringLength(5000, ErrorMessage = "配置JSON不能超过5000个字符")]
    public string ConfigurationJson { get; set; }

    /// <summary>
    /// 标签
    /// </summary>
    [StringLength(200, ErrorMessage = "标签不能超过200个字符")]
    public string Tags { get; set; }

    /// <summary>
    /// 模板ID（可选）
    /// </summary>
    public Guid? TemplateId { get; set; }
}