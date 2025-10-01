// ******************************************************************
//       /\ /|       @file       Tag.cs
//       \ V/        @brief      Tag Entity for Media Files
//       | "")       @author     Claude, AI Assistant  
//       /  |
//      /  \\        @Modified   2025-09-28
//    *(__\_\        @Copyright  Copyright (c) , 2025-09-28 Claude
// ******************************************************************

using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 标签实体
/// </summary>
public class Tag : Entity, IAuditableEntity
{
    /// <summary>
    /// 保护构造函数（用于EF Core）
    /// </summary>
    protected Tag()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="name">标签名称</param>
    /// <param name="description">标签描述</param>
    /// <param name="color">标签颜色</param>
    /// <param name="userId">创建者ID</param>
    /// <param name="category">标签分类</param>
    /// <param name="isSystem">是否为系统标签</param>
    public Tag(string name, string description, string color, Guid userId, string? category = null, bool isSystem = false)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
        Color = color ?? "#1890ff"; // 默认蓝色
        UserId = userId;
        Category = category;
        IsSystem = isSystem;
        IsActive = true;
        UsageCount = 0;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 标签名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 标签描述
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// 标签颜色（十六进制）
    /// </summary>
    public string Color { get; private set; } = "#1890ff";

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 标签分类（可选）
    /// </summary>
    public string? Category { get; private set; }

    /// <summary>
    /// 是否为系统标签
    /// </summary>
    public bool IsSystem { get; private set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 使用次数
    /// </summary>
    public int UsageCount { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 媒体文件标签关联
    /// </summary>
    public virtual ICollection<MediaFileTag> MediaFileTags { get; private set; } = new List<MediaFileTag>();

    /// <summary>
    /// 更新标签信息
    /// </summary>
    /// <param name="name">标签名称</param>
    /// <param name="description">标签描述</param>
    /// <param name="color">标签颜色</param>
    /// <param name="category">标签分类</param>
    /// <param name="isActive">是否激活</param>
    public void UpdateInfo(string name, string description, string color, string? category = null, bool? isActive = null)
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("系统标签不能被修改");
        }

        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? string.Empty;
        Color = color ?? "#1890ff";
        Category = category;
        
        if (isActive.HasValue)
        {
            IsActive = isActive.Value;
        }

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 增加使用次数
    /// </summary>
    public void IncrementUsageCount()
    {
        UsageCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 减少使用次数
    /// </summary>
    public void DecrementUsageCount()
    {
        if (UsageCount > 0)
        {
            UsageCount--;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 重置使用次数
    /// </summary>
    public void ResetUsageCount()
    {
        UsageCount = 0;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 软删除标签（设为非激活状态）
    /// </summary>
    public void SoftDelete()
    {
        if (IsSystem)
        {
            throw new InvalidOperationException("系统标签不能被删除");
        }

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 激活标签
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证标签信息
    /// </summary>
    /// <returns>验证结果</returns>
    public ValidationResult Validate()
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(Name))
        {
            result.AddError(nameof(Name), "标签名称不能为空");
        }
        else if (Name.Length > 50)
        {
            result.AddError(nameof(Name), "标签名称长度不能超过50个字符");
        }

        if (Description.Length > 500)
        {
            result.AddError(nameof(Description), "标签描述长度不能超过500个字符");
        }

        if (!IsValidHexColor(Color))
        {
            result.AddError(nameof(Color), "颜色格式无效，请使用十六进制格式（如：#1890ff）");
        }

        if (!string.IsNullOrEmpty(Category) && Category.Length > 100)
        {
            result.AddError(nameof(Category), "标签分类长度不能超过100个字符");
        }

        return result;
    }

    /// <summary>
    /// 验证十六进制颜色格式
    /// </summary>
    /// <param name="color">颜色字符串</param>
    /// <returns>是否为有效格式</returns>
    private static bool IsValidHexColor(string color)
    {
        if (string.IsNullOrEmpty(color))
            return false;

        if (!color.StartsWith("#"))
            return false;

        if (color.Length != 7) // #RRGGBB
            return false;

        for (int i = 1; i < color.Length; i++)
        {
            char c = color[i];
            if (!((c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f')))
                return false;
        }

        return true;
    }

    /// <summary>
    /// 转换为字符串
    /// </summary>
    /// <returns>标签名称</returns>
    public override string ToString()
    {
        return Name;
    }
}