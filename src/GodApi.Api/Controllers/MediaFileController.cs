using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GodApi.Api.Extensions;
using GodApi.Api.Models.Requests;
using GodApi.Api.Models.Responses;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Media.Dtos;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using GodApi.Infrastructure.Utils;

namespace GodApi.Api.Controllers
{
    /// <summary>
    /// 媒体文件控制器
    /// </summary>
    [ApiController]
    [Route("api/mediafile")]
    [Authorize]
    public class MediaFileController : ControllerBase
    {
        private readonly IMediaFileRepository _mediaFileRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IMediaCategoryService _mediaCategoryService;
        private readonly IMediaCategoryRepository _mediaCategoryRepository;
        private readonly ILogger<MediaFileController> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mediaFileRepository">媒体文件仓储</param>
        /// <param name="fileStorageService">文件存储服务</param>
        /// <param name="mediaCategoryService">媒体分类服务</param>
        /// <param name="mediaCategoryRepository">媒体分类仓储</param>
        /// <param name="logger">日志记录器</param>
        public MediaFileController(
            IMediaFileRepository mediaFileRepository,
            IFileStorageService fileStorageService,
            IMediaCategoryService mediaCategoryService,
            IMediaCategoryRepository mediaCategoryRepository,
            ILogger<MediaFileController> logger)
        {
            _mediaFileRepository = mediaFileRepository;
            _fileStorageService = fileStorageService;
            _mediaCategoryService = mediaCategoryService;
            _mediaCategoryRepository = mediaCategoryRepository;
            _logger = logger;
        }

        /// <summary>
        /// 获取当前用户的媒体文件列表
        /// </summary>
        /// <param name="query">查询参数</param>
        /// <returns>媒体文件列表</returns>
        [HttpGet]
        public async Task<ApiResult<PagedResult<MediaFileDto>>> GetMediaFiles([FromQuery] MediaFileQueryRequestVo query)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<PagedResult<MediaFileDto>>.CreateFail("无法识别当前用户");
                }

                // 获取媒体文件列表
                var mediaFiles = await _mediaFileRepository.GetByUserIdAsync(userId);

                // 根据查询条件筛选
                var filteredFiles = mediaFiles.AsQueryable();

                if (!string.IsNullOrEmpty(query.FileType))
                {
                    filteredFiles = filteredFiles.Where(f => f.FileType == query.FileType);
                }

                if (!string.IsNullOrEmpty(query.Keyword))
                {
                    filteredFiles = filteredFiles.Where(f =>
                        f.FileName.Contains(query.Keyword) ||
                        (f.Description != null && f.Description.Contains(query.Keyword)));
                }

                if (query.OnlyActive.HasValue)
                {
                    filteredFiles = filteredFiles.Where(f => f.IsActive == query.OnlyActive.Value);
                }

                if (query.CategoryId.HasValue && query.CategoryId != Guid.Empty)
                {
                    filteredFiles = filteredFiles.Where(f => f.CategoryId == query.CategoryId);
                }

                // 计算总记录数
                int totalCount = filteredFiles.Count();

                // 分页
                var pagedFiles = filteredFiles
                    .OrderByDescending(f => f.CreatedAt)
                    .Skip((query.PageIndex - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .ToList();

                // 转换为响应模型
                var result = new List<MediaFileDto>();
                foreach (var file in pagedFiles)
                {
                    result.Add(new MediaFileDto
                    {
                        Id = file.Id,
                        UserId = file.UserId,
                        FileName = file.FileName,
                        FilePath = file.FilePath,
                        FileType = file.FileType,
                        SizeInMB = file.SizeInMB,
                        Description = file.Description,
                        CategoryId = file.CategoryId,
                        CategoryName = file.Category?.Name,
                        CategoryPath = file.Category?.Path,
                        IsActive = file.IsActive,
                        Url = await _fileStorageService.GetFileUrlAsync(file.FilePath),
                        Tags = "", // TODO: 添加标签支持
                        CreatedAt = file.CreatedAt,
                        UpdatedAt = file.UpdatedAt
                    });
                }

                var pagedResult = new PagedResult<MediaFileDto>
                {
                    Items = result,
                    PageIndex = query.PageIndex,
                    PageSize = query.PageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize)
                };

                return ApiResult<PagedResult<MediaFileDto>>.CreateSuccess(pagedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取媒体文件列表时发生错误");
                return ApiResult<PagedResult<MediaFileDto>>.CreateFail("获取媒体文件列表失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 获取指定媒体文件
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <returns>媒体文件详情</returns>
        [HttpGet("{id}")]
        public async Task<ApiResult<MediaFileDto>> GetMediaFile(Guid id)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<MediaFileDto>.CreateFail("无法识别当前用户");
                }

                // 获取媒体文件
                var file = await _mediaFileRepository.GetByIdAsync(id);
                if (file == null)
                {
                    return ApiResult<MediaFileDto>.CreateFail("媒体文件不存在");
                }

                // 检查权限（只能访问自己的文件）
                if (file.UserId != userId)
                {
                    return ApiResult<MediaFileDto>.CreateFail("您无权访问此媒体文件");
                }

                // 转换为响应模型
                var result = new MediaFileDto
                {
                    Id = file.Id,
                    UserId = file.UserId,
                    FileName = file.FileName,
                    FilePath = file.FilePath,
                    FileType = file.FileType,
                    SizeInMB = file.SizeInMB,
                    Description = file.Description,
                    CategoryId = file.CategoryId,
                    CategoryName = file.Category?.Name,
                    CategoryPath = file.Category?.Path,
                    IsActive = file.IsActive,
                    Url = await _fileStorageService.GetFileUrlAsync(file.FilePath),
                    Tags = "", // TODO: 添加标签支持
                    CreatedAt = file.CreatedAt,
                    UpdatedAt = file.UpdatedAt
                };

                return ApiResult<MediaFileDto>.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取媒体文件时发生错误: {Id}", id);
                return ApiResult<MediaFileDto>.CreateFail("获取媒体文件失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 上传媒体文件
        /// </summary>
        /// <param name="request">上传请求</param>
        /// <returns>上传结果</returns>
        [HttpPost]
        [Authorize]
        public async Task<ApiResult<MediaFileDto>> UploadMediaFile([FromForm] MediaFileUploadRequestVo request)
        {
            try
            {
                var userId = User.GetUserId();
                if (userId == Guid.Empty)
                {
                    return ApiResult<MediaFileDto>.CreateFail("无法识别当前用户");
                }

                if (request.File == null || request.File.Length == 0)
                {
                    return ApiResult<MediaFileDto>.CreateFail("文件不能为空");
                }

                // 计算文件校验和
                string checksum = string.Empty;
                using (var ms = new MemoryStream())
                {
                    await request.File.CopyToAsync(ms);
                    ms.Position = 0;
                    using (var md5 = System.Security.Cryptography.MD5.Create())
                    {
                        var hash = md5.ComputeHash(ms.ToArray());
                        var sb = new System.Text.StringBuilder();
                        for (int i = 0; i < hash.Length; i++)
                        {
                            sb.Append(hash[i].ToString("x2"));
                        }

                        checksum = sb.ToString();
                    }
                }

                // 检查是否已存在相同的文件
                var existingFile = await _mediaFileRepository.GetByChecksumAsync(checksum, userId);
                if (existingFile != null)
                {
                    // 文件已存在，直接返回
                    var existingResult = new MediaFileDto
                    {
                        Id = existingFile.Id,
                        UserId = existingFile.UserId,
                        FileName = existingFile.FileName,
                        FilePath = existingFile.FilePath,
                        FileType = existingFile.FileType,
                        SizeInMB = existingFile.SizeInMB,
                        Description = existingFile.Description ?? string.Empty,
                        CategoryId = existingFile.CategoryId,
                        CategoryName = existingFile.Category?.Name,
                        CategoryPath = existingFile.Category?.Path,
                        IsActive = existingFile.IsActive,
                        CreatedAt = existingFile.CreatedAt,
                        UpdatedAt = existingFile.UpdatedAt == DateTime.MinValue ? existingFile.CreatedAt : existingFile.UpdatedAt
                    };

                    return ApiResult<MediaFileDto>.CreateSuccess(existingResult, "已使用已存在的文件，避免重复上传");
                }

                // 获取文件信息
                string fileName = request.FileName ?? request.File.FileName;
                string contentType = request.File.ContentType;
                var fileSize = (long)Math.Ceiling(request.File.Length / 1024.0 / 1024.0); // 转换为MB

                // 检查存储空间
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);
                var storageQuota = 5000; // 默认5GB配额

                if (currentUsage + fileSize > storageQuota)
                {
                    return ApiResult<MediaFileDto>.CreateFail($"存储空间不足，当前已使用：{currentUsage}MB，配额：{storageQuota}MB");
                }

                // 保存文件
                string filePath;
                using (var stream = request.File.OpenReadStream())
                {
                    filePath = await _fileStorageService.SaveFileAsync(fileName, stream, contentType);
                }

                // 创建媒体文件实体
                var mediaFile = new MediaFile(
                    userId,
                    fileName,
                    filePath,
                    contentType,
                    fileSize,
                    request.Description ?? string.Empty,
                    checksum,
                    request.CategoryId);

                // 保存到数据库
                var savedFile = await _mediaFileRepository.AddAsync(mediaFile);

                // 转换为DTO
                var result = new MediaFileDto
                {
                    Id = savedFile.Id,
                    UserId = savedFile.UserId,
                    FileName = savedFile.FileName,
                    FilePath = savedFile.FilePath,
                    FileType = savedFile.FileType,
                    SizeInMB = savedFile.SizeInMB,
                    Description = savedFile.Description ?? string.Empty,
                    CategoryId = savedFile.CategoryId,
                    CategoryName = savedFile.Category?.Name,
                    CategoryPath = savedFile.Category?.Path,
                    IsActive = savedFile.IsActive,
                    CreatedAt = savedFile.CreatedAt,
                    UpdatedAt = savedFile.UpdatedAt == DateTime.MinValue ? savedFile.CreatedAt : savedFile.UpdatedAt
                };

                // 如果指定了分类，将媒体文件关联到分类
                if (request.CategoryId.HasValue)
                {
                    try
                    {
                        var category = await _mediaCategoryRepository.GetByIdAsync(request.CategoryId.Value);
                        if (category != null)
                        {
                            savedFile.UpdateCategory(category);
                            await _mediaFileRepository.UpdateAsync(savedFile);
                            _logger.LogDebug("媒体文件 {MediaFileId} 的分类已经设置为 {CategoryId}", savedFile.Id, request.CategoryId.Value);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "将媒体文件 {MediaFileId} 关联到分类 {CategoryId} 时发生错误", savedFile.Id, request.CategoryId.Value);
                        // 不影响上传结果
                    }
                }

                return ApiResult<MediaFileDto>.CreateSuccess(result, "文件上传成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "上传文件时发生错误");
                return ApiResult<MediaFileDto>.CreateFail("文件上传失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 更新媒体文件信息
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>更新结果</returns>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ApiResult<MediaFileDto>> UpdateMediaFile(Guid id, [FromBody] MediaFileUpdateRequestVo request)
        {
            try
            {
                var userId = User.GetUserId();
                if (userId == Guid.Empty)
                {
                    return ApiResult<MediaFileDto>.CreateFail("无法识别当前用户");
                }

                var file = await _mediaFileRepository.GetByIdAsync(id);
                if (file == null)
                {
                    return ApiResult<MediaFileDto>.CreateFail("媒体文件不存在");
                }

                // 只能更新自己的文件
                if (file.UserId != userId)
                {
                    return ApiResult<MediaFileDto>.CreateFail("您无权更新此媒体文件");
                }

                // 更新文件信息
                file.UpdateInfo(
                    request.FileName ?? file.FileName,
                    request.Description ?? string.Empty,
                    request.IsActive ?? file.IsActive
                );

                // 更新分类
                if (request.CategoryId != file.CategoryId)
                {
                    if (request.CategoryId.HasValue)
                    {
                        // 如果指定了新分类，查找分类
                        var category = await _mediaCategoryService.GetCategoryAsync(request.CategoryId.Value);
                        if (category != null)
                        {
                            var categoryEntity = await _mediaCategoryRepository.GetByIdAsync(request.CategoryId.Value);
                            file.UpdateCategory(categoryEntity);
                        }
                    }
                    else
                    {
                        // 如果分类ID为null，清除分类
                        file.UpdateCategory(null);
                    }
                }

                var updatedFile = await _mediaFileRepository.UpdateAsync(file);

                // 转换为DTO
                var result = new MediaFileDto
                {
                    Id = updatedFile.Id,
                    UserId = updatedFile.UserId,
                    FileName = updatedFile.FileName,
                    FilePath = updatedFile.FilePath,
                    FileType = updatedFile.FileType,
                    SizeInMB = updatedFile.SizeInMB,
                    Description = updatedFile.Description ?? string.Empty,
                    CategoryId = updatedFile.CategoryId,
                    CategoryName = updatedFile.Category?.Name,
                    CategoryPath = updatedFile.Category?.Path,
                    IsActive = updatedFile.IsActive,
                    CreatedAt = updatedFile.CreatedAt,
                    UpdatedAt = updatedFile.UpdatedAt == DateTime.MinValue ? updatedFile.CreatedAt : updatedFile.UpdatedAt
                };

                return ApiResult<MediaFileDto>.CreateSuccess(result, "媒体文件信息更新成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新媒体文件信息时发生错误");
                return ApiResult<MediaFileDto>.CreateFail("更新媒体文件失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 删除媒体文件
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <returns>删除结果</returns>
        [HttpDelete("{id}")]
        public async Task<ApiResult> DeleteMediaFile(Guid id)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult.CreateFail("无法识别当前用户");
                }

                // 获取媒体文件
                var file = await _mediaFileRepository.GetByIdAsync(id);
                if (file == null)
                {
                    return ApiResult.CreateFail("媒体文件不存在");
                }

                // 检查权限（只能删除自己的文件）
                if (file.UserId != userId)
                {
                    return ApiResult.CreateFail("您无权删除此媒体文件");
                }

                // 清除媒体文件与分类的关联
                try
                {
                    //TODO 获取文件关联的所有分类
                }
                catch (Exception ex)
                {
                    // 记录错误但继续执行，不影响文件删除
                    _logger.LogWarning(ex, "清除媒体文件分类关联时发生错误: {Id}", id);
                }

                // 先从存储中删除文件
                var filePath = file.FilePath;
                bool storageDeleteResult = await _fileStorageService.DeleteFileAsync(filePath);
                if (!storageDeleteResult)
                {
                    _logger.LogWarning("从存储中删除文件失败: {FilePath}", filePath);
                    // 继续删除数据库记录
                }

                // 从数据库中删除记录
                bool dbDeleteResult = await _mediaFileRepository.DeleteAsync(id);
                if (!dbDeleteResult)
                {
                    return ApiResult.CreateFail("删除媒体文件记录失败");
                }

                return ApiResult.CreateSuccess("媒体文件删除成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除媒体文件时发生错误: {Id}", id);
                return ApiResult.CreateFail("删除媒体文件失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 按文件类型获取媒体文件
        /// </summary>
        /// <param name="fileType">文件类型</param>
        /// <returns>媒体文件列表</returns>
        [HttpGet("type/{fileType}")]
        public async Task<ApiResult<List<MediaFileDto>>> GetMediaFilesByType(string fileType)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<List<MediaFileDto>>.CreateFail("无法识别当前用户");
                }

                // 获取指定类型的媒体文件
                var mediaFiles = await _mediaFileRepository.GetByUserIdAndTypeAsync(userId, fileType);

                // 转换为响应模型
                var result = new List<MediaFileDto>();
                foreach (var file in mediaFiles)
                {
                    result.Add(new MediaFileDto
                    {
                        Id = file.Id,
                        UserId = file.UserId,
                        FileName = file.FileName,
                        FilePath = file.FilePath,
                        FileType = file.FileType,
                        SizeInMB = file.SizeInMB,
                        Description = file.Description,
                        CategoryId = file.CategoryId,
                        CategoryName = file.Category?.Name,
                        CategoryPath = file.Category?.Path,
                        IsActive = file.IsActive,
                        Url = await _fileStorageService.GetFileUrlAsync(file.FilePath),
                        Tags = "", // TODO: 添加标签支持
                        CreatedAt = file.CreatedAt,
                        UpdatedAt = file.UpdatedAt
                    });
                }

                return ApiResult<List<MediaFileDto>>.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取指定类型媒体文件时发生错误: {FileType}", fileType);
                return ApiResult<List<MediaFileDto>>.CreateFail("获取媒体文件失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 获取存储使用情况
        /// </summary>
        [HttpGet("usage")]
        public async Task<ApiResult<StorageUsageDto>> GetStorageUsage()
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<StorageUsageDto>.CreateFail("无法识别当前用户");
                }

                // 获取当前使用量
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);

                // 获取配额
                var storageQuota = 5000; // 默认5GB配额

                var result = new StorageUsageDto
                {
                    UsedMB = currentUsage,
                    TotalMB = storageQuota
                };

                return ApiResult<StorageUsageDto>.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取存储使用情况时发生错误");
                return ApiResult<StorageUsageDto>.CreateFail("获取存储使用情况失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 上传文件分片
        /// </summary>
        /// <param name="request">分片上传请求</param>
        /// <returns>分片上传结果</returns>
        [HttpPost("chunk")]
        public async Task<ApiResult<ChunkUploadDto>> UploadChunk([FromForm] MediaFileChunkUploadRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<ChunkUploadDto>.CreateFail("无法识别当前用户");
                }

                // 检查分片文件是否为空
                if (request.File == null || request.File.Length == 0)
                {
                    return ApiResult<ChunkUploadDto>.CreateFail("文件分片不能为空");
                }

                // 获取文件类型
                string fileType = request.File.ContentType;

                // 保存分片到存储服务
                using (var stream = request.File.OpenReadStream())
                {
                    // 保存分片并获取临时路径
                    await _fileStorageService.SaveChunkAsync(
                        request.FileName,
                        stream,
                        fileType,
                        request.ChunkIndex,
                        request.TotalChunks,
                        request.TempId);

                    // 返回响应
                    var result = new ChunkUploadDto
                    {
                        ChunkIndex = request.ChunkIndex,
                        FileName = request.FileName,
                        TempId = request.TempId,
                        Success = true
                    };

                    return ApiResult<ChunkUploadDto>.CreateSuccess(result, "分片上传成功");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "上传文件分片时发生错误: {FileName}, 分片: {ChunkIndex}/{TotalChunks}",
                    request.FileName, request.ChunkIndex, request.TotalChunks);

                return ApiResult<ChunkUploadDto>.CreateFail($"分片上传失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 合并文件分片
        /// </summary>
        /// <param name="request">合并请求</param>
        /// <returns>合并结果</returns>
        [HttpPost("merge")]
        public async Task<ApiResult<MediaFileDto>> MergeChunks([FromBody] MediaFileMergeChunksRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<MediaFileDto>.CreateFail("无法识别当前用户");
                }

                // 计算文件大小（MB）
                long sizeInMB = (long)Math.Ceiling(request.FileSize / (1024.0 * 1024.0));

                // 检查用户存储配额
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);
                var storageQuota = 5000; // 默认5GB配额

                if (currentUsage + sizeInMB > storageQuota)
                {
                    return ApiResult<MediaFileDto>.CreateFail($"存储空间不足，当前已使用：{currentUsage}MB，配额：{storageQuota}MB");
                }

                // 计算文件校验和 - 对于分片上传，我们使用文件名、大小和MIME类型的组合作为唯一标识
                // 注意：这种方法不如计算实际文件内容的哈希准确，但对于分片上传来说是一种实用的方法
                string checksum = CalculateFileIdentifier(request.FileName, request.FileSize, request.MimeType);

                // 检查是否存在相同的文件（基于校验和）
                var existingFile = await _mediaFileRepository.GetByChecksumAsync(checksum, userId);
                if (existingFile != null)
                {
                    _logger.LogInformation($"检测到重复文件: {request.FileName}, 使用已存在的文件: {existingFile.FileName}");

                    // 如果指定了分类，且与现有分类不同，则更新分类
                    if (request.CategoryId.HasValue && existingFile.CategoryId != request.CategoryId.Value)
                    {
                        try
                        {
                            var category = await _mediaCategoryRepository.GetByIdAsync(request.CategoryId.Value);
                            if (category != null)
                            {
                                existingFile.UpdateCategory(category);
                                await _mediaFileRepository.UpdateAsync(existingFile);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "更新重复文件 {MediaFileId} 的分类到 {CategoryId} 时发生错误",
                                existingFile.Id, request.CategoryId.Value);
                        }
                    }

                    // 将现有文件信息包装为响应模型
                    var result = new MediaFileDto
                    {
                        Id = existingFile.Id,
                        UserId = existingFile.UserId,
                        FileName = existingFile.FileName,
                        FilePath = existingFile.FilePath,
                        FileType = existingFile.FileType,
                        SizeInMB = existingFile.SizeInMB,
                        Description = existingFile.Description,
                        CategoryId = existingFile.CategoryId,
                        CategoryName = existingFile.Category?.Name,
                        CategoryPath = existingFile.Category?.Path,
                        IsActive = existingFile.IsActive,
                        Url = await _fileStorageService.GetFileUrlAsync(existingFile.FilePath),
                        Tags = "", // TODO: 添加标签支持
                        CreatedAt = existingFile.CreatedAt,
                        UpdatedAt = existingFile.UpdatedAt
                    };

                    // 清理临时分片文件
                    try
                    {
                        // 这里可以添加删除临时文件的逻辑，但需要注意不要阻塞响应
                        // 可以考虑使用后台任务或队列来处理这个清理工作
                        _logger.LogInformation($"需要清理临时分片文件: {request.TempId}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "清理临时分片文件时发生错误，但不影响文件处理");
                    }

                    // 如果指定了分类，将媒体文件关联到分类
                    if (request.CategoryId.HasValue)
                    {
                        // 由于result是DTO而不是实体，无法调用UpdateCategory方法
                        // 我们已经在前面更新了existingFile实体，此处无需再次更新
                        _logger.LogDebug("媒体文件 {MediaFileId} 的分类已经设置为 {CategoryId}", existingFile.Id, request.CategoryId.Value);
                    }

                    return ApiResult<MediaFileDto>.CreateSuccess(result, "已使用已存在的文件，避免重复上传");
                }

                // 合并分片
                string filePath = await _fileStorageService.MergeChunksAsync(
                    request.FileName,
                    request.MimeType,
                    request.TotalChunks,
                    request.TempId);

                // 创建媒体文件实体
                var mediaFile = new MediaFile(
                    userId,
                    request.FileName,
                    filePath,
                    request.MimeType,
                    sizeInMB,
                    request.Description ?? string.Empty,
                    checksum,
                    request.CategoryId);

                // 保存到数据库
                var savedFile = await _mediaFileRepository.AddAsync(mediaFile);

                // 如果指定了分类，将媒体文件关联到分类
                if (request.CategoryId.HasValue)
                {
                    try
                    {
                        var category = await _mediaCategoryRepository.GetByIdAsync(request.CategoryId.Value);
                        if (category != null)
                        {
                            savedFile.UpdateCategory(category);
                            await _mediaFileRepository.UpdateAsync(savedFile);
                            _logger.LogDebug("媒体文件 {MediaFileId} 的分类已经设置为 {CategoryId}", savedFile.Id, request.CategoryId.Value);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "将媒体文件 {MediaFileId} 关联到分类 {CategoryId} 时发生错误", savedFile.Id, request.CategoryId.Value);
                        // 不影响上传结果
                    }
                }

                // 转换为响应模型
                var data = new MediaFileDto
                {
                    Id = savedFile.Id,
                    UserId = savedFile.UserId,
                    FileName = savedFile.FileName,
                    FilePath = savedFile.FilePath,
                    FileType = savedFile.FileType,
                    SizeInMB = savedFile.SizeInMB,
                    Description = savedFile.Description,
                    IsActive = savedFile.IsActive,
                    Url = await _fileStorageService.GetFileUrlAsync(savedFile.FilePath),
                    Tags = "", // TODO: 添加标签支持
                    CreatedAt = savedFile.CreatedAt,
                    UpdatedAt = savedFile.UpdatedAt
                };

                return ApiResult<MediaFileDto>.CreateSuccess(data, "分片文件合并成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "合并文件分片时发生错误: {FileName}", request.FileName);
                return ApiResult<MediaFileDto>.CreateFail("合并分片失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 根据文件信息计算标识符（用于分片上传的重复检测）
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <param name="fileSize">文件大小</param>
        /// <param name="mimeType">文件类型</param>
        /// <returns>文件标识符</returns>
        private string CalculateFileIdentifier(string fileName, long fileSize, string mimeType)
        {
            // 创建一个唯一标识符，结合文件名、大小和类型
            string input = $"{fileName}|{fileSize}|{mimeType}";

            // 使用MD5计算哈希值（为了简化，直接在这里计算，而不是使用FileUtils）
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // 将字节数组转换为十六进制字符串
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }

                return sb.ToString();
            }
        }

        /// <summary>
        /// 批量上传媒体文件
        /// </summary>
        /// <param name="request">批量上传请求</param>
        /// <returns>上传结果</returns>
        [HttpPost("batch")]
        public async Task<ApiResult<List<MediaFileDto>>> UploadMultipleMediaFiles([FromForm] MediaFileBatchUploadRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<List<MediaFileDto>>.CreateFail("无法识别当前用户");
                }

                // 检查文件列表是否为空
                if (request.Files == null || request.Files.Count == 0)
                {
                    return ApiResult<List<MediaFileDto>>.CreateFail("请至少选择一个文件");
                }

                // 计算总文件大小（MB）及收集文件校验和
                long totalSizeInMB = 0;
                var fileChecksums = new Dictionary<int, string>();     // 索引 -> 校验和
                var duplicateFiles = new Dictionary<int, MediaFile>(); // 索引 -> 已存在的文件
                var filesToUpload = new List<int>();                   // 需要上传的文件索引

                for (int i = 0; i < request.Files.Count; i++)
                {
                    var file = request.Files[i];
                    long sizeInMB = (long)Math.Ceiling(file.Length / (1024.0 * 1024.0));

                    // 计算校验和
                    string checksum = await FileUtils.CalculateChecksumAsync(file);
                    fileChecksums[i] = checksum;

                    // 检查是否存在相同文件
                    var existingFile = await _mediaFileRepository.GetByChecksumAsync(checksum, userId);
                    if (existingFile != null)
                    {
                        duplicateFiles[i] = existingFile;
                        _logger.LogInformation($"检测到重复文件 {i}: {file.FileName}, 使用已存在的文件: {existingFile.FileName}");
                    }
                    else
                    {
                        filesToUpload.Add(i);
                        totalSizeInMB += sizeInMB;
                    }
                }

                // 检查用户存储配额 (仅考虑需要上传的文件)
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);
                var storageQuota = 5000; // 默认5GB配额

                if (currentUsage + totalSizeInMB > storageQuota)
                {
                    return ApiResult<List<MediaFileDto>>.CreateFail(
                        $"存储空间不足，当前已使用：{currentUsage}MB，配额：{storageQuota}MB，本次上传需要：{totalSizeInMB}MB");
                }

                // 保存文件并创建媒体文件实体
                var uploadResults = new List<MediaFileDto>();
                var successCount = 0;
                var mediaFileIds = new List<Guid>(); // 用于存储成功上传的文件ID

                // 首先处理已存在的文件
                foreach (var kvp in duplicateFiles)
                {
                    var existingFile = kvp.Value;

                    // 如果指定了分类，且与现有分类不同，则更新分类
                    if (request.CategoryId.HasValue && existingFile.CategoryId != request.CategoryId.Value)
                    {
                        try
                        {
                            var category = await _mediaCategoryRepository.GetByIdAsync(request.CategoryId.Value);
                            if (category != null)
                            {
                                existingFile.UpdateCategory(category);
                                await _mediaFileRepository.UpdateAsync(existingFile);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "更新重复文件 {MediaFileId} 的分类到 {CategoryId} 时发生错误",
                                existingFile.Id, request.CategoryId.Value);
                        }
                    }

                    uploadResults.Add(new MediaFileDto
                    {
                        Id = existingFile.Id,
                        UserId = existingFile.UserId,
                        FileName = existingFile.FileName,
                        FilePath = existingFile.FilePath,
                        FileType = existingFile.FileType,
                        SizeInMB = existingFile.SizeInMB,
                        Description = existingFile.Description,
                        CategoryId = existingFile.CategoryId,
                        CategoryName = existingFile.Category?.Name,
                        CategoryPath = existingFile.Category?.Path,
                        IsActive = existingFile.IsActive,
                        Url = await _fileStorageService.GetFileUrlAsync(existingFile.FilePath),
                        Tags = "", // TODO: 添加标签支持
                        CreatedAt = existingFile.CreatedAt,
                        UpdatedAt = existingFile.UpdatedAt
                    });
                    mediaFileIds.Add(existingFile.Id);
                    successCount++;
                }

                // 然后处理需要上传的文件
                foreach (var index in filesToUpload)
                {
                    try
                    {
                        var file = request.Files[index];

                        // 计算文件大小
                        long sizeInMB = (long)Math.Ceiling(file.Length / (1024.0 * 1024.0));

                        // 获取文件类型和名称
                        string fileType = file.ContentType;
                        string fileName = string.IsNullOrEmpty(request.FileNames?[index])
                            ? file.FileName
                            : request.FileNames[index];

                        // 获取校验和
                        string checksum = fileChecksums[index];

                        // 保存文件到存储服务
                        using (var stream = file.OpenReadStream())
                        {
                            // 保存文件并获取存储路径
                            string filePath = await _fileStorageService.SaveFileAsync(
                                fileName,
                                stream,
                                fileType);

                            // 创建媒体文件实体
                            var mediaFile = new MediaFile(
                                userId,
                                fileName,
                                filePath,
                                fileType,
                                sizeInMB,
                                request.Descriptions != null && request.Descriptions.Count > index
                                    ? request.Descriptions[index]
                                    : string.Empty,
                                checksum,
                                request.CategoryId);

                            // 保存到数据库
                            var savedFile = await _mediaFileRepository.AddAsync(mediaFile);
                            mediaFileIds.Add(savedFile.Id); // 添加到ID列表

                            // 转换为响应模型
                            uploadResults.Add(new MediaFileDto
                            {
                                Id = savedFile.Id,
                                UserId = savedFile.UserId,
                                FileName = savedFile.FileName,
                                FilePath = savedFile.FilePath,
                                FileType = savedFile.FileType,
                                SizeInMB = savedFile.SizeInMB,
                                Description = savedFile.Description,
                                CategoryId = savedFile.CategoryId,
                                CategoryName = savedFile.Category?.Name,
                                CategoryPath = savedFile.Category?.Path,
                                IsActive = savedFile.IsActive,
                                Url = await _fileStorageService.GetFileUrlAsync(savedFile.FilePath),
                                Tags = "", // TODO: 添加标签支持
                                CreatedAt = savedFile.CreatedAt,
                                UpdatedAt = savedFile.UpdatedAt
                            });

                            successCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "批量上传中某个文件处理失败: {FileName}", request.Files[index].FileName);
                        // 继续处理下一个文件，不中断批量上传
                    }
                }

                if (successCount == 0)
                {
                    return ApiResult<List<MediaFileDto>>.CreateFail("所有文件上传失败");
                }

                // 如果指定了分类，将媒体文件关联到分类
                if (request.CategoryId.HasValue)
                {
                    foreach (var mediaFileId in mediaFileIds)
                    {
                        try
                        {
                            // 当创建媒体文件和处理重复文件时已经设置了分类，此处无需再次设置
                            _logger.LogDebug("媒体文件 {MediaFileId} 的分类已经设置为 {CategoryId}", mediaFileId, request.CategoryId.Value);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "将媒体文件 {MediaFileId} 关联到分类 {CategoryId} 时发生错误", mediaFileId, request.CategoryId.Value);
                            // 不影响上传结果，继续处理下一个文件
                        }
                    }
                }

                // 计算重复文件数量
                int duplicateCount = duplicateFiles.Count;

                if (duplicateCount > 0)
                {
                    if (filesToUpload.Count == 0)
                    {
                        // 所有文件都是重复的
                        return ApiResult<List<MediaFileDto>>.CreateSuccess(
                            uploadResults,
                            $"所有文件({duplicateCount}个)均已存在，已返回现有文件信息");
                    }
                    else
                    {
                        // 部分文件是重复的
                        return ApiResult<List<MediaFileDto>>.CreateSuccess(
                            uploadResults,
                            $"成功上传{filesToUpload.Count}个新文件，{duplicateCount}个文件已存在(已返回现有文件信息)");
                    }
                }
                else if (successCount < request.Files.Count)
                {
                    // 有上传失败的文件，但没有重复文件
                    return ApiResult<List<MediaFileDto>>.CreateSuccess(
                        uploadResults,
                        $"成功上传{successCount}个文件，失败{request.Files.Count - successCount}个文件");
                }

                // 所有文件都是新的，且全部上传成功
                return ApiResult<List<MediaFileDto>>.CreateSuccess(
                    uploadResults,
                    $"成功上传{successCount}个文件");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量上传媒体文件时发生错误");
                return ApiResult<List<MediaFileDto>>.CreateFail("批量上传失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 批量删除媒体文件
        /// </summary>
        /// <param name="request">批量删除请求，包含要删除的文件ID列表</param>
        /// <returns>删除结果</returns>
        [HttpDelete("batch")]
        public async Task<ApiResult<BatchDeleteResultDto>> BatchDeleteMediaFiles([FromBody] MediaFileBatchDeleteRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<BatchDeleteResultDto>.CreateFail("无法识别当前用户");
                }

                // 参数校验
                if (request.Ids == null || request.Ids.Count == 0)
                {
                    return ApiResult<BatchDeleteResultDto>.CreateFail("请至少选择一个文件进行删除");
                }

                // 返回结果对象
                var result = new BatchDeleteResultDto
                {
                    SuccessCount = 0,
                    FailCount = 0,
                    TotalCount = request.Ids.Count,
                    FailedIds = new List<Guid>()
                };

                foreach (var id in request.Ids)
                {
                    try
                    {
                        // 获取媒体文件
                        var file = await _mediaFileRepository.GetByIdAsync(id);
                        if (file == null)
                        {
                            // 文件不存在，记录失败
                            result.FailCount++;
                            result.FailedIds.Add(id);
                            continue;
                        }

                        // 检查权限（只能删除自己的文件）
                        if (file.UserId != userId)
                        {
                            // 没有权限，记录失败
                            result.FailCount++;
                            result.FailedIds.Add(id);
                            continue;
                        }

                        // 清除媒体文件与分类的关联
                        try
                        {
                            //TODO 获取文件关联的所有分类
                        }
                        catch (Exception ex)
                        {
                            // 记录错误但继续执行，不影响文件删除
                            _logger.LogWarning(ex, "批量删除时清除媒体文件分类关联发生错误: {Id}", id);
                        }

                        // 先从存储中删除文件
                        var filePath = file.FilePath;
                        bool storageDeleteResult = await _fileStorageService.DeleteFileAsync(filePath);
                        if (!storageDeleteResult)
                        {
                            _logger.LogWarning("从存储中删除文件失败: {FilePath}", filePath);
                            // 继续删除数据库记录
                        }

                        // 从数据库中删除记录
                        bool dbDeleteResult = await _mediaFileRepository.DeleteAsync(id);
                        if (!dbDeleteResult)
                        {
                            // 删除数据库记录失败，记录失败
                            result.FailCount++;
                            result.FailedIds.Add(id);
                            continue;
                        }

                        // 删除成功
                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "批量删除中单个文件删除出错: {Id}", id);
                        result.FailCount++;
                        result.FailedIds.Add(id);
                    }
                }

                return ApiResult<BatchDeleteResultDto>.CreateSuccess(result,
                    $"批量删除完成，成功: {result.SuccessCount}，失败: {result.FailCount}，总计: {result.TotalCount}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量删除媒体文件时发生错误");
                return ApiResult<BatchDeleteResultDto>.CreateFail("批量删除媒体文件失败: " + ex.Message);
            }
        }
    }
}