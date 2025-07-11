using System;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 页面访问数据传输对象
    /// </summary>
    public class PageViewDto
    {
        /// <summary>
        /// 页面路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 页面标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 访问时间
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 停留时间（秒）
        /// </summary>
        public int? Duration { get; set; }

        /// <summary>
        /// 来源页面
        /// </summary>
        public string ReferrerPage { get; set; }

        /// <summary>
        /// 是否为入口页面
        /// </summary>
        public bool IsEntryPage { get; set; }

        /// <summary>
        /// 是否为退出页面
        /// </summary>
        public bool IsExitPage { get; set; }

        /// <summary>
        /// 交互次数
        /// </summary>
        public int InteractionCount { get; set; }

        /// <summary>
        /// 页面加载时间（毫秒）
        /// </summary>
        public int? LoadTime { get; set; }
    }
}