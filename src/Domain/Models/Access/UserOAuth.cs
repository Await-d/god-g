using System;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Access
{
    /// <summary>
    /// 用户第三方账号绑定
    /// </summary>
    public class UserOAuth : Entity, IAuditableEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// 第三方提供商
        /// </summary>
        public string Provider { get; private set; }

        /// <summary>
        /// 第三方账号ID
        /// </summary>
        public string ProviderId { get; private set; }

        /// <summary>
        /// 第三方账号用户名
        /// </summary>
        public string DisplayName { get; private set; }

        /// <summary>
        /// 第三方账号邮箱
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// 第三方账号头像URL
        /// </summary>
        public string AvatarUrl { get; private set; }

        /// <summary>
        /// 访问令牌
        /// </summary>
        public string AccessToken { get; private set; }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        public string RefreshToken { get; private set; }

        /// <summary>
        /// 令牌过期时间
        /// </summary>
        public DateTime? TokenExpiresAt { get; private set; }

        /// <summary>
        /// 第三方账号原始数据（JSON格式）
        /// </summary>
        public string RawData { get; private set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 用户（导航属性）
        /// </summary>
        public virtual User User { get; private set; }

        /// <summary>
        /// 构造函数（供ORM使用）
        /// </summary>
        private UserOAuth()
        {
        }

        /// <summary>
        /// 创建用户第三方账号绑定
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">第三方提供商</param>
        /// <param name="providerId">第三方账号ID</param>
        /// <param name="displayName">显示名称</param>
        /// <param name="email">邮箱</param>
        /// <param name="avatarUrl">头像URL</param>
        /// <param name="accessToken">访问令牌</param>
        /// <param name="refreshToken">刷新令牌</param>
        /// <param name="tokenExpiresAt">令牌过期时间</param>
        /// <param name="rawData">原始数据</param>
        public UserOAuth(
            Guid userId,
            string provider,
            string providerId,
            string displayName,
            string email,
            string avatarUrl,
            string accessToken,
            string refreshToken,
            DateTime? tokenExpiresAt,
            string rawData)
        {
            if (string.IsNullOrEmpty(provider))
                throw new ArgumentException("提供商不能为空", nameof(provider));

            if (string.IsNullOrEmpty(providerId))
                throw new ArgumentException("提供商ID不能为空", nameof(providerId));

            UserId = userId;
            Provider = provider;
            ProviderId = providerId;
            DisplayName = displayName;
            Email = email;
            AvatarUrl = avatarUrl;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            TokenExpiresAt = tokenExpiresAt;
            RawData = rawData;
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// 更新第三方账号信息
        /// </summary>
        /// <param name="displayName">显示名称</param>
        /// <param name="email">邮箱</param>
        /// <param name="avatarUrl">头像URL</param>
        /// <param name="accessToken">访问令牌</param>
        /// <param name="refreshToken">刷新令牌</param>
        /// <param name="tokenExpiresAt">令牌过期时间</param>
        /// <param name="rawData">原始数据</param>
        public void Update(
            string displayName,
            string email,
            string avatarUrl,
            string accessToken,
            string refreshToken,
            DateTime? tokenExpiresAt,
            string rawData)
        {
            DisplayName = displayName;
            Email = email;
            AvatarUrl = avatarUrl;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            TokenExpiresAt = tokenExpiresAt;
            RawData = rawData;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}