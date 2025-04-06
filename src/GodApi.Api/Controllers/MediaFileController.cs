using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Api.Models.Requests;
using GodApi.Api.Models.Responses;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Access;
using GodApi.Domain.Services.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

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
        private readonly IResourceQuotaService _resourceQuotaService;
        private readonly ILogger<MediaFileController> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mediaFileRepository">媒体文件仓储</param>
        /// <param name="fileStorageService">文件存储服务</param>
        /// <param name="resourceQuotaService">资源配额服务</param>
        /// <param name="logger">日志记录器</param>
        public MediaFileController(
            IMediaFileRepository mediaFileRepository,
            IFileStorageService fileStorageService,
            IResourceQuotaService resourceQuotaService,
            ILogger<MediaFileController> logger)
        {
            _mediaFileRepository = mediaFileRepository;
            _fileStorageService = fileStorageService;
            _resourceQuotaService = resourceQuotaService;
            _logger = logger;
        }

        /// <summary>
        /// 获取当前用户的媒体文件列表
        /// </summary>
        /// <param name="query">查询参数</param>
        /// <returns>媒体文件列表</returns>
        [HttpGet]
        public async Task<ApiResult<PagedResult<MediaFileResponseVo>>> GetMediaFiles([FromQuery] MediaFileQueryRequestVo query)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<PagedResult<MediaFileResponseVo>>.CreateFail("无法识别当前用户");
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

                // 计算总记录数
                int totalCount = filteredFiles.Count();

                // 分页
                var pagedFiles = filteredFiles
                    .OrderByDescending(f => f.CreatedAt)
                    .Skip((query.PageIndex - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .ToList();

                // 转换为响应模型
                var result = new List<MediaFileResponseVo>();
                foreach (var file in pagedFiles)
                {
                    result.Add(new MediaFileResponseVo
                    {
                        Id = file.Id,
                        UserId = file.UserId,
                        FileName = file.FileName,
                        FilePath = file.FilePath,
                        FileType = file.FileType,
                        SizeInMB = file.SizeInMB,
                        Description = file.Description,
                        IsActive = file.IsActive,
                        Url = await _fileStorageService.GetFileUrlAsync(file.FilePath),
                        Tags = "", // TODO: 添加标签支持
                        CreatedAt = file.CreatedAt,
                        UpdatedAt = file.UpdatedAt
                    });
                }

                var pagedResult = new PagedResult<MediaFileResponseVo>
                {
                    Items = result,
                    PageIndex = query.PageIndex,
                    PageSize = query.PageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize)
                };

                return ApiResult<PagedResult<MediaFileResponseVo>>.CreateSuccess(pagedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取媒体文件列表时发生错误");
                return ApiResult<PagedResult<MediaFileResponseVo>>.CreateFail("获取媒体文件列表失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 获取指定媒体文件
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <returns>媒体文件详情</returns>
        [HttpGet("{id}")]
        public async Task<ApiResult<MediaFileResponseVo>> GetMediaFile(Guid id)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("无法识别当前用户");
                }

                // 获取媒体文件
                var file = await _mediaFileRepository.GetByIdAsync(id);
                if (file == null)
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("媒体文件不存在");
                }

                // 检查权限（只能访问自己的文件）
                if (file.UserId != userId)
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("您无权访问此媒体文件");
                }

                // 转换为响应模型
                var result = new MediaFileResponseVo
                {
                    Id = file.Id,
                    UserId = file.UserId,
                    FileName = file.FileName,
                    FilePath = file.FilePath,
                    FileType = file.FileType,
                    SizeInMB = file.SizeInMB,
                    Description = file.Description,
                    IsActive = file.IsActive,
                    Url = await _fileStorageService.GetFileUrlAsync(file.FilePath),
                    Tags = "", // TODO: 添加标签支持
                    CreatedAt = file.CreatedAt,
                    UpdatedAt = file.UpdatedAt
                };

                return ApiResult<MediaFileResponseVo>.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取媒体文件时发生错误: {Id}", id);
                return ApiResult<MediaFileResponseVo>.CreateFail("获取媒体文件失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 上传媒体文件
        /// </summary>
        /// <param name="request">上传请求</param>
        /// <returns>上传结果</returns>
        [HttpPost]
        public async Task<ApiResult<MediaFileResponseVo>> UploadMediaFile([FromForm] MediaFileUploadRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("无法识别当前用户");
                }

                // 检查文件是否为空
                if (request.File == null || request.File.Length == 0)
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("文件不能为空");
                }

                // 计算文件大小（MB）
                long sizeInMB = (long)Math.Ceiling(request.File.Length / (1024.0 * 1024.0));

                // 检查用户存储配额
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);
                var storageQuota = await _resourceQuotaService.GetMediaStorageQuotaAsync(userId);

                if (currentUsage + sizeInMB > storageQuota)
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail($"存储空间不足，当前已使用：{currentUsage}MB，配额：{storageQuota}MB");
                }

                // 获取文件类型
                string fileType = request.File.ContentType;

                // 保存文件到存储服务
                using (var stream = request.File.OpenReadStream())
                {
                    // 保存文件并获取存储路径
                    string filePath = await _fileStorageService.SaveFileAsync(
                        request.FileName,
                        stream,
                        fileType);

                    // 创建媒体文件实体
                    var mediaFile = new MediaFile(
                        userId,
                        request.FileName,
                        filePath,
                        fileType,
                        sizeInMB,
                        request.Description ?? string.Empty);

                    // 保存到数据库
                    var savedFile = await _mediaFileRepository.AddAsync(mediaFile);

                    // 转换为响应模型
                    var result = new MediaFileResponseVo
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

                    return ApiResult<MediaFileResponseVo>.CreateSuccess(result, "文件上传成功");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "上传媒体文件时发生错误: {FileName}", request.FileName);
                return ApiResult<MediaFileResponseVo>.CreateFail("文件上传失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 更新媒体文件信息
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>更新结果</returns>
        [HttpPut("{id}")]
        public async Task<ApiResult<MediaFileResponseVo>> UpdateMediaFile(Guid id, [FromBody] MediaFileUpdateRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("无法识别当前用户");
                }

                // 获取媒体文件
                var file = await _mediaFileRepository.GetByIdAsync(id);
                if (file == null)
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("媒体文件不存在");
                }

                // 检查权限（只能更新自己的文件）
                if (file.UserId != userId)
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("您无权更新此媒体文件");
                }

                // 更新文件信息
                // 注意：此处假设MediaFile实体有更新方法，实际使用时根据实体设计调整
                file.UpdateInfo(request.FileName, request.Description, request.IsActive);
                // if (request.IsActive.HasValue)
                // {
                //    file.SetActive(request.IsActive.Value);
                // }

                // 保存更新
                var updatedFile = await _mediaFileRepository.UpdateAsync(file);

                // 转换为响应模型
                var result = new MediaFileResponseVo
                {
                    Id = updatedFile.Id,
                    UserId = updatedFile.UserId,
                    FileName = updatedFile.FileName,
                    FilePath = updatedFile.FilePath,
                    FileType = updatedFile.FileType,
                    SizeInMB = updatedFile.SizeInMB,
                    Description = updatedFile.Description,
                    IsActive = updatedFile.IsActive,
                    Url = await _fileStorageService.GetFileUrlAsync(updatedFile.FilePath),
                    Tags = "", // TODO: 添加标签支持
                    CreatedAt = updatedFile.CreatedAt,
                    UpdatedAt = updatedFile.UpdatedAt
                };

                return ApiResult<MediaFileResponseVo>.CreateSuccess(result, "媒体文件信息更新成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新媒体文件时发生错误: {Id}", id);
                return ApiResult<MediaFileResponseVo>.CreateFail("更新媒体文件失败: " + ex.Message);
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
        public async Task<ApiResult<List<MediaFileResponseVo>>> GetMediaFilesByType(string fileType)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<List<MediaFileResponseVo>>.CreateFail("无法识别当前用户");
                }

                // 获取指定类型的媒体文件
                var mediaFiles = await _mediaFileRepository.GetByUserIdAndTypeAsync(userId, fileType);

                // 转换为响应模型
                var result = new List<MediaFileResponseVo>();
                foreach (var file in mediaFiles)
                {
                    result.Add(new MediaFileResponseVo
                    {
                        Id = file.Id,
                        UserId = file.UserId,
                        FileName = file.FileName,
                        FilePath = file.FilePath,
                        FileType = file.FileType,
                        SizeInMB = file.SizeInMB,
                        Description = file.Description,
                        IsActive = file.IsActive,
                        Url = await _fileStorageService.GetFileUrlAsync(file.FilePath),
                        Tags = "", // TODO: 添加标签支持
                        CreatedAt = file.CreatedAt,
                        UpdatedAt = file.UpdatedAt
                    });
                }

                return ApiResult<List<MediaFileResponseVo>>.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取指定类型媒体文件时发生错误: {FileType}", fileType);
                return ApiResult<List<MediaFileResponseVo>>.CreateFail("获取媒体文件失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 获取存储使用情况
        /// </summary>
        [HttpGet("usage")]
        public async Task<ApiResult<StorageUsageResponseVo>> GetStorageUsage()
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<StorageUsageResponseVo>.CreateFail("无法识别当前用户");
                }

                // 获取当前使用量
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);

                // 获取配额
                var storageQuota = await _resourceQuotaService.GetMediaStorageQuotaAsync(userId);

                var result = new StorageUsageResponseVo
                {
                    UsedMB = currentUsage,
                    TotalMB = storageQuota
                };

                return ApiResult<StorageUsageResponseVo>.CreateSuccess(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取存储使用情况时发生错误");
                return ApiResult<StorageUsageResponseVo>.CreateFail("获取存储使用情况失败: " + ex.Message);
            }
        }
        
        /// <summary>
        /// 上传文件分片
        /// </summary>
        /// <param name="request">分片上传请求</param>
        /// <returns>分片上传结果</returns>
        [HttpPost("chunk")]
        public async Task<ApiResult<ChunkUploadResponseVo>> UploadChunk([FromForm] MediaFileChunkUploadRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<ChunkUploadResponseVo>.CreateFail("无法识别当前用户");
                }

                // 检查分片文件是否为空
                if (request.File == null || request.File.Length == 0)
                {
                    return ApiResult<ChunkUploadResponseVo>.CreateFail("文件分片不能为空");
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
                    var result = new ChunkUploadResponseVo
                    {
                        ChunkIndex = request.ChunkIndex,
                        FileName = request.FileName,
                        TempId = request.TempId,
                        Success = true
                    };

                    return ApiResult<ChunkUploadResponseVo>.CreateSuccess(result, "分片上传成功");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "上传文件分片时发生错误: {FileName}, 分片: {ChunkIndex}/{TotalChunks}", 
                    request.FileName, request.ChunkIndex, request.TotalChunks);
                
                return ApiResult<ChunkUploadResponseVo>.CreateFail($"分片上传失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 合并文件分片
        /// </summary>
        /// <param name="request">合并请求</param>
        /// <returns>合并结果</returns>
        [HttpPost("merge")]
        public async Task<ApiResult<MediaFileResponseVo>> MergeChunks([FromBody] MediaFileMergeChunksRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail("无法识别当前用户");
                }

                // 计算文件大小（MB）
                long sizeInMB = (long)Math.Ceiling(request.FileSize / (1024.0 * 1024.0));

                // 检查用户存储配额
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);
                var storageQuota = await _resourceQuotaService.GetMediaStorageQuotaAsync(userId);

                if (currentUsage + sizeInMB > storageQuota)
                {
                    return ApiResult<MediaFileResponseVo>.CreateFail($"存储空间不足，当前已使用：{currentUsage}MB，配额：{storageQuota}MB");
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
                    request.Description ?? string.Empty);

                // 保存到数据库
                var savedFile = await _mediaFileRepository.AddAsync(mediaFile);

                // 转换为响应模型
                var result = new MediaFileResponseVo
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

                return ApiResult<MediaFileResponseVo>.CreateSuccess(result, "文件合并成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "合并文件分片时发生错误: {FileName}, 总分片数: {TotalChunks}", 
                    request.FileName, request.TotalChunks);
                
                return ApiResult<MediaFileResponseVo>.CreateFail($"文件合并失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 批量上传媒体文件
        /// </summary>
        /// <param name="request">批量上传请求</param>
        /// <returns>上传结果</returns>
        [HttpPost("batch")]
        public async Task<ApiResult<List<MediaFileResponseVo>>> UploadMultipleMediaFiles([FromForm] MediaFileBatchUploadRequestVo request)
        {
            try
            {
                // 获取当前用户ID
                if (!Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out Guid userId))
                {
                    return ApiResult<List<MediaFileResponseVo>>.CreateFail("无法识别当前用户");
                }

                // 检查文件列表是否为空
                if (request.Files == null || request.Files.Count == 0)
                {
                    return ApiResult<List<MediaFileResponseVo>>.CreateFail("请至少选择一个文件");
                }

                // 计算总文件大小（MB）
                long totalSizeInMB = 0;
                foreach (var file in request.Files)
                {
                    totalSizeInMB += (long)Math.Ceiling(file.Length / (1024.0 * 1024.0));
                }

                // 检查用户存储配额
                var currentUsage = await _mediaFileRepository.GetTotalSizeByUserIdAsync(userId);
                var storageQuota = await _resourceQuotaService.GetMediaStorageQuotaAsync(userId);

                if (currentUsage + totalSizeInMB > storageQuota)
                {
                    return ApiResult<List<MediaFileResponseVo>>.CreateFail(
                        $"存储空间不足，当前已使用：{currentUsage}MB，配额：{storageQuota}MB，本次上传需要：{totalSizeInMB}MB");
                }

                // 保存文件并创建媒体文件实体
                var uploadResults = new List<MediaFileResponseVo>();
                var successCount = 0;
                var mediaFileIds = new List<Guid>(); // 用于存储成功上传的文件ID

                foreach (var file in request.Files)
                {
                    try
                    {
                        // 计算文件大小
                        long sizeInMB = (long)Math.Ceiling(file.Length / (1024.0 * 1024.0));
                        
                        // 获取文件类型和名称
                        string fileType = file.ContentType;
                        string fileName = string.IsNullOrEmpty(request.FileNames?[successCount]) 
                            ? file.FileName 
                            : request.FileNames[successCount];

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
                                request.Descriptions != null && request.Descriptions.Count > successCount
                                    ? request.Descriptions[successCount] 
                                    : string.Empty);

                            // 保存到数据库
                            var savedFile = await _mediaFileRepository.AddAsync(mediaFile);
                            mediaFileIds.Add(savedFile.Id); // 添加到ID列表

                            // 转换为响应模型
                            uploadResults.Add(new MediaFileResponseVo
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
                            });

                            successCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "批量上传中某个文件处理失败: {FileName}", file.FileName);
                        // 继续处理下一个文件，不中断批量上传
                    }
                }

                if (successCount == 0)
                {
                    return ApiResult<List<MediaFileResponseVo>>.CreateFail("所有文件上传失败");
                }

                // 如果指定了分类ID，则将所有成功上传的文件关联到该分类
                if (request.CategoryId.HasValue && mediaFileIds.Count > 0)
                {
                    try
                    {
                        // TODO
                        // 这里应该调用分类关联服务 - 具体实现取决于系统架构
                        // 以下是一个示例，实际代码需要根据您的系统调整
                        foreach (var mediaFileId in mediaFileIds)
                        {
                            // 假设您有一个服务或仓储方法用于将媒体文件关联到分类
                            // await _mediaCategoryRepository.AddMediaItemToCategoryAsync(mediaFileId, request.CategoryId.Value);
                            
                            // 如果您使用事件模式，也可以发布一个事件
                            // _eventBus.Publish(new MediaItemCategoryAssociatedEvent(mediaFileId, request.CategoryId.Value));
                            
                            // 临时注释：这里需要按照实际系统架构实现关联逻辑
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "批量上传后关联分类失败: {CategoryId}", request.CategoryId);
                        // 不影响上传结果，只记录日志
                    }
                }

                if (successCount < request.Files.Count)
                {
                    return ApiResult<List<MediaFileResponseVo>>.CreateSuccess(
                        uploadResults, 
                        $"成功上传{successCount}个文件，失败{request.Files.Count - successCount}个文件");
                }

                return ApiResult<List<MediaFileResponseVo>>.CreateSuccess(
                    uploadResults, 
                    $"成功上传{successCount}个文件");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量上传媒体文件时发生错误");
                return ApiResult<List<MediaFileResponseVo>>.CreateFail("批量上传失败: " + ex.Message);
            }
        }
    }
}