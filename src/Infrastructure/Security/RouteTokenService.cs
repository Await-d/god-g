// ******************************************************************
//       /\ /|       @file       RouteTokenService.cs
//       \ V/        @brief      Route Token Validation Service Implementation
//       | "")       @author     Claude, AI Assistant  
//       /  |
//      /  \\        @Modified   2025-09-28
//    *(__\_\        @Copyright  Copyright (c) , 2025-09-28 Claude
// ******************************************************************

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Services.Cache;
using GodApi.Domain.Services.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace GodApi.Infrastructure.Security;

/// <summary>
/// 路由令牌验证服务实现
/// </summary>
public class RouteTokenService : IRouteTokenService
{
    private readonly ILogger<RouteTokenService> _logger;
    private readonly ICacheService _cacheService;
    private readonly IConfiguration _configuration;
    private readonly TokenValidationParameters _tokenValidationParameters;
    private readonly SigningCredentials _signingCredentials;

    // 缓存键前缀
    private const string BlacklistCachePrefix = "route_token_blacklist:";
    private const string TokenCachePrefix = "route_token_cache:";
    
    // 默认配置
    private const int DefaultTokenExpirySeconds = 3600; // 1小时
    private const int BlacklistCacheExpiryHours = 24; // 黑名单缓存24小时

    public RouteTokenService(
        ILogger<RouteTokenService> logger,
        ICacheService cacheService,
        IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

        // 初始化JWT配置
        var jwtSettings = InitializeJwtSettings();
        _signingCredentials = CreateSigningCredentials(jwtSettings.SecretKey);
        _tokenValidationParameters = CreateTokenValidationParameters(jwtSettings);
    }

    /// <summary>
    /// 验证访问令牌
    /// </summary>
    public async Task<TokenValidationResult> ValidateTokenAsync(string token, Guid routeId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            _logger.LogWarning("令牌验证失败：令牌为空");
            return TokenValidationResult.Failure("令牌不能为空");
        }

        try
        {
            // 解析JWT令牌
            var tokenHandler = new JwtSecurityTokenHandler();
            
            if (!tokenHandler.CanReadToken(token))
            {
                _logger.LogWarning("令牌验证失败：令牌格式无效");
                return TokenValidationResult.Failure("令牌格式无效");
            }

            // 验证令牌签名和有效性
            ClaimsPrincipal claimsPrincipal;
            SecurityToken validatedToken;
            
            try
            {
                claimsPrincipal = tokenHandler.ValidateToken(token, _tokenValidationParameters, out validatedToken);
            }
            catch (SecurityTokenExpiredException)
            {
                _logger.LogWarning("令牌验证失败：令牌已过期");
                return TokenValidationResult.Failure("令牌已过期");
            }
            catch (SecurityTokenInvalidSignatureException)
            {
                _logger.LogWarning("令牌验证失败：令牌签名无效");
                return TokenValidationResult.Failure("令牌签名无效");
            }
            catch (SecurityTokenException ex)
            {
                _logger.LogWarning("令牌验证失败：{Message}", ex.Message);
                return TokenValidationResult.Failure($"令牌验证失败: {ex.Message}");
            }

            var jwtToken = validatedToken as JwtSecurityToken;
            if (jwtToken == null)
            {
                _logger.LogWarning("令牌验证失败：无法解析JWT令牌");
                return TokenValidationResult.Failure("无法解析JWT令牌");
            }

            // 获取令牌信息
            var tokenId = jwtToken.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti)?.Value;
            if (string.IsNullOrEmpty(tokenId))
            {
                _logger.LogWarning("令牌验证失败：令牌ID缺失");
                return TokenValidationResult.Failure("令牌ID缺失");
            }

            // 检查黑名单
            var isBlacklisted = await IsTokenBlacklistedAsync(tokenId, cancellationToken);
            if (isBlacklisted)
            {
                _logger.LogWarning("令牌验证失败：令牌在黑名单中 {TokenId}", tokenId);
                return TokenValidationResult.Failure("令牌已被撤销");
            }

            // 验证路由ID匹配
            var tokenRouteId = jwtToken.Claims.FirstOrDefault(x => x.Type == "route_id")?.Value;
            if (!string.IsNullOrEmpty(tokenRouteId) && Guid.TryParse(tokenRouteId, out var parsedRouteId))
            {
                if (parsedRouteId != routeId)
                {
                    _logger.LogWarning("令牌验证失败：路由ID不匹配 期望:{ExpectedRouteId} 实际:{ActualRouteId}", 
                        routeId, parsedRouteId);
                    return TokenValidationResult.Failure("令牌与指定路由不匹配");
                }
            }

            // 提取用户信息
            var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? userId = null;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            // 提取权限信息
            var permissions = claimsPrincipal.FindAll("permission").Select(c => c.Value).ToList();

            // 提取时间信息
            var issuedAt = DateTimeOffset.FromUnixTimeSeconds(jwtToken.IssuedAt).DateTime;
            var expiresAt = jwtToken.ValidTo;

            _logger.LogInformation("令牌验证成功 {TokenId} 用户:{UserId} 路由:{RouteId}", 
                tokenId, userId, routeId);

            return TokenValidationResult.Success(
                tokenId: tokenId,
                userId: userId,
                routeId: routeId,
                permissions: permissions,
                expiresAt: expiresAt,
                issuedAt: issuedAt
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "令牌验证过程中发生未知错误");
            return TokenValidationResult.Failure("令牌验证过程中发生错误");
        }
    }

    /// <summary>
    /// 生成访问令牌
    /// </summary>
    public async Task<string> GenerateTokenAsync(Guid routeId, Guid? userId = null, int expiresIn = DefaultTokenExpirySeconds, 
        IEnumerable<string>? permissions = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var tokenId = Guid.NewGuid().ToString();
            var issuedAt = DateTime.UtcNow;
            var expiresAt = issuedAt.AddSeconds(expiresIn);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, tokenId),
                new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(issuedAt).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                new("route_id", routeId.ToString()),
                new("token_type", "route_access")
            };

            // 添加用户ID（如果提供）
            if (userId.HasValue)
            {
                claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));
            }

            // 添加权限（如果提供）
            if (permissions != null)
            {
                foreach (var permission in permissions.Where(p => !string.IsNullOrWhiteSpace(p)))
                {
                    claims.Add(new Claim("permission", permission));
                }
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiresAt,
                SigningCredentials = _signingCredentials,
                Issuer = _configuration["Jwt:Issuer"] ?? "GodApi",
                Audience = _configuration["Jwt:Audience"] ?? "GodApi-RouteAccess"
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);

            // 缓存令牌信息以便快速查找
            var tokenInfo = new
            {
                TokenId = tokenId,
                RouteId = routeId,
                UserId = userId,
                Permissions = permissions?.ToList() ?? new List<string>(),
                IssuedAt = issuedAt,
                ExpiresAt = expiresAt
            };

            var cacheKey = $"{TokenCachePrefix}{tokenId}";
            var cacheExpiry = TimeSpan.FromSeconds(expiresIn + 300); // 缓存时间比令牌过期时间多5分钟
            await _cacheService.SetAsync(cacheKey, tokenInfo, cacheExpiry, cancellationToken);

            _logger.LogInformation("成功生成访问令牌 {TokenId} 路由:{RouteId} 用户:{UserId} 过期时间:{ExpiresAt}", 
                tokenId, routeId, userId, expiresAt);

            return token;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成访问令牌时发生错误 路由:{RouteId} 用户:{UserId}", routeId, userId);
            throw new InvalidOperationException("生成访问令牌失败", ex);
        }
    }

    /// <summary>
    /// 撤销令牌（加入黑名单）
    /// </summary>
    public async Task<bool> RevokeTokenAsync(string token, string reason = "User request", CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            _logger.LogWarning("撤销令牌失败：令牌为空");
            return false;
        }

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            
            if (!tokenHandler.CanReadToken(token))
            {
                _logger.LogWarning("撤销令牌失败：令牌格式无效");
                return false;
            }

            var jwtToken = tokenHandler.ReadJwtToken(token);
            var tokenId = jwtToken.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti)?.Value;

            if (string.IsNullOrEmpty(tokenId))
            {
                _logger.LogWarning("撤销令牌失败：无法获取令牌ID");
                return false;
            }

            // 将令牌ID加入黑名单
            var blacklistKey = $"{BlacklistCachePrefix}{tokenId}";
            var blacklistInfo = new
            {
                TokenId = tokenId,
                RevokedAt = DateTime.UtcNow,
                Reason = reason,
                ExpiresAt = jwtToken.ValidTo
            };

            // 黑名单缓存时间应该覆盖令牌的整个生命周期
            var cacheExpiry = jwtToken.ValidTo > DateTime.UtcNow 
                ? jwtToken.ValidTo.Subtract(DateTime.UtcNow).Add(TimeSpan.FromHours(1))
                : TimeSpan.FromHours(BlacklistCacheExpiryHours);

            await _cacheService.SetAsync(blacklistKey, blacklistInfo, cacheExpiry, cancellationToken);

            // 同时从令牌缓存中移除
            var tokenCacheKey = $"{TokenCachePrefix}{tokenId}";
            await _cacheService.RemoveAsync(tokenCacheKey, cancellationToken);

            _logger.LogInformation("成功撤销令牌 {TokenId} 原因:{Reason}", tokenId, reason);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "撤销令牌时发生错误 原因:{Reason}", reason);
            return false;
        }
    }

    /// <summary>
    /// 检查令牌是否在黑名单中
    /// </summary>
    public async Task<bool> IsTokenBlacklistedAsync(string tokenId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tokenId))
        {
            return false;
        }

        try
        {
            var blacklistKey = $"{BlacklistCachePrefix}{tokenId}";
            var blacklistInfo = await _cacheService.GetAsync<object>(blacklistKey, cancellationToken);
            return blacklistInfo != null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查令牌黑名单时发生错误 {TokenId}", tokenId);
            // 在出错时为了安全起见，假设令牌在黑名单中
            return true;
        }
    }

    /// <summary>
    /// 清理过期的黑名单令牌
    /// </summary>
    public async Task<int> CleanupExpiredBlacklistAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // 这里的实现取决于具体的缓存服务
            // 大多数现代缓存系统会自动清理过期的键
            // 这个方法主要用于手动清理或统计
            _logger.LogInformation("黑名单清理完成，过期项将由缓存系统自动清理");
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期黑名单时发生错误");
            return 0;
        }
    }

    #region 私有方法

    /// <summary>
    /// 初始化JWT设置
    /// </summary>
    private JwtSettings InitializeJwtSettings()
    {
        var secretKey = _configuration["Jwt:RouteTokenSecret"] ?? _configuration["Jwt:Secret"];
        if (string.IsNullOrEmpty(secretKey))
        {
            // 生成一个默认的密钥（仅用于开发环境）
            _logger.LogWarning("未配置JWT密钥，使用默认密钥（请在生产环境中配置）");
            secretKey = "GodApi-RouteToken-Default-Secret-Key-Please-Change-In-Production-Environment";
        }

        if (secretKey.Length < 32)
        {
            _logger.LogWarning("JWT密钥长度过短，建议使用至少32个字符的密钥");
        }

        return new JwtSettings
        {
            SecretKey = secretKey,
            Issuer = _configuration["Jwt:Issuer"] ?? "GodApi",
            Audience = _configuration["Jwt:Audience"] ?? "GodApi-RouteAccess",
            ExpiryMinutes = int.TryParse(_configuration["Jwt:ExpiryMinutes"], out var expiry) ? expiry : 60
        };
    }

    /// <summary>
    /// 创建签名凭据
    /// </summary>
    private static SigningCredentials CreateSigningCredentials(string secretKey)
    {
        var key = Encoding.UTF8.GetBytes(secretKey);
        var securityKey = new SymmetricSecurityKey(key);
        return new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
    }

    /// <summary>
    /// 创建令牌验证参数
    /// </summary>
    private static TokenValidationParameters CreateTokenValidationParameters(JwtSettings settings)
    {
        var key = Encoding.UTF8.GetBytes(settings.SecretKey);
        
        return new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = settings.Issuer,
            ValidateAudience = true,
            ValidAudience = settings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(5), // 允许5分钟的时钟偏差
            RequireExpirationTime = true,
            RequireSignedTokens = true
        };
    }

    #endregion

    #region 内部类

    /// <summary>
    /// JWT配置设置
    /// </summary>
    private class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpiryMinutes { get; set; } = 60;
    }

    #endregion
}