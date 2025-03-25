using System;
using System.IO;
using System.Threading.Tasks;
using GodApi.Domain.Services.Storage;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GodApi.Infrastructure.Storage;

/// <summary>
/// 本地文件存储服务实现
/// </summary>
public class LocalFileStorageService : IFileStorageService
{
    private readonly IHostEnvironment _environment;
    private readonly FileStorageOptions _options;
    private readonly ILogger<LocalFileStorageService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="environment">Web主机环境</param>
    /// <param name="options">文件存储配置选项</param>
    /// <param name="logger">日志记录器</param>
    public LocalFileStorageService(
        IHostEnvironment environment,
        IOptions<FileStorageOptions> options,
        ILogger<LocalFileStorageService> logger)
    {
        _environment = environment;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// 保存文件
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="content">文件内容</param>
    /// <param name="contentType">内容类型</param>
    /// <returns>文件的唯一标识符</returns>
    public async Task<string> SaveFileAsync(string fileName, Stream content, string contentType)
    {
        try
        {
            // 验证文件类型
            if (!_options.AllowedFileTypes.Contains(contentType))
            {
                throw new ArgumentException($"文件类型 {contentType} 不被允许");
            }

            // 验证文件大小
            if (content.Length > _options.FileSizeLimit)
            {
                throw new ArgumentException($"文件大小超过限制: {content.Length} 字节, 最大允许: {_options.FileSizeLimit} 字节");
            }

            // 创建唯一的文件标识符
            string fileId = Guid.NewGuid().ToString();
            
            // 获取文件扩展名
            string extension = Path.GetExtension(fileName);
            
            // 创建相对存储路径
            string relativePath = DateTime.UtcNow.ToString("yyyy/MM/dd");
            string directoryPath = Path.Combine(_options.LocalRootPath, relativePath);
            
            // 构建绝对路径
            string absoluteDirectoryPath = _options.UseRelativePath
                ? Path.Combine(_environment.ContentRootPath, directoryPath)
                : directoryPath;
            
            // 确保目录存在
            if (!Directory.Exists(absoluteDirectoryPath))
            {
                Directory.CreateDirectory(absoluteDirectoryPath);
            }
            
            // 构建文件名
            string newFileName = $"{fileId}{extension}";
            string filePath = Path.Combine(absoluteDirectoryPath, newFileName);
            
            // 保存文件
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                content.Position = 0;
                await content.CopyToAsync(fileStream);
            }
            
            // 返回文件的存储路径（作为ID）
            string storagePath = Path.Combine(relativePath, newFileName).Replace("\\", "/");
            return storagePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "保存文件时发生错误: {FileName}, {ContentType}", fileName, contentType);
            throw;
        }
    }

    /// <summary>
    /// 获取文件
    /// </summary>
    /// <param name="fileId">文件ID（存储路径）</param>
    /// <returns>文件内容流</returns>
    public async Task<Stream> GetFileAsync(string fileId)
    {
        try
        {
            // 构建绝对文件路径
            string filePath = _options.UseRelativePath
                ? Path.Combine(_environment.ContentRootPath, _options.LocalRootPath, fileId)
                : Path.Combine(_options.LocalRootPath, fileId);
            
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("文件不存在: {FileId}", fileId);
                return null;
            }
            
            // 创建内存流，避免文件锁定
            var memoryStream = new MemoryStream();
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                await fileStream.CopyToAsync(memoryStream);
            }
            
            // 重置流位置
            memoryStream.Position = 0;
            return memoryStream;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取文件时发生错误: {FileId}", fileId);
            throw;
        }
    }

    /// <summary>
    /// 删除文件
    /// </summary>
    /// <param name="fileId">文件ID（存储路径）</param>
    /// <returns>是否删除成功</returns>
    public Task<bool> DeleteFileAsync(string fileId)
    {
        try
        {
            // 构建绝对文件路径
            string filePath = _options.UseRelativePath
                ? Path.Combine(_environment.ContentRootPath, _options.LocalRootPath, fileId)
                : Path.Combine(_options.LocalRootPath, fileId);
            
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("尝试删除不存在的文件: {FileId}", fileId);
                return Task.FromResult(false);
            }
            
            // 删除文件
            File.Delete(filePath);
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除文件时发生错误: {FileId}", fileId);
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// 获取文件访问URL
    /// </summary>
    /// <param name="fileId">文件ID（存储路径）</param>
    /// <param name="expiryTime">过期时间（分钟）</param>
    /// <returns>可访问的URL</returns>
    public Task<string> GetFileUrlAsync(string fileId, int expiryTime = 60)
    {
        // 本地实现简单返回URL，不支持过期
        string url = $"{_options.BaseUrl}/{fileId}".Replace("//", "/");
        return Task.FromResult(url);
    }
} 