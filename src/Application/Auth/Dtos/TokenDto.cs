namespace Application.Auth.Dtos
{
    /// <summary>
    /// 令牌DTO
    /// </summary>
    public class TokenDto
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
        /// 令牌过期时间（UTC时间戳）
        /// </summary>
        public long ExpiresAt { get; set; }

        /// <summary>
        /// 令牌类型
        /// </summary>
        public string TokenType { get; set; } = "Bearer";
    }
}