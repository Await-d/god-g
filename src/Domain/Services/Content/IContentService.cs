using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Content;

/// <summary>
/// 内容管理领域服务接口
/// </summary>
public interface IContentService : IDomainService
{
    /// <summary>
    /// 创建内容
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="body">内容主体</param>
    /// <param name="authorId">作者ID</param>
    /// <param name="tags">标签列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>内容ID</returns>
    Task<Guid> CreateContentAsync(string title, string body, Guid authorId, IEnumerable<string> tags, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 更新内容
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="title">标题</param>
    /// <param name="body">内容主体</param>
    /// <param name="tags">标签列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task UpdateContentAsync(Guid contentId, string title, string body, IEnumerable<string> tags, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 发布内容
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="publishDate">发布日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task PublishContentAsync(Guid contentId, DateTime publishDate, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 撤回内容
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="reason">撤回原因</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task WithdrawContentAsync(Guid contentId, string reason, CancellationToken cancellationToken = default);
} 