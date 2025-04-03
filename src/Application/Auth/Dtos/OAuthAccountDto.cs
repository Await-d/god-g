namespace Application.Auth.Dtos
{
    /// <summary>
    /// 第三方账号DTO
    /// </summary>
    public class OAuthAccountDto
    {
        /// <summary>
        /// 第三方提供商
        /// </summary>
        public string Provider { get; set; }

        /// <summary>
        /// 第三方账号ID
        /// </summary>
        public string ProviderId { get; set; }

        /// <summary>
        /// 第三方账号显示名称
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// 第三方账号头像URL
        /// </summary>
        public string AvatarUrl { get; set; }

        /// <summary>
        /// 第三方账号绑定时间
        /// </summary>
        public DateTime BindTime { get; set; }
    }
}