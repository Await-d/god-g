using System;
using GodApi.Application.License.DTOs;
using GodApi.Application.Responses;

namespace GodApi.Api.Models.Responses.License;

/// <summary>
/// 激活码响应
/// </summary>
public class ActivationCodeResponse
{
    /// <summary>
    /// 激活码ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 激活码值
    /// </summary>
    public string CodeValue { get; set; } = string.Empty;

    /// <summary>
    /// 激活码类型
    /// </summary>
    public string CodeType { get; set; } = string.Empty;

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 有效期至
    /// </summary>
    public DateTime ValidUntil { get; set; }

    /// <summary>
    /// VIP权益类型
    /// </summary>
    public string? BenefitType { get; set; }

    /// <summary>
    /// 权益值
    /// </summary>
    public int? BenefitValue { get; set; }

    /// <summary>
    /// 最大使用次数
    /// </summary>
    public int? MaxUsageCount { get; set; }

    /// <summary>
    /// 已使用次数
    /// </summary>
    public int UsedCount { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 创建者用户名
    /// </summary>
    public string CreatedByUserName { get; set; } = string.Empty;

    /// <summary>
    /// 批次ID
    /// </summary>
    public string? BatchId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired { get; set; }

    /// <summary>
    /// 是否可用
    /// </summary>
    public bool IsAvailable { get; set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// 从DTO转换
    /// </summary>
    public static ActivationCodeResponse From(ActivationCodeDto dto)
    {
        return new ActivationCodeResponse
        {
            Id = dto.Id,
            CodeValue = dto.CodeValue,
            CodeType = dto.CodeType.ToString(),
            IsActive = dto.IsActive,
            ValidUntil = dto.ExpiresAt ?? DateTime.MaxValue,
            BenefitType = dto.BenefitType?.ToString(),
            BenefitValue = null, // Not available in DTO
            MaxUsageCount = dto.UsageLimit,
            UsedCount = dto.CurrentUsage,
            CreatedAt = dto.CreatedAt,
            CreatedByUserName = dto.CreatedByUserName,
            BatchId = dto.BatchId,
            Notes = dto.Notes,
            IsExpired = dto.IsExpired,
            IsAvailable = dto.CanActivate,
            LastUsedAt = dto.UpdatedAt
        };
    }
}

/// <summary>
/// 激活码统计响应
/// </summary>
public class ActivationCodeStatisticsResponse
{
    /// <summary>
    /// 总数
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 活跃数量
    /// </summary>
    public int ActiveCount { get; set; }

    /// <summary>
    /// 已使用数量
    /// </summary>
    public int UsedCount { get; set; }

    /// <summary>
    /// 已过期数量
    /// </summary>
    public int ExpiredCount { get; set; }

    /// <summary>
    /// 各类型统计
    /// </summary>
    public Dictionary<string, int> TypeStatistics { get; set; } = new();

    /// <summary>
    /// 各权益类型统计
    /// </summary>
    public Dictionary<string, int> BenefitTypeStatistics { get; set; } = new();

    /// <summary>
    /// 最近30天使用统计
    /// </summary>
    public List<DailyUsageStatistic> DailyUsageStatistics { get; set; } = new();

    /// <summary>
    /// 从DTO转换
    /// </summary>
    public static ActivationCodeStatisticsResponse From(ActivationCodeStatisticsDto dto)
    {
        return new ActivationCodeStatisticsResponse
        {
            TotalCount = dto.TotalCodes,
            ActiveCount = dto.ActiveCodes,
            UsedCount = dto.UsedCodes,
            ExpiredCount = dto.ExpiredCodes,
            TypeStatistics = dto.TypeStatistics.ToDictionary(
                kv => kv.Key.ToString(),
                kv => kv.Value),
            BenefitTypeStatistics = dto.TypeStatistics.ToDictionary(
                kv => kv.Key?.ToString() ?? "None",
                kv => kv.Value),
            DailyUsageStatistics = dto.DailyStats.Select(ds => new DailyUsageStatistic
            {
                Date = ds.Date,
                UsageCount = ds.ActivationCount,
                NewCodesCount = ds.NewCodesCount
            }).ToList()
        };
    }
}

/// <summary>
/// 每日使用统计
/// </summary>
public class DailyUsageStatistic
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 新增激活码数量
    /// </summary>
    public int NewCodesCount { get; set; }

    /// <summary>
    /// 从DTO转换
    /// </summary>
    public static DailyUsageStatistic From(ActivationCodeDailyStatisticDto dto)
    {
        return new DailyUsageStatistic
        {
            Date = dto.Date,
            UsageCount = dto.UsedCount,
            NewCodesCount = dto.GeneratedCount
        };
    }
}

/// <summary>
/// 激活码验证响应
/// </summary>
public class ActivationCodeValidationResponse
{
    /// <summary>
    /// 是否有效
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 激活码信息
    /// </summary>
    public ActivationCodeResponse? ActivationCode { get; set; }

    /// <summary>
    /// 验证消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string? DeviceFingerprint { get; set; }

    /// <summary>
    /// 从DTO转换
    /// </summary>
    public static ActivationCodeValidationResponse From(ActivationCodeValidationDto dto)
    {
        return new ActivationCodeValidationResponse
        {
            IsValid = dto.IsValid,
            ActivationCode = null, // Not provided in this DTO
            Message = dto.ErrorMessage ?? "验证成功",
            DeviceFingerprint = null // Not provided in this DTO
        };
    }
}

/// <summary>
/// 激活码使用响应
/// </summary>
public class ActivationCodeUsageResponse
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 激活记录
    /// </summary>
    public ActivationRecordResponse? ActivationRecord { get; set; }

    /// <summary>
    /// 从DTO转换
    /// </summary>
    public static ActivationCodeUsageResponse From(ActivationCodeUsageResultDto dto)
    {
        return new ActivationCodeUsageResponse
        {
            Success = dto.Success,
            Message = dto.ErrorMessage ?? "使用成功",
            ActivationRecord = null // Need to create from other properties
        };
    }
}

/// <summary>
/// 激活记录响应
/// </summary>
public class ActivationRecordResponse
{
    /// <summary>
    /// 记录ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 激活码ID
    /// </summary>
    public Guid ActivationCodeId { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 激活时间
    /// </summary>
    public DateTime ActivatedAt { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string? DeviceFingerprint { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 从DTO转换
    /// </summary>
    public static ActivationRecordResponse From(ActivationRecordDto dto)
    {
        return new ActivationRecordResponse
        {
            Id = dto.Id,
            ActivationCodeId = dto.ActivationCodeId,
            UserId = dto.UserId,
            ActivatedAt = dto.ActivatedAt,
            IpAddress = dto.IpAddress,
            DeviceFingerprint = dto.DeviceFingerprint,
            UserAgent = dto.UserAgent
        };
    }
}

/// <summary>
/// 分页激活码响应
/// </summary>
public class PagedActivationCodeResponse
{
    /// <summary>
    /// 激活码列表
    /// </summary>
    public List<ActivationCodeResponse> Items { get; set; } = new();

    /// <summary>
    /// 总记录数
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 当前页码
    /// </summary>
    public int PageIndex { get; set; }

    /// <summary>
    /// 每页大小
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 总页数
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// 是否有上一页
    /// </summary>
    public bool HasPreviousPage { get; set; }

    /// <summary>
    /// 是否有下一页
    /// </summary>
    public bool HasNextPage { get; set; }

    /// <summary>
    /// 从DTO转换
    /// </summary>
    public static PagedActivationCodeResponse From(PagedResult<ActivationCodeDto> pagedResult)
    {
        return new PagedActivationCodeResponse
        {
            Items = pagedResult.Items.Select(ActivationCodeResponse.From).ToList(),
            TotalCount = pagedResult.TotalCount,
            PageIndex = pagedResult.PageIndex,
            PageSize = pagedResult.PageSize,
            TotalPages = pagedResult.TotalPages,
            HasPreviousPage = pagedResult.HasPreviousPage,
            HasNextPage = pagedResult.HasNextPage
        };
    }
}