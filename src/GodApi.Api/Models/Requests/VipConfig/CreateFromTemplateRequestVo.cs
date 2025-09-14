using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.VipConfig;

/// <summary>
/// 从模板创建VIP权益配置请求对象
/// </summary>
public class CreateFromTemplateRequestVo
{
    /// <summary>
    /// 模板ID
    /// </summary>
    [Required(ErrorMessage = "模板ID不能为空")]
    public Guid TemplateId { get; set; }

    /// <summary>
    /// 目标计划ID
    /// </summary>
    [Required(ErrorMessage = "计划ID不能为空")]
    public Guid PlanId { get; set; }

    /// <summary>
    /// 是否覆盖现有配置
    /// </summary>
    public bool OverrideExisting { get; set; } = false;

    /// <summary>
    /// 自定义配置（可选，用于覆盖模板中的部分配置）
    /// </summary>
    [StringLength(5000, ErrorMessage = "自定义配置JSON不能超过5000个字符")]
    public string CustomConfigurationJson { get; set; }
}