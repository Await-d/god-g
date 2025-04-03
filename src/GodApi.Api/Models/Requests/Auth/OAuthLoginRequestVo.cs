using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth
{
    /// <summary>
    /// 第三方登录请求VO
    /// </summary>
    public class OAuthLoginRequestVo : BaseRequestVo
    {
        /// <summary>
        /// 第三方提供商
        /// </summary>
        [Required(ErrorMessage = "第三方提供商不能为空")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "提供商名称格式不正确")]
        public string Provider { get; set; }

        /// <summary>
        /// 登录成功后重定向URL
        /// </summary>
        [Required(ErrorMessage = "重定向URL不能为空")]
        [Url(ErrorMessage = "重定向URL格式不正确")]
        public string RedirectUrl { get; set; }

        /// <summary>
        /// 状态参数，用于防止CSRF攻击
        /// </summary>
        public string State { get; set; }
    }
}