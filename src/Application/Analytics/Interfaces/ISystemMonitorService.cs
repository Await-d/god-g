using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses;

namespace GodApi.Application.Analytics.Interfaces
{
    /// <summary>
    /// 系统监控服务接口
    /// </summary>
    public interface ISystemMonitorService
    {
        /// <summary>
        /// 获取系统性能概览
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>系统性能概览数据</returns>
        Task<SystemPerformanceOverviewDto> GetSystemPerformanceOverviewAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取性能历史数据
        /// </summary>
        /// <param name="metric">指标类型: cpu, memory, disk, network</param>
        /// <param name="timespan">时间范围: hour, day, week, month</param>
        /// <param name="interval">采样间隔: minute, hour, day</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>性能历史数据</returns>
        Task<PerformanceHistoryDto> GetPerformanceHistoryAsync(
            string metric,
            string timespan,
            string interval,
            CancellationToken cancellationToken = default);
    }
}