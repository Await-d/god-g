namespace GodApi.Domain.Models.Content;

/// <summary>
/// 响应选择策略
/// </summary>
public enum ResponseSelectionStrategy
{
    /// <summary>
    /// 随机选择
    /// </summary>
    Random = 0,

    /// <summary>
    /// 顺序选择
    /// </summary>
    Sequential = 1,

    /// <summary>
    /// 最近最少使用
    /// </summary>
    LeastRecentlyUsed = 2,

    /// <summary>
    /// 基于权重
    /// </summary>
    Weighted = 3,

    /// <summary>
    /// 轮询
    /// </summary>
    RoundRobin = 4,

    /// <summary>
    /// 基于时间 (例如: 根据一天中的时间、星期几等)
    /// </summary>
    TimeBased = 5,

    /// <summary>
    /// 返回所有匹配项
    /// </summary>
    All = 6,

    /// <summary>
    /// 基于标签匹配
    /// </summary>
    TagMatching = 7,

    /// <summary>
    /// 基于用户定义规则
    /// </summary>
    CustomRule = 8
}