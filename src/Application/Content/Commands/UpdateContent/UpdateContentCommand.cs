using System;
using System.Collections.Generic;
using GodApi.Infrastructure.Common.Commands;

namespace GodApi.Application.Content.Commands.UpdateContent;

/// <summary>
/// 更新内容命令
/// </summary>
public class UpdateContentCommand : ICommand
{
    /// <summary>
    /// 内容ID
    /// </summary>
    public Guid ContentId { get; set; }
    
    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; }
    
    /// <summary>
    /// 内容主体
    /// </summary>
    public string Body { get; set; }
    
    /// <summary>
    /// 标签列表
    /// </summary>
    public List<string> Tags { get; set; } = new List<string>();
} 