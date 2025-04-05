using System;
using GodApi.Application.Content.Queries.GetContent.Models;
using GodApi.Infrastructure.Common.Queries;

namespace GodApi.Application.Content.Queries.GetContent;

/// <summary>
/// 获取内容查询
/// </summary>
public class GetContentQuery : IQuery<ContentDto>
{
    /// <summary>
    /// 内容ID
    /// </summary>
    public Guid ContentId { get; set; }
} 