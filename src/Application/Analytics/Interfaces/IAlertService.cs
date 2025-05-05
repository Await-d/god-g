using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Analytics.DTOs;

namespace GodApi.Application.Analytics.Interfaces
{
    /// <summary>
    /// 告警服务接口
    /// </summary>
    public interface IAlertService
    {
        /// <summary>
        /// 获取系统告警历史
        /// </summary>
        /// <param name="severity">告警级别: info, warning, error, critical</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="page">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>系统告警历史记录</returns>
        Task<GodApi.Application.Responses.PagedResult<SystemAlertDto>> GetSystemAlertsAsync(
            string severity,
            DateTime? startTime,
            DateTime? endTime,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}