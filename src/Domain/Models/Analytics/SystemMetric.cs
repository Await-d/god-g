using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Analytics;

/// <summary>
/// 系统指标实体类
/// </summary>
public class SystemMetric : Entity
{
    /// <summary>
    /// 指标名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 指标值
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// 指标单位
    /// </summary>
    public string Unit { get; private set; }

    /// <summary>
    /// 指标分类
    /// </summary>
    public string Category { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime Timestamp { get; private set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="value">指标值</param>
    /// <param name="unit">指标单位</param>
    /// <param name="category">指标分类</param>
    public SystemMetric(string name, string value, string unit, string category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullException(nameof(value));

        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentNullException(nameof(unit));

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentNullException(nameof(category));

        Name = name;
        Value = value;
        Unit = unit;
        Category = category;
        Timestamp = DateTime.UtcNow;
    }

    protected SystemMetric() { }
}