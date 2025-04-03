using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth
{
    /// <summary>
    /// 解绑第三方账号请求VO
    /// </summary>
    public class UnbindOAuthAccountRequestVo : BaseRequestVo
    {
        /// <summary>
        /// 第三方提供商
        /// </summary>
        [Required(ErrorMessage = "第三方提供商不能为空")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "提供商名称格式不正确")]
        public string Provider { get; set; }
    }
}