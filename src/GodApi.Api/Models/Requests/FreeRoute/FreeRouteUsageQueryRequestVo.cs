using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.FreeRoute;

/// <summary>
/// 免费路由使用情况查询请求模型
/// </summary>
public class FreeRouteUsageQueryRequestVo : BaseRequestVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    [Required(ErrorMessage = "开始时间不能为空")]
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    [Required(ErrorMessage = "结束时间不能为空")]
    public DateTime EndTime { get; set; }

    /// <summary>
    /// IP地址过滤（可选）
    /// </summary>
    [StringLength(45, ErrorMessage = "IP地址长度不能超过45个字符")]
    public string? IpAddress { get; set; }

    /// <summary>
    /// 页号
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "页号必须大于0")]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// 每页大小
    /// </summary>
    [Range(1, 1000, ErrorMessage = "每页大小必须在1-1000之间")]
    public int PageSize { get; set; } = 100;

    /// <summary>
    /// 自定义验证
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null) return baseResult;

        // 验证时间范围
        if (EndTime <= StartTime)
        {
            return new ValidationResult("结束时间必须大于开始时间");
        }

        // 验证查询时间跨度不能超过6个月
        var maxTimeSpan = TimeSpan.FromDays(180);
        if (EndTime - StartTime > maxTimeSpan)
        {
            return new ValidationResult("查询时间跨度不能超过6个月");
        }

        // 验证时间不能是未来时间
        if (StartTime > DateTime.UtcNow || EndTime > DateTime.UtcNow)
        {
            return new ValidationResult("查询时间不能是未来时间");
        }

        return null;
    }
}