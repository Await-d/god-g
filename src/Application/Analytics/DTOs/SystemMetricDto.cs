using System;

namespace GodApi.Application.Analytics.DTOs;

/// <summary>
/// 系统指标DTO
/// </summary>
public class SystemMetricDto
{
    /// <summary>
    /// 指标ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 指标名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 指标值
    /// </summary>
    public string Value { get; set; }

    /// <summary>
    /// 指标单位
    /// </summary>
    public string Unit { get; set; }

    /// <summary>
    /// 指标类别
    /// </summary>
    public string Category { get; set; }

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}