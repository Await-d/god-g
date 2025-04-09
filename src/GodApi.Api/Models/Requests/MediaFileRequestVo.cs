using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GodApi.Api.Models.Requests;

/// <summary>
/// 媒体文件上传请求模型
/// </summary>
public class MediaFileUploadRequestVo
{
    /// <summary>
    /// 文件名称
    /// </summary>
    [Required(ErrorMessage = "文件名称不能为空")]
    [StringLength(100, ErrorMessage = "文件名称长度不能超过100个字符")]
    public string FileName { get; set; }

    /// <summary>
    /// 文件
    /// </summary>
    [Required(ErrorMessage = "文件不能为空")]
    public IFormFile File { get; set; }

    /// <summary>
    /// 文件描述
    /// </summary>
    [StringLength(500, ErrorMessage = "文件描述长度不能超过500个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// 标签，以逗号分隔
    /// </summary>
    [StringLength(100, ErrorMessage = "标签不能超过100个字符")]
    public string? Tags { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; set; }
}

/// <summary>
/// 媒体文件批量上传请求模型
/// </summary>
public class MediaFileBatchUploadRequestVo
{
    /// <summary>
    /// 文件列表
    /// </summary>
    [Required(ErrorMessage = "文件列表不能为空")]
    public List<IFormFile> Files { get; set; }

    /// <summary>
    /// 文件名称列表 (可选，如果不提供则使用原始文件名)
    /// </summary>
    public List<string>? FileNames { get; set; }

    /// <summary>
    /// 文件描述列表 (可选)
    /// </summary>
    public List<string>? Descriptions { get; set; }

    /// <summary>
    /// 分类ID (可选，所有文件共用同一个分类)
    /// </summary>
    public Guid? CategoryId { get; set; }
}

/// <summary>
/// 媒体文件批量删除请求模型
/// </summary>
public class MediaFileBatchDeleteRequestVo
{
    /// <summary>
    /// 要删除的媒体文件ID列表
    /// </summary>
    [Required(ErrorMessage = "文件ID列表不能为空")]
    public List<Guid> Ids { get; set; }
}

/// <summary>
/// 媒体文件分片上传请求模型
/// </summary>
public class MediaFileChunkUploadRequestVo
{
    /// <summary>
    /// 文件分片
    /// </summary>
    [Required(ErrorMessage = "文件分片不能为空")]
    public IFormFile File { get; set; }

    /// <summary>
    /// 文件名称
    /// </summary>
    [Required(ErrorMessage = "文件名称不能为空")]
    [StringLength(100, ErrorMessage = "文件名称长度不能超过100个字符")]
    public string FileName { get; set; }

    /// <summary>
    /// 临时ID（用于标识分片属于哪个完整文件）
    /// </summary>
    [Required(ErrorMessage = "临时ID不能为空")]
    public string TempId { get; set; }

    /// <summary>
    /// 分片索引
    /// </summary>
    [Required(ErrorMessage = "分片索引不能为空")]
    public int ChunkIndex { get; set; }

    /// <summary>
    /// 总分片数
    /// </summary>
    [Required(ErrorMessage = "总分片数不能为空")]
    public int TotalChunks { get; set; }

    /// <summary>
    /// 文件描述
    /// </summary>
    [StringLength(500, ErrorMessage = "文件描述长度不能超过500个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; set; }
}

/// <summary>
/// 分片合并请求模型
/// </summary>
public class MediaFileMergeChunksRequestVo
{
    /// <summary>
    /// 文件名称
    /// </summary>
    [Required(ErrorMessage = "文件名称不能为空")]
    [StringLength(100, ErrorMessage = "文件名称长度不能超过100个字符")]
    public string FileName { get; set; }

    /// <summary>
    /// 临时ID（用于标识分片属于哪个完整文件）
    /// </summary>
    [Required(ErrorMessage = "临时ID不能为空")]
    public string TempId { get; set; }

    /// <summary>
    /// 总分片数
    /// </summary>
    [Required(ErrorMessage = "总分片数不能为空")]
    public int TotalChunks { get; set; }

    /// <summary>
    /// 文件大小（字节）
    /// </summary>
    [Required(ErrorMessage = "文件大小不能为空")]
    public long FileSize { get; set; }

    /// <summary>
    /// MIME类型
    /// </summary>
    [Required(ErrorMessage = "MIME类型不能为空")]
    public string MimeType { get; set; }

    /// <summary>
    /// 文件描述
    /// </summary>
    [StringLength(500, ErrorMessage = "文件描述长度不能超过500个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; set; }
}

/// <summary>
/// 媒体文件更新请求模型
/// </summary>
public class MediaFileUpdateRequestVo
{
    /// <summary>
    /// 文件名称
    /// </summary>
    [StringLength(200, ErrorMessage = "文件名称不能超过200个字符")]
    public string FileName { get; set; }

    /// <summary>
    /// 文件描述
    /// </summary>
    [StringLength(500, ErrorMessage = "文件描述不能超过500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// 标签，以逗号分隔
    /// </summary>
    [StringLength(100, ErrorMessage = "标签不能超过100个字符")]
    public string Tags { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; set; }
}

/// <summary>
/// 媒体文件查询请求模型
/// </summary>
public class MediaFileQueryRequestVo
{
    /// <summary>
    /// 文件类型
    /// </summary>
    public string? FileType { get; set; }

    /// <summary>
    /// 关键词（搜索文件名和描述）
    /// </summary>
    public string? Keyword { get; set; }

    /// <summary>
    /// 标签
    /// </summary>
    public string? Tag { get; set; }

    /// <summary>
    /// 是否只显示启用的文件
    /// </summary>
    public bool? OnlyActive { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// 页码
    /// </summary>
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 每页条数
    /// </summary>
    public int PageSize { get; set; } = 10;
}