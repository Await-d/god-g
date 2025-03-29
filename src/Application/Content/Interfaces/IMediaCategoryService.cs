using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Content.DTOs;

namespace GodApi.Application.Content.Interfaces;

/// <summary>
/// 媒体分类服务接口
/// </summary>
public interface IMediaCategoryService
{
    /// <summary>
    /// 创建分类
    /// </summary>
    /// <param name="name">分类名称</param>
    /// <param name="description">分类描述</param>
    /// <param name="parentId">父分类ID</param>
    /// <param name="sortOrder">排序序号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的分类</returns>
    Task<MediaCategoryDto> CreateCategoryAsync(
        string name,
        string description = "",
        Guid? parentId = null,
        int sortOrder = 0,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <param name="name">分类名称</param>
    /// <param name="description">分类描述</param>
    /// <param name="sortOrder">排序序号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的分类</returns>
    Task<MediaCategoryDto> UpdateCategoryAsync(
        Guid id,
        string name,
        string description = "",
        int sortOrder = 0,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 移动分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <param name="parentId">新的父分类ID，为null表示移动到根级别</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的分类</returns>
    Task<MediaCategoryDto> MoveCategoryAsync(
        Guid id,
        Guid? parentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分类</returns>
    Task<MediaCategoryDto> GetCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取分类树
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分类树</returns>
    Task<IEnumerable<MediaCategoryDto>> GetCategoryTreeAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取根分类
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>根分类列表</returns>
    Task<IEnumerable<MediaCategoryDto>> GetRootCategoriesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取子分类
    /// </summary>
    /// <param name="parentId">父分类ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>子分类列表</returns>
    Task<IEnumerable<MediaCategoryDto>> GetChildCategoriesAsync(
        Guid parentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取媒体项所属的分类
    /// </summary>
    /// <param name="mediaItemId">媒体项ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分类列表</returns>
    Task<IEnumerable<MediaCategoryDto>> GetCategoriesByMediaItemIdAsync(
        Guid mediaItemId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取分类下的媒体项
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeSubcategories">是否包含子分类的媒体项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>媒体项列表</returns>
    Task<IEnumerable<MediaItemDto>> GetMediaItemsByCategoryIdAsync(
        Guid categoryId,
        bool includeSubcategories = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 将媒体项添加到分类
    /// </summary>
    /// <param name="mediaItemId">媒体项ID</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="sortOrder">排序序号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> AddMediaItemToCategoryAsync(
        Guid mediaItemId,
        Guid categoryId,
        int sortOrder = 0,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 从分类中移除媒体项
    /// </summary>
    /// <param name="mediaItemId">媒体项ID</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> RemoveMediaItemFromCategoryAsync(
        Guid mediaItemId,
        Guid categoryId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeleteCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 激活分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的分类</returns>
    Task<MediaCategoryDto> ActivateCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 停用分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的分类</returns>
    Task<MediaCategoryDto> DeactivateCategoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}