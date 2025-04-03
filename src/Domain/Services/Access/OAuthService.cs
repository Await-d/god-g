using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// OAuth认证服务实现
    /// </summary>
    public class OAuthService : IOAuthService
    {
        private readonly ILogger<OAuthService> _logger;
        private readonly IUserRepository _userRepository;
        private readonly IUserOAuthRepository _userOAuthRepository;
        private readonly IAuthService _authService;
        private readonly OAuthSettings _oauthSettings;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger">日志</param>
        /// <param name="userRepository">用户仓储</param>
        /// <param name="userOAuthRepository">用户OAuth仓储</param>
        /// <param name="authService">认证服务</param>
        /// <param name="oauthSettings">OAuth配置</param>
        public OAuthService(
            ILogger<OAuthService> logger,
            IUserRepository userRepository,
            IUserOAuthRepository userOAuthRepository,
            IAuthService authService,
            IOptions<OAuthSettings> oauthSettings)
        {
            _logger = logger;
            _userRepository = userRepository;
            _userOAuthRepository = userOAuthRepository;
            _authService = authService;
            _oauthSettings = oauthSettings.Value;
        }

        /// <summary>
        /// 获取第三方登录URL
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="redirectUrl">重定向URL</param>
        /// <param name="state">状态参数</param>
        /// <returns>登录URL</returns>
        public Task<string> GetAuthorizationUrlAsync(string provider, string redirectUrl, string state = null)
        {
            var oauthProvider = GetOAuthProvider(provider);
            return oauthProvider.GetAuthorizationUrlAsync(redirectUrl, state);
        }

        /// <summary>
        /// 处理第三方登录回调
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="code">授权码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>第三方用户信息</returns>
        public async Task<OAuthUserInfo> ProcessCallbackAsync(string provider, string code, CancellationToken cancellationToken = default)
        {
            var oauthProvider = GetOAuthProvider(provider);

            try
            {
                // 获取OAuth访问令牌
                var tokenResponse = await oauthProvider.GetAccessTokenAsync(code, cancellationToken);

                // 获取用户信息
                var userInfo = await oauthProvider.GetUserInfoAsync(tokenResponse.AccessToken, cancellationToken);

                // 填充基本信息
                userInfo.Provider = provider;
                userInfo.AccessToken = tokenResponse.AccessToken;
                userInfo.RefreshToken = tokenResponse.RefreshToken;
                userInfo.TokenExpiresAt = tokenResponse.ExpiresAt;

                return userInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理OAuth回调失败: {Provider}, {Message}", provider, ex.Message);
                throw new InvalidOperationException($"处理{provider}登录回调失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 查找或创建第三方登录用户
        /// </summary>
        /// <param name="providerInfo">第三方用户信息</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户信息</returns>
        public async Task<User> FindOrCreateUserAsync(OAuthUserInfo providerInfo, CancellationToken cancellationToken = default)
        {
            // 检查是否已经存在第三方账号绑定
            var existingOAuth = await _userOAuthRepository.FindByProviderInfoAsync(
                providerInfo.Provider,
                providerInfo.ProviderId,
                cancellationToken);

            if (existingOAuth != null)
            {
                // 获取关联的用户
                var existingUser = await _userRepository.GetByIdAsync(existingOAuth.UserId, cancellationToken);
                if (existingUser != null)
                {
                    // 更新OAuth信息
                    existingOAuth.Update(
                        providerInfo.Name,
                        providerInfo.Email,
                        providerInfo.AvatarUrl,
                        providerInfo.AccessToken,
                        providerInfo.RefreshToken,
                        providerInfo.TokenExpiresAt,
                        providerInfo.RawData);

                    await _userOAuthRepository.UpdateAsync(existingOAuth.Id, existingOAuth, cancellationToken);
                    return existingUser;
                }
            }

            // 尝试通过邮箱查找用户
            User user = null;
            if (!string.IsNullOrEmpty(providerInfo.Email))
            {
                user = await _userRepository.GetByEmailAsync(providerInfo.Email, cancellationToken);
            }

            // 如果用户不存在，创建新用户
            if (user == null)
            {
                // 生成用户名
                string username = GenerateUniqueUsername(providerInfo);

                // 生成随机密码
                string password = Guid.NewGuid().ToString("N").Substring(0, 12) + "Aa1!";

                // 创建用户
                user = await _authService.CreateUserAsync(username, providerInfo.Email, password, null, cancellationToken);
            }

            // 创建OAuth绑定
            var userOAuth = new UserOAuth(
                user.Id,
                providerInfo.Provider,
                providerInfo.ProviderId,
                providerInfo.Name,
                providerInfo.Email,
                providerInfo.AvatarUrl,
                providerInfo.AccessToken,
                providerInfo.RefreshToken,
                providerInfo.TokenExpiresAt,
                providerInfo.RawData);

            await _userOAuthRepository.AddAsync(userOAuth, cancellationToken);

            return user;
        }

        /// <summary>
        /// 绑定第三方账号到现有用户
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="providerInfo">第三方用户信息</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定结果</returns>
        public async Task<bool> BindUserAccountAsync(Guid userId, OAuthUserInfo providerInfo, CancellationToken cancellationToken = default)
        {
            // 检查用户是否存在
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                throw new InvalidOperationException($"用户不存在: {userId}");
            }

            // 检查第三方账号是否已被绑定
            var existingOAuth = await _userOAuthRepository.FindByProviderInfoAsync(
                providerInfo.Provider,
                providerInfo.ProviderId,
                cancellationToken);

            if (existingOAuth != null)
            {
                if (existingOAuth.UserId == userId)
                {
                    // 更新现有绑定
                    existingOAuth.Update(
                        providerInfo.Name,
                        providerInfo.Email,
                        providerInfo.AvatarUrl,
                        providerInfo.AccessToken,
                        providerInfo.RefreshToken,
                        providerInfo.TokenExpiresAt,
                        providerInfo.RawData);

                    await _userOAuthRepository.UpdateAsync(existingOAuth.Id, existingOAuth, cancellationToken);
                    return true;
                }
                else
                {
                    // 该第三方账号已被其他用户绑定
                    throw new InvalidOperationException($"该{providerInfo.Provider}账号已被其他用户绑定");
                }
            }

            // 检查用户是否已绑定同类型的第三方账号
            var existingUserOAuth = await _userOAuthRepository.FindByUserIdAndProviderAsync(
                userId,
                providerInfo.Provider,
                cancellationToken);

            if (existingUserOAuth != null)
            {
                // 更新现有绑定
                existingUserOAuth.Update(
                    providerInfo.Name,
                    providerInfo.Email,
                    providerInfo.AvatarUrl,
                    providerInfo.AccessToken,
                    providerInfo.RefreshToken,
                    providerInfo.TokenExpiresAt,
                    providerInfo.RawData);

                await _userOAuthRepository.UpdateAsync(existingUserOAuth.Id, existingUserOAuth, cancellationToken);
                return true;
            }

            // 创建新的绑定
            var userOAuth = new UserOAuth(
                userId,
                providerInfo.Provider,
                providerInfo.ProviderId,
                providerInfo.Name,
                providerInfo.Email,
                providerInfo.AvatarUrl,
                providerInfo.AccessToken,
                providerInfo.RefreshToken,
                providerInfo.TokenExpiresAt,
                providerInfo.RawData);

            await _userOAuthRepository.AddAsync(userOAuth, cancellationToken);
            return true;
        }

        /// <summary>
        /// 解绑第三方账号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">第三方提供商</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>解绑结果</returns>
        public async Task<bool> UnbindUserAccountAsync(Guid userId, string provider, CancellationToken cancellationToken = default)
        {
            // 检查用户是否存在
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                throw new InvalidOperationException($"用户不存在: {userId}");
            }

            // 查找绑定记录
            var oauth = await _userOAuthRepository.FindByUserIdAndProviderAsync(
                userId,
                provider,
                cancellationToken);

            if (oauth == null)
            {
                return false; // 未绑定
            }

            // 删除绑定
            await _userOAuthRepository.DeleteAsync(oauth.Id, cancellationToken);
            return true;
        }

        /// <summary>
        /// 获取用户绑定的第三方账号列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>第三方账号列表</returns>
        public async Task<List<UserOAuth>> GetUserOAuthAccountsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            // 检查用户是否存在
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                throw new InvalidOperationException($"用户不存在: {userId}");
            }

            // 获取用户所有绑定的第三方账号
            return await _userOAuthRepository.GetByUserIdAsync(userId, cancellationToken);
        }

        /// <summary>
        /// 生成唯一用户名
        /// </summary>
        /// <param name="providerInfo">第三方用户信息</param>
        /// <returns>用户名</returns>
        private string GenerateUniqueUsername(OAuthUserInfo providerInfo)
        {
            // 首先尝试使用第三方账号的用户名
            string baseUsername = string.IsNullOrEmpty(providerInfo.Name)
                ? $"{providerInfo.Provider}User"
                : providerInfo.Name;

            // 规范化用户名，只保留字母、数字和下划线
            baseUsername = System.Text.RegularExpressions.Regex.Replace(
                baseUsername,
                @"[^\w]",
                "_");

            // 确保长度适合
            if (baseUsername.Length > 20)
            {
                baseUsername = baseUsername.Substring(0, 20);
            }
            else if (baseUsername.Length < 3)
            {
                baseUsername = baseUsername.PadRight(3, '_');
            }

            // 添加提供商前缀
            return $"{providerInfo.Provider}_{baseUsername}_{DateTime.UtcNow.Ticks % 10000}";
        }

        /// <summary>
        /// 获取OAuth提供商实现
        /// </summary>
        /// <param name="provider">提供商名称</param>
        /// <returns>OAuth提供商接口</returns>
        private IOAuthProvider GetOAuthProvider(string provider)
        {
            provider = provider.ToLower();

            switch (provider)
            {
                case "github":
                    return new GitHubOAuthProvider(_oauthSettings.GitHub);
                case "google":
                    return new GoogleOAuthProvider(_oauthSettings.Google);
                case "wechat":
                    return new WeChatOAuthProvider(_oauthSettings.WeChat);
                case "qq":
                    return new QQOAuthProvider(_oauthSettings.QQ);
                case "gitee":
                    return new GiteeOAuthProvider(_oauthSettings.Gitee);
                default:
                    throw new NotSupportedException($"不支持的OAuth提供商: {provider}");
            }
        }
    }
}
