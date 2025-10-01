using System;
using System.Collections.Generic;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// 批量操作结果DTO
/// </summary>
/// <typeparam name="T">操作结果类型</typeparam>
public class BatchOperationResultDto<T>
{
    /// <summary>
    /// 总数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 成功数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 失败数量
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// 成功率
    /// </summary>
    public double SuccessRate => TotalCount == 0 ? 0 : (double)SuccessCount / TotalCount * 100;

    /// <summary>
    /// 成功结果列表
    /// </summary>
    public List<T> SuccessResults { get; set; } = new();

    /// <summary>
    /// 失败结果列表
    /// </summary>
    public List<BatchOperationError> Errors { get; set; } = new();

    /// <summary>
    /// 操作是否完全成功
    /// </summary>
    public bool IsCompleteSuccess => FailureCount == 0;

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime OperationTime { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 操作持续时间（毫秒）
    /// </summary>
    public long DurationMs { get; set; }
}

/// <summary>
/// 批量操作错误信息
/// </summary>
public class BatchOperationError
{
    /// <summary>
    /// 错误项目索引
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 错误项目标识符
    /// </summary>
    public string ItemIdentifier { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息
    /// </summary>
    public string ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// 错误详情
    /// </summary>
    public string? ErrorDetails { get; set; }

    /// <summary>
    /// 错误发生时间
    /// </summary>
    public DateTime ErrorTime { get; set; } = DateTime.UtcNow;
}