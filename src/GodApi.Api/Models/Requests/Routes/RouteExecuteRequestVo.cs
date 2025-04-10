using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 路由执行请求模型
/// </summary>
public class RouteExecuteRequestVo
{
    /// <summary>
    /// 路由路径
    /// </summary>
    [Required(ErrorMessage = "路由路径不能为空")]
    [StringLength(200, ErrorMessage = "路由路径长度不能超过200个字符")]
    public string Path { get; set; }

    /// <summary>
    /// 请求参数
    /// </summary>
    public Dictionary<string, string>? Parameters { get; set; }

    /// <summary>
    /// 访问令牌（用于令牌访问控制）
    /// </summary>
    [StringLength(500, ErrorMessage = "访问令牌长度不能超过500个字符")]
    public string? AccessToken { get; set; }

    /// <summary>
    /// 访问密码（用于密码访问控制）
    /// </summary>
    [StringLength(100, ErrorMessage = "访问密码长度不能超过100个字符")]
    public string? AccessPassword { get; set; }
}