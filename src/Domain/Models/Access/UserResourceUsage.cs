using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 用户资源使用情况
/// </summary>
public class UserResourceUsage : ValidationEntity
{
    /// <summary>
    /// 唯一标识符
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; private set; }
    
    /// <summary>
    /// 已使用的自定义路由数量
    /// </summary>
    public int CustomRouteUsed { get; private set; }
    
    /// <summary>
    /// 已使用的媒体存储空间（MB）
    /// </summary>
    public long MediaStorageUsed { get; private set; }
    
    /// <summary>
    /// 上次检查时间
    /// </summary>
    public DateTime LastChecked { get; private set; }
    
    /// <summary>
    /// 上次警告时间
    /// </summary>
    public DateTime? LastWarningDate { get; private set; }
    
    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime UpdatedAt { get; private set; }
    
    /// <summary>
    /// 用于EF Core的私有构造函数
    /// </summary>
    private UserResourceUsage() { }
    
    /// <summary>
    /// 创建新的用户资源使用情况记录
    /// </summary>
    /// <param name="userId">用户ID</param>
    public UserResourceUsage(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        }
        
        Id = Guid.NewGuid();
        UserId = userId;
        CustomRouteUsed = 0;
        MediaStorageUsed = 0;
        LastChecked = DateTime.UtcNow;
        LastWarningDate = null;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 增加自定义路由使用量
    /// </summary>
    /// <param name="count">增加的数量</param>
    public void IncreaseCustomRouteUsage(int count)
    {
        if (count < 0)
        {
            throw new ArgumentException("增加的数量不能为负数", nameof(count));
        }
        
        CustomRouteUsed += count;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 减少自定义路由使用量
    /// </summary>
    /// <param name="count">减少的数量</param>
    public void DecreaseCustomRouteUsage(int count)
    {
        if (count < 0)
        {
            throw new ArgumentException("减少的数量不能为负数", nameof(count));
        }
        
        CustomRouteUsed = Math.Max(0, CustomRouteUsed - count);
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 设置自定义路由使用量
    /// </summary>
    /// <param name="count">新的使用量</param>
    public void SetCustomRouteUsage(int count)
    {
        if (count < 0)
        {
            throw new ArgumentException("使用量不能为负数", nameof(count));
        }
        
        CustomRouteUsed = count;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 增加媒体存储使用量
    /// </summary>
    /// <param name="sizeInMB">增加的大小（MB）</param>
    public void IncreaseMediaStorageUsage(long sizeInMB)
    {
        if (sizeInMB < 0)
        {
            throw new ArgumentException("增加的大小不能为负数", nameof(sizeInMB));
        }
        
        MediaStorageUsed += sizeInMB;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 减少媒体存储使用量
    /// </summary>
    /// <param name="sizeInMB">减少的大小（MB）</param>
    public void DecreaseMediaStorageUsage(long sizeInMB)
    {
        if (sizeInMB < 0)
        {
            throw new ArgumentException("减少的大小不能为负数", nameof(sizeInMB));
        }
        
        MediaStorageUsed = Math.Max(0, MediaStorageUsed - sizeInMB);
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 设置媒体存储使用量
    /// </summary>
    /// <param name="sizeInMB">新的使用量（MB）</param>
    public void SetMediaStorageUsage(long sizeInMB)
    {
        if (sizeInMB < 0)
        {
            throw new ArgumentException("使用量不能为负数", nameof(sizeInMB));
        }
        
        MediaStorageUsed = sizeInMB;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 更新最后检查时间
    /// </summary>
    public void UpdateLastChecked()
    {
        LastChecked = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 更新最后警告时间
    /// </summary>
    public void UpdateLastWarningDate()
    {
        LastWarningDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 重置使用量
    /// </summary>
    public void Reset()
    {
        CustomRouteUsed = 0;
        MediaStorageUsed = 0;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();
        
        if (UserId == Guid.Empty)
        {
            result.AddError(nameof(UserId), "用户ID不能为空");
        }
        
        if (CustomRouteUsed < 0)
        {
            result.AddError(nameof(CustomRouteUsed), "已使用的自定义路由数量不能为负数");
        }
        
        if (MediaStorageUsed < 0)
        {
            result.AddError(nameof(MediaStorageUsed), "已使用的媒体存储空间不能为负数");
        }
        
        return result;
    }
} 