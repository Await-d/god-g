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

    /// <summary>
    /// 保存文件分片
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="content">分片内容</param>
    /// <param name="contentType">内容类型</param>
    /// <param name="chunkIndex">分片索引</param>
    /// <param name="totalChunks">总分片数</param>
    /// <param name="tempId">临时文件ID</param>
    /// <returns>临时分片路径</returns>
    Task<string> SaveChunkAsync(string fileName, Stream content, string contentType, int chunkIndex, int totalChunks, string tempId);

    /// <summary>
    /// 合并分片
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="contentType">内容类型</param>
    /// <param name="totalChunks">总分片数</param>
    /// <param name="tempId">临时文件ID</param>
    /// <returns>合并后的文件路径</returns>
    Task<string> MergeChunksAsync(string fileName, string contentType, int totalChunks, string tempId);

    /// <summary>
    /// 读取文本文件内容
    /// </summary>
    /// <param name="fileId">文件ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件文本内容</returns>
    Task<string> ReadTextFileAsync(string fileId, CancellationToken cancellationToken = default);
}