using System;
using System.Collections.Generic;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 内容过滤条件
/// </summary>
public class ContentFilter
{
    /// <summary>
    /// 仅发布的内容
    /// </summary>
    public bool PublishedOnly { get; set; } = true;

    /// <summary>
    /// 作者ID
    /// </summary>
    public Guid? AuthorId { get; set; }

    /// <summary>
    /// 包含任一标签
    /// </summary>
    public List<string> IncludeAnyTags { get; set; } = new List<string>();

    /// <summary>
    /// 必须包含所有标签
    /// </summary>
    public List<string> IncludeAllTags { get; set; } = new List<string>();

    /// <summary>
    /// 排除任一标签
    /// </summary>
    public List<string> ExcludeAnyTags { get; set; } = new List<string>();

    /// <summary>
    /// 最小创建日期
    /// </summary>
    public DateTime? MinCreateDate { get; set; }

    /// <summary>
    /// 最大创建日期
    /// </summary>
    public DateTime? MaxCreateDate { get; set; }

    /// <summary>
    /// 关键词搜索（在标题和内容中）
    /// </summary>
    public string Keyword { get; set; }

    /// <summary>
    /// 最小内容长度
    /// </summary>
    public int? MinContentLength { get; set; }

    /// <summary>
    /// 最大内容长度
    /// </summary>
    public int? MaxContentLength { get; set; }

    /// <summary>
    /// 是否有效
    /// </summary>
    /// <returns>是否有效</returns>
    public bool IsValid()
    {
        // 检查日期范围是否有效
        if (MinCreateDate.HasValue && MaxCreateDate.HasValue && MinCreateDate > MaxCreateDate)
        {
            return false;
        }

        // 检查内容长度范围是否有效
        if (MinContentLength.HasValue && MaxContentLength.HasValue && MinContentLength > MaxContentLength)
        {
            return false;
        }

        return true;
    }
}