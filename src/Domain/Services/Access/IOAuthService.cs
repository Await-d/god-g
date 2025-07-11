using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// 第三方认证服务接口
    /// </summary>
    public interface IOAuthService : IDomainService
    {
        /// <summary>
        /// 获取第三方登录URL
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="redirectUrl">重定向URL</param>
        /// <param name="state">状态参数</param>
        /// <returns>登录URL</returns>
        Task<string> GetAuthorizationUrlAsync(string provider, string redirectUrl, string state = null);

        /// <summary>
        /// 处理第三方登录回调
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="code">授权码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>第三方用户信息</returns>
        Task<OAuthUserInfo> ProcessCallbackAsync(string provider, string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// 查找或创建第三方登录用户
        /// </summary>
        /// <param name="providerInfo">第三方用户信息</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户信息</returns>
        Task<User> FindOrCreateUserAsync(OAuthUserInfo providerInfo, CancellationToken cancellationToken = default);

        /// <summary>
        /// 绑定第三方账号到现有用户
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="providerInfo">第三方用户信息</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定结果</returns>
        Task<bool> BindUserAccountAsync(Guid userId, OAuthUserInfo providerInfo, CancellationToken cancellationToken = default);

        /// <summary>
        /// 解绑第三方账号
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">第三方提供商</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>解绑结果</returns>
        Task<bool> UnbindUserAccountAsync(Guid userId, string provider, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取用户绑定的第三方账号列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>第三方账号列表</returns>
        Task<List<UserOAuth>> GetUserOAuthAccountsAsync(Guid userId, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// 第三方用户信息
    /// </summary>
    public class OAuthUserInfo
    {
        /// <summary>
        /// 提供商
        /// </summary>
        public string Provider { get; set; }

        /// <summary>
        /// 第三方账号ID
        /// </summary>
        public string ProviderId { get; set; }

        /// <summary>
        /// 用户名/昵称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 头像URL
        /// </summary>
        public string AvatarUrl { get; set; }

        /// <summary>
        /// 访问令牌
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        public string RefreshToken { get; set; }

        /// <summary>
        /// 令牌过期时间
        /// </summary>
        public DateTime? TokenExpiresAt { get; set; }

        /// <summary>
        /// 原始数据
        /// </summary>
        public string RawData { get; set; }
    }
}