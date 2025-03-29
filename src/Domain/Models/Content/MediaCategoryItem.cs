using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 媒体分类项（关联媒体项和分类的中间表）
/// </summary>
public class MediaCategoryItem : Entity
{
    /// <summary>
    /// 关联ID
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 媒体项ID
    /// </summary>
    public Guid MediaItemId { get; private set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid CategoryId { get; private set; }

    /// <summary>
    /// 媒体项（导航属性）
    /// </summary>
    public MediaItem MediaItem { get; private set; }

    /// <summary>
    /// 分类（导航属性）
    /// </summary>
    public MediaCategory Category { get; private set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 私有构造函数（供ORM使用）
    /// </summary>
    private MediaCategoryItem()
    {
    }

    /// <summary>
    /// 创建媒体分类项关联
    /// </summary>
    /// <param name="mediaItem">媒体项</param>
    /// <param name="category">分类</param>
    /// <param name="sortOrder">排序序号</param>
    public MediaCategoryItem(MediaItem mediaItem, MediaCategory category, int sortOrder = 0)
    {
        if (mediaItem == null)
        {
            throw new ArgumentNullException(nameof(mediaItem), "媒体项不能为空");
        }

        if (category == null)
        {
            throw new ArgumentNullException(nameof(category), "分类不能为空");
        }

        Id = Guid.NewGuid();
        MediaItemId = mediaItem.Id;
        MediaItem = mediaItem;
        CategoryId = category.Id;
        Category = category;
        SortOrder = sortOrder;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新排序序号
    /// </summary>
    /// <param name="sortOrder">排序序号</param>
    public void UpdateSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
    }
}