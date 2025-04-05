using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.Auth.Dtos
{
    /// <summary>
    /// 更新用户请求数据
    /// </summary>
    public class UpdateUserDto
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [StringLength(50, MinimumLength = 3, ErrorMessage = "用户名长度必须在3-50个字符之间")]
        public string Username { get; set; }

        /// <summary>
        /// 邮箱地址
        /// </summary>
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string Email { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度必须在6-100个字符之间")]
        public string Password { get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// VIP计划类型
        /// </summary>
        public VipPlanType? VipPlan { get; set; }

        /// <summary>
        /// 用户状态
        /// </summary>
        public string Status { get; set; }
    }
}