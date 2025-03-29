using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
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
        return await _dbSet.FindAsync(id);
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
            .Take(count)
            .ToListAsync();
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
}