using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Auth
{
    /// <summary>
    /// 第三方认证提供商实体
    /// </summary>
    public class AuthProvider : Entity
    {
        /// <summary>
        /// 认证类型
        /// </summary>
        public string Type { get; private set; }

        /// <summary>
        /// 提供商名称
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; private set; }

        /// <summary>
        /// 客户端ID
        /// </summary>
        public string ClientId { get; private set; }

        /// <summary>
        /// 客户端密钥
        /// </summary>
        public string ClientSecret { get; private set; }

        /// <summary>
        /// 回调URI
        /// </summary>
        public string RedirectUri { get; private set; }

        /// <summary>
        /// 授权范围
        /// </summary>
        public List<string>? Scope { get; private set; }

        /// <summary>
        /// 图标URL
        /// </summary>
        public string IconUrl { get; private set; }

        /// <summary>
        /// 品牌颜色
        /// </summary>
        public string Color { get; private set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        public int Order { get; private set; }

        /// <summary>
        /// 是否自动注册
        /// </summary>
        public bool AutoRegister { get; private set; }

        /// <summary>
        /// 默认角色
        /// </summary>
        public string DefaultRole { get; private set; }

        /// <summary>
        /// 额外配置项
        /// </summary>
        public Dictionary<string, object> Config { get; private set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// 创建一个新的认证提供商
        /// </summary>
        protected AuthProvider() { }

        /// <summary>
        /// 创建一个新的认证提供商
        /// </summary>
        public AuthProvider(
            string type,
            string name,
            bool enabled,
            string clientId,
            string clientSecret,
            string redirectUri,
            List<string> scope,
            string iconUrl = null,
            string color = null,
            int order = 0,
            bool autoRegister = true,
            string defaultRole = "user",
            Dictionary<string, object> config = null)
        {
            // 验证参数
            ValidateParameters(type, name, clientId, clientSecret, redirectUri, scope);

            // 设置基本属性
            Id = Guid.NewGuid();
            Type = type;
            Name = name;
            Enabled = enabled;
            ClientId = clientId;
            ClientSecret = clientSecret;
            RedirectUri = redirectUri;
            Scope = scope ?? new List<string>();
            IconUrl = iconUrl;
            Color = color;
            Order = order;
            AutoRegister = autoRegister;
            DefaultRole = defaultRole ?? "user";
            Config = config ?? new Dictionary<string, object>();
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// 更新认证提供商信息
        /// </summary>
        public void Update(
            string name,
            bool enabled,
            string clientId,
            string clientSecret,
            string redirectUri,
            List<string> scope,
            string iconUrl = null,
            string color = null,
            int order = 0,
            bool autoRegister = true,
            string defaultRole = "user",
            Dictionary<string, object> config = null)
        {
            // 验证参数
            ValidateParameters(Type, name, clientId, clientSecret, redirectUri, scope);

            // 更新属性
            Name = name;
            Enabled = enabled;
            ClientId = clientId;
            ClientSecret = clientSecret;
            RedirectUri = redirectUri;
            Scope = scope ?? Scope;
            IconUrl = iconUrl;
            Color = color;
            Order = order;
            AutoRegister = autoRegister;
            DefaultRole = defaultRole ?? "user";
            Config = config ?? Config;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// 启用此提供商
        /// </summary>
        public void Enable()
        {
            if (!Enabled)
            {
                Enabled = true;
                UpdatedAt = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// 禁用此提供商
        /// </summary>
        public void Disable()
        {
            if (Enabled)
            {
                Enabled = false;
                UpdatedAt = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// 验证参数有效性
        /// </summary>
        private void ValidateParameters(string type, string name, string clientId, string clientSecret, string redirectUri, List<string> scope)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("认证类型不能为空", nameof(type));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("提供商名称不能为空", nameof(name));

            if (string.IsNullOrWhiteSpace(clientId))
                throw new ArgumentException("客户端ID不能为空", nameof(clientId));

            if (string.IsNullOrWhiteSpace(clientSecret))
                throw new ArgumentException("客户端密钥不能为空", nameof(clientSecret));

            if (string.IsNullOrWhiteSpace(redirectUri))
                throw new ArgumentException("回调地址不能为空", nameof(redirectUri));

            if (scope == null || scope.Count == 0)
                throw new ArgumentException("授权范围不能为空", nameof(scope));
        }
    }
}