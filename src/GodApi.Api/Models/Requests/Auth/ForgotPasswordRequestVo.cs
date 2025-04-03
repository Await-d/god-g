using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth
{
    /// <summary>
    /// 忘记密码请求VO
    /// </summary>
    public class ForgotPasswordRequestVo : BaseRequestVo
    {
        /// <summary>
        /// 电子邮箱
        /// </summary>
        [Required(ErrorMessage = "邮箱不能为空")]
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        [StringLength(100, ErrorMessage = "邮箱长度不能超过100个字符")]
        public string Email { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string CaptchaCode { get; set; }

        /// <summary>
        /// 验证码ID
        /// </summary>
        public string CaptchaId { get; set; }
    }
}