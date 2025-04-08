using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 媒体分类仓储接口
/// </summary>
public interface IMediaCategoryRepository : IRepository<MediaCategory>
{
    /// <summary>
    /// 添加分类
    /// </summary>
    /// <param name="category">分类实体</param>
    /// <returns>添加的分类</returns>
    Task<MediaCategory> AddAsync(MediaCategory category);

    /// <summary>
    /// 更新分类
    /// </summary>
    /// <param name="category">分类实体</param>
    /// <returns>更新后的分类</returns>
    Task<MediaCategory> UpdateAsync(MediaCategory category);

    /// <summary>
    /// 获取分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <returns>分类实体</returns>
    Task<MediaCategory> GetByIdAsync(Guid id);

    /// <summary>
    /// 获取所有分类
    /// </summary>
    /// <returns>所有分类</returns>
    Task<IEnumerable<MediaCategory>> GetAllAsync();

    /// <summary>
    /// 获取顶级分类
    /// </summary>
    /// <returns>顶级分类列表</returns>
    Task<IEnumerable<MediaCategory>> GetRootCategoriesAsync();

    /// <summary>
    /// 获取子分类
    /// </summary>
    /// <param name="parentId">父分类ID</param>
    /// <returns>子分类列表</returns>
    Task<IEnumerable<MediaCategory>> GetChildrenAsync(Guid parentId);

    /// <summary>
    /// 获取分类树
    /// </summary>
    /// <returns>分类树（包含所有层级）</returns>
    Task<IEnumerable<MediaCategory>> GetCategoryTreeAsync();

    /// <summary>
    /// 按路径获取分类
    /// </summary>
    /// <param name="path">分类路径</param>
    /// <returns>分类实体</returns>
    Task<MediaCategory> GetByPathAsync(string path);
    
    /// <summary>
    /// 删除分类
    /// </summary>
    /// <param name="id">分类ID</param>
    /// <returns>是否成功删除</returns>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// 获取分类数量
    /// </summary>
    /// <returns>分类总数</returns>
    Task<int> GetCountAsync();
    
}