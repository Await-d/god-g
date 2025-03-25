using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth;

/// <summary>
/// 验证令牌请求
/// </summary>
public class ValidateTokenRequestVo
{
    /// <summary>
    /// JWT令牌
    /// </summary>
    [Required(ErrorMessage = "令牌不能为空")]
    public string Token { get; set; }
} 