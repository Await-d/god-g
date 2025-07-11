using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.Auth.Dtos
{
    /// <summary>
    /// 创建用户请求数据
    /// </summary>
    public class CreateUserDto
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
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "密码不能为空")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度必须在6-100个字符之间")]
        public string Password { get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        [Required(ErrorMessage = "角色不能为空")]
        public string Role { get; set; }

        /// <summary>
        /// VIP计划类型
        /// </summary>
        public VipPlanType VipPlan { get; set; } = VipPlanType.Basic;

        /// <summary>
        /// 用户状态，默认为活跃
        /// </summary>
        public string Status { get; set; } = "active";
    }
}