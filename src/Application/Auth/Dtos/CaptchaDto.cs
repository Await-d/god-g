namespace Application.Auth.Dtos
{
    /// <summary>
    /// 验证码DTO
    /// </summary>
    public class CaptchaDto
    {
        /// <summary>
        /// 验证码ID
        /// </summary>
        public string CaptchaId { get; set; }

        /// <summary>
        /// 验证码图片（Base64编码）
        /// </summary>
        public string CaptchaImage { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        public int ExpiresIn { get; set; }
    }
}