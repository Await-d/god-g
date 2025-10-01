using System;
using System.Collections.Generic;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.License.DTOs;

/// <summary>
/// 激活码数据传输对象
/// </summary>
public class ActivationCodeDto
{
    /// <summary>
    /// 激活码ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 激活码字符串值
    /// </summary>
    public string CodeValue { get; set; }

    /// <summary>
    /// 激活码类型
    /// </summary>
    public ActivationCodeType CodeType { get; set; }

    /// <summary>
    /// 激活码类型名称
    /// </summary>
    public string CodeTypeName { get; set; }

    /// <summary>
    /// 关联的VIP权益类型
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// VIP权益类型名称
    /// </summary>
    public string BenefitTypeName { get; set; }

    /// <summary>
    /// 最大使用次数限制
    /// </summary>
    public int UsageLimit { get; set; }

    /// <summary>
    /// 当前已使用次数
    /// </summary>
    public int CurrentUsage { get; set; }

    /// <summary>
    /// 剩余使用次数
    /// </summary>
    public int RemainingUsage { get; set; }

    /// <summary>
    /// 使用率百分比
    /// </summary>
    public decimal UsagePercentage { get; set; }

    /// <summary>
    /// 过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 是否启用状态
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired { get; set; }

    /// <summary>
    /// 是否可以激活
    /// </summary>
    public bool CanActivate { get; set; }

    /// <summary>
    /// 创建者用户ID
    /// </summary>
    public Guid CreatedBy { get; set; }

    /// <summary>
    /// 创建者用户名
    /// </summary>
    public string CreatedByUserName { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 加密签名
    /// </summary>
    public string Signature { get; set; }

    /// <summary>
    /// 扩展元数据
    /// </summary>
    public string Metadata { get; set; }

    /// <summary>
    /// 批次ID
    /// </summary>
    public string BatchId { get; set; }

    /// <summary>
    /// 备注信息
    /// </summary>
    public string Notes { get; set; }

    /// <summary>
    /// 激活记录列表
    /// </summary>
    public List<ActivationRecordDto> ActivationRecords { get; set; } = new();

    /// <summary>
    /// 激活用户数量
    /// </summary>
    public int ActivatedUserCount { get; set; }

    /// <summary>
    /// 状态描述
    /// </summary>
    public string StatusDescription { get; set; }

    /// <summary>
    /// 有效期描述
    /// </summary>
    public string ValidityDescription { get; set; }
}

/// <summary>
/// 激活记录数据传输对象
/// </summary>
public class ActivationRecordDto
{
    /// <summary>
    /// 记录ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 关联的激活码ID
    /// </summary>
    public Guid ActivationCodeId { get; set; }

    /// <summary>
    /// 激活用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 激活用户名
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string DeviceFingerprint { get; set; }

    /// <summary>
    /// 设备类型
    /// </summary>
    public string DeviceType { get; set; }

    /// <summary>
    /// 激活时的IP地址
    /// </summary>
    public string IpAddress { get; set; }

    /// <summary>
    /// 地理位置信息
    /// </summary>
    public string GeoLocation { get; set; }

    /// <summary>
    /// 用户代理信息
    /// </summary>
    public string UserAgent { get; set; }

    /// <summary>
    /// 浏览器类型
    /// </summary>
    public string BrowserType { get; set; }

    /// <summary>
    /// 操作系统信息
    /// </summary>
    public string OperatingSystem { get; set; }

    /// <summary>
    /// 浏览器信息
    /// </summary>
    public string BrowserInfo { get; set; }

    /// <summary>
    /// 激活时间
    /// </summary>
    public DateTime ActivatedAt { get; set; }

    /// <summary>
    /// 记录过期时间（用于临时激活）
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 记录是否有效
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired { get; set; }

    /// <summary>
    /// 验证错误信息
    /// </summary>
    public string ValidationErrors { get; set; }

    /// <summary>
    /// 最后验证时间
    /// </summary>
    public DateTime LastValidatedAt { get; set; }

    /// <summary>
    /// 是否可疑
    /// </summary>
    public bool IsSuspicious { get; set; }

    /// <summary>
    /// 状态描述
    /// </summary>
    public string StatusDescription { get; set; }
}

/// <summary>
/// 激活码统计数据传输对象
/// </summary>
public class ActivationCodeStatisticsDto
{
    /// <summary>
    /// 总激活码数量
    /// </summary>
    public int TotalCodes { get; set; }

    /// <summary>
    /// 已使用激活码数量
    /// </summary>
    public int UsedCodes { get; set; }

    /// <summary>
    /// 活跃激活码数量
    /// </summary>
    public int ActiveCodes { get; set; }

    /// <summary>
    /// 已过期激活码数量
    /// </summary>
    public int ExpiredCodes { get; set; }

    /// <summary>
    /// 停用激活码数量
    /// </summary>
    public int DeactivatedCodes { get; set; }

    /// <summary>
    /// 总激活次数
    /// </summary>
    public int TotalActivations { get; set; }

    /// <summary>
    /// 独立用户数
    /// </summary>
    public int UniqueUsers { get; set; }

    /// <summary>
    /// 独立设备数
    /// </summary>
    public int UniqueDevices { get; set; }

    /// <summary>
    /// 平均使用率
    /// </summary>
    public decimal AverageUsageRate { get; set; }

    /// <summary>
    /// 总生成数量（兼容属性）
    /// </summary>
    public int TotalGenerated
    {
        get => TotalCodes;
        set => TotalCodes = value;
    }

    /// <summary>
    /// 总激活数量（兼容属性）
    /// </summary>
    public int TotalActivated
    {
        get => TotalActivations;
        set => TotalActivations = value;
    }

    /// <summary>
    /// 当前有效数量（兼容属性）
    /// </summary>
    public int ActiveCount
    {
        get => ActiveCodes;
        set => ActiveCodes = value;
    }

    /// <summary>
    /// 成功激活率
    /// </summary>
    public decimal SuccessRate { get; set; }

    /// <summary>
    /// 按类型统计
    /// </summary>
    public Dictionary<string, int> TypeStatistics { get; set; } = new();

    /// <summary>
    /// 每日激活统计
    /// </summary>
    public List<DailyActivationStatsDto> DailyStats { get; set; } = new();

    /// <summary>
    /// 按状态统计
    /// </summary>
    public Dictionary<string, int> StatusStatistics { get; set; } = new();

    /// <summary>
    /// 即将过期数量（30天内）
    /// </summary>
    public int ExpiringSoonCount { get; set; }

    /// <summary>
    /// 统计时间范围
    /// </summary>
    public DateTime StatisticsFrom { get; set; }

    /// <summary>
    /// 统计结束时间
    /// </summary>
    public DateTime StatisticsTo { get; set; }
}

/// <summary>
/// 每日激活统计数据传输对象
/// </summary>
public class DailyActivationStatsDto
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// 日期字符串（用于前端显示）
    /// </summary>
    public string DateString { get; set; }

    /// <summary>
    /// 激活次数
    /// </summary>
    public int ActivationCount { get; set; }

    /// <summary>
    /// 新用户数
    /// </summary>
    public int NewUserCount { get; set; }

    /// <summary>
    /// 成功率
    /// </summary>
    public decimal SuccessRate { get; set; }

    /// <summary>
    /// 失败次数
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// 新激活码数量
    /// </summary>
    public int NewCodesCount { get; set; }
}

