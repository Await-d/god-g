using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Api.Models.Requests.License;

/// <summary>
/// 创建激活码请求
/// </summary>
public class CreateActivationCodeRequest
{
    /// <summary>
    /// 激活码类型
    /// </summary>
    [Required]
    public ActivationCodeType CodeType { get; set; }

    /// <summary>
    /// 有效期至
    /// </summary>
    [Required]
    public DateTime ValidUntil { get; set; }

    /// <summary>
    /// VIP权益类型
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 权益值
    /// </summary>
    public int? BenefitValue { get; set; }

    /// <summary>
    /// 最大使用次数
    /// </summary>
    public int? MaxUsageCount { get; set; }

    /// <summary>
    /// 激活码长度
    /// </summary>
    [Range(8, 32)]
    public int? CodeLength { get; set; }

    /// <summary>
    /// 元数据
    /// </summary>
    [StringLength(2000)]
    public string? Metadata { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [StringLength(500)]
    public string? Notes { get; set; }
}

/// <summary>
/// 批量创建激活码请求
/// </summary>
public class BatchCreateActivationCodesRequest
{
    /// <summary>
    /// 激活码类型
    /// </summary>
    [Required]
    public ActivationCodeType CodeType { get; set; }

    /// <summary>
    /// 生成数量
    /// </summary>
    [Required]
    [Range(1, 1000)]
    public int Count { get; set; }

    /// <summary>
    /// 有效期至
    /// </summary>
    [Required]
    public DateTime ValidUntil { get; set; }

    /// <summary>
    /// VIP权益类型
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 权益值
    /// </summary>
    public int? BenefitValue { get; set; }

    /// <summary>
    /// 最大使用次数
    /// </summary>
    public int? MaxUsageCount { get; set; }

    /// <summary>
    /// 激活码长度
    /// </summary>
    [Range(8, 32)]
    public int? CodeLength { get; set; }

    /// <summary>
    /// 元数据
    /// </summary>
    [StringLength(2000)]
    public string? Metadata { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [StringLength(500)]
    public string? Notes { get; set; }
}

/// <summary>
/// 搜索激活码请求
/// </summary>
public class SearchActivationCodesRequest
{
    /// <summary>
    /// 激活码值
    /// </summary>
    [StringLength(50)]
    public string? CodeValue { get; set; }

    /// <summary>
    /// 激活码类型
    /// </summary>
    public ActivationCodeType? CodeType { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// 创建者
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// 批次ID
    /// </summary>
    [StringLength(100)]
    public string? BatchId { get; set; }

    /// <summary>
    /// 权益类型
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 创建时间开始
    /// </summary>
    public DateTime? CreatedFrom { get; set; }

    /// <summary>
    /// 创建时间结束
    /// </summary>
    public DateTime? CreatedTo { get; set; }

    /// <summary>
    /// 过期时间开始
    /// </summary>
    public DateTime? ExpiresFrom { get; set; }

    /// <summary>
    /// 过期时间结束
    /// </summary>
    public DateTime? ExpiresTo { get; set; }

    /// <summary>
    /// 页码
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// 页面大小
    /// </summary>
    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// 排序字段
    /// </summary>
    [StringLength(50)]
    public string? SortBy { get; set; }

    /// <summary>
    /// 是否降序
    /// </summary>
    public bool IsDescending { get; set; } = true;
}

/// <summary>
/// 验证激活码请求
/// </summary>
public class ValidateActivationCodeRequest
{
    /// <summary>
    /// 激活码值
    /// </summary>
    [Required]
    [StringLength(50)]
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// 用户代理
    /// </summary>
    [StringLength(1000)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// 附加数据
    /// </summary>
    [StringLength(1000)]
    public string? AdditionalData { get; set; }
}

/// <summary>
/// 激活码使用请求
/// </summary>
public class UseActivationCodeRequest
{
    /// <summary>
    /// 激活码值
    /// </summary>
    [Required]
    [StringLength(50)]
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// 用户代理
    /// </summary>
    [StringLength(1000)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// 附加数据
    /// </summary>
    [StringLength(1000)]
    public string? AdditionalData { get; set; }
}

/// <summary>
/// 导出激活码请求
/// </summary>
public class ExportActivationCodesRequest
{
    /// <summary>
    /// 导出格式
    /// </summary>
    [Required]
    public ExportFormat Format { get; set; }

    /// <summary>
    /// 激活码类型过滤
    /// </summary>
    public ActivationCodeType? CodeType { get; set; }

    /// <summary>
    /// 是否激活过滤
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// 创建者过滤
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// 权益类型过滤
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 创建时间开始
    /// </summary>
    public DateTime? CreatedFrom { get; set; }

    /// <summary>
    /// 创建时间结束
    /// </summary>
    public DateTime? CreatedTo { get; set; }

    /// <summary>
    /// 过期时间开始
    /// </summary>
    public DateTime? ExpiresFrom { get; set; }

    /// <summary>
    /// 过期时间结束
    /// </summary>
    public DateTime? ExpiresTo { get; set; }
}

/// <summary>
/// 验证离线令牌请求
/// </summary>
public class ValidateOfflineTokenRequest
{
    /// <summary>
    /// 离线令牌
    /// </summary>
    [Required]
    [StringLength(1000)]
    public string Token { get; set; } = string.Empty;
}

/// <summary>
/// 导出格式枚举
/// </summary>
public enum ExportFormat
{
    /// <summary>
    /// CSV格式
    /// </summary>
    Csv = 1,

    /// <summary>
    /// Excel格式
    /// </summary>
    Excel = 2,

    /// <summary>
    /// JSON格式
    /// </summary>
    Json = 3
}