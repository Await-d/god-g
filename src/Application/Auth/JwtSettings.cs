namespace GodApi.Application.Auth;

/// <summary>
/// JWT设置
/// </summary>
public class JwtSettings
{
    /// <summary>
    /// 密钥
    /// </summary>
    public string Secret { get; set; }
    
    /// <summary>
    /// 颁发者
    /// </summary>
    public string Issuer { get; set; }
    
    /// <summary>
    /// 受众
    /// </summary>
    public string Audience { get; set; }
    
    /// <summary>
    /// 过期分钟数
    /// </summary>
    public int ExpiryMinutes { get; set; }
} 