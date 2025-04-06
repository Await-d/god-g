using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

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
    public MediaFile(Guid userId, string fileName, string filePath, string fileType, long sizeInMB, string description = "")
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
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 更新文件信息
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="filePath">文件路径</param>
    /// <param name="fileType">文件类型</param>
    /// <param name="sizeInMB">文件大小（MB）</param>
    /// <param name="description">文件描述</param>
    public void Update(string fileName, string filePath, string fileType, long sizeInMB, string description = "")
    {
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
        
        FileName = fileName;
        FilePath = filePath;
        FileType = fileType;
        SizeInMB = sizeInMB;
        Description = description ?? "";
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
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();
        
        if (Id == Guid.Empty)
        {
            result.AddError(nameof(Id), "ID不能为空");
        }
        
        if (UserId == Guid.Empty)
        {
            result.AddError(nameof(UserId), "用户ID不能为空");
        }
        
        if (string.IsNullOrWhiteSpace(FileName))
        {
            result.AddError(nameof(FileName), "文件名不能为空");
        }
        else if (FileName.Length > 200)
        {
            result.AddError(nameof(FileName), "文件名不能超过200个字符");
        }
        
        if (string.IsNullOrWhiteSpace(FilePath))
        {
            result.AddError(nameof(FilePath), "文件路径不能为空");
        }
        else if (FilePath.Length > 500)
        {
            result.AddError(nameof(FilePath), "文件路径不能超过500个字符");
        }
        
        if (string.IsNullOrWhiteSpace(FileType))
        {
            result.AddError(nameof(FileType), "文件类型不能为空");
        }
        else if (FileType.Length > 50)
        {
            result.AddError(nameof(FileType), "文件类型不能超过50个字符");
        }
        
        if (SizeInMB <= 0)
        {
            result.AddError(nameof(SizeInMB), "文件大小必须大于0");
        }
        
        if (Description != null && Description.Length > 500)
        {
            result.AddError(nameof(Description), "文件描述不能超过500个字符");
        }
        
        return result;
    }

    public void UpdateInfo(string requestFileName, string? requestDescription, bool? requestIsActive)
    {
        FileName = requestFileName;
        Description = requestDescription;
        IsActive = requestIsActive ?? IsActive;
    }
} 