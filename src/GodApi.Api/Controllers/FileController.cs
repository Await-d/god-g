using GodApi.Api.Models.Responses;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Services.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.IO;
using System.Threading.Tasks;
using GodApi.Application.Responses;

namespace GodApi.Api.Controllers;

/// <summary>
/// 文件管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;
    private readonly FileExtensionContentTypeProvider _contentTypeProvider;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="fileStorageService">文件存储服务</param>
    public FileController(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
        _contentTypeProvider = new FileExtensionContentTypeProvider();
    }

    /// <summary>
    /// 上传文件
    /// </summary>
    /// <param name="file">文件</param>
    /// <returns>文件元数据</returns>
    [HttpPost("upload")]
    public async Task<ApiResult<FileMetadataDto>> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return ApiResult<FileMetadataDto>.CreateFail("未提供文件");
        }

        // 获取文件内容类型
        string contentType = file.ContentType;
        if (string.IsNullOrEmpty(contentType))
        {
            if (!_contentTypeProvider.TryGetContentType(file.FileName, out contentType))
            {
                contentType = "application/octet-stream";
            }
        }

        // 保存文件
        using (var stream = file.OpenReadStream())
        {
            string fileId = await _fileStorageService.SaveFileAsync(file.FileName, stream, contentType);
            
            // 构建文件元数据DTO
            var fileMetadata = new FileMetadataDto
            {
                Id = fileId,
                FileName = file.FileName,
                ContentType = contentType,
                FileSize = file.Length,
                Url = await _fileStorageService.GetFileUrlAsync(fileId)
            };
            
            return ApiResult<FileMetadataDto>.CreateSuccess(fileMetadata, "文件上传成功");
        }
    }

    /// <summary>
    /// 获取文件
    /// </summary>
    /// <param name="id">文件ID</param>
    /// <returns>文件内容</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetFile(string id)
    {
        var fileStream = await _fileStorageService.GetFileAsync(id);
        if (fileStream == null)
        {
            return NotFound("文件不存在");
        }

        // 尝试获取文件内容类型
        string contentType = "application/octet-stream";
        string fileName = Path.GetFileName(id);
        if (!string.IsNullOrEmpty(fileName))
        {
            _contentTypeProvider.TryGetContentType(fileName, out contentType);
        }

        return File(fileStream, contentType);
    }

    /// <summary>
    /// 删除文件
    /// </summary>
    /// <param name="id">文件ID</param>
    /// <returns>删除结果</returns>
    [HttpDelete("{id}")]
    public async Task<ApiResult> DeleteFile(string id)
    {
        bool result = await _fileStorageService.DeleteFileAsync(id);
        if (result)
        {
            return ApiResult.CreateSuccess("文件删除成功");
        }
        else
        {
            return ApiResult.CreateFail("文件删除失败");
        }
    }
}

/// <summary>
/// 文件元数据DTO
/// </summary>
public class FileMetadataDto
{
    /// <summary>
    /// 文件ID
    /// </summary>
    public string Id { get; set; }
    
    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; set; }
    
    /// <summary>
    /// 内容类型
    /// </summary>
    public string ContentType { get; set; }
    
    /// <summary>
    /// 文件大小
    /// </summary>
    public long FileSize { get; set; }
    
    /// <summary>
    /// 文件URL
    /// </summary>
    public string Url { get; set; }
} 