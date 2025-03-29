namespace GodApi.Application.Content.DTOs
{
    /// <summary>
    /// 内容权重策略DTO
    /// </summary>
    public enum ContentWeightStrategyDto
    {
        /// <summary>
        /// 平均权重
        /// </summary>
        Equal = 0,

        /// <summary>
        /// 按创建时间（新内容权重更高）
        /// </summary>
        CreationTimeNewer = 1,

        /// <summary>
        /// 按创建时间（旧内容权重更高）
        /// </summary>
        CreationTimeOlder = 2,

        /// <summary>
        /// 按内容长度（长内容权重更高）
        /// </summary>
        ContentLengthLonger = 3,

        /// <summary>
        /// 按内容长度（短内容权重更高）
        /// </summary>
        ContentLengthShorter = 4,

        /// <summary>
        /// 按标签匹配数（匹配标签越多权重越高）
        /// </summary>
        TagMatches = 5,

        /// <summary>
        /// 自定义权重
        /// </summary>
        CustomWeight = 6
    }
}