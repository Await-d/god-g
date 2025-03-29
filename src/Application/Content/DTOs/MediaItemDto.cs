using System;
using System.Collections.Generic;

namespace GodApi.Application.Content.DTOs;

/// <summary>
/// 媒体项DTO
/// </summary>
public class MediaItemDto
{
    /// <summary>
    /// 媒体项ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 媒体项名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 媒体项描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 媒体类型
    /// </summary>
    public string Type { get; set; }

    /// <summary>
    /// 内容路径
    /// </summary>
    public string ContentPath { get; set; }

    /// <summary>
    /// MIME类型
    /// </summary>
    public string MimeType { get; set; }

    /// <summary>
    /// 文件大小(字节)
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// 校验和
    /// </summary>
    public string Checksum { get; set; }

    /// <summary>
    /// 是否可用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 数据源类型
    /// </summary>
    public string SourceType { get; set; }

    /// <summary>
    /// 数据源ID
    /// </summary>
    public string SourceId { get; set; }

    /// <summary>
    /// 标签列表
    /// </summary>
    public List<string> Tags { get; set; } = new List<string>();

    /// <summary>
    /// 所属分类列表
    /// </summary>
    public List<MediaCategoryDto> Categories { get; set; } = new List<MediaCategoryDto>();

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 文件URL
    /// </summary>
    public string Url { get; set; }
}