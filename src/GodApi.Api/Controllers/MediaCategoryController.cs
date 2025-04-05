using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Api.Models.Requests.Media;
using GodApi.Api.Models.Responses;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Responses;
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
        private readonly ILogger<MediaCategoryController> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mediaCategoryService">媒体分类服务</param>
        /// <param name="logger">日志记录器</param>
        public MediaCategoryController(
            IMediaCategoryService mediaCategoryService,
            ILogger<MediaCategoryController> logger)
        {
            _mediaCategoryService = mediaCategoryService ?? throw new ArgumentNullException(nameof(mediaCategoryService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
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
        /// 获取指定分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns>分类详情</returns>
        [HttpGet("{id}")]
        public async Task<ApiResult<MediaCategoryDto>> GetCategory(Guid id)
        {
            try
            {
                var category = await _mediaCategoryService.GetCategoryAsync(id);
                return ApiResult<MediaCategoryDto>.CreateSuccess(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取分类失败: {Id}", id);
                return ApiResult<MediaCategoryDto>.CreateFail($"获取分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建分类
        /// </summary>
        /// <param name="request">创建请求</param>
        /// <returns>创建的分类</returns>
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

                return ApiResult<MediaCategoryDto>.CreateSuccess(category, "分类创建成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建分类失败: {Name}", request.Name);
                return ApiResult<MediaCategoryDto>.CreateFail($"创建分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 更新分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <param name="request">更新请求</param>
        /// <returns>更新后的分类</returns>
        [HttpPut("{id}")]
        public async Task<ApiResult<MediaCategoryDto>> UpdateCategory(Guid id, [FromBody] MediaCategoryUpdateRequestVo request)
        {
            try
            {
                var category = await _mediaCategoryService.UpdateCategoryAsync(
                    id,
                    request.Name,
                    request.Description,
                    request.SortOrder);

                return ApiResult<MediaCategoryDto>.CreateSuccess(category, "分类更新成功");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新分类失败: {Id}", id);
                return ApiResult<MediaCategoryDto>.CreateFail($"更新分类失败: {ex.Message}");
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
        /// 删除分类
        /// </summary>
        /// <param name="id">分类ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        public async Task<ApiResult> DeleteCategory(Guid id)
        {
            try
            {
                var result = await _mediaCategoryService.DeleteCategoryAsync(id);
                return result
                    ? ApiResult.CreateSuccess("分类删除成功")
                    : ApiResult.CreateFail("分类删除失败");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除分类失败: {Id}", id);
                return ApiResult.CreateFail($"删除分类失败: {ex.Message}");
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
        /// 获取媒体项所属的分类
        /// </summary>
        /// <param name="mediaItemId">媒体项ID</param>
        /// <returns>分类列表</returns>
        [HttpGet("bymediaitem/{mediaItemId}")]
        public async Task<ApiResult<List<MediaCategoryDto>>> GetCategoriesByMediaItem(Guid mediaItemId)
        {
            try
            {
                var categories = await _mediaCategoryService.GetCategoriesByMediaItemIdAsync(mediaItemId);
                return ApiResult<List<MediaCategoryDto>>.CreateSuccess(categories as List<MediaCategoryDto> ?? new List<MediaCategoryDto>(categories));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取媒体项所属分类失败: {MediaItemId}", mediaItemId);
                return ApiResult<List<MediaCategoryDto>>.CreateFail($"获取媒体项所属分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取分类下的媒体项
        /// </summary>
        /// <param name="categoryId">分类ID</param>
        /// <param name="includeSubcategories">是否包含子分类的媒体项</param>
        /// <returns>媒体项列表</returns>
        [HttpGet("{categoryId}/mediaitems")]
        public async Task<ApiResult<List<MediaItemDto>>> GetMediaItemsByCategory(Guid categoryId, [FromQuery] bool includeSubcategories = false)
        {
            try
            {
                var mediaItems = await _mediaCategoryService.GetMediaItemsByCategoryIdAsync(categoryId, includeSubcategories);
                return ApiResult<List<MediaItemDto>>.CreateSuccess(mediaItems as List<MediaItemDto> ?? new List<MediaItemDto>(mediaItems));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取分类下的媒体项失败: {CategoryId}, 包含子分类: {IncludeSubcategories}", categoryId, includeSubcategories);
                return ApiResult<List<MediaItemDto>>.CreateFail($"获取分类下的媒体项失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 将媒体项添加到分类
        /// </summary>
        /// <param name="request">添加请求</param>
        /// <returns>操作结果</returns>
        [HttpPost("addmediaitem")]
        public async Task<ApiResult> AddMediaItemToCategory([FromBody] MediaItemCategoryRequestVo request)
        {
            try
            {
                var result = await _mediaCategoryService.AddMediaItemToCategoryAsync(
                    request.MediaItemId,
                    request.CategoryId,
                    request.SortOrder);

                return result
                    ? ApiResult.CreateSuccess("媒体项已添加到分类")
                    : ApiResult.CreateFail("添加媒体项到分类失败");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加媒体项到分类失败: {MediaItemId}, {CategoryId}", request.MediaItemId, request.CategoryId);
                return ApiResult.CreateFail($"添加媒体项到分类失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从分类中移除媒体项
        /// </summary>
        /// <param name="request">移除请求</param>
        /// <returns>操作结果</returns>
        [HttpPost("removemediaitem")]
        public async Task<ApiResult> RemoveMediaItemFromCategory([FromBody] MediaItemCategoryRequestVo request)
        {
            try
            {
                var result = await _mediaCategoryService.RemoveMediaItemFromCategoryAsync(
                    request.MediaItemId,
                    request.CategoryId);

                return result
                    ? ApiResult.CreateSuccess("媒体项已从分类中移除")
                    : ApiResult.CreateFail("从分类中移除媒体项失败");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "从分类中移除媒体项失败: {MediaItemId}, {CategoryId}", request.MediaItemId, request.CategoryId);
                return ApiResult.CreateFail($"从分类中移除媒体项失败: {ex.Message}");
            }
        }
    }
}