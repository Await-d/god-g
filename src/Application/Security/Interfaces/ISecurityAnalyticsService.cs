using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Security.DTOs;

namespace GodApi.Application.Security.Interfaces;

/// <summary>
/// 安全分析服务接口 - 提供安全事件分析和威胁检测功能
/// </summary>
public interface ISecurityAnalyticsService
{
    /// <summary>
    /// 检测异常访问模式
    /// </summary>
    /// <param name="startDate">开始时间</param>
    /// <param name="endDate">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>异常访问模式检测结果</returns>
    Task<ThreatAnalysisDto> DetectAnomalousAccessPatternsAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成安全事件报告
    /// </summary>
    /// <param name="startDate">开始时间</param>
    /// <param name="endDate">结束时间</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>安全事件报告</returns>
    Task<SecurityEventReportDto> GenerateSecurityEventReportAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取实时威胁监控数据
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实时威胁监控数据</returns>
    Task<RealTimeThreatMonitorDto> GetRealTimeThreatMonitorAsync(
        CancellationToken cancellationToken = default);
}