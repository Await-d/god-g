namespace GodApi.Domain.Models.Content;

/// <summary>
/// 自定义路由目标类型
/// </summary>
public enum CustomRouteTargetType
{
    /// <summary>
    /// 直接内容
    /// </summary>
    DirectContent = 0,

    /// <summary>
    /// 媒体文件
    /// </summary>
    MediaFile = 1,

    /// <summary>
    /// 媒体分类
    /// </summary>
    MediaCategory = 2,

    /// <summary>
    /// 外部URL
    /// </summary>
    ExternalUrl = 3,

    /// <summary>
    /// API端点
    /// </summary>
    ApiEndpoint = 4
}