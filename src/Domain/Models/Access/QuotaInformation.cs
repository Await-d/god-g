using System;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// 配额信息模型
/// </summary>
public class QuotaInformation
{
    /// <summary>
    /// 自定义路由配额
    /// </summary>
    public int CustomRouteQuota { get; set; }
    
    /// <summary>
    /// 已使用的自定义路由数量
    /// </summary>
    public int CustomRouteUsed { get; set; }
    
    /// <summary>
    /// 媒体存储配额（MB）
    /// </summary>
    public long MediaStorageQuota { get; set; }
    
    /// <summary>
    /// 已使用的媒体存储空间（MB）
    /// </summary>
    public long MediaStorageUsed { get; set; }
    
    /// <summary>
    /// 自定义路由使用百分比
    /// </summary>
    public double CustomRouteUsagePercentage => 
        CustomRouteQuota > 0 ? Math.Round((double)CustomRouteUsed / CustomRouteQuota * 100, 2) : 0;
    
    /// <summary>
    /// 媒体存储使用百分比
    /// </summary>
    public double MediaStorageUsagePercentage => 
        MediaStorageQuota > 0 ? Math.Round((double)MediaStorageUsed / MediaStorageQuota * 100, 2) : 0;
    
    /// <summary>
    /// 剩余自定义路由数量
    /// </summary>
    public int RemainingCustomRoutes => Math.Max(0, CustomRouteQuota - CustomRouteUsed);
    
    /// <summary>
    /// 剩余媒体存储空间（MB）
    /// </summary>
    public long RemainingMediaStorage => Math.Max(0, MediaStorageQuota - MediaStorageUsed);
} 