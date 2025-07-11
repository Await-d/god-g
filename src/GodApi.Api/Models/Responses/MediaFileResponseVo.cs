using System;

namespace GodApi.Api.Models.Responses;

/// <summary>
/// 媒体文件响应模型
/// </summary>
public class MediaFileResponseVo
{
    /// <summary>
    /// 文件ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 文件名称
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// 文件路径
    /// </summary>
    public string FilePath { get; set; }

    /// <summary>
    /// 文件类型
    /// </summary>
    public string FileType { get; set; }

    /// <summary>
    /// 文件大小（MB）
    /// </summary>
    public long SizeInMB { get; set; }

    /// <summary>
    /// 文件描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 文件URL
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// 标签（以逗号分隔）
    /// </summary>
    public string Tags { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// 分片上传响应模型
/// </summary>
public class ChunkUploadResponseVo
{
    /// <summary>
    /// 分片索引
    /// </summary>
    public int ChunkIndex { get; set; }
    
    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; set; }
    
    /// <summary>
    /// 临时ID
    /// </summary>
    public string TempId { get; set; }
    
    /// <summary>
    /// 是否上传成功
    /// </summary>
    public bool Success { get; set; }
}