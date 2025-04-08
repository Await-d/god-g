using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Common.Exceptions;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Content.Services;

/// <summary>
/// 媒体分类服务实现
/// </summary>
public class MediaCategoryService : IMediaCategoryService
{
    private readonly IMediaCategoryRepository _mediaCategoryRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<MediaCategoryService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    public MediaCategoryService(
        IMediaCategoryRepository mediaCategoryRepository,
        IMapper mapper,
        ILogger<MediaCategoryService> logger)
    {
        _mediaCategoryRepository = mediaCategoryRepository ?? throw new ArgumentNullException(nameof(mediaCategoryRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 创建分类
    /// </summary>
    public async Task<MediaCategoryDto> CreateCategoryAsync(
        string name,
        string description = "",
        Guid? parentId = null,
        int sortOrder = 0,
        CancellationToken cancellationToken = default)
    {
        try
        {
            MediaCategory category;

            if (parentId.HasValue)
            {
                // 创建子分类
                var parentCategory = await _mediaCategoryRepository.GetByIdAsync(parentId.Value);
                if (parentCategory == null)
                {
                    throw new ResourceNotFoundException("MediaCategory", parentId.Value);
                }

                category = new MediaCategory(name, parentCategory, description, sortOrder);
            }
            else
            {
                // 创建根分类
                category = new MediaCategory(name, description, sortOrder);
            }

            // 保存分类
            var createdCategory = await _mediaCategoryRepository.AddAsync(category);

            // 转换为DTO
            return _mapper.Map<MediaCategoryDto>(createdCategory);
        }
        catch (Exception ex) when (!(ex is ResourceNotFoundException))
        {
            _logger.LogError(ex, "创建媒体分类失败: {Name}", name);
            throw new ContentProcessingException($"创建媒体分类失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 更新分类
    /// </summary>
    public async Task<MediaCategoryDto> UpdateCategoryAsync(
        Guid id,
        string name,
        string description = "",
        int sortOrder = 0,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取分类
            var category = await _mediaCategoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new ResourceNotFoundException("MediaCategory", id);
            }

            // 更新分类
            category.Update(name, description, sortOrder);

            // 保存更新
            var updatedCategory = await _mediaCategoryRepository.UpdateAsync(category);

            // 转换为DTO
            return _mapper.Map<MediaCategoryDto>(updatedCategory);
        }
        catch (Exception ex) when (!(ex is ResourceNotFoundException))
        {
            _logger.LogError(ex, "更新媒体分类失败: {Id}", id);
            throw new ContentProcessingException($"更新媒体分类失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 移动分类
    /// </summary>
    public async Task<MediaCategoryDto> MoveCategoryAsync(
        Guid id,
        Guid? parentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取分类
            var category = await _mediaCategoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new ResourceNotFoundException("MediaCategory", id);
            }

            if (parentId.HasValue)
            {
                // 移动到新的父分类下
                var parentCategory = await _mediaCategoryRepository.GetByIdAsync(parentId.Value);
                if (parentCategory == null)
                {
                    throw new ResourceNotFoundException("MediaCategory", parentId.Value);
                }

                category.MoveTo(parentCategory);
            }
            else
            {
                // 移动到根级别
                category.MoveToRoot();
            }

            // 保存更新
            var updatedCategory = await _mediaCategoryRepository.UpdateAsync(category);

            // 转换为DTO
            return _mapper.Map<MediaCategoryDto>(updatedCategory);
        }
        catch (Exception ex) when (!(ex is ResourceNotFoundException))
        {
            _logger.LogError(ex, "移动媒体分类失败: {Id}", id);
            throw new ContentProcessingException($"移动媒体分类失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 获取分类
    /// </summary>
    public async Task<MediaCategoryDto> GetCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var category = await _mediaCategoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new ResourceNotFoundException("MediaCategory", id);
            }

            var categoryDto = _mapper.Map<MediaCategoryDto>(category);

            // TODO 获取媒体项数量
            categoryDto.MediaItemCount = 0;

            return categoryDto;
        }
        catch (Exception ex) when (!(ex is ResourceNotFoundException))
        {
            _logger.LogError(ex, "获取媒体分类失败: {Id}", id);
            throw new ContentProcessingException($"获取媒体分类失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 获取分类树
    /// </summary>
    public async Task<IEnumerable<MediaCategoryDto>> GetCategoryTreeAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var categories = await _mediaCategoryRepository.GetCategoryTreeAsync();
            return _mapper.Map<IEnumerable<MediaCategoryDto>>(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取媒体分类树失败");
            throw new ContentProcessingException($"获取媒体分类树失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 获取根分类
    /// </summary>
    public async Task<IEnumerable<MediaCategoryDto>> GetRootCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var rootCategories = await _mediaCategoryRepository.GetRootCategoriesAsync();
            return _mapper.Map<IEnumerable<MediaCategoryDto>>(rootCategories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取根媒体分类失败");
            throw new ContentProcessingException($"获取根媒体分类失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 获取子分类
    /// </summary>
    public async Task<IEnumerable<MediaCategoryDto>> GetChildCategoriesAsync(
        Guid parentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var childCategories = await _mediaCategoryRepository.GetChildrenAsync(parentId);
            return _mapper.Map<IEnumerable<MediaCategoryDto>>(childCategories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取子媒体分类失败: {ParentId}", parentId);
            throw new ContentProcessingException($"获取子媒体分类失败: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 删除分类
    /// </summary>
    public async Task<bool> DeleteCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _mediaCategoryRepository.DeleteAsync(id);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "删除媒体分类失败: {Id} - {Message}", id, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除媒体分类失败: {Id}", id);
            throw new ContentProcessingException($"删除媒体分类失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 激活分类
    /// </summary>
    public async Task<MediaCategoryDto> ActivateCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取分类
            var category = await _mediaCategoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new ResourceNotFoundException("MediaCategory", id);
            }

            // 设置为激活状态
            category.Activate();

            // 保存更新
            var updatedCategory = await _mediaCategoryRepository.UpdateAsync(category);

            // 转换为DTO
            return _mapper.Map<MediaCategoryDto>(updatedCategory);
        }
        catch (Exception ex) when (!(ex is ResourceNotFoundException))
        {
            _logger.LogError(ex, "激活媒体分类失败: {Id}", id);
            throw new ContentProcessingException($"激活媒体分类失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 停用分类
    /// </summary>
    public async Task<MediaCategoryDto> DeactivateCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取分类
            var category = await _mediaCategoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new ResourceNotFoundException("MediaCategory", id);
            }

            // 设置为停用状态
            category.Deactivate();

            // 保存更新
            var updatedCategory = await _mediaCategoryRepository.UpdateAsync(category);

            // 转换为DTO
            return _mapper.Map<MediaCategoryDto>(updatedCategory);
        }
        catch (Exception ex) when (!(ex is ResourceNotFoundException))
        {
            _logger.LogError(ex, "停用媒体分类失败: {Id}", id);
            throw new ContentProcessingException($"停用媒体分类失败: {ex.Message}");
        }
    }
}