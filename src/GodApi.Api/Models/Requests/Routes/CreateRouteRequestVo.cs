using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Models.Content;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 创建路由请求模型
/// </summary>
public class CreateRouteRequestVo
{
    /// <summary>
    /// 路由名称
    /// </summary>
    [Required(ErrorMessage = "路由名称不能为空")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "路由名称长度应在1-100个字符之间")]
    public string name { get; set; }

    /// <summary>
    /// 路由路径
    /// </summary>
    [Required(ErrorMessage = "路由路径不能为空")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "路由路径长度应在1-200个字符之间")]
    [RegularExpression(@"^[a-zA-Z0-9\-_\/]+$", ErrorMessage = "路由路径只能包含字母、数字、短横线、下划线和斜杠")]
    public string path { get; set; }

    /// <summary>
    /// 响应类型
    /// </summary>
    [Required(ErrorMessage = "响应类型不能为空")]
    public CustomRouteResponseType responseType { get; set; }

    /// <summary>
    /// 目标类型
    /// </summary>
    [Required(ErrorMessage = "目标类型不能为空")]
    public CustomRouteTargetType targetType { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    public Guid? categoryId { get; set; }

    /// <summary>
    /// 目标URL
    /// </summary>
    [StringLength(500, ErrorMessage = "目标URL长度不能超过500个字符")]
    [Url(ErrorMessage = "目标URL格式不正确")]
    public string targetUrl { get; set; }

    /// <summary>
    /// 直接内容
    /// </summary>
    [StringLength(4000, ErrorMessage = "直接内容长度不能超过4000个字符")]
    public string content { get; set; }

    /// <summary>
    /// 是否随机返回内容
    /// </summary>
    public bool isRandom { get; set; }

    /// <summary>
    /// 缓存时间（秒）
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "缓存时间不能为负数")]
    public int cacheSeconds { get; set; }

    /// <summary>
    /// 访问控制
    /// </summary>
    [Required(ErrorMessage = "访问控制不能为空")]
    public RouteAccessControl accessControl { get; set; }

    /// <summary>
    /// 访问密码
    /// </summary>
    [StringLength(100, ErrorMessage = "访问密码长度不能超过100个字符")]
    public string accessPassword { get; set; }

    /// <summary>
    /// 访问次数限制
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "访问次数限制不能为负数")]
    public int accessLimit { get; set; }

    /// <summary>
    /// 响应模板
    /// </summary>
    [StringLength(4000, ErrorMessage = "响应模板长度不能超过4000个字符")]
    public string responseTemplate { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool isActive { get; set; } = true;

    /// <summary>
    /// 路由参数列表
    /// </summary>
    public List<RouteParameterVo> parameters { get; set; } = new List<RouteParameterVo>();

    /// <summary>
    /// 过滤器设置
    /// </summary>
    public RouteFilterVo filter { get; set; }

    /// <summary>
    /// 响应策略设置
    /// </summary>
    public RouteResponseStrategyVo responseStrategy { get; set; }
}