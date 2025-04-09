using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 媒体文件仓储实现
/// </summary>
public class MediaFileRepository : Repository<MediaFile>, IMediaFileRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public MediaFileRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <summary>
    /// 添加媒体文件
    /// </summary>
    /// <param name="file">媒体文件实体</param>
    /// <returns>添加后的实体</returns>
    public async Task<MediaFile> AddAsync(MediaFile file)
    {
        await _dbSet.AddAsync(file);
        await _dbContext.SaveChangesAsync();
        return file;
    }

    /// <summary>
    /// 更新媒体文件
    /// </summary>
    /// <param name="file">媒体文件实体</param>
    /// <returns>更新后的实体</returns>
    public async Task<MediaFile> UpdateAsync(MediaFile file)
    {
        _dbContext.Entry(file).State = EntityState.Modified;
        await _dbContext.SaveChangesAsync();
        return file;
    }

    /// <summary>
    /// 获取媒体文件
    /// </summary>
    /// <param name="id">文件ID</param>
    /// <returns>媒体文件实体</returns>
    public async Task<MediaFile> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Include(f => f.Category)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    /// <summary>
    /// 获取用户的所有媒体文件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的所有媒体文件</returns>
    public async Task<IEnumerable<MediaFile>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Where(f => f.UserId == userId)
            .Include(f => f.Category)
            .ToListAsync();
    }

    /// <summary>
    /// 根据路径获取媒体文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>媒体文件实体</returns>
    public async Task<MediaFile> GetByPathAsync(string filePath)
    {
        return await _dbSet
            .Include(f => f.Category)
            .FirstOrDefaultAsync(f => f.FilePath == filePath);
    }

    /// <summary>
    /// 获取用户的媒体存储总大小
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>媒体存储总大小（MB）</returns>
    public async Task<long> GetTotalSizeByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Where(f => f.UserId == userId)
            .SumAsync(f => f.SizeInMB);
    }

    /// <summary>
    /// 根据文件类型获取用户的媒体文件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="fileType">文件类型</param>
    /// <returns>指定类型的用户媒体文件</returns>
    public async Task<IEnumerable<MediaFile>> GetByUserIdAndTypeAsync(Guid userId, string fileType)
    {
        return await _dbSet
            .Where(f => f.UserId == userId && f.FileType == fileType)
            .Include(f => f.Category)
            .ToListAsync();
    }

    /// <summary>
    /// 获取所有指定类型的媒体文件
    /// </summary>
    /// <param name="fileType">文件类型</param>
    /// <returns>指定类型的所有媒体文件</returns>
    public async Task<IEnumerable<MediaFile>> GetByTypeAsync(string fileType)
    {
        return await _dbSet
            .Where(f => f.FileType == fileType)
            .Include(f => f.Category)
            .ToListAsync();
    }

    /// <summary>
    /// 获取最近上传的媒体文件
    /// </summary>
    /// <param name="count">返回数量</param>
    /// <returns>最近上传的媒体文件</returns>
    public async Task<IEnumerable<MediaFile>> GetRecentlyUploadedAsync(int count = 10)
    {
        return await _dbSet
            .OrderByDescending(f => f.CreatedAt)
            .Include(f => f.Category)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// 根据校验和查找媒体文件
    /// </summary>
    /// <param name="checksum">文件校验和</param>
    /// <param name="userId">用户ID（可选，如果提供则只搜索该用户的文件）</param>
    /// <returns>匹配校验和的媒体文件</returns>
    public async Task<MediaFile> GetByChecksumAsync(string checksum, Guid? userId = null)
    {
        var query = _dbSet.Where(f => f.Checksum == checksum && f.IsActive);

        if (userId.HasValue)
        {
            query = query.Where(f => f.UserId == userId.Value);
        }

        return await query
            .Include(f => f.Category)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 检查用户是否有相同校验和的文件
    /// </summary>
    /// <param name="checksum">文件校验和</param>
    /// <param name="userId">用户ID</param>
    /// <returns>是否存在相同校验和的文件</returns>
    public async Task<bool> ExistsByChecksumAsync(string checksum, Guid userId)
    {
        return await _dbSet
            .AnyAsync(f => f.Checksum == checksum && f.UserId == userId && f.IsActive);
    }

    /// <summary>
    /// 删除媒体文件
    /// </summary>
    /// <param name="id">文件ID</param>
    /// <returns>操作是否成功</returns>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var file = await _dbSet.FindAsync(id);
        if (file == null)
        {
            return false;
        }

        _dbSet.Remove(file);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// 按分类ID获取媒体文件
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <returns>该分类下的媒体文件列表</returns>
    public async Task<IEnumerable<MediaFile>> GetByCategoryIdAsync(Guid categoryId)
    {
        return await _dbSet
            .Where(f => f.CategoryId == categoryId)
            .Include(f => f.Category)
            .ToListAsync();
    }

    /// <summary>
    /// 按分类ID列表获取媒体文件
    /// </summary>
    /// <param name="categoryIds">分类ID列表</param>
    /// <returns>这些分类下的媒体文件列表</returns>
    public async Task<IEnumerable<MediaFile>> GetByCategoryIdsAsync(IEnumerable<Guid> categoryIds)
    {
        return await _dbSet
            .Where(f => f.CategoryId.HasValue && categoryIds.Contains(f.CategoryId.Value))
            .Include(f => f.Category)
            .ToListAsync();
    }
}