using System;
using System.Collections.Generic;

namespace GodApi.Application.Auth.DTOs
{
    /// <summary>
    /// 第三方认证提供商返回模型
    /// </summary>
    public class AuthProviderDto
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 认证类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 提供商名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 客户端ID
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// 客户端密钥
        /// </summary>
        public string ClientSecret { get; set; }

        /// <summary>
        /// 回调URI
        /// </summary>
        public string RedirectUri { get; set; }

        /// <summary>
        /// 授权范围
        /// </summary>
        public List<string>? Scope { get; set; }

        /// <summary>
        /// 图标URL
        /// </summary>
        public string IconUrl { get; set; }

        /// <summary>
        /// 品牌颜色
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 是否自动注册
        /// </summary>
        public bool AutoRegister { get; set; }

        /// <summary>
        /// 默认角色
        /// </summary>
        public string DefaultRole { get; set; }

        /// <summary>
        /// 额外配置项
        /// </summary>
        public Dictionary<string, object> Config { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}