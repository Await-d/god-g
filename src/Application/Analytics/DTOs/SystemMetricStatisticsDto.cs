// // ******************************************************************
// //       /\ /|       @file       SystemMetricStatisticsDto.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-23 18:34
// //    *(__\_\        @Copyright  Copyright (c) , 2025-03-29 12:03 Await
// // ******************************************************************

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
    public List<SystemMetricTimeSeriesDto> TimeSeries { get; set; } = new();

    /// <summary>
    /// 统计开始日期
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// 统计结束日期
    /// </summary>
    public DateTime EndDate { get; set; }
}