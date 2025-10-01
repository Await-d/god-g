using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.FreeRoute;

/// <summary>
/// 更新免费路由配额请求模型
/// </summary>
public class UpdateFreeRouteQuotaRequestVo : BaseRequestVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// 每日限制
    /// </summary>
    [Range(1, 1000000, ErrorMessage = "每日限制必须在1-1000000之间")]
    public int DailyLimit { get; set; }

    /// <summary>
    /// 每周限制
    /// </summary>
    [Range(1, 10000000, ErrorMessage = "每周限制必须在1-10000000之间")]
    public int WeeklyLimit { get; set; }

    /// <summary>
    /// 每月限制
    /// </summary>
    [Range(1, 50000000, ErrorMessage = "每月限制必须在1-50000000之间")]
    public int MonthlyLimit { get; set; }

    /// <summary>
    /// 每IP每日限制
    /// </summary>
    [Range(1, 10000, ErrorMessage = "每IP每日限制必须在1-10000之间")]
    public int IpDailyLimit { get; set; }

    /// <summary>
    /// 是否需要认证
    /// </summary>
    public bool RequireAuth { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 自定义验证
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null) return baseResult;

        // 验证限制层级关系
        if (DailyLimit > WeeklyLimit)
        {
            return new ValidationResult("每日限制不能大于每周限制");
        }

        if (WeeklyLimit > MonthlyLimit)
        {
            return new ValidationResult("每周限制不能大于每月限制");
        }

        if (IpDailyLimit > DailyLimit)
        {
            return new ValidationResult("每IP每日限制不能大于总的每日限制");
        }

        return null;
    }
}