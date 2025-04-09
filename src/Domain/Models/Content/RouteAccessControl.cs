namespace GodApi.Domain.Models.Content;

/// <summary>
/// 路由访问控制
/// </summary>
public enum RouteAccessControl
{
    /// <summary>
    /// 公开访问
    /// </summary>
    Public = 0,

    /// <summary>
    /// 仅已登录用户
    /// </summary>
    Authenticated = 1,

    /// <summary>
    /// 需要密码
    /// </summary>
    Password = 2,

    /// <summary>
    /// 指定角色
    /// </summary>
    Role = 3,

    /// <summary>
    /// 仅创建者
    /// </summary>
    Owner = 4,

    /// <summary>
    /// 白名单IP
    /// </summary>
    IpWhitelist = 5,

    /// <summary>
    /// 基于Token访问
    /// </summary>
    Token = 7
}