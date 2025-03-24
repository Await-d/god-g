using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 内容仓储接口
/// </summary>
public interface IContentRepository : IRepository<Content>
{
    /// <summary>
    /// 获取指定作者的内容列表
    /// </summary>
    /// <param name="authorId">作者ID</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>内容列表</returns>
    Task<List<Content>> GetByAuthorAsync(Guid authorId, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取包含指定标签的内容列表
    /// </summary>
    /// <param name="tags">标签列表</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>内容列表</returns>
    Task<List<Content>> GetByTagsAsync(IEnumerable<string> tags, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取已发布的内容列表
    /// </summary>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>内容列表</returns>
    Task<List<Content>> GetPublishedAsync(int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 检查标题是否已存在
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="excludeContentId">排除的内容ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    Task<bool> TitleExistsAsync(string title, Guid? excludeContentId = null, CancellationToken cancellationToken = default);
} 