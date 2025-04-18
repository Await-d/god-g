using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 创建自定义路由过滤器请求DTO
/// </summary>
public class CreateCustomRouteFilterDto
{
    /// <summary>
    /// ID
    /// </summary>
    public Guid? Id { get; set; }

    /// <summary>
    /// 文件类型过滤器 (例如: image/jpeg,image/png)
    /// </summary>
    [StringLength(500, ErrorMessage = "文件类型过滤器长度不能超过500个字符")]
    public string? FileTypeFilter { get; set; }

    /// <summary>
    /// 文件名过滤器 (例如: *.jpg,*.png)
    /// </summary>
    [StringLength(500, ErrorMessage = "文件名过滤器长度不能超过500个字符")]
    public string? FileNameFilter { get; set; }

    /// <summary>
    /// 标签过滤器
    /// </summary>
    [StringLength(500, ErrorMessage = "标签过滤器长度不能超过500个字符")]
    public string? TagFilter { get; set; }

    /// <summary>
    /// 最小文件大小 (KB)
    /// </summary>
    [Range(0, long.MaxValue, ErrorMessage = "最小文件大小不能为负数")]
    public long? MinSize { get; set; }

    /// <summary>
    /// 最大文件大小 (KB)
    /// </summary>
    [Range(0, long.MaxValue, ErrorMessage = "最大文件大小不能为负数")]
    public long? MaxSize { get; set; }

    /// <summary>
    /// 最早创建时间
    /// </summary>
    public DateTime? MinCreatedAt { get; set; }

    /// <summary>
    /// 最晚创建时间
    /// </summary>
    public DateTime? MaxCreatedAt { get; set; }

    /// <summary>
    /// 最大返回数量
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "最大返回数量不能为负数")]
    public int? MaxResults { get; set; }

    /// <summary>
    /// 排序字段
    /// </summary>
    [StringLength(50, ErrorMessage = "排序字段长度不能超过50个字符")]
    public string? OrderBy { get; set; }

    /// <summary>
    /// 排序方向 (升序/降序)
    /// </summary>
    public bool IsAscending { get; set; } = true;
}