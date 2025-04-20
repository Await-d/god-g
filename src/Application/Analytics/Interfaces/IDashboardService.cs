using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Application.Analytics.DTOs;

namespace GodApi.Application.Analytics.Interfaces
{
    /// <summary>
    /// 仪表盘服务接口
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// 获取仪表盘概览统计数据
        /// </summary>
        /// <returns>仪表盘统计信息</returns>
        Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();

        /// <summary>
        /// 获取热门路由数据
        /// </summary>
        /// <param name="count">获取数量，默认为10</param>
        /// <returns>热门路由列表</returns>
        Task<List<PopularRouteDto>> GetPopularRoutesAsync(int count = 10);

        /// <summary>
        /// 获取系统状态数据
        /// </summary>
        /// <returns>系统状态信息</returns>
        Task<SystemStatusDto> GetSystemStatusAsync();

        /// <summary>
        /// 获取访问趋势数据
        /// </summary>
        /// <param name="timeRange">时间范围，可选值：day, week, month</param>
        /// <param name="interval">数据间隔，可选值：minute, hour, day</param>
        /// <returns>访问趋势数据</returns>
        Task<AccessTrendDto> GetAccessTrendAsync(string timeRange = "day", string interval = "hour");
    }
}