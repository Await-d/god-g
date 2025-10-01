using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.License.DTOs;

/// <summary>
/// 生成激活码请求
/// </summary>
public class GenerateActivationCodeRequest
{
    /// <summary>
    /// 激活码类型
    /// </summary>
    [Required(ErrorMessage = "激活码类型是必需的")]
    public ActivationCodeType CodeType { get; set; }

    /// <summary>
    /// 关联的VIP权益类型（可选）
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 使用次数限制
    /// </summary>
    [Range(1, 10000, ErrorMessage = "使用次数限制必须在1-10000之间")]
    public int UsageLimit { get; set; } = 1;

    /// <summary>
    /// 过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 激活码长度
    /// </summary>
    [Range(8, 64, ErrorMessage = "激活码长度必须在8-64字符之间")]
    public int CodeLength { get; set; } = 16;

    /// <summary>
    /// 是否包含校验位
    /// </summary>
    public bool IncludeChecksum { get; set; } = true;

    /// <summary>
    /// 扩展元数据（JSON格式）
    /// </summary>
    [MaxLength(2000, ErrorMessage = "元数据长度不能超过2000字符")]
    public string Metadata { get; set; }

    /// <summary>
    /// 备注信息
    /// </summary>
    [MaxLength(500, ErrorMessage = "备注长度不能超过500字符")]
    public string Notes { get; set; }

    /// <summary>
    /// 是否生成数字签名
    /// </summary>
    public bool GenerateSignature { get; set; } = true;

    /// <summary>
    /// 创建者ID
    /// </summary>
    [Required(ErrorMessage = "创建者ID是必需的")]
    public Guid CreatedBy { get; set; }
}

/// <summary>
/// 批量生成激活码请求
/// </summary>
public class BatchGenerateActivationCodeRequest
{
    /// <summary>
    /// 激活码类型
    /// </summary>
    [Required(ErrorMessage = "激活码类型是必需的")]
    public ActivationCodeType CodeType { get; set; }

    /// <summary>
    /// 生成数量
    /// </summary>
    [Range(1, 1000, ErrorMessage = "生成数量必须在1-1000之间")]
    public int Count { get; set; }

    /// <summary>
    /// 关联的VIP权益类型（可选）
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 使用次数限制
    /// </summary>
    [Range(1, 10000, ErrorMessage = "使用次数限制必须在1-10000之间")]
    public int UsageLimit { get; set; } = 1;

    /// <summary>
    /// 过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 激活码长度
    /// </summary>
    [Range(8, 64, ErrorMessage = "激活码长度必须在8-64字符之间")]
    public int CodeLength { get; set; } = 16;

    /// <summary>
    /// 是否包含校验位
    /// </summary>
    public bool IncludeChecksum { get; set; } = true;

    /// <summary>
    /// 批次名称前缀
    /// </summary>
    [MaxLength(20, ErrorMessage = "批次名称前缀不能超过20字符")]
    public string BatchPrefix { get; set; }

    /// <summary>
    /// 扩展元数据（JSON格式）
    /// </summary>
    [MaxLength(2000, ErrorMessage = "元数据长度不能超过2000字符")]
    public string Metadata { get; set; }

    /// <summary>
    /// 备注信息
    /// </summary>
    [MaxLength(500, ErrorMessage = "备注长度不能超过500字符")]
    public string Notes { get; set; }

    /// <summary>
    /// 是否生成数字签名
    /// </summary>
    public bool GenerateSignature { get; set; } = true;

    /// <summary>
    /// 创建者ID
    /// </summary>
    [Required(ErrorMessage = "创建者ID是必需的")]
    public Guid CreatedBy { get; set; }
}

/// <summary>
/// 验证激活码请求DTO
/// </summary>
public class ValidateActivationCodeRequestDto
{
    /// <summary>
    /// 激活码值
    /// </summary>
    [Required(ErrorMessage = "激活码是必需的")]
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// IP地址
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 附加数据
    /// </summary>
    public Dictionary<string, object>? AdditionalData { get; set; }
}

/// <summary>
/// 使用激活码请求DTO
/// </summary>
public class UseActivationCodeRequestDto
{
    /// <summary>
    /// 激活码值
    /// </summary>
    [Required(ErrorMessage = "激活码是必需的")]
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// 用户ID
    /// </summary>
    [Required(ErrorMessage = "用户ID是必需的")]
    public Guid UserId { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string? DeviceFingerprint { get; set; }

    /// <summary>
    /// 附加数据
    /// </summary>
    public Dictionary<string, object>? AdditionalData { get; set; }
}

/// <summary>
/// 生成离线令牌请求DTO
/// </summary>
public class GenerateOfflineTokenRequestDto
{
    /// <summary>
    /// 激活码值
    /// </summary>
    [Required(ErrorMessage = "激活码是必需的")]
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// 用户ID
    /// </summary>
    [Required(ErrorMessage = "用户ID是必需的")]
    public Guid UserId { get; set; }

    /// <summary>
    /// 设备指纹
    /// </summary>
    [Required(ErrorMessage = "设备指纹是必需的")]
    public string DeviceFingerprint { get; set; } = string.Empty;

    /// <summary>
    /// IP地址
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 有效期（天）
    /// </summary>
    [Range(1, 365, ErrorMessage = "有效期必须在1-365天之间")]
    public int ValidDays { get; set; } = 30;
}

/// <summary>
/// 离线令牌结果
/// </summary>
public class OfflineTokenResult
{
    /// <summary>
    /// 离线令牌
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// 令牌过期时间
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// 令牌有效期（与ExpiresAt保持一致）
    /// </summary>
    public DateTime ValidUntil
    {
        get => ExpiresAt;
        set => ExpiresAt = value;
    }

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string DeviceFingerprint { get; set; } = string.Empty;

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// 离线令牌验证结果
/// </summary>
public class OfflineTokenValidationResult
{
    /// <summary>
    /// 是否有效
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 激活码值
    /// </summary>
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string DeviceFingerprint { get; set; } = string.Empty;

    /// <summary>
    /// 令牌过期时间
    /// </summary>
    public DateTime ValidUntil { get; set; }

    /// <summary>
    /// 验证错误信息
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired => DateTime.UtcNow > ValidUntil;
}

/// <summary>
/// 批量创建激活码请求DTO
/// </summary>
public class BatchCreateActivationCodesRequestDto
{
    /// <summary>
    /// 激活码类型
    /// </summary>
    [Required(ErrorMessage = "激活码类型是必需的")]
    public ActivationCodeType CodeType { get; set; }

    /// <summary>
    /// 生成数量
    /// </summary>
    [Range(1, 1000, ErrorMessage = "生成数量必须在1-1000之间")]
    public int Count { get; set; }

    /// <summary>
    /// VIP权益类型
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 最大使用次数
    /// </summary>
    [Range(1, 10000, ErrorMessage = "最大使用次数必须在1-10000之间")]
    public int MaxUsageCount { get; set; } = 1;

    /// <summary>
    /// 有效期至
    /// </summary>
    public DateTime? ValidUntil { get; set; }

    /// <summary>
    /// 激活码长度
    /// </summary>
    [Range(8, 64, ErrorMessage = "激活码长度必须在8-64字符之间")]
    public int CodeLength { get; set; } = 16;

    /// <summary>
    /// 扩展元数据（JSON格式）
    /// </summary>
    [MaxLength(2000, ErrorMessage = "元数据长度不能超过2000字符")]
    public string? Metadata { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// 激活请求
/// </summary>
public class ActivateCodeRequest
{
    /// <summary>
    /// 激活码值
    /// </summary>
    [Required(ErrorMessage = "激活码是必需的")]
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// 用户ID
    /// </summary>
    [Required(ErrorMessage = "用户ID是必需的")]
    public Guid UserId { get; set; }

    /// <summary>
    /// 设备指纹
    /// </summary>
    [Required(ErrorMessage = "设备指纹是必需的")]
    public string DeviceFingerprint { get; set; } = string.Empty;

    /// <summary>
    /// IP地址
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 数字签名
    /// </summary>
    public string? Signature { get; set; }

    /// <summary>
    /// 是否验证签名
    /// </summary>
    public bool VerifySignature { get; set; } = true;

    /// <summary>
    /// 验证数字签名
    /// </summary>
    /// <param name="secretKey">私钥</param>
    /// <returns>验证结果</returns>
    public bool ValidateSignature(string secretKey)
    {
        if (string.IsNullOrEmpty(Signature) || string.IsNullOrEmpty(secretKey))
            return false;

        // 简单的签名验证实现（在生产环境中应使用更安全的算法）
        var expectedSignature = System.Security.Cryptography.MD5.HashData(
            System.Text.Encoding.UTF8.GetBytes($"{CodeValue}:{UserId}:{DeviceFingerprint}:{secretKey}"));
        var expectedSignatureString = Convert.ToHexString(expectedSignature).ToLower();

        return string.Equals(Signature, expectedSignatureString, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>
/// 搜索激活码请求
/// </summary>
public class SearchActivationCodesRequest
{
    /// <summary>
    /// 激活码值（模糊搜索）
    /// </summary>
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
    /// 创建者ID
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// 批次ID
    /// </summary>
    public string? BatchId { get; set; }

    /// <summary>
    /// VIP权益类型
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
    [Range(1, int.MaxValue, ErrorMessage = "页码必须大于0")]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// 页面大小
    /// </summary>
    [Range(1, 100, ErrorMessage = "页面大小必须在1-100之间")]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// 排序字段
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// 是否降序
    /// </summary>
    public bool IsDescending { get; set; } = false;
}

/// <summary>
/// 统计请求
/// </summary>
public class GetStatisticsRequest
{
    /// <summary>
    /// 开始日期
    /// </summary>
    [Required(ErrorMessage = "开始日期是必需的")]
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    [Required(ErrorMessage = "结束日期是必需的")]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// 激活码类型
    /// </summary>
    public ActivationCodeType? CodeType { get; set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid? CreatedBy { get; set; }
}

/// <summary>
/// 导出激活码请求
/// </summary>
public class ExportActivationCodesRequest
{
    /// <summary>
    /// 导出格式
    /// </summary>
    [Required(ErrorMessage = "导出格式是必需的")]
    public ExportFormat Format { get; set; }

    /// <summary>
    /// 搜索条件
    /// </summary>
    public SearchActivationCodesRequest? SearchCriteria { get; set; }

    /// <summary>
    /// 是否包含敏感数据
    /// </summary>
    public bool IncludeSensitiveData { get; set; } = false;

    /// <summary>
    /// 是否包含激活记录
    /// </summary>
    public bool IncludeActivationRecords { get; set; } = false;

    /// <summary>
    /// 操作者ID
    /// </summary>
    [Required(ErrorMessage = "操作者ID是必需的")]
    public Guid OperatorId { get; set; }
}

/// <summary>
/// 创建激活码请求DTO
/// </summary>
public class CreateActivationCodeRequestDto
{
    /// <summary>
    /// 激活码类型
    /// </summary>
    [Required(ErrorMessage = "激活码类型是必需的")]
    public ActivationCodeType CodeType { get; set; }

    /// <summary>
    /// VIP权益类型
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 最大使用次数
    /// </summary>
    [Range(1, 10000, ErrorMessage = "最大使用次数必须在1-10000之间")]
    public int MaxUsageCount { get; set; } = 1;

    /// <summary>
    /// 有效期至
    /// </summary>
    public DateTime? ValidUntil { get; set; }

    /// <summary>
    /// 激活码长度
    /// </summary>
    [Range(8, 64, ErrorMessage = "激活码长度必须在8-64字符之间")]
    public int CodeLength { get; set; } = 16;

    /// <summary>
    /// 扩展元数据（JSON格式）
    /// </summary>
    [MaxLength(2000, ErrorMessage = "元数据长度不能超过2000字符")]
    public string? Metadata { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// 导出格式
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
    Json = 3,

    /// <summary>
    /// XML格式
    /// </summary>
    Xml = 4
}