using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth;

/// <summary>
/// 登录请求
/// </summary>
public class LoginRequestVo
{
    /// <summary>
    /// 用户名
    /// </summary>
    [Required(ErrorMessage = "用户名不能为空")]
    public string Username { get; set; }
    
    /// <summary>
    /// 密码
    /// </summary>
    [Required(ErrorMessage = "密码不能为空")]
    public string Password { get; set; }
} 