using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GodApi.Application.Auth.DTOs;

namespace GodApi.Application.Auth.Dtos
{
    /// <summary>
    /// 认证提供程序列表DTO
    /// </summary>
    public class AuthProviderListDto
    {
        /// <summary>
        /// 认证提供程序列表
        /// </summary>
        public List<AuthProviderDto> Items { get; set; } = new List<AuthProviderDto>();
    }


    /// <summary>
    /// 创建认证提供程序DTO
    /// </summary>
    public class CreateAuthProviderDto
    {
        /// <summary>
        /// 认证类型
        /// </summary>
        [Required(ErrorMessage = "认证类型不能为空")]
        public string Type { get; set; }

        /// <summary>
        /// 提供程序名称
        /// </summary>
        [Required(ErrorMessage = "提供程序名称不能为空")]
        public string Name { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 客户端ID
        /// </summary>
        [Required(ErrorMessage = "客户端ID不能为空")]
        public string ClientId { get; set; }

        /// <summary>
        /// 客户端密钥
        /// </summary>
        [Required(ErrorMessage = "客户端密钥不能为空")]
        public string ClientSecret { get; set; }

        /// <summary>
        /// 回调URI
        /// </summary>
        [Required(ErrorMessage = "回调URI不能为空")]
        public string RedirectUri { get; set; }

        /// <summary>
        /// 授权范围
        /// </summary>
        public List<string> Scope { get; set; } = new List<string>();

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
        public int Order { get; set; } = 0;

        /// <summary>
        /// 是否自动注册
        /// </summary>
        public bool AutoRegister { get; set; } = true;

        /// <summary>
        /// 默认角色
        /// </summary>
        public string DefaultRole { get; set; } = "user";

        /// <summary>
        /// 额外配置项
        /// </summary>
        public Dictionary<string, object> Config { get; set; } = new Dictionary<string, object>();
    }

    /// <summary>
    /// 更新认证提供程序DTO
    /// </summary>
    public class UpdateAuthProviderDto
    {
        /// <summary>
        /// 提供程序名称
        /// </summary>
        [Required(ErrorMessage = "提供程序名称不能为空")]
        public string Name { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 客户端ID
        /// </summary>
        [Required(ErrorMessage = "客户端ID不能为空")]
        public string ClientId { get; set; }

        /// <summary>
        /// 客户端密钥
        /// </summary>
        public string ClientSecret { get; set; }

        /// <summary>
        /// 回调URI
        /// </summary>
        [Required(ErrorMessage = "回调URI不能为空")]
        public string RedirectUri { get; set; }

        /// <summary>
        /// 授权范围
        /// </summary>
        public List<string> Scope { get; set; }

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
    }
}