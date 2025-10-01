using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Security;

/// <summary>
/// 更新IP访问控制请求VO
/// </summary>
public class UpdateIpAccessControlRequestVo : BaseRequestVo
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
    /// 是否启用
    /// </summary>
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 优先级
    /// </summary>
    [Range(1, 1000, ErrorMessage = "优先级范围为1-1000")]
    public int? Priority { get; set; }

    /// <summary>
    /// 过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 扩展验证逻辑
    /// </summary>
    public override ValidationResult? Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 验证过期时间
        if (ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow)
        {
            return new ValidationResult("过期时间必须晚于当前时间");
        }

        return null;
    }
}