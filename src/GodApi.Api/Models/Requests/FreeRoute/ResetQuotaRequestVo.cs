using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Services.Content;

namespace GodApi.Api.Models.Requests.FreeRoute;

/// <summary>
/// 重置配额请求模型
/// </summary>
public class ResetQuotaRequestVo : BaseRequestVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// 重置类型
    /// </summary>
    [Required(ErrorMessage = "重置类型不能为空")]
    public QuotaResetType ResetType { get; set; }

    /// <summary>
    /// 重置原因（可选）
    /// </summary>
    [StringLength(500, ErrorMessage = "重置原因长度不能超过500个字符")]
    public string? Reason { get; set; }
}