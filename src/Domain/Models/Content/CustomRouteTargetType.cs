namespace GodApi.Domain.Models.Content;

/// <summary>
/// 自定义路由目标类型
/// </summary>
public enum CustomRouteTargetType
{
    /// <summary>
    /// 文字
    /// </summary>
    Text = 0,

    /// <summary>
    /// 图片
    /// </summary>
    Image = 1,

    /// <summary>
    /// 音乐
    /// </summary>
    Music = 2,

    /// <summary>
    /// 视频
    /// </summary>
    Video = 3,

    /// <summary>
    /// 外部URL 
    /// </summary>
    ExternalUrl = 4,
}