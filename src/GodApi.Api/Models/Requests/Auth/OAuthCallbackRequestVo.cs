using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth
{
    /// <summary>
    /// 第三方登录回调请求VO
    /// </summary>
    public class OAuthCallbackRequestVo : BaseRequestVo
    {
        /// <summary>
        /// 第三方提供商
        /// </summary>
        [Required(ErrorMessage = "第三方提供商不能为空")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "提供商名称格式不正确")]
        public string Provider { get; set; }

        /// <summary>
        /// 授权码
        /// </summary>
        [Required(ErrorMessage = "授权码不能为空")]
        public string Code { get; set; }

        /// <summary>
        /// 状态参数
        /// </summary>
        public string State { get; set; }
    }
}