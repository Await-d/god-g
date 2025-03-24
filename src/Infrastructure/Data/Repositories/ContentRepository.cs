using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 内容仓储实现
/// </summary>
public class ContentRepository : Repository<Content>, IContentRepository
{
    /// <summary>
    /// 初始化内容仓储
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public ContentRepository(GodApiDbContext dbContext) 
        : base(dbContext)
    {
    }
    
    /// <summary>
    /// 获取指定作者的内容列表
    /// </summary>
    public async Task<List<Content>> GetByAuthorAsync(Guid authorId, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.AuthorId == authorId)
            .OrderByDescending(c => c.CreatedAt)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 获取包含指定标签的内容列表
    /// </summary>
    public async Task<List<Content>> GetByTagsAsync(IEnumerable<string> tags, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var tagsList = tags.ToList();
        
        var query = _dbSet.Where(c => tagsList.Any(tag => EF.Functions.Like(string.Join(",", c.Tags), $"%{tag}%")));
        
        return await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 获取已发布的内容列表
    /// </summary>
    public async Task<List<Content>> GetPublishedAsync(int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.IsPublished)
            .OrderByDescending(c => c.PublishDate)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
    
    /// <summary>
    /// 检查标题是否已存在
    /// </summary>
    public async Task<bool> TitleExistsAsync(string title, Guid? excludeContentId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(c => c.Title == title);
        
        if (excludeContentId.HasValue)
        {
            query = query.Where(c => c.Id != excludeContentId.Value);
        }
        
        return await query.AnyAsync(cancellationToken);
    }
} 