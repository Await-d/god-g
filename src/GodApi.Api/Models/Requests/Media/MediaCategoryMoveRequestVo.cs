using System;

namespace GodApi.Api.Models.Requests.Media;

/// <summary>
/// 媒体分类移动请求
/// </summary>
public class MediaCategoryMoveRequestVo
{
    /// <summary>
    /// 新的父分类ID，为null表示移动到根级别
    /// </summary>
    public Guid? ParentId { get; set; }
}