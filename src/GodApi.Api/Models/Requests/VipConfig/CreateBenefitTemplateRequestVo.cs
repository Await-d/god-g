using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.VipConfig;

/// <summary>
/// 创建VIP权益模板请求对象
/// </summary>
public class CreateBenefitTemplateRequestVo
{
    /// <summary>
    /// 模板名称
    /// </summary>
    [Required(ErrorMessage = "模板名称不能为空")]
    [StringLength(100, ErrorMessage = "模板名称不能超过100个字符")]
    public string Name { get; set; }

    /// <summary>
    /// 模板描述
    /// </summary>
    [StringLength(500, ErrorMessage = "模板描述不能超过500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 模板类别
    /// </summary>
    [StringLength(50, ErrorMessage = "模板类别不能超过50个字符")]
    public string Category { get; set; } = "默认";

    /// <summary>
    /// 配置JSON
    /// </summary>
    [Required(ErrorMessage = "配置JSON不能为空")]
    [StringLength(5000, ErrorMessage = "配置JSON不能超过5000个字符")]
    public string ConfigurationJson { get; set; }

    /// <summary>
    /// 版本号
    /// </summary>
    [StringLength(20, ErrorMessage = "版本号不能超过20个字符")]
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// 标签
    /// </summary>
    [StringLength(200, ErrorMessage = "标签不能超过200个字符")]
    public string Tags { get; set; }

    /// <summary>
    /// 排序顺序
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "排序顺序必须大于等于0")]
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否设为默认模板
    /// </summary>
    public bool IsDefault { get; set; } = false;
}