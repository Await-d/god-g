namespace GodApi.Infrastructure.Storage;

/// <summary>
/// 文件存储配置选项
/// </summary>
public class FileStorageOptions
{
    /// <summary>
    /// 存储类型（Local, Azure, AWS等）
    /// </summary>
    public string StorageType { get; set; } = "Local";
    
    /// <summary>
    /// 本地存储根路径
    /// </summary>
    public string LocalRootPath { get; set; } = "wwwroot/uploads";
    
    /// <summary>
    /// 是否使用相对路径
    /// </summary>
    public bool UseRelativePath { get; set; } = true;
    
    /// <summary>
    /// 文件URL的基础地址
    /// </summary>
    public string BaseUrl { get; set; } = "/uploads";
    
    /// <summary>
    /// 文件大小限制（字节）
    /// </summary>
    public long FileSizeLimit { get; set; } = 10 * 1024 * 1024; // 默认10MB
    
    /// <summary>
    /// 允许的文件类型
    /// </summary>
    public string[] AllowedFileTypes { get; set; } = new[] 
    { 
        "image/jpeg", 
        "image/png", 
        "image/gif", 
        "application/pdf",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "text/plain",
        "video/mp4"
    };
} 