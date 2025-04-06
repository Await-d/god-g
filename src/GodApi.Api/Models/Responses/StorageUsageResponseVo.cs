namespace GodApi.Api.Models.Responses;

/// <summary>
/// 存储使用情况响应模型
/// </summary>
public class StorageUsageResponseVo
{
    /// <summary>
    /// 已使用空间（MB）
    /// </summary>
    public long UsedMB { get; set; }
    
    /// <summary>
    /// 总空间配额（MB）
    /// </summary>
    public long TotalMB { get; set; }
    
    /// <summary>
    /// 使用百分比
    /// </summary>
    public double UsagePercentage => TotalMB > 0 ? Math.Round((double)UsedMB / TotalMB * 100, 2) : 0;
} 