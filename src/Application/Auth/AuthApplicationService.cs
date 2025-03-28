using GodApi.Domain.Models.Access;
using GodApi.Domain.Services.Access;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Auth.Dtos;
using GodApi.Application.Auth;

namespace Application.Auth
{
    /// <summary>
    /// 认证应用服务实现
    /// </summary>
    public class AuthApplicationService : IAuthApplicationService
    {
        private readonly IAuthService _authService;
        private readonly JwtSettings _jwtSettings;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="authService">认证服务</param>
        /// <param name="jwtSettings">JWT设置</param>
        public AuthApplicationService(
            IAuthService authService,
            IOptions<JwtSettings> jwtSettings)
        {
            _authService = authService;
            _jwtSettings = jwtSettings.Value;
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <param name="rememberMe">记住登录状态</param>
        /// <param name="captchaCode">验证码</param>
        /// <param name="captchaId">验证码ID</param>
        /// <returns>登录结果</returns>
        public async Task<LoginResultDto> LoginAsync(string username, string password, bool rememberMe, string captchaCode, string captchaId)
        {
            // 验证验证码
            // 这里简化处理，实际应用中需要验证验证码正确性

            var user = await _authService.ValidateCredentialsAsync(username, password);
            if (user == null)
            {
                throw new InvalidOperationException("用户名或密码错误");
            }

            // 生成令牌
            var accessToken = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            // 计算过期时间
            var expiryMinutes = rememberMe ? _jwtSettings.ExpiryMinutes * 10 : _jwtSettings.ExpiryMinutes;
            var expiresAt = DateTimeOffset.UtcNow.AddMinutes(expiryMinutes).ToUnixTimeSeconds();

            // 存储刷新令牌
            // 实际应用中应该将刷新令牌存储到数据库

            return new LoginResultDto
            {
                UserId = user.Id,
                Username = user.Username,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                Roles = user.Roles?.Select(r => r.Name).ToList() ?? new List<string>()
            };
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="email">邮箱</param>
        /// <param name="password">密码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户ID</returns>
        public async Task<string> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default)
        {
            var user = await _authService.CreateUserAsync(username, email, password, null, cancellationToken);
            return user.Id.ToString();
        }

        /// <summary>
        /// 验证令牌
        /// </summary>
        /// <param name="token">JWT令牌</param>
        /// <returns>是否有效</returns>
        public bool ValidateToken(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = _jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out _);

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 用户注销
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>任务</returns>
        public Task LogoutAsync(string userId)
        {
            // 实际应用中应该将用户的刷新令牌标记为无效
            return Task.CompletedTask;
        }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        /// <param name="refreshToken">刷新令牌</param>
        /// <returns>新的访问令牌</returns>
        public async Task<TokenDto> RefreshTokenAsync(string refreshToken)
        {
            // 验证刷新令牌
            // 实际应用中应该从数据库验证刷新令牌的有效性

            // 这里简化处理，假设刷新令牌有效，并且找到了对应的用户
            // 实际应用中需要查询数据库找到对应用户
            var userId = Guid.Parse("00000000-0000-0000-0000-000000000001"); // 示例ID
            var user = await _authService.GetUserByIdAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException("无效的刷新令牌");
            }

            // 生成新的访问令牌和刷新令牌
            var accessToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            // 更新刷新令牌
            // 实际应用中应该更新数据库中的刷新令牌

            return new TokenDto
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes).ToUnixTimeSeconds(),
                TokenType = "Bearer"
            };
        }

        /// <summary>
        /// 生成验证码
        /// </summary>
        /// <returns>验证码信息</returns>
        public CaptchaDto GenerateCaptcha()
        {
            // 实际应用中应该生成随机验证码和图片
            // 这里简化处理，返回一个模拟的验证码

            return new CaptchaDto
            {
                CaptchaId = Guid.NewGuid().ToString(),
                CaptchaImage = "模拟的Base64验证码图片",
                ExpiresIn = 300 // 5分钟过期
            };
        }

        /// <summary>
        /// 生成JWT令牌
        /// </summary>
        /// <param name="user">用户</param>
        /// <returns>JWT令牌</returns>
        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            // 添加角色声明
            if (user.Roles != null)
            {
                foreach (var role in user.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.Name));

                    // 添加权限声明
                    if (role.Permissions != null)
                    {
                        foreach (var permission in role.Permissions)
                        {
                            claims.Add(new Claim("permission", permission.Name));
                        }
                    }
                }
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// 生成刷新令牌
        /// </summary>
        /// <returns>刷新令牌</returns>
        private string GenerateRefreshToken()
        {
            // 生成一个随机的刷新令牌
            return Guid.NewGuid().ToString();
        }
    }
}