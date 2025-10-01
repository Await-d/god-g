using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Attributes;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Application.Security.DTOs;
using GodApi.Application.Security.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GodApi.Api.Controllers.Analytics;

/// <summary>
/// 分析控制器
/// </summary>
[ApiController]
[Route("api/analytics")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;
    private readonly ISecurityAnalyticsService _securityAnalyticsService;

    public AnalyticsController(
        IAnalyticsService analyticsService,
        ISecurityAnalyticsService securityAnalyticsService)
    {
        _analyticsService = analyticsService ?? throw new ArgumentNullException(nameof(analyticsService));
        _securityAnalyticsService = securityAnalyticsService ?? throw new ArgumentNullException(nameof(securityAnalyticsService));
    }

    /// <summary>
    /// 获取API访问日志
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="routePath">路由路径(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问日志列表</returns>
    [HttpGet("api-logs")]
    [ProducesResponseType(typeof(List<ApiAccessLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<List<ApiAccessLogDto>>> GetApiAccessLogs(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var logs = await _analyticsService.GetApiAccessLogsAsync(
            startDate, endDate, routePath, cancellationToken);

        return Ok(logs);
    }

    /// <summary>
    /// 获取API令牌访问日志
    /// </summary>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="startDate">开始日期(可选)</param>
    /// <param name="endDate">结束日期(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问日志列表</returns>
    [HttpGet("api-logs/token/{apiTokenId}")]
    [ProducesResponseType(typeof(List<ApiAccessLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<List<ApiAccessLogDto>>> GetApiTokenAccessLogs(
        [FromRoute] Guid apiTokenId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var logs = await _analyticsService.GetApiTokenAccessLogsAsync(
            apiTokenId, startDate, endDate, cancellationToken);

        return Ok(logs);
    }

    /// <summary>
    /// 获取API访问统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="groupBy">分组方式(day/hour)</param>
    /// <param name="routePath">路由路径(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问统计数据</returns>
    [HttpGet("api-stats")]
    [ProducesResponseType(typeof(AccessStatisticsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<AccessStatisticsDto>> GetApiAccessStatistics(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string groupBy = "day",
        [FromQuery] string routePath = null,
        CancellationToken cancellationToken = default)
    {
        var statistics = await _analyticsService.GetApiAccessStatisticsAsync(
            startDate, endDate, groupBy, routePath, cancellationToken);

        return Ok(statistics);
    }

    /// <summary>
    /// 获取系统指标
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="category">指标类别(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标列表</returns>
    [HttpGet("system-metrics")]
    [ProducesResponseType(typeof(List<SystemMetricDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<List<SystemMetricDto>>> GetSystemMetrics(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] string category = null,
        CancellationToken cancellationToken = default)
    {
        var metrics = await _analyticsService.GetSystemMetricsAsync(
            startDate, endDate, category, cancellationToken);

        return Ok(metrics);
    }

    /// <summary>
    /// 获取最新系统指标
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最新系统指标</returns>
    [HttpGet("system-metrics/latest/{name}")]
    [ProducesResponseType(typeof(SystemMetricDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<SystemMetricDto>> GetLatestSystemMetric(
        [FromRoute] string name,
        CancellationToken cancellationToken = default)
    {
        var metric = await _analyticsService.GetLatestSystemMetricAsync(name, cancellationToken);

        if (metric == null)
        {
            return NotFound($"未找到名称为'{name}'的系统指标");
        }

        return Ok(metric);
    }

    /// <summary>
    /// 获取指定类别的最新系统指标
    /// </summary>
    /// <param name="category">指标类别</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最新系统指标列表</returns>
    [HttpGet("system-metrics/category/{category}")]
    [ProducesResponseType(typeof(List<SystemMetricDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<List<SystemMetricDto>>> GetLatestSystemMetricsByCategory(
        [FromRoute] string category,
        CancellationToken cancellationToken = default)
    {
        var metrics = await _analyticsService.GetLatestSystemMetricsByCategoryAsync(
            category, cancellationToken);

        return Ok(metrics);
    }

    /// <summary>
    /// 获取系统指标统计
    /// </summary>
    /// <param name="name">指标名称</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标统计</returns>
    [HttpGet("system-metrics/statistics/{name}")]
    [ProducesResponseType(typeof(SystemMetricStatisticsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<SystemMetricStatisticsDto>> GetSystemMetricStatistics(
        [FromRoute] string name,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var statistics = await _analyticsService.GetSystemMetricStatisticsAsync(
            name, startDate, endDate, cancellationToken);

        if (statistics == null)
        {
            return NotFound($"未找到名称为'{name}'的系统指标统计");
        }

        return Ok(statistics);
    }

    /// <summary>
    /// 获取所有系统指标类别
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标类别列表</returns>
    [HttpGet("system-metrics/categories")]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<List<string>>> GetAllSystemMetricCategories(
        CancellationToken cancellationToken = default)
    {
        var categories = await _analyticsService.GetAllSystemMetricCategoriesAsync(cancellationToken);

        return Ok(categories);
    }

    /// <summary>
    /// 获取所有系统指标名称
    /// </summary>
    /// <param name="category">指标类别(可选)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>系统指标名称列表</returns>
    [HttpGet("system-metrics/names")]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<List<string>>> GetAllSystemMetricNames(
        [FromQuery] string category = null,
        CancellationToken cancellationToken = default)
    {
        var names = await _analyticsService.GetAllSystemMetricNamesAsync(category, cancellationToken);

        return Ok(names);
    }

    #region 安全统计端点

    /// <summary>
    /// 获取威胁分析结果
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>威胁分析结果</returns>
    [HttpGet("security/threat-analysis")]
    [ProducesResponseType(typeof(ThreatAnalysisDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<ThreatAnalysisDto>> GetThreatAnalysis(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var analysis = await _securityAnalyticsService.DetectAnomalousAccessPatternsAsync(
            startDate, endDate, cancellationToken);

        return Ok(analysis);
    }

    /// <summary>
    /// 获取安全事件报告
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>安全事件报告</returns>
    [HttpGet("security/event-report")]
    [ProducesResponseType(typeof(SecurityEventReportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<SecurityEventReportDto>> GetSecurityEventReport(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var report = await _securityAnalyticsService.GenerateSecurityEventReportAsync(
            startDate, endDate, cancellationToken);

        return Ok(report);
    }

    /// <summary>
    /// 获取实时威胁监控数据
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>实时威胁监控数据</returns>
    [HttpGet("security/real-time-monitor")]
    [ProducesResponseType(typeof(RealTimeThreatMonitorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<RealTimeThreatMonitorDto>> GetRealTimeThreatMonitor(
        CancellationToken cancellationToken = default)
    {
        var monitor = await _securityAnalyticsService.GetRealTimeThreatMonitorAsync(cancellationToken);

        return Ok(monitor);
    }

    /// <summary>
    /// 获取安全事件报告（过去24小时）
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>过去24小时的安全事件报告</returns>
    [HttpGet("security/daily-report")]
    [ProducesResponseType(typeof(SecurityEventReportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<SecurityEventReportDto>> GetDailySecurityReport(
        CancellationToken cancellationToken = default)
    {
        var endDate = DateTime.UtcNow;
        var startDate = endDate.AddHours(-24);

        var report = await _securityAnalyticsService.GenerateSecurityEventReportAsync(
            startDate, endDate, cancellationToken);

        return Ok(report);
    }

    /// <summary>
    /// 获取威胁分析结果（过去7天）
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>过去7天的威胁分析结果</returns>
    [HttpGet("security/weekly-threat-analysis")]
    [ProducesResponseType(typeof(ThreatAnalysisDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [AuthorizeRoles("Admin")]
    public async Task<ActionResult<ThreatAnalysisDto>> GetWeeklyThreatAnalysis(
        CancellationToken cancellationToken = default)
    {
        var endDate = DateTime.UtcNow;
        var startDate = endDate.AddDays(-7);

        var analysis = await _securityAnalyticsService.DetectAnomalousAccessPatternsAsync(
            startDate, endDate, cancellationToken);

        return Ok(analysis);
    }

    #endregion
}