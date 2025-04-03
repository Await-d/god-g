namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// OAuth设置
    /// </summary>
    public class OAuthSettings
    {
        /// <summary>
        /// GitHub配置
        /// </summary>
        public OAuthProviderSettings GitHub { get; set; }

        /// <summary>
        /// 微信配置
        /// </summary>
        public OAuthProviderSettings WeChat { get; set; }

        /// <summary>
        /// QQ配置
        /// </summary>
        public OAuthProviderSettings QQ { get; set; }

        /// <summary>
        /// Google配置
        /// </summary>
        public OAuthProviderSettings Google { get; set; }

        /// <summary>
        /// Gitee配置
        /// </summary>
        public OAuthProviderSettings Gitee { get; set; }
    }

    /// <summary>
    /// OAuth提供商设置
    /// </summary>
    public class OAuthProviderSettings
    {
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 客户端ID
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// 客户端密钥
        /// </summary>
        public string ClientSecret { get; set; }

        /// <summary>
        /// 授权URL
        /// </summary>
        public string AuthorizationEndpoint { get; set; }

        /// <summary>
        /// 令牌URL
        /// </summary>
        public string TokenEndpoint { get; set; }

        /// <summary>
        /// 用户信息URL
        /// </summary>
        public string UserInfoEndpoint { get; set; }

        /// <summary>
        /// 范围
        /// </summary>
        public string Scope { get; set; }
    }
}