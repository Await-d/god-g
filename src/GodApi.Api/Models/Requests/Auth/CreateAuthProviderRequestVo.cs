using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Auth
{
    /// <summary>
    /// 创建第三方认证提供商请求模型
    /// </summary>
    public class CreateAuthProviderRequestVo
    {
        /// <summary>
        /// 认证类型
        /// </summary>
        [Required(ErrorMessage = "认证类型不能为空")]
        public string Type { get; set; }

        /// <summary>
        /// 提供商名称
        /// </summary>
        [Required(ErrorMessage = "提供商名称不能为空")]
        [StringLength(50, ErrorMessage = "提供商名称不能超过50个字符")]
        public string Name { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; } = false;

        /// <summary>
        /// 客户端ID
        /// </summary>
        [Required(ErrorMessage = "客户端ID不能为空")]
        [StringLength(100, ErrorMessage = "客户端ID不能超过100个字符")]
        public string ClientId { get; set; }

        /// <summary>
        /// 客户端密钥
        /// </summary>
        [Required(ErrorMessage = "客户端密钥不能为空")]
        [StringLength(200, ErrorMessage = "客户端密钥不能超过200个字符")]
        public string ClientSecret { get; set; }

        /// <summary>
        /// 回调URI
        /// </summary>
        [Required(ErrorMessage = "回调URI不能为空")]
        [Url(ErrorMessage = "回调URI格式不正确")]
        public string RedirectUri { get; set; }

        /// <summary>
        /// 授权范围
        /// </summary>
        [Required(ErrorMessage = "授权范围不能为空")]
        public List<string> Scope { get; set; }

        /// <summary>
        /// 图标URL
        /// </summary>
        [Url(ErrorMessage = "图标URL格式不正确")]
        public string IconUrl { get; set; }

        /// <summary>
        /// 品牌颜色
        /// </summary>
        [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "颜色格式不正确，应为十六进制格式如#FFFFFF")]
        public string Color { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        [Range(0, 100, ErrorMessage = "显示顺序必须在0到100之间")]
        public int Order { get; set; } = 0;

        /// <summary>
        /// 是否自动注册
        /// </summary>
        public bool AutoRegister { get; set; } = true;

        /// <summary>
        /// 默认角色
        /// </summary>
        [StringLength(50, ErrorMessage = "默认角色名称不能超过50个字符")]
        public string DefaultRole { get; set; } = "user";

        /// <summary>
        /// 额外配置项
        /// </summary>
        public Dictionary<string, object> Config { get; set; } = new Dictionary<string, object>();
    }
}