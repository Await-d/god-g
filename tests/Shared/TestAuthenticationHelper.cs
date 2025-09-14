using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace GodApi.Tests.Shared;

/// <summary>
/// 测试认证帮助类
/// 用于生成测试用的JWT令牌和设置认证头
/// </summary>
public static class TestAuthenticationHelper
{
    private const string TestSecretKey = "TestSecretKeyForJwtTokenGenerationThatIsAtLeast256BitsLong";
    private const string TestIssuer = "GodApiTestIssuer";
    private const string TestAudience = "GodApiTestAudience";

    /// <summary>
    /// 生成测试JWT令牌
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    /// <param name="roles">用户角色</param>
    /// <param name="expireMinutes">过期时间（分钟）</param>
    /// <returns>JWT令牌字符串</returns>
    public static string GenerateTestJwtToken(
        Guid userId, 
        string username = "testuser", 
        string[]? roles = null, 
        int expireMinutes = 60)
    {
        roles ??= new[] { "User" };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestSecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new("userId", userId.ToString()),
            new(ClaimTypes.Name, username),
            new(JwtRegisteredClaimNames.Sub, username),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        // 添加角色声明
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: TestIssuer,
            audience: TestAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// 生成管理员JWT令牌
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    /// <returns>管理员JWT令牌</returns>
    public static string GenerateAdminJwtToken(Guid userId, string username = "admin")
    {
        return GenerateTestJwtToken(userId, username, new[] { "Admin", "User" });
    }

    /// <summary>
    /// 生成VIP用户JWT令牌
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    /// <returns>VIP用户JWT令牌</returns>
    public static string GenerateVipUserJwtToken(Guid userId, string username = "vipuser")
    {
        return GenerateTestJwtToken(userId, username, new[] { "User", "VipUser" });
    }

    /// <summary>
    /// 为HttpClient设置认证头
    /// </summary>
    /// <param name="httpClient">HTTP客户端</param>
    /// <param name="jwtToken">JWT令牌</param>
    public static void SetAuthenticationHeader(HttpClient httpClient, string jwtToken)
    {
        httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken);
    }

    /// <summary>
    /// 为HttpClient设置管理员认证
    /// </summary>
    /// <param name="httpClient">HTTP客户端</param>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    public static void SetAdminAuthentication(HttpClient httpClient, Guid userId, string username = "admin")
    {
        var token = GenerateAdminJwtToken(userId, username);
        SetAuthenticationHeader(httpClient, token);
    }

    /// <summary>
    /// 为HttpClient设置VIP用户认证
    /// </summary>
    /// <param name="httpClient">HTTP客户端</param>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    public static void SetVipUserAuthentication(HttpClient httpClient, Guid userId, string username = "vipuser")
    {
        var token = GenerateVipUserJwtToken(userId, username);
        SetAuthenticationHeader(httpClient, token);
    }

    /// <summary>
    /// 为HttpClient设置普通用户认证
    /// </summary>
    /// <param name="httpClient">HTTP客户端</param>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    public static void SetUserAuthentication(HttpClient httpClient, Guid userId, string username = "user")
    {
        var token = GenerateTestJwtToken(userId, username);
        SetAuthenticationHeader(httpClient, token);
    }

    /// <summary>
    /// 清除HttpClient的认证头
    /// </summary>
    /// <param name="httpClient">HTTP客户端</param>
    public static void ClearAuthentication(HttpClient httpClient)
    {
        httpClient.DefaultRequestHeaders.Authorization = null;
    }

    /// <summary>
    /// 验证JWT令牌的有效性
    /// </summary>
    /// <param name="token">JWT令牌</param>
    /// <returns>是否有效</returns>
    public static bool ValidateTestToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestSecretKey));

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidIssuer = TestIssuer,
                ValidateAudience = true,
                ValidAudience = TestAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
            return validatedToken != null;
        }
        catch
        {
            return false;
        }
    }
}