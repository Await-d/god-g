using System;
using System.Collections.Generic;

namespace Application.Auth.Dtos
{
    /// <summary>
    /// 用户个人资料数据传输对象
    /// </summary>
    public class UserProfileDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 邮箱地址
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 头像URL
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 角色列表
        /// </summary>
        public List<string> Roles { get; set; }

        /// <summary>
        /// 注册时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// 是否已验证邮箱
        /// </summary>
        public bool IsEmailVerified { get; set; }
    }
}