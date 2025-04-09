using System;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 自定义路由过滤器DTO
/// </summary>
public class CustomRouteFilterDto
{
    /// <summary>
    /// 过滤器ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 文件类型过滤器 (例如: image/jpeg,image/png)
    /// </summary>
    public string? FileTypeFilter { get; set; }

    /// <summary>
    /// 文件名过滤器 (例如: *.jpg,*.png)
    /// </summary>
    public string? FileNameFilter { get; set; }

    /// <summary>
    /// 标签过滤器
    /// </summary>
    public string? TagFilter { get; set; }

    /// <summary>
    /// 最小文件大小 (KB)
    /// </summary>
    public long? MinSize { get; set; }

    /// <summary>
    /// 最大文件大小 (KB)
    /// </summary>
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
    public int? MaxResults { get; set; }

    /// <summary>
    /// 排序字段
    /// </summary>
    public string? OrderBy { get; set; }

    /// <summary>
    /// 排序方向 (升序/降序)
    /// </summary>
    public bool IsAscending { get; set; }
}