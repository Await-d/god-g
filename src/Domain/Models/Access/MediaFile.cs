using System;
using System;
using System.Collections.Generic;
using System.Linq;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;
using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 媒体文件模型
/// </summary>
public class MediaFile : ValidationEntity
{
    /// <summary>
    /// 唯一标识符
    /// </summary>
    public new Guid Id { get; private set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; private set; }

    /// <summary>
    /// 文件路径
    /// </summary>
    public string FilePath { get; private set; }

    /// <summary>
    /// 文件类型
    /// </summary>
    public string FileType { get; private set; }

    /// <summary>
    /// 文件大小（MB）
    /// </summary>
    public long SizeInMB { get; private set; }

    /// <summary>
    /// 文件描述
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// 文件校验和（用于检测重复文件）
    /// </summary>
    public string? Checksum { get; private set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? CategoryId { get; private set; }

    /// <summary>
    /// 分类（导航属性）
    /// </summary>
    public MediaCategory? Category { get; private set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private MediaFile() { }

    /// <summary>
    /// 创建新的媒体文件
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="fileName">文件名</param>
    /// <param name="filePath">文件路径</param>
    /// <param name="fileType">文件类型</param>
    /// <param name="sizeInMB">文件大小（MB）</param>
    /// <param name="description">文件描述</param>
    /// <param name="checksum">文件校验和</param>
    /// <param name="categoryId">分类ID</param>
    public MediaFile(
        Guid userId,
        string fileName,
        string filePath,
        string fileType,
        long sizeInMB,
        string description = "",
        string? checksum = null,
        Guid? categoryId = null)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("文件名不能为空", nameof(fileName));
        }

        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("文件路径不能为空", nameof(filePath));
        }

        if (string.IsNullOrWhiteSpace(fileType))
        {
            throw new ArgumentException("文件类型不能为空", nameof(fileType));
        }

        if (sizeInMB <= 0)
        {
            throw new ArgumentException("文件大小必须大于0", nameof(sizeInMB));
        }

        Id = Guid.NewGuid();
        UserId = userId;
        FileName = fileName;
        FilePath = filePath;
        FileType = fileType;
        SizeInMB = sizeInMB;
        Description = description ?? "";
        Checksum = checksum;
        CategoryId = categoryId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        ValidateAndThrow("创建媒体文件失败，请检查输入数据");
    }

    /// <summary>
    /// 更新媒体文件信息
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="description">文件描述</param>
    /// <param name="isActive">是否启用</param>
    public void UpdateInfo(string? fileName = null, string? description = null, bool? isActive = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("文件名不能为空", nameof(fileName));
        }

        if (string.IsNullOrWhiteSpace(FilePath))
        {
            throw new ArgumentException("文件路径不能为空", nameof(FilePath));
        }

        if (string.IsNullOrWhiteSpace(FileType))
        {
            throw new ArgumentException("文件类型不能为空", nameof(FileType));
        }

        if (SizeInMB <= 0)
        {
            throw new ArgumentException("文件大小必须大于0", nameof(SizeInMB));
        }

        FileName = fileName;
        FilePath = FilePath;
        FileType = FileType;
        SizeInMB = SizeInMB;
        Description = description ?? "";
        IsActive = isActive ?? IsActive;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置文件校验和
    /// </summary>
    /// <param name="checksum">校验和</param>
    public void SetChecksum(string checksum)
    {
        if (string.IsNullOrWhiteSpace(checksum))
        {
            throw new ArgumentException("校验和不能为空", nameof(checksum));
        }

        Checksum = checksum;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 启用文件
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用文件
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新文件分类
    /// </summary>
    /// <param name="category">分类对象</param>
    public void UpdateCategory(MediaCategory? category)
    {
        if (category == null)
        {
            CategoryId = null;
            Category = null;
        }
        else
        {
            CategoryId = category.Id;
            Category = category;
        }
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置文件分类（内部方法，供MediaCategory调用）
    /// </summary>
    /// <param name="category">分类对象</param>
    internal void SetCategory(MediaCategory category)
    {
        Category = category;
        CategoryId = category?.Id;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 清除文件分类（内部方法，供MediaCategory调用）
    /// </summary>
    internal void ClearCategory()
    {
        Category = null;
        CategoryId = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    /// <summary>
    /// 媒体文件标签关联集合
    /// </summary>
    public virtual ICollection<MediaFileTag> MediaFileTags { get; private set; } = new List<MediaFileTag>();

    /// <summary>
    /// 添加标签
    /// </summary>
    /// <param name="tag">标签实体</param>
    /// <param name="userId">操作用户ID</param>
    /// <param name="notes">备注信息</param>
    /// <returns>标签关联实体</returns>
    public MediaFileTag AddTag(Tag tag, Guid userId, string? notes = null)
    {
        if (tag == null)
            throw new ArgumentNullException(nameof(tag));

        if (userId == Guid.Empty)
            throw new ArgumentException("用户ID不能为空", nameof(userId));

        // 检查标签是否已存在
        if (MediaFileTags.Any(mt => mt.TagId == tag.Id))
        {
            throw new InvalidOperationException($"标签 '{tag.Name}' 已经关联到此媒体文件");
        }

        // 创建标签关联
        var mediaFileTag = new MediaFileTag(Id, tag.Id, userId, notes);
        MediaFileTags.Add(mediaFileTag);

        // 增加标签使用次数
        tag.IncrementUsageCount();

        UpdatedAt = DateTime.UtcNow;
        return mediaFileTag;
    }

    /// <summary>
    /// 移除标签
    /// </summary>
    /// <param name="tagId">标签ID</param>
    /// <returns>是否移除成功</returns>
    public bool RemoveTag(Guid tagId)
    {
        var mediaFileTag = MediaFileTags.FirstOrDefault(mt => mt.TagId == tagId);
        if (mediaFileTag == null)
            return false;

        MediaFileTags.Remove(mediaFileTag);
        UpdatedAt = DateTime.UtcNow;
        return true;
    }

    /// <summary>
    /// 移除所有标签
    /// </summary>
    public void RemoveAllTags()
    {
        MediaFileTags.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 检查是否包含指定标签
    /// </summary>
    /// <param name="tagId">标签ID</param>
    /// <returns>是否包含</returns>
    public bool HasTag(Guid tagId)
    {
        return MediaFileTags.Any(mt => mt.TagId == tagId);
    }

    /// <summary>
    /// 检查是否包含指定标签名称
    /// </summary>
    /// <param name="tagName">标签名称</param>
    /// <returns>是否包含</returns>
    public bool HasTag(string tagName)
    {
        if (string.IsNullOrWhiteSpace(tagName))
            return false;

        return MediaFileTags.Any(mt => mt.Tag != null && 
            string.Equals(mt.Tag.Name, tagName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 获取所有标签名称
    /// </summary>
    /// <returns>标签名称列表</returns>
    public IEnumerable<string> GetTagNames()
    {
        return MediaFileTags.Where(mt => mt.Tag != null).Select(mt => mt.Tag!.Name);
    }

    /// <summary>
    /// 获取标签数量
    /// </summary>
    /// <returns>标签数量</returns>
    public int GetTagCount()
    {
        return MediaFileTags.Count;
    }

    /// <summary>
    /// 批量添加标签
    /// </summary>
    /// <param name="tags">标签列表</param>
    /// <param name="userId">操作用户ID</param>
    /// <returns>成功添加的标签关联列表</returns>
    public IEnumerable<MediaFileTag> AddTags(IEnumerable<Tag> tags, Guid userId)
    {
        if (tags == null)
            throw new ArgumentNullException(nameof(tags));

        var addedTags = new List<MediaFileTag>();
        
        foreach (var tag in tags)
        {
            try
            {
                var mediaFileTag = AddTag(tag, userId);
                addedTags.Add(mediaFileTag);
            }
            catch (InvalidOperationException)
            {
                // 标签已存在，跳过
                continue;
            }
        }

        return addedTags;
    }

    /// <summary>
    /// 批量移除标签
    /// </summary>
    /// <param name="tagIds">标签ID列表</param>
    /// <returns>成功移除的数量</returns>
    public int RemoveTags(IEnumerable<Guid> tagIds)
    {
        if (tagIds == null)
            return 0;

        var removedCount = 0;
        foreach (var tagId in tagIds)
        {
            if (RemoveTag(tagId))
                removedCount++;
        }

        return removedCount;
    }

    public override ValidationResult Validate()
    {
        var validationResult = new ValidationResult();

        if (UserId == Guid.Empty)
        {
            validationResult.AddError(nameof(UserId), "用户ID不能为空");
        }

        if (string.IsNullOrWhiteSpace(FileName))
        {
            validationResult.AddError(nameof(FileName), "文件名不能为空");
        }
        else if (FileName.Length > 255)
        {
            validationResult.AddError(nameof(FileName), "文件名不能超过255个字符");
        }

        if (string.IsNullOrWhiteSpace(FilePath))
        {
            validationResult.AddError(nameof(FilePath), "文件路径不能为空");
        }

        if (string.IsNullOrWhiteSpace(FileType))
        {
            validationResult.AddError(nameof(FileType), "文件类型不能为空");
        }

        if (SizeInMB <= 0)
        {
            validationResult.AddError(nameof(SizeInMB), "文件大小必须大于0");
        }

        if (Description?.Length > 1000)
        {
            validationResult.AddError(nameof(Description), "文件描述不能超过1000个字符");
        }

        return validationResult;
    }
}