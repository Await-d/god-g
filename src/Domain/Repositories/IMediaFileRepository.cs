using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 媒体文件仓储接口
/// </summary>
public interface IMediaFileRepository : IRepository<MediaFile>
{
    /// <summary>
    /// 添加媒体文件
    /// </summary>
    /// <param name="file">媒体文件实体</param>
    /// <returns>添加后的实体</returns>
    Task<MediaFile> AddAsync(MediaFile file);

    /// <summary>
    /// 更新媒体文件
    /// </summary>
    /// <param name="file">媒体文件实体</param>
    /// <returns>更新后的实体</returns>
    Task<MediaFile> UpdateAsync(MediaFile file);

    /// <summary>
    /// 获取媒体文件
    /// </summary>
    /// <param name="id">文件ID</param>
    /// <returns>媒体文件实体</returns>
    Task<MediaFile> GetByIdAsync(Guid id);

    /// <summary>
    /// 获取用户的所有媒体文件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的所有媒体文件</returns>
    Task<IEnumerable<MediaFile>> GetByUserIdAsync(Guid userId);

    /// <summary>
    /// 根据路径获取媒体文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>媒体文件实体</returns>
    Task<MediaFile> GetByPathAsync(string filePath);

    /// <summary>
    /// 获取用户的媒体存储总大小
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>媒体存储总大小（MB）</returns>
    Task<long> GetTotalSizeByUserIdAsync(Guid userId);

    /// <summary>
    /// 根据文件类型获取用户的媒体文件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="fileType">文件类型</param>
    /// <returns>指定类型的用户媒体文件</returns>
    Task<IEnumerable<MediaFile>> GetByUserIdAndTypeAsync(Guid userId, string fileType);

    /// <summary>
    /// 获取所有指定类型的媒体文件
    /// </summary>
    /// <param name="fileType">文件类型</param>
    /// <returns>指定类型的所有媒体文件</returns>
    Task<IEnumerable<MediaFile>> GetByTypeAsync(string fileType);

    /// <summary>
    /// 获取最近上传的媒体文件
    /// </summary>
    /// <param name="count">返回数量</param>
    /// <returns>最近上传的媒体文件</returns>
    Task<IEnumerable<MediaFile>> GetRecentlyUploadedAsync(int count = 10);

    /// <summary>
    /// 删除媒体文件
    /// </summary>
    /// <param name="id">文件ID</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// 根据校验和查找媒体文件
    /// </summary>
    /// <param name="checksum">文件校验和</param>
    /// <param name="userId">用户ID（可选，如果提供则只搜索该用户的文件）</param>
    /// <returns>匹配校验和的媒体文件</returns>
    Task<MediaFile> GetByChecksumAsync(string checksum, Guid? userId = null);

    /// <summary>
    /// 检查用户是否有相同校验和的文件
    /// </summary>
    /// <param name="checksum">文件校验和</param>
    /// <param name="userId">用户ID</param>
    /// <returns>是否存在相同校验和的文件</returns>
    Task<bool> ExistsByChecksumAsync(string checksum, Guid userId);

    /// <summary>
    /// 按分类ID获取媒体文件
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <returns>该分类下的媒体文件列表</returns>
    Task<IEnumerable<MediaFile>> GetByCategoryIdAsync(Guid categoryId);

    /// <summary>
    /// 按分类ID列表获取媒体文件
    /// </summary>
    /// <param name="categoryIds">分类ID列表</param>
    /// <returns>这些分类下的媒体文件列表</returns>
    Task<IEnumerable<MediaFile>> GetByCategoryIdsAsync(IEnumerable<Guid> categoryIds);
}