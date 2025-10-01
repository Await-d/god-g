using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Security;

/// <summary>
/// 创建频率限制规则请求VO
/// </summary>
public class CreateRateLimitRuleRequestVo : BaseRequestVo
{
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
    /// 路径模式（支持通配符）
    /// </summary>
    [Required(ErrorMessage = "路径模式不能为空")]
    [StringLength(200, ErrorMessage = "路径模式不能超过200个字符")]
    public string PathPattern { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法（可选，空表示所有方法）
    /// </summary>
    [StringLength(50, ErrorMessage = "HTTP方法不能超过50个字符")]
    public string? HttpMethod { get; set; }

    /// <summary>
    /// 最大请求数
    /// </summary>
    [Required(ErrorMessage = "最大请求数不能为空")]
    [Range(1, int.MaxValue, ErrorMessage = "最大请求数必须大于0")]
    public int MaxRequests { get; set; }

    /// <summary>
    /// 时间窗口（秒）
    /// </summary>
    [Required(ErrorMessage = "时间窗口不能为空")]
    [Range(1, 86400, ErrorMessage = "时间窗口范围为1-86400秒(24小时)")]
    public int TimeWindowSeconds { get; set; }

    /// <summary>
    /// 策略类型 (0=固定窗口, 1=滑动窗口, 2=令牌桶)
    /// </summary>
    [Range(0, 2, ErrorMessage = "策略类型必须为0(固定窗口)、1(滑动窗口)或2(令牌桶)")]
    public int PolicyType { get; set; } = 0;

    /// <summary>
    /// 限制作用域 (0=全局, 1=IP, 2=用户, 3=API令牌)
    /// </summary>
    [Range(0, 3, ErrorMessage = "限制作用域必须为0(全局)、1(IP)、2(用户)或3(API令牌)")]
    public int LimitScope { get; set; } = 1;

    /// <summary>
    /// 封禁时长（秒），超过限制后的封禁时间
    /// </summary>
    [Range(0, 86400, ErrorMessage = "封禁时长范围为0-86400秒(24小时)")]
    public int BlockDurationSeconds { get; set; } = 0;

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 优先级（数字越小优先级越高）
    /// </summary>
    [Range(1, 1000, ErrorMessage = "优先级范围为1-1000")]
    public int Priority { get; set; } = 100;

    /// <summary>
    /// 扩展验证逻辑
    /// </summary>
    public override ValidationResult? Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 验证路径模式格式
        if (!PathPattern.StartsWith('/'))
        {
            return new ValidationResult("路径模式必须以'/'开头");
        }

        // 验证HTTP方法
        if (!string.IsNullOrEmpty(HttpMethod))
        {
            var validMethods = new[] { "GET", "POST", "PUT", "DELETE", "PATCH", "HEAD", "OPTIONS" };
            if (!validMethods.Contains(HttpMethod.ToUpper()))
            {
                return new ValidationResult($"无效的HTTP方法: {HttpMethod}");
            }
        }

        return null;
    }
}