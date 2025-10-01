using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Security;

/// <summary>
/// 更新频率限制规则请求VO
/// </summary>
public class UpdateRateLimitRuleRequestVo : BaseRequestVo
{
    /// <summary>
    /// 规则名称
    /// </summary>
    [StringLength(100, ErrorMessage = "规则名称不能超过100个字符")]
    public string? Name { get; set; }

    /// <summary>
    /// 规则描述
    /// </summary>
    [StringLength(500, ErrorMessage = "规则描述不能超过500个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// 最大请求数
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "最大请求数必须大于0")]
    public int? MaxRequests { get; set; }

    /// <summary>
    /// 时间窗口（秒）
    /// </summary>
    [Range(1, 86400, ErrorMessage = "时间窗口范围为1-86400秒(24小时)")]
    public int? TimeWindowSeconds { get; set; }

    /// <summary>
    /// 封禁时长（秒）
    /// </summary>
    [Range(0, 86400, ErrorMessage = "封禁时长范围为0-86400秒(24小时)")]
    public int? BlockDurationSeconds { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 优先级
    /// </summary>
    [Range(1, 1000, ErrorMessage = "优先级范围为1-1000")]
    public int? Priority { get; set; }
}