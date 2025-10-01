using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.FreeRoute;

/// <summary>
/// 配置免费路由请求模型
/// </summary>
public class ConfigureFreeRouteRequestVo : BaseRequestVo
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
    public int DailyLimit { get; set; } = 1000;

    /// <summary>
    /// 每周限制
    /// </summary>
    [Range(1, 10000000, ErrorMessage = "每周限制必须在1-10000000之间")]
    public int WeeklyLimit { get; set; } = 5000;

    /// <summary>
    /// 每月限制
    /// </summary>
    [Range(1, 50000000, ErrorMessage = "每月限制必须在1-50000000之间")]
    public int MonthlyLimit { get; set; } = 20000;

    /// <summary>
    /// 每IP每日限制
    /// </summary>
    [Range(1, 10000, ErrorMessage = "每IP每日限制必须在1-10000之间")]
    public int IpDailyLimit { get; set; } = 100;

    /// <summary>
    /// 是否需要认证
    /// </summary>
    public bool RequireAuth { get; set; } = false;

    /// <summary>
    /// 自定义验证
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null) return baseResult;

        // 验证限制层级关系：日限制 <= 周限制 <= 月限制
        if (DailyLimit > WeeklyLimit)
        {
            return new ValidationResult("每日限制不能大于每周限制");
        }

        if (WeeklyLimit > MonthlyLimit)
        {
            return new ValidationResult("每周限制不能大于每月限制");
        }

        // 验证IP限制合理性
        if (IpDailyLimit > DailyLimit)
        {
            return new ValidationResult("每IP每日限制不能大于总的每日限制");
        }

        return null;
    }
}