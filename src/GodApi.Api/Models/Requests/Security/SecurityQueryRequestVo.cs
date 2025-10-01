using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Security;

/// <summary>
/// 安全查询请求VO
/// </summary>
public class SecurityQueryRequestVo : BaseRequestVo
{
    /// <summary>
    /// 开始日期
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 结束日期
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 页码
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "页码必须大于0")]
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 页大小
    /// </summary>
    [Range(1, 100, ErrorMessage = "页大小范围为1-100")]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// 扩展验证逻辑
    /// </summary>
    public override ValidationResult? Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 验证日期范围
        if (StartDate.HasValue && EndDate.HasValue && StartDate.Value > EndDate.Value)
        {
            return new ValidationResult("开始日期不能晚于结束日期");
        }

        return null;
    }
}

/// <summary>
/// IP访问控制查询请求VO
/// </summary>
public class IpAccessControlQueryRequestVo : SecurityQueryRequestVo
{
    /// <summary>
    /// 控制类型筛选（可选）
    /// </summary>
    [Range(0, 1, ErrorMessage = "控制类型必须为0(白名单)或1(黑名单)")]
    public int? ControlType { get; set; }

    /// <summary>
    /// 是否启用筛选（可选）
    /// </summary>
    public bool? IsEnabled { get; set; }
}

/// <summary>
/// 频率限制规则查询请求VO
/// </summary>
public class RateLimitRuleQueryRequestVo : SecurityQueryRequestVo
{
    /// <summary>
    /// 是否启用筛选（可选）
    /// </summary>
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 路径模式筛选（可选）
    /// </summary>
    [StringLength(200, ErrorMessage = "路径模式不能超过200个字符")]
    public string? PathPattern { get; set; }
}

/// <summary>
/// 违规记录查询请求VO
/// </summary>
public class ViolationQueryRequestVo : SecurityQueryRequestVo
{
    /// <summary>
    /// IP地址筛选（可选）
    /// </summary>
    [StringLength(45, ErrorMessage = "IP地址长度不能超过45个字符")]
    public string? IpAddress { get; set; }

    /// <summary>
    /// 规则ID筛选（可选）
    /// </summary>
    public Guid? RuleId { get; set; }
}