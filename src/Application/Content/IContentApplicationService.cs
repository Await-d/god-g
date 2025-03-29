using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Common;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Queries.GetContent.Models;

namespace GodApi.Application.Content;

/// <summary>
/// 内容应用服务接口
/// </summary>
public interface IContentApplicationService : IApplicationService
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
    Task<Guid> CreateContentAsync(string title, string body, Guid authorId, List<string> tags = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新内容
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="title">标题</param>
    /// <param name="body">内容主体</param>
    /// <param name="tags">标签列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task UpdateContentAsync(Guid contentId, string title, string body, List<string> tags = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 发布内容
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="publishDate">发布日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task PublishContentAsync(Guid contentId, DateTime? publishDate = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 撤回内容
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="reason">撤回原因</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task WithdrawContentAsync(Guid contentId, string reason, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取内容
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>内容DTO</returns>
    Task<ContentDto> GetContentAsync(Guid contentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取内容列表
    /// </summary>
    /// <param name="authorId">作者ID</param>
    /// <param name="tags">标签列表</param>
    /// <param name="publishedOnly">是否只获取已发布内容</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>内容DTO列表</returns>
    Task<List<ContentDto>> GetContentListAsync(Guid? authorId = null, List<string> tags = null, bool publishedOnly = false, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// 随机获取一个内容
    /// </summary>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容或null</returns>
    Task<ContentDto> GetRandomContentAsync(
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 加权随机获取一个内容
    /// </summary>
    /// <param name="weightStrategy">权重策略</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容或null</returns>
    Task<ContentDto> GetWeightedRandomContentAsync(
        ContentWeightStrategyDto weightStrategy,
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 随机获取多个内容
    /// </summary>
    /// <param name="count">获取数量</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="ensureDistinct">确保结果唯一</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容列表</returns>
    Task<IEnumerable<ContentDto>> GetRandomContentsAsync(
        int count,
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 加权随机获取多个内容
    /// </summary>
    /// <param name="count">获取数量</param>
    /// <param name="weightStrategy">权重策略</param>
    /// <param name="filter">内容过滤条件</param>
    /// <param name="excludedIds">要排除的内容ID列表</param>
    /// <param name="ensureDistinct">确保结果唯一</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容列表</returns>
    Task<IEnumerable<ContentDto>> GetWeightedRandomContentsAsync(
        int count,
        ContentWeightStrategyDto weightStrategy,
        ContentFilterDto filter = null,
        IEnumerable<Guid> excludedIds = null,
        bool ensureDistinct = true,
        CancellationToken cancellationToken = default);
}