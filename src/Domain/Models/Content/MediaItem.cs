namespace GodApi.Domain.Models.Content;

public class MediaItem
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public MediaType Type { get; private set; }
    public string ContentPath { get; private set; }
    public string MimeType { get; private set; }
    public long FileSize { get; private set; }
    public string Checksum { get; private set; }
    public bool IsActive { get; private set; }
    public DataSourceType SourceType { get; private set; }
    public string SourceId { get; private set; }
    public List<MediaTag> Tags { get; private set; }
    /// <summary>
    /// 分类关联
    /// </summary>
    public List<MediaCategoryItem> Categories { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private MediaItem()
    {
        // For EF Core
        Tags = new List<MediaTag>();
        Categories = new List<MediaCategoryItem>();
    }

    public MediaItem(
        string name,
        string description,
        MediaType type,
        string contentPath,
        string mimeType,
        long fileSize,
        string checksum,
        DataSourceType sourceType,
        string sourceId)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        Type = type;
        ContentPath = contentPath ?? throw new ArgumentNullException(nameof(contentPath));
        MimeType = mimeType ?? throw new ArgumentNullException(nameof(mimeType));
        FileSize = fileSize;
        Checksum = checksum;
        IsActive = true;
        SourceType = sourceType;
        SourceId = sourceId;
        Tags = new List<MediaTag>();
        Categories = new List<MediaCategoryItem>();
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string description)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddTag(string tag)
    {
        var mediaTag = new MediaTag(tag);
        Tags.Add(mediaTag);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveTag(string tag)
    {
        var mediaTag = Tags.FirstOrDefault(t => t.Name == tag);
        if (mediaTag != null)
        {
            Tags.Remove(mediaTag);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 添加到分类
    /// </summary>
    /// <param name="category">分类</param>
    /// <param name="sortOrder">排序序号</param>
    /// <returns>创建的分类关联</returns>
    public MediaCategoryItem AddToCategory(MediaCategory category, int sortOrder = 0)
    {
        if (category == null)
        {
            throw new ArgumentNullException(nameof(category), "分类不能为空");
        }

        // 检查是否已经添加到该分类
        var existingRelation = Categories.FirstOrDefault(c => c.CategoryId == category.Id);
        if (existingRelation != null)
        {
            // 已存在，更新排序
            existingRelation.UpdateSortOrder(sortOrder);
            return existingRelation;
        }

        // 创建新关联
        var relation = new MediaCategoryItem(this, category, sortOrder);
        Categories.Add(relation);
        UpdatedAt = DateTime.UtcNow;
        return relation;
    }

    /// <summary>
    /// 从分类中移除
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <returns>是否成功移除</returns>
    public bool RemoveFromCategory(Guid categoryId)
    {
        var relation = Categories.FirstOrDefault(c => c.CategoryId == categoryId);
        if (relation != null)
        {
            Categories.Remove(relation);
            UpdatedAt = DateTime.UtcNow;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 从所有分类中移除
    /// </summary>
    public void RemoveFromAllCategories()
    {
        Categories.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}