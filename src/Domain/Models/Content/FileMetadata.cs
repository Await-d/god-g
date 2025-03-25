namespace GodApi.Domain.Models.Content;

/// <summary>
/// 文件元数据
/// </summary>
public class FileMetadata
{
    /// <summary>
    /// 文件标识符
    /// </summary>
    public string Id { get; private set; }
    
    /// <summary>
    /// 原始文件名
    /// </summary>
    public string FileName { get; private set; }
    
    /// <summary>
    /// 内容类型（MIME类型）
    /// </summary>
    public string ContentType { get; private set; }
    
    /// <summary>
    /// 文件大小（字节）
    /// </summary>
    public long FileSize { get; private set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 上传者ID
    /// </summary>
    public Guid? UploaderId { get; private set; }
    
    /// <summary>
    /// 存储路径或标识符
    /// </summary>
    public string StoragePath { get; private set; }

    /// <summary>
    /// 创建文件元数据对象
    /// </summary>
    /// <param name="id">文件标识符</param>
    /// <param name="fileName">原始文件名</param>
    /// <param name="contentType">内容类型</param>
    /// <param name="fileSize">文件大小</param>
    /// <param name="storagePath">存储路径</param>
    /// <param name="uploaderId">上传者ID</param>
    public FileMetadata(string id, string fileName, string contentType, long fileSize, string storagePath, Guid? uploaderId = null)
    {
        Id = id;
        FileName = fileName;
        ContentType = contentType;
        FileSize = fileSize;
        StoragePath = storagePath;
        UploaderId = uploaderId;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 检查文件是否为图片
    /// </summary>
    /// <returns>是否为图片</returns>
    public bool IsImage()
    {
        return ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 检查文件是否为视频
    /// </summary>
    /// <returns>是否为视频</returns>
    public bool IsVideo()
    {
        return ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 检查文件是否为文档
    /// </summary>
    /// <returns>是否为文档</returns>
    public bool IsDocument()
    {
        string[] documentTypes = new[] 
        { 
            "application/pdf", 
            "application/msword", 
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "application/vnd.ms-excel",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "application/vnd.ms-powerpoint",
            "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            "text/plain"
        };
        
        return documentTypes.Contains(ContentType, StringComparer.OrdinalIgnoreCase);
    }
} 