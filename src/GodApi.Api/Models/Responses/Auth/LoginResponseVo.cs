namespace GodApi.Api.Models.Responses;

/// <summary>
/// 登录响应
/// </summary>
public class LoginResponseVo
{
    /// <summary>
    /// JWT令牌
    /// </summary>
    public string Token { get; set; }
    
    /// <summary>
    /// 用户名
    /// </summary>
    public string Username { get; set; }
} 