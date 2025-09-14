using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Api.Models.Requests;
using GodApi.Domain.Models.Access;

namespace GodApi.Api.Models.Requests.VipConfig;

/// <summary>
/// VIP权益配置请求对象
/// </summary>
public class VipBenefitConfigRequestVo : BaseRequestVo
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
    /// 排序顺序
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "排序顺序必须大于等于0")]
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 权益图标URL
    /// </summary>
    [StringLength(500, ErrorMessage = "图标URL不能超过500个字符")]
    public string IconUrl { get; set; }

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
    [StringLength(2000, ErrorMessage = "高级配置JSON不能超过2000个字符")]
    public string ConfigurationJson { get; set; }

    /// <summary>
    /// 标签
    /// </summary>
    [StringLength(200, ErrorMessage = "标签不能超过200个字符")]
    public string Tags { get; set; }

    /// <summary>
    /// 是否为模板配置
    /// </summary>
    public bool IsTemplate { get; set; } = false;

    /// <summary>
    /// 条件表达式（JSON格式）
    /// </summary>
    [StringLength(1000, ErrorMessage = "条件表达式不能超过1000个字符")]
    public string ConditionExpression { get; set; }

    /// <summary>
    /// 模板ID（可选）
    /// </summary>
    public Guid? TemplateId { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 自定义验证
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 验证生效时间范围
        if (ValidFrom.HasValue && ValidTo.HasValue && ValidFrom > ValidTo)
        {
            return new ValidationResult("生效开始时间不能晚于结束时间", new[] { nameof(ValidFrom), nameof(ValidTo) });
        }

        // 验证JSON格式（如果有值）
        if (!string.IsNullOrWhiteSpace(ConfigurationJson))
        {
            try
            {
                System.Text.Json.JsonDocument.Parse(ConfigurationJson);
            }
            catch
            {
                return new ValidationResult("高级配置JSON格式无效", new[] { nameof(ConfigurationJson) });
            }
        }

        // 验证条件表达式JSON格式
        if (!string.IsNullOrWhiteSpace(ConditionExpression))
        {
            try
            {
                System.Text.Json.JsonDocument.Parse(ConditionExpression);
            }
            catch
            {
                return new ValidationResult("条件表达式JSON格式无效", new[] { nameof(ConditionExpression) });
            }
        }

        return null;
    }
}

/// <summary>
/// 批量VIP权益配置请求对象
/// </summary>
public class BatchVipBenefitConfigRequestVo : BaseRequestVo
{
    /// <summary>
    /// VIP权益配置列表
    /// </summary>
    [Required(ErrorMessage = "权益配置列表不能为空")]
    [MinLength(1, ErrorMessage = "至少需要一个权益配置")]
    public List<VipBenefitConfigRequestVo> Configurations { get; set; } = new List<VipBenefitConfigRequestVo>();

    /// <summary>
    /// 是否跳过重复配置
    /// </summary>
    public bool SkipDuplicates { get; set; } = false;

    /// <summary>
    /// 是否验证所有配置后再执行
    /// </summary>
    public bool ValidateAllFirst { get; set; } = true;

    /// <summary>
    /// 自定义验证
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 验证每个配置项
        for (int i = 0; i < Configurations.Count; i++)
        {
            var configResult = Configurations[i].Validate();
            if (configResult != null)
            {
                return new ValidationResult($"配置项 {i + 1}: {configResult.ErrorMessage}", new[] { $"Configurations[{i}]" });
            }
        }

        // 检查是否有重复的配置（相同的PlanId和BenefitType）
        var duplicates = Configurations.GroupBy(c => new { c.PlanId, c.BenefitType })
                                     .Where(g => g.Count() > 1)
                                     .ToList();

        if (duplicates.Any() && !SkipDuplicates)
        {
            var firstDuplicate = duplicates.First().Key;
            return new ValidationResult($"存在重复的权益配置: 计划ID {firstDuplicate.PlanId}, 权益类型 {firstDuplicate.BenefitType}",
                                     new[] { nameof(Configurations) });
        }

        return null;
    }
}