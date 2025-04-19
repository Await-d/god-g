// // ******************************************************************
// //       /\ /|       @file       LocalFileStorageService.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 21:25
// //    *(__\_\        @Copyright  Copyright (c) , 2025-03-25 19:03 Await
// // ******************************************************************

using System;
using System.IO;
using System.Threading.Tasks;
using GodApi.Domain.Services.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IHostingEnvironment = Microsoft.Extensions.Hosting.IHostEnvironment;

namespace GodApi.Infrastructure.Storage;

/// <summary>
/// 本地文件存储服务实现
/// </summary>
public class LocalFileStorageService : IFileStorageService
{
    private readonly IHostingEnvironment _environment;
    private readonly ILogger<LocalFileStorageService> _logger;
    private readonly FileStorageOptions _options;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="environment">Web主机环境</param>
    /// <param name="options">文件存储配置选项</param>
    /// <param name="logger">日志记录器</param>
    public LocalFileStorageService(
        IHostingEnvironment environment,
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
            if (!_options.AllowedFileTypes.Contains(contentType)) throw new ArgumentException($"文件类型 {contentType} 不被允许");

            // 验证文件大小
            if (content.Length > _options.FileSizeLimit) throw new ArgumentException($"文件大小超过限制: {content.Length} 字节, 最大允许: {_options.FileSizeLimit} 字节");

            // 创建唯一的文件标识符
            var fileId = Guid.NewGuid().ToString();

            // 获取文件扩展名
            var extension = Path.GetExtension(fileName);

            // 创建相对存储路径
            var relativePath = DateTime.UtcNow.ToString("yyyy/MM/dd");
            var directoryPath = Path.Combine(_options.LocalRootPath, relativePath);

            // 构建绝对路径
            var absoluteDirectoryPath = _options.UseRelativePath
                ? Path.Combine(_environment.ContentRootPath, directoryPath)
                : directoryPath;

            // 确保目录存在
            if (!Directory.Exists(absoluteDirectoryPath)) Directory.CreateDirectory(absoluteDirectoryPath);

            // 构建文件名
            var newFileName = $"{fileId}{extension}";
            var filePath = Path.Combine(absoluteDirectoryPath, newFileName);

            // 保存文件
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                content.Position = 0;
                await content.CopyToAsync(fileStream);
            }

            // 返回文件的存储路径（作为ID）
            var storagePath = Path.Combine(relativePath, newFileName).Replace("\\", "/");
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
            var filePath = _options.UseRelativePath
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
            var filePath = _options.UseRelativePath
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
        var url = $"{_options.BaseUrl}/{fileId}";
        return Task.FromResult(url);
    }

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
    public async Task<string> SaveChunkAsync(string fileName, Stream content, string contentType, int chunkIndex, int totalChunks, string tempId)
    {
        try
        {
            // 创建临时目录路径 - 使用wwwroot目录
            var tempPath = Path.Combine("upload_temp", tempId);
            var absoluteTempPath = Path.Combine(_environment.ContentRootPath, tempPath);

            // 确保目录存在
            if (!Directory.Exists(absoluteTempPath)) Directory.CreateDirectory(absoluteTempPath);

            // 构建分片文件名
            var chunkFileName = $"chunk_{chunkIndex:D5}.part";
            var chunkFilePath = Path.Combine(absoluteTempPath, chunkFileName);

            // 保存分片文件
            using (var fileStream = new FileStream(chunkFilePath, FileMode.Create))
            {
                content.Position = 0;
                await content.CopyToAsync(fileStream);
            }

            // 返回临时路径 - 基于wwwroot的相对路径
            return Path.Combine(tempPath, chunkFileName).Replace("\\", "/");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "保存文件分片时发生错误: {FileName}, {ChunkIndex}/{TotalChunks}", fileName, chunkIndex, totalChunks);
            throw;
        }
    }

    /// <summary>
    /// 合并分片
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="contentType">内容类型</param>
    /// <param name="totalChunks">总分片数</param>
    /// <param name="tempId">临时文件ID</param>
    /// <returns>合并后的文件路径</returns>
    public async Task<string> MergeChunksAsync(string fileName, string contentType, int totalChunks, string tempId)
    {
        // 临时目录路径 - 使用wwwroot目录
        var tempPath = Path.Combine("upload_temp", tempId);
        var absoluteTempPath = Path.Combine(_environment.ContentRootPath, tempPath);

        try
        {
            // 验证临时目录是否存在
            if (!Directory.Exists(absoluteTempPath)) throw new DirectoryNotFoundException($"临时目录不存在: {tempPath}");

            // 验证所有分片是否存在
            for (var i = 0; i < totalChunks; i++)
            {
                var chunkFileName = $"chunk_{i:D5}.part";
                var chunkFilePath = Path.Combine(absoluteTempPath, chunkFileName);

                if (!File.Exists(chunkFilePath)) throw new FileNotFoundException($"分片文件不存在: {chunkFileName}");
            }

            // 创建最终文件的存储路径
            var fileId = Guid.NewGuid().ToString();
            var extension = Path.GetExtension(fileName);
            var relativePath = DateTime.UtcNow.ToString("yyyy/MM/dd");
            var directoryPath = Path.Combine(_options.LocalRootPath, relativePath);

            // 构建绝对路径
            var absoluteDirectoryPath = _options.UseRelativePath
                ? Path.Combine(_environment.ContentRootPath, directoryPath)
                : directoryPath;

            // 确保目录存在
            if (!Directory.Exists(absoluteDirectoryPath)) Directory.CreateDirectory(absoluteDirectoryPath);

            // 构建最终文件名
            var newFileName = $"{fileId}{extension}";
            var filePath = Path.Combine(absoluteDirectoryPath, newFileName);

            // 合并文件
            using (var outputStream = new FileStream(filePath, FileMode.Create))
            {
                for (var i = 0; i < totalChunks; i++)
                {
                    var chunkFileName = $"chunk_{i:D5}.part";
                    var chunkFilePath = Path.Combine(absoluteTempPath, chunkFileName);

                    using (var inputStream = new FileStream(chunkFilePath, FileMode.Open))
                    {
                        await inputStream.CopyToAsync(outputStream);
                    }
                }
            }

            // 返回文件的存储路径
            var storagePath = Path.Combine(relativePath, newFileName).Replace("\\", "/");

            // 清理临时文件
            try
            {
                Directory.Delete(absoluteTempPath, true);
            }
            catch (Exception ex)
            {
                // 记录但不抛出异常
                _logger.LogWarning(ex, "清理临时文件时发生错误: {TempPath}", absoluteTempPath);
            }

            return storagePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "合并文件分片时发生错误: {FileName}, {TotalChunks}, {TempId}", fileName, totalChunks, tempId);
            throw;
        }
    }

    public Task<string> ReadTextFileAsync(string fileId, CancellationToken cancellationToken = default)
    {
        try
        {
            //剔除多余前缀
            fileId = fileId.Replace(_options.BaseUrl + "/", "");
            // 构建绝对文件路径
            var filePath = _options.UseRelativePath
                ? Path.Combine(_environment.ContentRootPath, _options.LocalRootPath, fileId)
                : Path.Combine(_options.LocalRootPath, fileId);

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("文本文件不存在: {FileId}", fileId);
                return Task.FromResult(string.Empty);
            }

            // 读取文件内容
            var content = File.ReadAllText(filePath);
            return Task.FromResult(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "读取文本文件时发生错误: {FileId}", fileId);
            return Task.FromResult(string.Empty);
        }
    }
}