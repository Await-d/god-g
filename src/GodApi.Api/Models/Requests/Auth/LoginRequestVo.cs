using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth;

/// <summary>
/// 登录请求VO
/// </summary>
public class LoginRequestVo : BaseRequestVo
{
    /// <summary>
    /// 用户名或邮箱
    /// </summary>
    [Required(ErrorMessage = "用户名或邮箱不能为空")]
    [StringLength(100, ErrorMessage = "用户名或邮箱长度不能超过100个字符")]
    public string Username { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "密码长度必须在6-50个字符之间")]
    public string Password { get; set; }

    /// <summary>
    /// 记住登录状态
    /// </summary>
    public bool RememberMe { get; set; } = false;

    /// <summary>
    /// 验证码（如果启用了验证码）
    /// </summary>
    public string CaptchaCode { get; set; }

    /// <summary>
    /// 验证码ID（如果启用了验证码）
    /// </summary>
    public string CaptchaId { get; set; }

    /// <summary>
    /// 扩展验证逻辑
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        // 先调用基类验证
        var baseResult = base.Validate();
        if (baseResult != null)
        {
            return baseResult;
        }

        // 自定义验证逻辑
        // 例如：验证码仅在启用时验证
        // 此处仅为演示，实际验证逻辑可能更复杂

        return null; // 验证通过
    }
}