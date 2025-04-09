using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 自定义路由过滤器
/// </summary>
public class CustomRouteFilter : Entity
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 路由
    /// </summary>
    public CustomRoute? Route { get; private set; }

    /// <summary>
    /// 文件类型过滤器 (例如: image/jpeg,image/png)
    /// </summary>
    public string? FileTypeFilter { get; private set; }

    /// <summary>
    /// 文件名过滤器 (例如: *.jpg,*.png)
    /// </summary>
    public string? FileNameFilter { get; private set; }

    /// <summary>
    /// 标签过滤器
    /// </summary>
    public string? TagFilter { get; private set; }

    /// <summary>
    /// 最小文件大小 (KB)
    /// </summary>
    public long? MinSize { get; private set; }

    /// <summary>
    /// 最大文件大小 (KB)
    /// </summary>
    public long? MaxSize { get; private set; }

    /// <summary>
    /// 最早创建时间
    /// </summary>
    public DateTime? MinCreatedAt { get; private set; }

    /// <summary>
    /// 最晚创建时间
    /// </summary>
    public DateTime? MaxCreatedAt { get; private set; }

    /// <summary>
    /// 最大返回数量
    /// </summary>
    public int? MaxResults { get; private set; }

    /// <summary>
    /// 排序字段
    /// </summary>
    public string? OrderBy { get; private set; }

    /// <summary>
    /// 排序方向 (升序/降序)
    /// </summary>
    public bool IsAscending { get; private set; }

    protected CustomRouteFilter() { }

    public CustomRouteFilter(
        Guid routeId,
        string? fileTypeFilter = null,
        string? fileNameFilter = null,
        string? tagFilter = null,
        long? minSize = null,
        long? maxSize = null,
        DateTime? minCreatedAt = null,
        DateTime? maxCreatedAt = null,
        int? maxResults = null,
        string? orderBy = null,
        bool isAscending = true)
    {
        Id = Guid.NewGuid();
        RouteId = routeId;
        FileTypeFilter = fileTypeFilter;
        FileNameFilter = fileNameFilter;
        TagFilter = tagFilter;
        MinSize = minSize;
        MaxSize = maxSize;
        MinCreatedAt = minCreatedAt;
        MaxCreatedAt = maxCreatedAt;
        MaxResults = maxResults;
        OrderBy = orderBy;
        IsAscending = isAscending;
    }

    /// <summary>
    /// 更新过滤器信息
    /// </summary>
    public void Update(
        string? fileTypeFilter,
        string? fileNameFilter,
        string? tagFilter,
        long? minSize,
        long? maxSize,
        DateTime? minCreatedAt,
        DateTime? maxCreatedAt,
        int? maxResults,
        string? orderBy,
        bool isAscending)
    {
        FileTypeFilter = fileTypeFilter;
        FileNameFilter = fileNameFilter;
        TagFilter = tagFilter;
        MinSize = minSize;
        MaxSize = maxSize;
        MinCreatedAt = minCreatedAt;
        MaxCreatedAt = maxCreatedAt;
        MaxResults = maxResults;
        OrderBy = orderBy;
        IsAscending = isAscending;
    }
}