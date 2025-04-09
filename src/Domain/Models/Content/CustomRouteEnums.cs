namespace GodApi.Domain.Models.Content;

/// <summary>
/// 自定义路由响应类型
/// </summary>
public enum CustomRouteResponseType
{
    /// <summary>
    /// 图片
    /// </summary>
    Image = 0,

    /// <summary>
    /// 文本
    /// </summary>
    Text = 1,

    /// <summary>
    /// 视频
    /// </summary>
    Video = 2,

    /// <summary>
    /// 音频
    /// </summary>
    Audio = 3,

    /// <summary>
    /// JSON
    /// </summary>
    Json = 4,

    /// <summary>
    /// 文件流
    /// </summary>
    FileStream = 5,

    /// <summary>
    /// 重定向
    /// </summary>
    Redirect = 6,

    /// <summary>
    /// HTML内容
    /// </summary>
    Html = 7,

    /// <summary>
    /// XML内容
    /// </summary>
    Xml = 8
}

/// <summary>
/// 路由参数类型
/// </summary>
public enum RouteParameterType
{
    /// <summary>
    /// 路径参数
    /// </summary>
    Path = 0,

    /// <summary>
    /// 查询参数
    /// </summary>
    Query = 1
}