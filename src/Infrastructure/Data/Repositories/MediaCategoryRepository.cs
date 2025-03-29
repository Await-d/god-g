using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 媒体分类仓储实现
/// </summary>
public class MediaCategoryRepository : Repository<MediaCategory>, IMediaCategoryRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public MediaCategoryRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <summary>
    /// 添加分类
    /// </summary>
    /// <param name="category">分类实体</param>
    /// <returns>添加的分类</returns>
    public async Task<MediaCategory> AddAsync(MediaCategory category)
    {
        await _dbSet.AddAsync(category);
        await _dbContext.SaveChangesAsync();
        return category;
    }

    /// <summary>
    /// 更新分类
    /// </summary>
    /// <param name="category">分类实体</param>
    /// <returns>更新后的分类</returns>
    public async Task<MediaCategory> UpdateAsync(MediaCategory category)
    {
        _dbContext.Entry(category).State = EntityState.Modified;
        await _dbContext.SaveChangesAsync();
        return category;
    }

    /// <summary>
    /// 获取分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <returns>分类实体</returns>
    public async Task<MediaCategory> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Include(c => c.Children)
            .Include(c => c.MediaItems)
                .ThenInclude(mi => mi.MediaItem)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    /// <summary>
    /// 获取所有分类
    /// </summary>
    /// <returns>所有分类</returns>
    public async Task<IEnumerable<MediaCategory>> GetAllAsync()
    {
        return await _dbSet
            .OrderBy(c => c.Level)
            .ThenBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取顶级分类
    /// </summary>
    /// <returns>顶级分类列表</returns>
    public async Task<IEnumerable<MediaCategory>> GetRootCategoriesAsync()
    {
        return await _dbSet
            .Where(c => c.ParentId == null)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取子分类
    /// </summary>
    /// <param name="parentId">父分类ID</param>
    /// <returns>子分类列表</returns>
    public async Task<IEnumerable<MediaCategory>> GetChildrenAsync(Guid parentId)
    {
        return await _dbSet
            .Where(c => c.ParentId == parentId)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取分类树
    /// </summary>
    /// <returns>分类树（包含所有层级）</returns>
    public async Task<IEnumerable<MediaCategory>> GetCategoryTreeAsync()
    {
        // 获取所有分类，并按层级组织
        var allCategories = await _dbSet
            .Include(c => c.Children)
            .ToListAsync();

        // 筛选出顶级分类
        return allCategories
            .Where(c => c.ParentId == null)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name);
    }

    /// <summary>
    /// 按路径获取分类
    /// </summary>
    /// <param name="path">分类路径</param>
    /// <returns>分类实体</returns>
    public async Task<MediaCategory> GetByPathAsync(string path)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.Path == path);
    }

    /// <summary>
    /// 获取媒体项的所有分类
    /// </summary>
    /// <param name="mediaItemId">媒体项ID</param>
    /// <returns>媒体项的分类列表</returns>
    public async Task<IEnumerable<MediaCategory>> GetByMediaItemIdAsync(Guid mediaItemId)
    {
        return await _dbContext.Set<MediaCategoryItem>()
            .Where(ci => ci.MediaItemId == mediaItemId)
            .Select(ci => ci.Category)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取分类下的所有媒体项
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeSubcategories">是否包含子分类的媒体项</param>
    /// <returns>分类下的媒体项列表</returns>
    public async Task<IEnumerable<MediaItem>> GetMediaItemsByCategoryIdAsync(Guid categoryId, bool includeSubcategories = false)
    {
        if (!includeSubcategories)
        {
            // 仅获取当前分类下的媒体项
            return await _dbContext.Set<MediaCategoryItem>()
                .Where(ci => ci.CategoryId == categoryId)
                .Select(ci => ci.MediaItem)
                .OrderBy(mi => mi.Name)
                .ToListAsync();
        }
        else
        {
            // 获取当前分类及所有子分类下的媒体项
            // 首先获取当前分类
            var category = await _dbSet
                .Include(c => c.Children)
                .FirstOrDefaultAsync(c => c.Id == categoryId);

            if (category == null)
            {
                return new List<MediaItem>();
            }

            // 获取当前分类及所有子分类的ID列表
            var categoryIds = new List<Guid> { categoryId };
            await CollectCategoryIdsRecursively(category, categoryIds);

            // 获取所有分类下的媒体项
            return await _dbContext.Set<MediaCategoryItem>()
                .Where(ci => categoryIds.Contains(ci.CategoryId))
                .Select(ci => ci.MediaItem)
                .Distinct()
                .OrderBy(mi => mi.Name)
                .ToListAsync();
        }
    }

    /// <summary>
    /// 递归收集分类及其子分类的ID
    /// </summary>
    /// <param name="category">起始分类</param>
    /// <param name="categoryIds">ID列表</param>
    private async Task CollectCategoryIdsRecursively(MediaCategory category, List<Guid> categoryIds)
    {
        if (category.Children?.Any() != true)
        {
            // 如果没有子分类，直接加载子分类
            var children = await _dbSet
                .Where(c => c.ParentId == category.Id)
                .ToListAsync();

            if (!children.Any()) return;

            foreach (var child in children)
            {
                categoryIds.Add(child.Id);
                await CollectCategoryIdsRecursively(child, categoryIds);
            }
        }
        else
        {
            // 如果子分类已经加载，直接使用
            foreach (var child in category.Children)
            {
                categoryIds.Add(child.Id);
                await CollectCategoryIdsRecursively(child, categoryIds);
            }
        }
    }

    /// <summary>
    /// 删除分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <returns>是否成功删除</returns>
    public async Task<bool> DeleteAsync(Guid id)
    {
        // 检查是否有子分类
        var hasChildren = await _dbSet.AnyAsync(c => c.ParentId == id);
        if (hasChildren)
        {
            throw new InvalidOperationException("无法删除包含子分类的分类，请先删除或移动其子分类");
        }

        // 获取分类
        var category = await _dbSet.FindAsync(id);
        if (category == null)
        {
            return false;
        }

        // 删除与该分类相关的所有媒体项关联
        var relatedItems = await _dbContext.Set<MediaCategoryItem>()
            .Where(ci => ci.CategoryId == id)
            .ToListAsync();

        _dbContext.RemoveRange(relatedItems);

        // 删除分类
        _dbSet.Remove(category);
        await _dbContext.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// 获取分类数量
    /// </summary>
    /// <returns>分类总数</returns>
    public async Task<int> GetCountAsync()
    {
        return await _dbSet.CountAsync();
    }

    /// <summary>
    /// 获取媒体项与分类的关联
    /// </summary>
    /// <param name="mediaItemId">媒体项ID</param>
    /// <param name="categoryId">分类ID</param>
    /// <returns>媒体项与分类的关联</returns>
    public async Task<MediaCategoryItem> GetMediaCategoryItemAsync(Guid mediaItemId, Guid categoryId)
    {
        return await _dbContext.Set<MediaCategoryItem>()
            .FirstOrDefaultAsync(ci => ci.MediaItemId == mediaItemId && ci.CategoryId == categoryId);
    }

    /// <summary>
    /// 移除媒体项与分类的关联
    /// </summary>
    /// <param name="relation">媒体项与分类的关联</param>
    /// <returns>是否成功删除</returns>
    public async Task<bool> RemoveMediaCategoryItemAsync(MediaCategoryItem relation)
    {
        if (relation == null)
        {
            return false;
        }

        _dbContext.Set<MediaCategoryItem>().Remove(relation);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}