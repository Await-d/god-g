namespace GodApi.Domain.Models.Content;

/// <summary>
/// 内容权重策略
/// </summary>
public enum ContentWeightStrategy
{
    /// <summary>
    /// 平均权重
    /// </summary>
    Equal = 0,

    /// <summary>
    /// 基于创建时间（新内容权重更高）
    /// </summary>
    CreationTimeNewer = 1,

    /// <summary>
    /// 基于创建时间（旧内容权重更高）
    /// </summary>
    CreationTimeOlder = 2,

    /// <summary>
    /// 基于内容长度（长内容权重更高）
    /// </summary>
    ContentLengthLonger = 3,

    /// <summary>
    /// 基于内容长度（短内容权重更高）
    /// </summary>
    ContentLengthShorter = 4,

    /// <summary>
    /// 基于标签匹配数量（匹配标签越多权重越高）
    /// </summary>
    TagMatches = 5,

    /// <summary>
    /// 基于自定义权重字段
    /// </summary>
    CustomWeight = 100
}