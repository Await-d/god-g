using System;
using System.Collections.Generic;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 媒体分类DTO
/// </summary>
public class MediaCategoryDto
{
    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 分类名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 分类描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// 父分类ID
    /// </summary>
    public Guid? ParentId { get; set; }

    /// <summary>
    /// 父分类名称
    /// </summary>
    public string ParentName { get; set; }

    /// <summary>
    /// 分类路径
    /// </summary>
    public string Path { get; set; }

    /// <summary>
    /// 层级深度
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 子分类列表
    /// </summary>
    public List<MediaCategoryDto> Children { get; set; } = new List<MediaCategoryDto>();

    /// <summary>
    /// 是否可用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// 媒体项数量
    /// </summary>
    public int MediaItemCount { get; set; }
}