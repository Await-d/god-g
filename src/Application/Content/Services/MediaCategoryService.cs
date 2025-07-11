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
        Guid userId,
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

                category = new MediaCategory(name, parentCategory, userId, description, sortOrder);
            }
            else
            {
                // 创建根分类
                category = new MediaCategory(name, userId, description, sortOrder);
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
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取分类
            var category = await _mediaCategoryRepository.GetByIdAndUserIdAsync(id, userId);
            if (category == null)
            {
                throw new ResourceNotFoundException("MediaCategory", id);
            }

            if (parentId.HasValue)
            {
                // 移动到新的父分类下
                var parentCategory = await _mediaCategoryRepository.GetByIdAndUserIdAsync(parentId.Value, userId);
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
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var category = await _mediaCategoryRepository.GetByIdAndUserIdAsync(id, userId);
        return ToDto(category);
    }

    /// <summary>
    /// 获取分类树
    /// </summary>
    public async Task<IEnumerable<MediaCategoryDto>> GetCategoryTreeAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var categoryTree = await _mediaCategoryRepository.GetCategoryTreeByUserIdAsync(userId);
        return categoryTree.Select(c => ToDto(c)).ToList();
    }

    /// <summary>
    /// 获取根分类
    /// </summary>
    public async Task<IEnumerable<MediaCategoryDto>> GetRootCategoriesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var rootCategories = await _mediaCategoryRepository.GetRootCategoriesByUserIdAsync(userId);
        return rootCategories.Select(c => ToDto(c)).ToList();
    }

    /// <summary>
    /// 获取子分类
    /// </summary>
    public async Task<IEnumerable<MediaCategoryDto>> GetChildCategoriesAsync(
        Guid parentId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var childCategories = await _mediaCategoryRepository.GetChildrenByUserIdAsync(parentId, userId);
        return childCategories.Select(c => ToDto(c)).ToList();
    }

    /// <summary>
    /// 删除分类
    /// </summary>
    public async Task<bool> DeleteCategoryAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _mediaCategoryRepository.DeleteByUserIdAsync(id, userId);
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
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取分类
            var category = await _mediaCategoryRepository.GetByIdAndUserIdAsync(id, userId);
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
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取分类
            var category = await _mediaCategoryRepository.GetByIdAndUserIdAsync(id, userId);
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

    private MediaCategoryDto ToDto(MediaCategory category)
    {
        if (category == null)
        {
            return null;
        }

        return new MediaCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            SortOrder = category.SortOrder,
            ParentId = category.ParentId,
            ParentName = category.Parent?.Name,
            Path = category.Path,
            Level = category.Level,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt,
            FileCount = category.Files?.Count ?? 0,
            Children = category.Children?.Select(c => ToDto(c)).ToList() ?? new List<MediaCategoryDto>()
        };
    }
}