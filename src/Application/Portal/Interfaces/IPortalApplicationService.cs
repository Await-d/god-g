using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Portal.DTOs;

namespace GodApi.Application.Portal.Interfaces
{
    /// <summary>
    /// 门户应用服务接口
    /// </summary>
    public interface IPortalApplicationService
    {
        /// <summary>
        /// 获取公开统计数据
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>门户统计数据</returns>
        Task<PortalStatisticsDto> GetPublicStatisticsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取系统健康状态
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>系统健康状态</returns>
        Task<SystemHealthDto> GetSystemHealthStatusAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取可用API列表
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>可用API列表</returns>
        Task<IEnumerable<PublicApiDto>> GetAvailableAPIsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 清除门户缓存
        /// </summary>
        void InvalidatePortalCache();
    }
}