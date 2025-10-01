using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Security;

/// <summary>
/// 创建IP访问控制请求VO
/// </summary>
public class CreateIpAccessControlRequestVo : BaseRequestVo
{
    /// <summary>
    /// 控制类型 (0=白名单, 1=黑名单)
    /// </summary>
    [Required(ErrorMessage = "控制类型不能为空")]
    [Range(0, 1, ErrorMessage = "控制类型必须为0(白名单)或1(黑名单)")]
    public int ControlType { get; set; }

    /// <summary>
    /// 规则名称
    /// </summary>
    [Required(ErrorMessage = "规则名称不能为空")]
    [StringLength(100, ErrorMessage = "规则名称不能超过100个字符")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 规则描述
    /// </summary>
    [StringLength(500, ErrorMessage = "规则描述不能超过500个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// IP地址或CIDR范围列表
    /// </summary>
    [Required(ErrorMessage = "IP地址列表不能为空")]
    [MinLength(1, ErrorMessage = "至少需要一个IP地址")]
    public List<string> IpAddresses { get; set; } = new();

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 优先级
    /// </summary>
    [Range(1, 1000, ErrorMessage = "优先级范围为1-1000")]
    public int Priority { get; set; } = 100;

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

        // 验证IP地址格式
        foreach (var ip in IpAddresses)
        {
            if (string.IsNullOrWhiteSpace(ip))
            {
                return new ValidationResult("IP地址不能为空");
            }

            if (!IsValidIpOrCidr(ip))
            {
                return new ValidationResult($"无效的IP地址或CIDR格式: {ip}");
            }
        }

        // 验证过期时间
        if (ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow)
        {
            return new ValidationResult("过期时间必须晚于当前时间");
        }

        return null;
    }

    /// <summary>
    /// 验证IP地址或CIDR格式
    /// </summary>
    private static bool IsValidIpOrCidr(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // 检查是否为CIDR格式
        if (input.Contains('/'))
        {
            var parts = input.Split('/');
            if (parts.Length != 2)
                return false;

            if (!System.Net.IPAddress.TryParse(parts[0], out _))
                return false;

            if (!int.TryParse(parts[1], out int prefix))
                return false;

            // IPv4 CIDR前缀范围0-32，IPv6为0-128
            return prefix >= 0 && prefix <= 128;
        }

        // 检查是否为有效IP地址
        return System.Net.IPAddress.TryParse(input, out _);
    }
}