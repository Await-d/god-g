using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Content;

/// <summary>
/// 创建内容请求VO
/// </summary>
public class CreateContentRequestVo
{
    /// <summary>
    /// 内容标题
    /// </summary>
    [Required(ErrorMessage = "内容标题不能为空")]
    [StringLength(100, ErrorMessage = "内容标题长度不能超过100个字符")]
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// 内容正文
    /// </summary>
    [Required(ErrorMessage = "内容正文不能为空")]
    public string Content { get; set; } = string.Empty;
    
    /// <summary>
    /// 作者ID
    /// </summary>
    [Required(ErrorMessage = "作者ID不能为空")]
    public Guid AuthorId { get; set; }
    
    /// <summary>
    /// 标签列表
    /// </summary>
    public List<string> Tags { get; set; } = new List<string>();
}
