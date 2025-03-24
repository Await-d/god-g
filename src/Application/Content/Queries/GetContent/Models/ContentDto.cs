using System;
using System.Collections.Generic;

namespace GodApi.Application.Content.Queries.GetContent.Models;

/// <summary>
/// 内容DTO
/// </summary>
public class ContentDto
{
    /// <summary>
    /// 内容ID
    /// </summary>
    public Guid Id { get; set; }
    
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
    
    /// <summary>
    /// 发布日期
    /// </summary>
    public DateTime? PublishDate { get; set; }
    
    /// <summary>
    /// 是否已发布
    /// </summary>
    public bool IsPublished { get; set; }
    
    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    
    /// <summary>
    /// 内容状态
    /// </summary>
    public string Status { get; set; }
} 