using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Content.Queries.GetContent.Models;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Models.Technical.Exceptions;
using GodApi.Infrastructure.Common.Exceptions;
using GodApi.Infrastructure.Common.Queries;

namespace GodApi.Application.Content.Queries.GetContent;

/// <summary>
/// 获取内容查询处理程序
/// </summary>
public class GetContentQueryHandler : IQueryHandler<GetContentQuery, ContentDto>
{
    // 实际应用中，这里应该是内容仓储接口
    // 为了简化示例，我们假设这里是一个方法，可以获取内容
    private readonly Func<Guid, Domain.Models.Content.Content> _getContentById;
    
    /// <summary>
    /// 初始化获取内容查询处理程序
    /// </summary>
    public GetContentQueryHandler()
    {
        // 模拟从数据库获取内容
        _getContentById = (id) => {
            // 在实际应用中，这里应该是从数据库查询内容
            // 这里仅为示例
            if (id == Guid.Empty)
                throw new EntityNotFoundException(typeof(Domain.Models.Content.Content), id);
                
            return new Domain.Models.Content.Content("示例标题", "示例内容", Guid.NewGuid());
        };
    }
    
    /// <summary>
    /// 处理查询
    /// </summary>
    public async Task<ContentDto> HandleAsync(GetContentQuery query, CancellationToken cancellationToken = default)
    {
        try
        {
            // 验证查询
            if (query.ContentId == Guid.Empty)
            {
                throw new QueryValidationException("ContentId", "内容ID不能为空");
            }
            
            // 获取内容
            var content = _getContentById(query.ContentId);
            
            // 映射到DTO
            var contentDto = new ContentDto
            {
                Id = content.Id,
                Title = content.Title,
                Body = content.Body,
                AuthorId = content.AuthorId,
                Tags = content.Tags.ToList(),
                PublishDate = content.PublishDate,
                IsPublished = content.IsPublished,
                CreatedAt = content.CreatedAt,
                UpdatedAt = content.UpdatedAt,
                Status = content.Status.ToString()
            };
            
            return await Task.FromResult(contentDto);
        }
        catch (EntityNotFoundException ex)
        {
            // 将领域实体未找到异常转换为应用层异常
            throw new ResourceNotFoundException(
                "Content", 
                query.ContentId);
        }
    }
} 