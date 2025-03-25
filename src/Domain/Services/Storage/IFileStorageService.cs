namespace GodApi.Domain.Services.Storage;

/// <summary>
/// 文件存储服务接口
/// </summary>
public interface IFileStorageService : IDomainService
{
    /// <summary>
    /// 保存文件
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="content">文件内容</param>
    /// <param name="contentType">内容类型</param>
    /// <returns>文件的唯一标识符</returns>
    Task<string> SaveFileAsync(string fileName, Stream content, string contentType);
    
    /// <summary>
    /// 获取文件
    /// </summary>
    /// <param name="fileId">文件ID</param>
    /// <returns>文件内容流</returns>
    Task<Stream> GetFileAsync(string fileId);
    
    /// <summary>
    /// 删除文件
    /// </summary>
    /// <param name="fileId">文件ID</param>
    /// <returns>是否删除成功</returns>
    Task<bool> DeleteFileAsync(string fileId);
    
    /// <summary>
    /// 获取文件访问URL
    /// </summary>
    /// <param name="fileId">文件ID</param>
    /// <param name="expiryTime">过期时间（分钟）</param>
    /// <returns>可访问的URL</returns>
    Task<string> GetFileUrlAsync(string fileId, int expiryTime = 60);
} 