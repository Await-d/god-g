using GodApi.Domain.Models.Access;
using GodApi.Domain.Services.Access;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Auth.Dtos;
using GodApi.Application.Auth;
using Microsoft.Extensions.Caching.Memory;
using GodApi.Domain.Repositories;
using GodApi.Domain.Models.Technical.Exceptions;

namespace Application.Auth
{
    /// <summary>
    /// 认证应用服务实现
    /// </summary>
    public class AuthApplicationService : IAuthApplicationService
    {
        private readonly IAuthService _authService;
        private readonly IOAuthService _oauthService;
        private readonly JwtSettings _jwtSettings;
        private readonly IMemoryCache _memoryCache;
        private const int MAX_LOGIN_ATTEMPTS = 5;
        private const int LOGIN_LOCKOUT_MINUTES = 30;
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="authService">认证服务</param>
        /// <param name="oauthService">OAuth服务</param>
        /// <param name="jwtSettings">JWT设置</param>
        /// <param name="memoryCache">内存缓存</param>
        /// <param name="userRepository">用户仓库</param>
        /// <param name="roleRepository">角色仓库</param>
        /// <param name="unitOfWork">工作单元</param>
        public AuthApplicationService(
            IAuthService authService,
            IOAuthService oauthService,
            IOptions<JwtSettings> jwtSettings,
            IMemoryCache memoryCache,
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork)
        {
            _authService = authService;
            _oauthService = oauthService;
            _jwtSettings = jwtSettings.Value;
            _memoryCache = memoryCache;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <param name="rememberMe">记住登录状态</param>
        /// <param name="captchaCode">验证码（不再使用）</param>
        /// <param name="captchaId">验证码ID（不再使用）</param>
        /// <param name="ipAddress">客户端IP地址</param>
        /// <returns>登录结果</returns>
        public async Task<LoginResultDto> LoginAsync(string username, string password, bool rememberMe, string captchaCode, string captchaId, string ipAddress = null)
        {
            // 不再验证验证码，忽略captchaCode和captchaId参数

            // 检查IP地址的登录失败次数，如果超过限制则拒绝登录
            if (!string.IsNullOrEmpty(ipAddress))
            {
                CheckIpLockout(ipAddress);
            }

            var user = await _authService.ValidateCredentialsAsync(username, password);
            if (user == null)
            {
                // 记录登录失败次数
                if (!string.IsNullOrEmpty(ipAddress))
                {
                    RecordFailedLoginAttempt(ipAddress);
                }

                throw new InvalidOperationException("用户名或密码错误");
            }

            // 登录成功，清除失败计数
            if (!string.IsNullOrEmpty(ipAddress))
            {
                ResetFailedLoginAttempts(ipAddress);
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
                Avatar = user.AvatarUrl != null && !user.AvatarUrl.StartsWith("http")
                    ? $"http://localhost:5101{user.AvatarUrl}" // 为相对路径添加域名
                    : user.AvatarUrl,                          // 如果已经是完整URL或为空则直接使用
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt,
                Roles = user.Roles?.Select(r => r.Name).ToList() ?? new List<string>()
            };
        }

        /// <summary>
        /// 检查IP是否被锁定
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        private void CheckIpLockout(string ipAddress)
        {
            string cacheKey = $"login_lockout_{ipAddress}";
            if (_memoryCache.TryGetValue(cacheKey, out DateTime lockoutEnd))
            {
                if (lockoutEnd > DateTime.Now)
                {
                    TimeSpan remaining = lockoutEnd - DateTime.Now;
                    throw new InvalidOperationException($"由于多次登录失败，此IP已被临时锁定。请在{Math.Ceiling(remaining.TotalMinutes)}分钟后重试。");
                }
            }
        }

        /// <summary>
        /// 记录登录失败次数
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        private void RecordFailedLoginAttempt(string ipAddress)
        {
            string attemptsKey = $"login_attempts_{ipAddress}";

            if (!_memoryCache.TryGetValue(attemptsKey, out int attempts))
            {
                attempts = 0;
            }

            attempts++;

            // 设置失败次数，过期时间为1小时
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            _memoryCache.Set(attemptsKey, attempts, cacheEntryOptions);

            // 如果失败次数达到上限，锁定IP
            if (attempts >= MAX_LOGIN_ATTEMPTS)
            {
                string lockoutKey = $"login_lockout_{ipAddress}";
                var lockoutEnd = DateTime.Now.AddMinutes(LOGIN_LOCKOUT_MINUTES);

                _memoryCache.Set(lockoutKey, lockoutEnd, new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(LOGIN_LOCKOUT_MINUTES)));

                // 重置计数器
                _memoryCache.Remove(attemptsKey);
            }
        }

        /// <summary>
        /// 重置登录失败次数
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        private void ResetFailedLoginAttempts(string ipAddress)
        {
            string attemptsKey = $"login_attempts_{ipAddress}";
            _memoryCache.Remove(attemptsKey);
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="email">邮箱</param>
        /// <param name="password">密码</param>
        /// <param name="ipAddress">客户端IP地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户ID</returns>
        public async Task<string> RegisterAsync(string username, string email, string password, string ipAddress = null, CancellationToken cancellationToken = default)
        {
            // 检查IP地址的注册次数，如果超过限制则拒绝注册
            if (!string.IsNullOrEmpty(ipAddress))
            {
                CheckIpRegistrationLimit(ipAddress);

                // 记录注册尝试
                RecordRegistrationAttempt(ipAddress);
            }

            var user = await _authService.CreateUserAsync(username, email, password, null, cancellationToken);
            return user.Id.ToString();
        }

        /// <summary>
        /// 检查IP是否因多次注册而被锁定
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        private void CheckIpRegistrationLimit(string ipAddress)
        {
            string cacheKey = $"register_lockout_{ipAddress}";
            if (_memoryCache.TryGetValue(cacheKey, out DateTime lockoutEnd))
            {
                if (lockoutEnd > DateTime.Now)
                {
                    TimeSpan remaining = lockoutEnd - DateTime.Now;
                    throw new InvalidOperationException($"由于短时间内多次注册，此IP已被临时锁定。请在{Math.Ceiling(remaining.TotalMinutes)}分钟后重试。");
                }
            }
        }

        /// <summary>
        /// 记录注册尝试次数
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        private void RecordRegistrationAttempt(string ipAddress)
        {
            string attemptsKey = $"register_attempts_{ipAddress}";

            if (!_memoryCache.TryGetValue(attemptsKey, out int attempts))
            {
                attempts = 0;
            }

            attempts++;

            // 设置注册尝试次数，过期时间为4小时
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(4));

            _memoryCache.Set(attemptsKey, attempts, cacheEntryOptions);

            // 如果注册次数达到上限（3次），锁定IP
            // 注册限制可以设置得比登录更严格
            if (attempts >= 3)
            {
                string lockoutKey = $"register_lockout_{ipAddress}";
                var lockoutEnd = DateTime.Now.AddHours(12);  // 锁定12小时

                _memoryCache.Set(lockoutKey, lockoutEnd, new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromHours(12)));

                // 重置计数器
                _memoryCache.Remove(attemptsKey);

                throw new InvalidOperationException("您已经多次注册，请稍后再试。");
            }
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

        /// <summary>
        /// 验证邮箱
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="token">验证令牌</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>验证结果</returns>
        public async Task<bool> VerifyEmailAsync(string userId, string token, CancellationToken cancellationToken = default)
        {
            // 实际应用中应该验证令牌的有效性
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                throw new ArgumentException("用户ID和验证令牌不能为空");
            }

            try
            {
                var user = await _authService.GetUserByIdAsync(Guid.Parse(userId), cancellationToken);
                if (user == null)
                {
                    return false;
                }

                // 验证邮箱
                // 实际应用中应该验证令牌的有效性
                user.VerifyEmail();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 重新发送验证邮件
        /// </summary>
        /// <param name="email">邮箱地址</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>发送结果</returns>
        public async Task<bool> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("邮箱不能为空", nameof(email));
            }

            var user = await _authService.GetUserByUsernameAsync(email, cancellationToken);
            if (user == null)
            {
                return false;
            }

            // 发送验证邮件
            // 实际应用中需要生成令牌并发送邮件

            return true;
        }

        /// <summary>
        /// 忘记密码
        /// </summary>
        /// <param name="email">邮箱</param>
        /// <param name="captchaCode">验证码</param>
        /// <param name="captchaId">验证码ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>发送结果</returns>
        public async Task<bool> ForgotPasswordAsync(string email, string captchaCode, string captchaId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("邮箱不能为空", nameof(email));
            }

            // 验证验证码 - 忘记密码必须提供验证码
            if (string.IsNullOrEmpty(captchaCode) || string.IsNullOrEmpty(captchaId))
            {
                throw new ArgumentException("验证码不能为空");
            }

            // TODO: 实际应用中需要验证验证码的正确性
            // 这里可以添加验证码验证的实际逻辑

            var user = await _authService.GetUserByUsernameAsync(email, cancellationToken);
            if (user == null)
            {
                // 不要泄露用户存在与否的信息
                return true;
            }

            // 发送重置密码邮件
            // 实际应用中需要生成令牌并发送邮件

            return true;
        }

        /// <summary>
        /// 重置密码
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="token">重置令牌</param>
        /// <param name="newPassword">新密码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>重置结果</returns>
        public async Task<bool> ResetPasswordAsync(string userId, string token, string newPassword, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(newPassword))
            {
                throw new ArgumentException("用户ID、重置令牌和新密码不能为空");
            }

            try
            {
                var user = await _authService.GetUserByIdAsync(Guid.Parse(userId), cancellationToken);
                if (user == null)
                {
                    return false;
                }

                // 验证重置令牌
                // 实际应用中需要验证令牌的有效性

                // 更新密码
                var passwordHash = _authService.HashPassword(newPassword);
                user.UpdatePassword(passwordHash);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="oldPassword">旧密码</param>
        /// <param name="newPassword">新密码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>修改结果</returns>
        public async Task<bool> ChangePasswordAsync(string userId, string oldPassword, string newPassword, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                throw new ArgumentException("用户ID、旧密码和新密码不能为空");
            }

            try
            {
                var user = await _authService.GetUserByIdAsync(Guid.Parse(userId), cancellationToken);
                if (user == null)
                {
                    return false;
                }

                // 验证旧密码
                if (!_authService.VerifyPassword(oldPassword, user.PasswordHash))
                {
                    return false;
                }

                // 更新密码
                var passwordHash = _authService.HashPassword(newPassword);
                user.UpdatePassword(passwordHash);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 获取第三方登录URL
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="redirectUrl">重定向URL</param>
        /// <param name="state">状态参数</param>
        /// <returns>授权URL</returns>
        public async Task<string> GetOAuthUrlAsync(string provider, string redirectUrl, string state = null)
        {
            try
            {
                return await _oauthService.GetAuthorizationUrlAsync(provider, redirectUrl, state);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"获取第三方登录URL失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 第三方登录回调处理
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="code">授权码</param>
        /// <param name="state">状态参数</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>登录结果</returns>
        public async Task<LoginResultDto> OAuthCallbackAsync(string provider, string code, string state, CancellationToken cancellationToken = default)
        {
            try
            {
                // 处理OAuth回调
                var userInfo = await _oauthService.ProcessCallbackAsync(provider, code, cancellationToken);

                // 查找或创建用户
                var user = await _oauthService.FindOrCreateUserAsync(userInfo, cancellationToken);

                // 生成JWT令牌
                var accessToken = GenerateJwtToken(user);
                var refreshToken = GenerateRefreshToken();

                // 设置过期时间
                var expiresAt = DateTimeOffset.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes).ToUnixTimeSeconds();

                // 记录登录
                user.RecordLogin();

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
            catch (Exception ex)
            {
                throw new InvalidOperationException($"处理第三方登录回调失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 绑定第三方账号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">第三方提供商</param>
        /// <param name="code">授权码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定结果</returns>
        public async Task<bool> BindOAuthAccountAsync(string userId, string provider, string code, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(provider) || string.IsNullOrEmpty(code))
            {
                throw new ArgumentException("用户ID、提供商和授权码不能为空");
            }

            try
            {
                var userGuid = Guid.Parse(userId);

                // 处理OAuth回调
                var userInfo = await _oauthService.ProcessCallbackAsync(provider, code, cancellationToken);

                // 绑定账号
                return await _oauthService.BindUserAccountAsync(userGuid, userInfo, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"绑定第三方账号失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 解绑第三方账号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">第三方提供商</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>解绑结果</returns>
        public async Task<bool> UnbindOAuthAccountAsync(string userId, string provider, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(provider))
            {
                throw new ArgumentException("用户ID和提供商不能为空");
            }

            try
            {
                var userGuid = Guid.Parse(userId);

                // 解绑账号
                return await _oauthService.UnbindUserAccountAsync(userGuid, provider, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"解绑第三方账号失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取已绑定的第三方账号列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>第三方账号列表</returns>
        public async Task<List<OAuthAccountDto>> GetOAuthAccountsAsync(string userId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentException("用户ID不能为空", nameof(userId));
            }

            try
            {
                var userGuid = Guid.Parse(userId);

                // 获取绑定的账号列表
                var accounts = await _oauthService.GetUserOAuthAccountsAsync(userGuid, cancellationToken);

                // 转换为DTO
                return accounts.Select(a => new Dtos.OAuthAccountDto
                {
                    Provider = a.Provider,
                    ProviderId = a.ProviderId,
                    DisplayName = a.DisplayName,
                    AvatarUrl = a.AvatarUrl,
                    BindTime = a.CreatedAt
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"获取第三方账号列表失败: {ex.Message}", ex);
            }
        }

        /// <inheritdoc/>
        public async Task<UserProfileDto> GetUserProfileAsync(string userId, CancellationToken cancellationToken = default)
        {
            var userGuid = Guid.Parse(userId);
            var user = await _userRepository.GetByIdAsync(userGuid, cancellationToken);
            if (user == null)
            {
                throw EntityNotFoundException.For<User>(userId);
            }

            // 获取用户角色名称列表 - 确保角色正确加载
            var roles = new List<string>();

            // 显式检查角色集合是否为空
            if (user.Roles != null && user.Roles.Any())
            {
                roles = user.Roles.Select(r => r.Name).ToList();
            }

            // 如果没有从关系中获取到角色，从角色仓储中获取
            if (roles.Count == 0)
            {
                try
                {
                    // 通过角色仓储获取用户角色
                    var userRoles = await _roleRepository.GetUserRolesAsync(userGuid, cancellationToken);
                    if (userRoles != null && userRoles.Any())
                    {
                        roles = userRoles.Select(r => r.Name).ToList();
                    }
                    else
                    {
                        // 仍然没有角色，添加默认角色
                        roles.Add("user");
                        Console.WriteLine($"用户 {userId} 没有分配角色，使用默认角色 'user'");
                    }
                }
                catch (Exception ex)
                {
                    // 记录异常但不中断流程
                    Console.WriteLine($"获取用户角色时发生错误: {ex.Message}");
                    // 确保至少有一个默认角色
                    roles.Add("user");
                }
            }

            return new UserProfileDto
            {
                Id = user.Id.ToString(),
                Username = user.Username,
                Email = user.Email,
                Avatar = user.AvatarUrl != null && !user.AvatarUrl.StartsWith("http")
                    ? $"http://localhost:5101{user.AvatarUrl}" // 为相对路径添加域名
                    : user.AvatarUrl, // 如果已经是完整URL或为空则直接使用
                Roles = roles,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                IsEmailVerified = user.IsEmailVerified
            };
        }

        /// <inheritdoc/>
        public async Task<UserProfileDto> UpdateUserProfileAsync(string userId, string username, string email, string avatar = null, CancellationToken cancellationToken = default)
        {
            var userGuid = Guid.Parse(userId);
            var user = await _userRepository.GetByIdAsync(userGuid, cancellationToken);
            if (user == null)
            {
                throw EntityNotFoundException.For<User>(userId);
            }

            // 使用新的Update方法支持部分更新，包括头像
            user.Update(username, email, avatar);

            // 保存更改
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 获取更新后的用户信息
            return await GetUserProfileAsync(userId, cancellationToken);
        }
    }
}