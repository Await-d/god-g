using System;
using System.Collections.Generic;
using System.Linq;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Exceptions;
using GodApi.Domain.Models.Technical.Validation;
using GodApi.Domain.Models.Content.Rules;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 内容实体
/// </summary>
public class Content : ValidationEntity
{
    private List<string> _tags;
    
    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; private set; }
    
    /// <summary>
    /// 内容主体
    /// </summary>
    public string Body { get; private set; }
    
    /// <summary>
    /// 作者ID
    /// </summary>
    public Guid AuthorId { get; private set; }
    
    /// <summary>
    /// 标签列表
    /// </summary>
    public IReadOnlyCollection<string> Tags => _tags.AsReadOnly();
    
    /// <summary>
    /// 发布日期
    /// </summary>
    public DateTime? PublishDate { get; private set; }
    
    /// <summary>
    /// 是否已发布
    /// </summary>
    public bool IsPublished => PublishDate.HasValue && PublishDate <= DateTime.UtcNow;
    
    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// 内容状态
    /// </summary>
    public ContentStatus Status { get; private set; }

    /// <summary>
    /// 创建内容（供ORM使用）
    /// </summary>
    protected Content()
    {
        _tags = new List<string>();
    }
    
    /// <summary>
    /// 创建内容
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="body">内容主体</param>
    /// <param name="authorId">作者ID</param>
    /// <param name="tags">标签列表</param>
    /// <param name="checkTitleExists">检查标题是否存在的方法</param>
    public Content(string title, string body, Guid authorId, IEnumerable<string> tags = null, Func<string, Guid?, bool> checkTitleExists = null)
    {
        Title = title;
        Body = body;
        AuthorId = authorId;
        _tags = tags?.ToList() ?? new List<string>();
        CreatedAt = DateTime.UtcNow;
        Status = ContentStatus.Draft;
        
        ValidateAndThrow("创建内容失败，请检查输入数据");
        
        // 检查标题是否重复
        if (checkTitleExists != null)
        {
            CheckRule(new ContentTitleMustNotBeDuplicatedRule(title, null, checkTitleExists));
        }
    }

    /// <summary>
    /// 更新内容
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="body">内容主体</param>
    /// <param name="tags">标签列表</param>
    /// <param name="checkTitleExists">检查标题是否存在的方法</param>
    public void Update(string title, string body, IEnumerable<string> tags = null, Func<string, Guid?, bool> checkTitleExists = null)
    {
        if (Status == ContentStatus.Withdrawn)
        {
            throw new BusinessRuleViolationException("已撤回的内容不能更新");
        }
        
        Title = title;
        Body = body;
        
        if (tags != null)
        {
            _tags = tags.ToList();
        }
        
        UpdatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("更新内容失败，请检查输入数据");
        
        // 检查标题是否重复
        if (checkTitleExists != null)
        {
            CheckRule(new ContentTitleMustNotBeDuplicatedRule(title, Id, checkTitleExists));
        }
    }

    /// <summary>
    /// 发布内容
    /// </summary>
    /// <param name="publishDate">发布日期</param>
    public void Publish(DateTime? publishDate = null)
    {
        if (Status == ContentStatus.Withdrawn)
        {
            throw new BusinessRuleViolationException("已撤回的内容不能发布");
        }
        
        // 验证是否已填写必要信息
        if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(Body))
        {
            throw new BusinessRuleViolationException("内容必须填写标题和内容主体才能发布");
        }
        
        PublishDate = publishDate ?? DateTime.UtcNow;
        Status = ContentStatus.Published;
        UpdatedAt = DateTime.UtcNow;
        
        ValidateAndThrow("发布内容失败");
    }

    /// <summary>
    /// 撤回内容
    /// </summary>
    /// <param name="reason">撤回原因</param>
    public void Withdraw(string reason)
    {
        if (string.IsNullOrEmpty(reason))
        {
            throw new BusinessRuleViolationException("撤回内容必须提供原因");
        }
        
        Status = ContentStatus.Withdrawn;
        UpdatedAt = DateTime.UtcNow;
        
        // 添加撤回事件
        var contentWithdrawnEvent = new ContentWithdrawnEvent(Id, reason);
        AddDomainEvent(contentWithdrawnEvent);
    }

    /// <summary>
    /// 添加标签
    /// </summary>
    /// <param name="tag">标签</param>
    public void AddTag(string tag)
    {
        if (string.IsNullOrEmpty(tag))
        {
            throw new BusinessRuleViolationException("标签不能为空");
        }
        
        if (!_tags.Contains(tag))
        {
            _tags.Add(tag);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 移除标签
    /// </summary>
    /// <param name="tag">标签</param>
    public void RemoveTag(string tag)
    {
        if (_tags.Remove(tag))
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 验证内容
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = new ValidationResult();
        
        // 验证标题
        if (string.IsNullOrEmpty(Title))
        {
            result.AddError(nameof(Title), "标题不能为空");
        }
        else if (Title.Length > 200)
        {
            result.AddError(nameof(Title), "标题不能超过200个字符");
        }
        
        // 验证内容主体
        if (string.IsNullOrEmpty(Body))
        {
            result.AddError(nameof(Body), "内容主体不能为空");
        }
        
        // 验证作者ID
        if (AuthorId == Guid.Empty)
        {
            result.AddError(nameof(AuthorId), "作者ID不能为空");
        }
        
        // 验证标签
        if (_tags != null)
        {
            foreach (var tag in _tags)
            {
                if (string.IsNullOrEmpty(tag))
                {
                    result.AddError(nameof(Tags), "标签不能为空");
                }
                else if (tag.Length > 50)
                {
                    result.AddError(nameof(Tags), $"标签'{tag}'不能超过50个字符");
                }
            }
        }
        
        return result;
    }
}

/// <summary>
/// 内容被撤回事件
/// </summary>
public class ContentWithdrawnEvent : DomainEvent
{
    /// <summary>
    /// 内容ID
    /// </summary>
    public Guid ContentId { get; }
    
    /// <summary>
    /// 撤回原因
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// 初始化撤回事件
    /// </summary>
    /// <param name="contentId">内容ID</param>
    /// <param name="reason">撤回原因</param>
    public ContentWithdrawnEvent(Guid contentId, string reason)
    {
        ContentId = contentId;
        Reason = reason;
    }
}

/// <summary>
/// 内容状态
/// </summary>
public enum ContentStatus
{
    /// <summary>
    /// 草稿
    /// </summary>
    Draft = 0,
    
    /// <summary>
    /// 已发布
    /// </summary>
    Published = 1,
    
    /// <summary>
    /// 已撤回
    /// </summary>
    Withdrawn = 2
} 