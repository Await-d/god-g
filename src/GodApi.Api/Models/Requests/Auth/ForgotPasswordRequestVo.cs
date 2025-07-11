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
        [Required(ErrorMessage = "验证码不能为空")]
        public string CaptchaCode { get; set; }

        /// <summary>
        /// 验证码ID
        /// </summary>
        [Required(ErrorMessage = "验证码ID不能为空")]
        public string CaptchaId { get; set; }

        /// <summary>
        /// 扩展验证逻辑
        /// </summary>
        /// <returns>验证结果</returns>
        public override ValidationResult Validate()
        {
            // 先调用基类验证
            var baseResult = base.Validate();
            if (baseResult != null)
            {
                return baseResult;
            }

            // 忘记密码必须使用验证码
            if (string.IsNullOrEmpty(CaptchaCode) || string.IsNullOrEmpty(CaptchaId))
            {
                return new ValidationResult("必须提供验证码", new[] { nameof(CaptchaCode), nameof(CaptchaId) });
            }

            return null; // 验证通过
        }
    }
}