using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth
{
    /// <summary>
    /// 更新用户个人资料请求视图对象
    /// </summary>
    public class UpdateProfileRequestVo
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [Required(ErrorMessage = "用户名不能为空")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "用户名长度必须在3-50个字符之间")]
        public string Username { get; set; }

        /// <summary>
        /// 邮箱地址
        /// </summary>
        [Required(ErrorMessage = "邮箱不能为空")]
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string Email { get; set; }

        /// <summary>
        /// 头像URL
        /// </summary>
        public string Avatar { get; set; }
    }
}