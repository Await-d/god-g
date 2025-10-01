// ******************************************************************
//       /\ /|       @file       MediaFileTag.cs
//       \ V/        @brief      Media File Tag Association Entity
//       | "")       @author     Claude, AI Assistant  
//       /  |
//      /  \\        @Modified   2025-09-28
//    *(__\_\        @Copyright  Copyright (c) , 2025-09-28 Claude
// ******************************************************************

using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 媒体文件标签关联实体（多对多关系）
/// </summary>
public class MediaFileTag : Entity, IAuditableEntity
{
    /// <summary>
    /// 保护构造函数（用于EF Core）
    /// </summary>
    protected MediaFileTag()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mediaFileId">媒体文件ID</param>
    /// <param name="tagId">标签ID</param>
    /// <param name="userId">操作用户ID</param>
    /// <param name="notes">备注信息</param>
    public MediaFileTag(Guid mediaFileId, Guid tagId, Guid userId, string? notes = null)
    {
        Id = Guid.NewGuid();
        MediaFileId = mediaFileId;
        TagId = tagId;
        UserId = userId;
        Notes = notes ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 媒体文件ID
    /// </summary>
    public Guid MediaFileId { get; private set; }

    /// <summary>
    /// 标签ID
    /// </summary>
    public Guid TagId { get; private set; }

    /// <summary>
    /// 操作用户ID（添加此标签的用户）
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 备注信息（可选）
    /// </summary>
    public string Notes { get; private set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 媒体文件导航属性
    /// </summary>
    public virtual MediaFile? MediaFile { get; private set; }

    /// <summary>
    /// 标签导航属性
    /// </summary>
    public virtual Tag? Tag { get; private set; }

    /// <summary>
    /// 更新备注信息
    /// </summary>
    /// <param name="notes">新的备注信息</param>
    public void UpdateNotes(string? notes)
    {
        Notes = notes ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证关联信息
    /// </summary>
    /// <returns>验证结果</returns>
    public ValidationResult Validate()
    {
        var result = new ValidationResult();

        if (MediaFileId == Guid.Empty)
        {
            result.AddError(nameof(MediaFileId), "媒体文件ID不能为空");
        }

        if (TagId == Guid.Empty)
        {
            result.AddError(nameof(TagId), "标签ID不能为空");
        }

        if (UserId == Guid.Empty)
        {
            result.AddError(nameof(UserId), "用户ID不能为空");
        }

        if (Notes.Length > 1000)
        {
            result.AddError(nameof(Notes), "备注信息长度不能超过1000个字符");
        }

        return result;
    }

    /// <summary>
    /// 转换为字符串
    /// </summary>
    /// <returns>关联信息描述</returns>
    public override string ToString()
    {
        return $"MediaFile:{MediaFileId} - Tag:{TagId}";
    }
}