using System;
using GodApi.Domain.Models.Technical.Rules;

namespace GodApi.Domain.Models.Content.Rules;

/// <summary>
/// 内容标题不能重复的业务规则
/// </summary>
public class ContentTitleMustNotBeDuplicatedRule : IBusinessRule
{
    private readonly string _title;
    private readonly Guid? _exceptContentId;
    private readonly Func<string, Guid?, bool> _titleExistsCheck;
    
    /// <summary>
    /// 错误消息
    /// </summary>
    public string Message => $"标题 '{_title}' 已存在，请使用其他标题";

    /// <summary>
    /// 初始化内容标题不能重复的业务规则
    /// </summary>
    /// <param name="title">标题</param>
    /// <param name="exceptContentId">排除的内容ID</param>
    /// <param name="titleExistsCheck">标题存在性检查</param>
    public ContentTitleMustNotBeDuplicatedRule(string title, Guid? exceptContentId, Func<string, Guid?, bool> titleExistsCheck)
    {
        _title = title;
        _exceptContentId = exceptContentId;
        _titleExistsCheck = titleExistsCheck;
    }

    /// <summary>
    /// 检查业务规则是否被满足
    /// </summary>
    /// <returns>是否满足</returns>
    public bool IsSatisfiedBy()
    {
        // 标题为空时不需要检查重复性
        if (string.IsNullOrEmpty(_title))
            return true;
        
        // 调用标题存在性检查方法
        return !_titleExistsCheck(_title, _exceptContentId);
    }
} 