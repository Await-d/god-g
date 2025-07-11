using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 媒体内容分类
/// </summary>
public class MediaCategory : Entity
{
    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 分类名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 分类描述
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// 父分类ID
    /// </summary>
    public Guid? ParentId { get; private set; }

    /// <summary>
    /// 父分类（导航属性）
    /// </summary>
    public MediaCategory Parent { get; private set; }

    /// <summary>
    /// 子分类列表（导航属性）
    /// </summary>
    public List<MediaCategory> Children { get; private set; }

    /// <summary>
    /// 文件列表（导航属性）
    /// </summary>
    public List<MediaFile> Files { get; private set; }

    /// <summary>
    /// 分类路径（完整路径，格式：/根分类/子分类/当前分类）
    /// </summary>
    public string Path { get; private set; }

    /// <summary>
    /// 层级深度（从0开始，表示第几级分类）
    /// </summary>
    public int Level { get; private set; }

    /// <summary>
    /// 是否可用
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 私有构造函数（供ORM使用）
    /// </summary>
    private MediaCategory()
    {
        Children = new List<MediaCategory>();
        Files = new List<MediaFile>();
    }

    /// <summary>
    /// 创建顶级分类
    /// </summary>
    /// <param name="name">分类名称</param>
    /// <param name="userId">创建人ID</param>
    /// <param name="description">分类描述</param>
    /// <param name="sortOrder">排序序号</param>
    public MediaCategory(string name, Guid userId, string description = "", int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("分类名称不能为空", nameof(name));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("创建人ID不能为空", nameof(userId));
        }

        Id = Guid.NewGuid();
        Name = name;
        Description = description ?? string.Empty;
        SortOrder = sortOrder;
        ParentId = null;
        Path = $"/{name}";
        Level = 0;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        UserId = userId;
        Children = new List<MediaCategory>();
        Files = new List<MediaFile>();
    }

    /// <summary>
    /// 创建子分类
    /// </summary>
    /// <param name="name">分类名称</param>
    /// <param name="parent">父分类</param>
    /// <param name="userId">创建人ID</param>
    /// <param name="description">分类描述</param>
    /// <param name="sortOrder">排序序号</param>
    public MediaCategory(string name, MediaCategory parent, Guid userId, string description = "", int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("分类名称不能为空", nameof(name));
        }

        if (parent == null)
        {
            throw new ArgumentNullException(nameof(parent), "父分类不能为空");
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("创建人ID不能为空", nameof(userId));
        }

        Id = Guid.NewGuid();
        Name = name;
        Description = description ?? string.Empty;
        SortOrder = sortOrder;
        ParentId = parent.Id;
        Parent = parent;
        Path = $"{parent.Path}/{name}";
        Level = parent.Level + 1;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        UserId = userId;
        Children = new List<MediaCategory>();
        Files = new List<MediaFile>();
    }

    /// <summary>
    /// 更新分类信息
    /// </summary>
    /// <param name="name">分类名称</param>
    /// <param name="description">分类描述</param>
    /// <param name="sortOrder">排序序号</param>
    public void Update(string name, string description = "", int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("分类名称不能为空", nameof(name));
        }

        Name = name;
        Description = description ?? string.Empty;
        SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;

        // 更新当前节点和所有子节点的路径
        UpdatePathRecursively();
    }

    /// <summary>
    /// 添加子分类
    /// </summary>
    /// <param name="name">分类名称</param>
    /// <param name="userId">创建人ID</param>
    /// <param name="description">分类描述</param>
    /// <param name="sortOrder">排序序号</param>
    /// <returns>创建的子分类</returns>
    public MediaCategory AddChild(string name, Guid userId, string description = "", int sortOrder = 0)
    {
        var child = new MediaCategory(name, this, userId, description, sortOrder);
        Children.Add(child);
        return child;
    }

    /// <summary>
    /// 移动到新的父分类下
    /// </summary>
    /// <param name="newParent">新的父分类</param>
    public void MoveTo(MediaCategory newParent)
    {
        if (newParent == null)
        {
            throw new ArgumentNullException(nameof(newParent), "父分类不能为空");
        }

        // 防止循环引用：新父节点不能是当前节点的子节点
        var parent = newParent;
        while (parent != null)
        {
            if (parent.Id == this.Id)
            {
                throw new InvalidOperationException("不能将分类移动到其子分类下");
            }
            parent = parent.Parent;
        }

        // 更新父分类
        ParentId = newParent.Id;
        Parent = newParent;
        Level = newParent.Level + 1;

        // 更新当前节点和所有子节点的路径
        UpdatePathRecursively();
    }

    /// <summary>
    /// 移动到根级别（成为顶级分类）
    /// </summary>
    public void MoveToRoot()
    {
        ParentId = null;
        Parent = null;
        Level = 0;
        Path = $"/{Name}";

        // 更新所有子节点的路径
        UpdateChildrenPaths();
    }

    /// <summary>
    /// 递归更新当前节点和所有子节点的路径
    /// </summary>
    private void UpdatePathRecursively()
    {
        // 更新当前节点的路径
        Path = Parent != null ? $"{Parent.Path}/{Name}" : $"/{Name}";

        // 更新所有子节点的路径
        UpdateChildrenPaths();
    }

    /// <summary>
    /// 更新所有子节点的路径
    /// </summary>
    private void UpdateChildrenPaths()
    {
        foreach (var child in Children)
        {
            child.Path = $"{Path}/{child.Name}";
            child.Level = Level + 1;
            child.UpdateChildrenPaths();
        }
    }

    /// <summary>
    /// 激活分类
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 添加文件到分类
    /// </summary>
    /// <param name="file">媒体文件</param>
    public void AddFile(MediaFile file)
    {
        if (file == null)
        {
            throw new ArgumentNullException(nameof(file), "文件不能为空");
        }

        if (!Files.Contains(file))
        {
            Files.Add(file);
            file.SetCategory(this); // 设置文件的分类
        }
    }

    /// <summary>
    /// 从分类中移除文件
    /// </summary>
    /// <param name="file">媒体文件</param>
    public void RemoveFile(MediaFile file)
    {
        if (file == null)
        {
            throw new ArgumentNullException(nameof(file), "文件不能为空");
        }

        if (Files.Contains(file))
        {
            Files.Remove(file);
            file.ClearCategory(); // 清除文件的分类
        }
    }

    /// <summary>
    /// 停用分类
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;

        // 同时停用关联的文件
        foreach (var file in Files)
        {
            file.Deactivate();
        }
    }
}