using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GodApi.Api.Extensions;
using GodApi.Api.Models.Requests;
using GodApi.Api.Models.Requests.Media;
using GodApi.Api.Models.Responses;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Media.Dtos;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers
{
    /// <summary>
    /// 媒体分类控制器
    /// </summary>
    [ApiController]
    [Route("api/mediacategory")]
    [Authorize]
    public class MediaCategoryController : ControllerBase
    {
        private readonly IMediaCategoryService _mediaCategoryService;
        private readonly IMediaCategoryRepository _mediaCategoryRepository;
        private readonly IMediaFileRepository _mediaFileRepository;
        private readonly ILogger<MediaCategoryController> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mediaCategoryService">媒体分类服务</param>
        /// <param name="mediaCategoryRepository">媒体分类仓库</param>
        /// <param name="mediaFileRepository">媒体文件仓库</param>
        /// <param name="logger">日志记录器</param>
        public MediaCategoryController(
            IMediaCategoryService mediaCategoryService,
            IMediaCategoryRepository mediaCategoryRepository,
            IMediaFileRepository mediaFileRepository,
            ILogger<MediaCategoryController> logger)
        {
            _mediaCategoryService = mediaCategoryService;
            _mediaCategoryRepository = mediaCategoryRepository;
            _mediaFileRepository = mediaFileRepository;
            _logger = logger;
        }

        /// <summary>
        /// 获取媒体分类列表
        /// </summary>
        /// <param name="name">分类名称</param>
        /// <returns>媒体分类列表</returns>
        [HttpGet]
        public async Task<ApiResult<List<MediaCategoryDto>>> GetCategories(
            [FromQuery] string name = null)
        {
            try
            {
                var userId = User.GetUserId();
                var categories = new List<MediaCategoryDto>();

                // 获取分类树
                var allCategories = await _mediaCategoryService.GetCategoryTreeAsync();
                categories = allCategories.ToList();

                // 如果需要按名称筛选
                if (!string.IsNullOrEmpty(name))
                {
                    categories = categories.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                return ApiResult<List<MediaCategoryDto>>.CreateSuccess(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取媒体分类列表失败");
                return ApiResult<List<MediaCategoryDto>>.CreateFail("获取媒体分类列表失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 获取媒体分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns>媒体分类详情</returns>
        [HttpGet("{id}")]
        public async Task<ApiResult<MediaCategoryDto>> GetCategory(Guid id)
        {
            try
            {
                var userId = User.GetUserId();
                var category = await _mediaCategoryService.GetCategoryAsync(id);

                if (category == null)
                {
                    return ApiResult<MediaCategoryDto>.CreateFail("媒体分类不存在");
                }

                return ApiResult<MediaCategoryDto>.CreateSuccess(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取媒体分类失败");
                return ApiResult<MediaCategoryDto>.CreateFail("获取媒体分类失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 创建媒体分类
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <returns>创建的媒体分类</returns>
        [HttpPost]
        public async Task<ApiResult<MediaCategoryDto>> CreateCategory([FromBody] MediaCategoryCreateRequestVo request)
        {
            try
            {
                var category = await _mediaCategoryService.CreateCategoryAsync(
                    request.Name,
                    request.Description,
                    request.ParentId,
                    request.SortOrder);

                return ApiResult<MediaCategoryDto>.CreateSuccess(category, "媒体分类创建成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建媒体分类失败");
                return ApiResult<MediaCategoryDto>.CreateFail("创建媒体分类失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 更新媒体分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>更新后的媒体分类</returns>
        [HttpPut("{id}")]
        public async Task<ApiResult<MediaCategoryDto>> UpdateCategory(Guid id, [FromBody] MediaCategoryUpdateRequestVo request)
        {
            try
            {
                // 验证分类是否存在
                var existingCategory = await _mediaCategoryRepository.GetByIdAsync(id);
                if (existingCategory == null)
                {
                    return ApiResult<MediaCategoryDto>.CreateFail("媒体分类不存在");
                }

                // 更新分类
                var category = await _mediaCategoryService.UpdateCategoryAsync(
                    id,
                    request.Name,
                    request.Description,
                    request.SortOrder);

                return ApiResult<MediaCategoryDto>.CreateSuccess(category, "媒体分类更新成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新媒体分类失败");
                return ApiResult<MediaCategoryDto>.CreateFail("更新媒体分类失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 删除媒体分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        public async Task<ApiResult<bool>> DeleteCategory(Guid id)
        {
            try
            {
                // 验证分类是否存在
                var category = await _mediaCategoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return ApiResult<bool>.CreateFail("媒体分类不存在");
                }

                // 检查该分类是否包含文件
                var files = await _mediaFileRepository.GetByCategoryIdAsync(id);
                if (files.Any())
                {
                    return ApiResult<bool>.CreateFail("该分类下存在文件，请先移除或删除这些文件");
                }

                // 检查该分类是否有子分类
                var childCategories = await _mediaCategoryService.GetChildCategoriesAsync(id);
                if (childCategories.Any())
                {
                    return ApiResult<bool>.CreateFail("该分类下存在子分类，请先删除子分类");
                }

                bool result = await _mediaCategoryService.DeleteCategoryAsync(id);
                return ApiResult<bool>.CreateSuccess(result, "媒体分类删除成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除媒体分类失败");
                return ApiResult<bool>.CreateFail("删除媒体分类失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 获取分类树
        /// </summary>
        /// <returns>分类树</returns>
        [HttpGet("tree")]
        public async Task<ApiResult<List<MediaCategoryDto>>> GetCategoryTree()
        {
            try
            {
                var categoryTree = await _mediaCategoryService.GetCategoryTreeAsync();
                return ApiResult<List<MediaCategoryDto>>.CreateSuccess(categoryTree as List<MediaCategoryDto> ?? new List<MediaCategoryDto>(categoryTree));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取分类树失败");
                return ApiResult<List<MediaCategoryDto>>.CreateFail($"获取分类树失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取根分类
        /// </summary>
        /// <returns>根分类列表</returns>
        [HttpGet("root")]
        public async Task<ApiResult<List<MediaCategoryDto>>> GetRootCategories()
        {
            try
            {
                var rootCategories = await _mediaCategoryService.GetRootCategoriesAsync();
                return ApiResult<List<MediaCategoryDto>>.CreateSuccess(rootCategories as List<MediaCategoryDto> ?? new List<MediaCategoryDto>(rootCategories));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取根分类失败");
                return ApiResult<List<MediaCategoryDto>>.CreateFail($"获取根分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取子分类
        /// </summary>
        /// <param name="parentId">父分类ID</param>
        /// <returns>子分类列表</returns>
        [HttpGet("children/{parentId}")]
        public async Task<ApiResult<List<MediaCategoryDto>>> GetChildCategories(Guid parentId)
        {
            try
            {
                var childCategories = await _mediaCategoryService.GetChildCategoriesAsync(parentId);
                return ApiResult<List<MediaCategoryDto>>.CreateSuccess(childCategories as List<MediaCategoryDto> ?? new List<MediaCategoryDto>(childCategories));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取子分类失败: {ParentId}", parentId);
                return ApiResult<List<MediaCategoryDto>>.CreateFail($"获取子分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 移动分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <param name="request">移动请求</param>
        /// <returns>移动后的分类</returns>
        [HttpPut("{id}/move")]
        public async Task<ApiResult<MediaCategoryDto>> MoveCategory(Guid id, [FromBody] MediaCategoryMoveRequestVo request)
        {
            try
            {
                var category = await _mediaCategoryService.MoveCategoryAsync(id, request.ParentId);
                return ApiResult<MediaCategoryDto>.CreateSuccess(category, "分类移动成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "移动分类失败: {Id}, 新父分类: {ParentId}", id, request.ParentId);
                return ApiResult<MediaCategoryDto>.CreateFail($"移动分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 激活分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns>更新后的分类</returns>
        [HttpPut("{id}/activate")]
        public async Task<ApiResult<MediaCategoryDto>> ActivateCategory(Guid id)
        {
            try
            {
                var category = await _mediaCategoryService.ActivateCategoryAsync(id);
                return ApiResult<MediaCategoryDto>.CreateSuccess(category, "分类已激活");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "激活分类失败: {Id}", id);
                return ApiResult<MediaCategoryDto>.CreateFail($"激活分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 停用分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns>更新后的分类</returns>
        [HttpPut("{id}/deactivate")]
        public async Task<ApiResult<MediaCategoryDto>> DeactivateCategory(Guid id)
        {
            try
            {
                var category = await _mediaCategoryService.DeactivateCategoryAsync(id);
                return ApiResult<MediaCategoryDto>.CreateSuccess(category, "分类已停用");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "停用分类失败: {Id}", id);
                return ApiResult<MediaCategoryDto>.CreateFail($"停用分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取分类下文件
        /// </summary>
        /// <param name="categoryId">分类ID</param>
        /// <returns>分类下的文件列表</returns>
        [HttpGet("{categoryId}/files")]
        public async Task<ApiResult<List<MediaFileDto>>> GetFilesByCategory(Guid categoryId)
        {
            try
            {
                var userId = User.GetUserId();
                if (userId == Guid.Empty)
                {
                    return ApiResult<List<MediaFileDto>>.CreateFail("无法识别当前用户");
                }

                // 验证分类是否存在
                var category = await _mediaCategoryService.GetCategoryAsync(categoryId);
                if (category == null)
                {
                    return ApiResult<List<MediaFileDto>>.CreateFail("分类不存在");
                }

                // 获取该分类下的所有文件
                var files = await _mediaFileRepository.GetByCategoryIdAsync(categoryId);

                // 过滤出当前用户的文件
                var userFiles = files.Where(f => f.UserId == userId).ToList();

                // 转换为DTO
                var fileList = userFiles.Select(f => new MediaFileDto
                {
                    Id = f.Id,
                    UserId = f.UserId,
                    FileName = f.FileName,
                    FilePath = f.FilePath,
                    FileType = f.FileType,
                    SizeInMB = f.SizeInMB,
                    Description = f.Description,
                    CategoryId = f.CategoryId,
                    CategoryName = f.Category?.Name,
                    CategoryPath = f.Category?.Path,
                    IsActive = f.IsActive,
                    CreatedAt = f.CreatedAt,
                    UpdatedAt = f.UpdatedAt
                }).ToList();

                return ApiResult<List<MediaFileDto>>.CreateSuccess(fileList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取分类文件列表时发生错误");
                return ApiResult<List<MediaFileDto>>.CreateFail($"获取分类文件列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 添加文件到分类
        /// </summary>
        /// <param name="categoryId">分类ID</param>
        /// <param name="fileId">文件ID</param>
        /// <returns>操作结果</returns>
        [HttpPost("{categoryId}/files/{fileId}")]
        public async Task<ApiResult> AddFileToCategory(Guid categoryId, Guid fileId)
        {
            try
            {
                var userId = User.GetUserId();
                if (userId == Guid.Empty)
                {
                    return ApiResult.CreateFail("无法识别当前用户");
                }

                // 获取分类
                var category = await _mediaCategoryRepository.GetByIdAsync(categoryId);
                if (category == null)
                {
                    return ApiResult.CreateFail("分类不存在");
                }

                // 获取文件
                var file = await _mediaFileRepository.GetByIdAsync(fileId);
                if (file == null)
                {
                    return ApiResult.CreateFail("文件不存在");
                }

                // 验证文件所有权
                if (file.UserId != userId)
                {
                    return ApiResult.CreateFail("您无权操作此文件");
                }

                // 添加文件到分类
                category.AddFile(file);
                await _mediaCategoryRepository.UpdateAsync(category);

                return ApiResult.CreateSuccess("文件已添加到分类");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加文件到分类时发生错误");
                return ApiResult.CreateFail($"添加文件到分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从分类中移除文件
        /// </summary>
        /// <param name="categoryId">分类ID</param>
        /// <param name="fileId">文件ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{categoryId}/files/{fileId}")]
        public async Task<ApiResult> RemoveFileFromCategory(Guid categoryId, Guid fileId)
        {
            try
            {
                var userId = User.GetUserId();
                if (userId == Guid.Empty)
                {
                    return ApiResult.CreateFail("无法识别当前用户");
                }

                // 获取分类
                var category = await _mediaCategoryRepository.GetByIdAsync(categoryId);
                if (category == null)
                {
                    return ApiResult.CreateFail("分类不存在");
                }

                // 获取文件
                var file = await _mediaFileRepository.GetByIdAsync(fileId);
                if (file == null)
                {
                    return ApiResult.CreateFail("文件不存在");
                }

                // 验证文件所有权
                if (file.UserId != userId)
                {
                    return ApiResult.CreateFail("您无权操作此文件");
                }

                // 从分类中移除文件
                category.RemoveFile(file);
                await _mediaCategoryRepository.UpdateAsync(category);

                return ApiResult.CreateSuccess("文件已从分类中移除");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "从分类中移除文件时发生错误");
                return ApiResult.CreateFail($"从分类中移除文件失败: {ex.Message}");
            }
        }
    }
}