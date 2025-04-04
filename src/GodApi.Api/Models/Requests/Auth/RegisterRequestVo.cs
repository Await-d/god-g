using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth;

/// <summary>
/// 注册请求VO
/// </summary>
public class RegisterRequestVo : BaseRequestVo
{
    /// <summary>
    /// 用户名
    /// </summary>
    [Required(ErrorMessage = "用户名不能为空")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "用户名长度必须在3-50个字符之间")]
    [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "用户名只能包含字母、数字、下划线和连字符")]
    public string Username { get; set; }

    /// <summary>
    /// 电子邮箱
    /// </summary>
    [Required(ErrorMessage = "邮箱不能为空")]
    [EmailAddress(ErrorMessage = "邮箱格式不正确")]
    [StringLength(100, ErrorMessage = "邮箱长度不能超过100个字符")]
    public string Email { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "密码长度必须在6-50个字符之间")]
    // [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$", ErrorMessage = "密码必须包含大小写字母和数字")]
    public string Password { get; set; }

    /// <summary>
    /// 确认密码
    /// </summary>
    [Required(ErrorMessage = "确认密码不能为空")]
    [Compare("Password", ErrorMessage = "两次输入的密码不一致")]
    public string ConfirmPassword { get; set; }

    /// <summary>
    /// 验证码
    /// </summary>
    public string? CaptchaCode { get; set; }

    /// <summary>
    /// 验证码ID
    /// </summary>
    public string? CaptchaId { get; set; }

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

        // 注册不再需要验证码
        // 移除了之前的验证码验证逻辑

        return null; // 验证通过
    }
}