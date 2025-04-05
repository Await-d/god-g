using System;
using System.Collections.Generic;
using GodApi.Infrastructure.Common.Commands;

namespace GodApi.Application.Content.Commands.CreateContent;

/// <summary>
/// 创建内容命令
/// </summary>
public class CreateContentCommand : ICommand<Guid>
{
    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; }
    
    /// <summary>
    /// 内容主体
    /// </summary>
    public string Body { get; set; }
    
    /// <summary>
    /// 作者ID
    /// </summary>
    public Guid AuthorId { get; set; }
    
    /// <summary>
    /// 标签列表
    /// </summary>
    public List<string> Tags { get; set; } = new List<string>();
} 