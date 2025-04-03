using System;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// OAuth提供商接口
    /// </summary>
    public interface IOAuthProvider
    {
        /// <summary>
        /// 获取授权URL
        /// </summary>
        /// <param name="redirectUrl">重定向URL</param>
        /// <param name="state">状态参数</param>
        /// <returns>授权URL</returns>
        Task<string> GetAuthorizationUrlAsync(string redirectUrl, string state = null);

        /// <summary>
        /// 获取访问令牌
        /// </summary>
        /// <param name="code">授权码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>令牌响应</returns>
        Task<OAuthTokenResponse> GetAccessTokenAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="accessToken">访问令牌</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户信息</returns>
        Task<OAuthUserInfo> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// OAuth令牌响应
    /// </summary>
    public class OAuthTokenResponse
    {
        /// <summary>
        /// 访问令牌
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        public string RefreshToken { get; set; }

        /// <summary>
        /// 令牌类型
        /// </summary>
        public string TokenType { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpiresAt => ExpiresIn > 0 ? DateTime.UtcNow.AddSeconds(ExpiresIn) : null;

        /// <summary>
        /// 范围
        /// </summary>
        public string Scope { get; set; }
    }
}