using System;

namespace GodApi.Domain.Models.Analytics
{
    /// <summary>
    /// 热门路由数据
    /// </summary>
    public class PopularRoute
    {
        /// <summary>
        /// 路由路径
        /// </summary>
        public string Route { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 平均响应时间（毫秒）
        /// </summary>
        public double AverageResponseTime { get; set; }

        /// <summary>
        /// 错误率（百分比）
        /// </summary>
        public double ErrorRate { get; set; }

        /// <summary>
        /// 唯一访客数
        /// </summary>
        public int UniqueVisitors { get; set; }
    }
}