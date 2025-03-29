using System;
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
    public string Description { get; set; }

    /// <summary>
    /// 文件标签（以逗号分隔）
    /// </summary>
    [StringLength(200, ErrorMessage = "标签长度不能超过200个字符")]
    public string Tags { get; set; }
}

/// <summary>
/// 媒体文件更新请求模型
/// </summary>
public class MediaFileUpdateRequestVo
{
    /// <summary>
    /// 文件名称
    /// </summary>
    [StringLength(100, ErrorMessage = "文件名称长度不能超过100个字符")]
    public string FileName { get; set; }

    /// <summary>
    /// 文件描述
    /// </summary>
    [StringLength(500, ErrorMessage = "文件描述长度不能超过500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 文件标签（以逗号分隔）
    /// </summary>
    [StringLength(200, ErrorMessage = "标签长度不能超过200个字符")]
    public string Tags { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool? IsActive { get; set; }
}

/// <summary>
/// 媒体文件查询请求模型
/// </summary>
public class MediaFileQueryRequestVo
{
    /// <summary>
    /// 文件类型
    /// </summary>
    public string FileType { get; set; }

    /// <summary>
    /// 关键词（搜索文件名和描述）
    /// </summary>
    public string Keyword { get; set; }

    /// <summary>
    /// 标签
    /// </summary>
    public string Tag { get; set; }

    /// <summary>
    /// 是否只显示启用的文件
    /// </summary>
    public bool? OnlyActive { get; set; }

    /// <summary>
    /// 页码
    /// </summary>
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 每页条数
    /// </summary>
    public int PageSize { get; set; } = 10;
}