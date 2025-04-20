using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs;

/// <summary>
/// 系统指标统计DTO
/// </summary>
public class SystemMetricStatisticsDto
{
    /// <summary>
    /// 指标名称
    /// </summary>
    public string MetricName { get; set; }

    /// <summary>
    /// 指标类别
    /// </summary>
    public string Category { get; set; }

    /// <summary>
    /// 指标单位
    /// </summary>
    public string Unit { get; set; }

    /// <summary>
    /// 平均值
    /// </summary>
    public double AverageValue { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public double MaxValue { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    public double MinValue { get; set; }

    /// <summary>
    /// 时间序列数据
    /// </summary>
    public List<SystemMetricTimeSeriesDto> TimeSeries { get; set; } = new List<SystemMetricTimeSeriesDto>();

    /// <summary>
    /// 统计开始日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 统计结束日期
    /// </summary>
    public DateTime EndDate { get; set; }
}

/// <summary>
/// 系统指标时间序列DTO
/// </summary>
public class SystemMetricTimeSeriesDto
{
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// 指标值
    /// </summary>
    public string Value { get; set; }
}