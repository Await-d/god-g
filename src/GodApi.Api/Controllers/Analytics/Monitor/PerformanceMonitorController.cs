// // ******************************************************************
// //       /\ /|       @file       PerformanceMonitorController.cs
// //       \ V/        @brief      系统性能监控控制器
// //       | "")       @author     Claude
// //       /  |
// //      /  \\        @Modified   2023-07-20 10:30
// //    *(__\_\        @Copyright  Copyright (c) 2023
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers.Analytics.Monitor
{
    /// <summary>
    /// 系统性能监控控制器
    /// </summary>
    [ApiController]
    [Route("api/monitor/performance")]
    [Authorize(Policy = "MonitorPolicy")]
    public class PerformanceMonitorController : ControllerBase
    {
        private readonly ILogger<PerformanceMonitorController> _logger;
        private readonly ISystemMonitorService _monitorService;
        private readonly IAlertService _alertService;

        /// <summary>
        /// 构造函数
        /// </summary>
        public PerformanceMonitorController(
            ILogger<PerformanceMonitorController> logger,
            ISystemMonitorService monitorService,
            IAlertService alertService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _monitorService = monitorService ?? throw new ArgumentNullException(nameof(monitorService));
            _alertService = alertService ?? throw new ArgumentNullException(nameof(alertService));
        }

        /// <summary>
        /// 获取系统性能概览
        /// </summary>
        /// <returns>系统性能概览数据</returns>
        [HttpGet("overview")]
        [ProducesResponseType(typeof(ApiResult<SystemPerformanceOverviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPerformanceOverview(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("获取系统性能概览数据");
                var result = await _monitorService.GetSystemPerformanceOverviewAsync(cancellationToken);
                return Ok(ApiResult<SystemPerformanceOverviewDto>.CreateSuccess(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统性能概览数据时发生错误");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult.CreateFail("获取系统性能概览数据失败", 500));
            }
        }

        /// <summary>
        /// 获取历史性能数据
        /// </summary>
        /// <param name="metric">指标类型: cpu, memory, disk, network</param>
        /// <param name="timespan">时间范围: hour, day, week, month。默认为day</param>
        /// <param name="interval">采样间隔: minute, hour, day。默认根据timespan自动选择</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>历史性能数据</returns>
        [HttpGet("history")]
        [ProducesResponseType(typeof(ApiResult<PerformanceHistoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPerformanceHistory(
            [FromQuery] string metric,
            [FromQuery] string timespan = "day",
            [FromQuery] string interval = "",
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrEmpty(metric))
                {
                    return BadRequest(ApiResult.CreateFail("指标类型不能为空", 400));
                }

                // 验证指标类型
                if (!IsValidMetric(metric))
                {
                    return BadRequest(ApiResult.CreateFail("无效的指标类型", 400));
                }

                // 验证时间范围
                if (!IsValidTimespan(timespan))
                {
                    return BadRequest(ApiResult.CreateFail("无效的时间范围", 400));
                }

                // 如果未指定间隔，根据时间范围自动选择
                if (string.IsNullOrEmpty(interval))
                {
                    interval = GetDefaultInterval(timespan);
                }
                else if (!IsValidInterval(interval))
                {
                    return BadRequest(ApiResult.CreateFail("无效的采样间隔", 400));
                }

                _logger.LogInformation("获取历史性能数据，指标：{Metric}，时间范围：{Timespan}，间隔：{Interval}",
                    metric, timespan, interval);

                var result = await _monitorService.GetPerformanceHistoryAsync(
                    metric, timespan, interval, cancellationToken);

                return Ok(ApiResult<PerformanceHistoryDto>.CreateSuccess(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取历史性能数据时发生错误");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult.CreateFail("获取历史性能数据失败", 500));
            }
        }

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
        [HttpGet("alerts")]
        [ProducesResponseType(typeof(ApiResult<GodApi.Application.Responses.PagedResult<SystemAlertDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSystemAlerts(
            [FromQuery] string severity = null,
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // 验证页码和每页数量
                if (page < 1)
                {
                    return BadRequest(ApiResult.CreateFail("页码必须大于0", 400));
                }

                if (pageSize < 1 || pageSize > 100)
                {
                    return BadRequest(ApiResult.CreateFail("每页数量必须在1-100之间", 400));
                }

                // 验证告警级别
                if (!string.IsNullOrEmpty(severity) && !IsValidSeverity(severity))
                {
                    return BadRequest(ApiResult.CreateFail("无效的告警级别", 400));
                }

                _logger.LogInformation("获取系统告警历史，级别：{Severity}，页码：{Page}，每页数量：{PageSize}",
                    severity, page, pageSize);

                var result = await _alertService.GetSystemAlertsAsync(
                    severity,
                    startTime,
                    endTime,
                    page,
                    pageSize,
                    cancellationToken);

                return Ok(ApiResult<GodApi.Application.Responses.PagedResult<SystemAlertDto>>.CreateSuccess(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统告警历史时发生错误");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult.CreateFail("获取系统告警历史失败", 500));
            }
        }

        #region 辅助方法

        /// <summary>
        /// 验证指标类型是否有效
        /// </summary>
        /// <param name="metric">指标类型</param>
        /// <returns>是否有效</returns>
        private bool IsValidMetric(string metric)
        {
            return new[] { "cpu", "memory", "disk", "network" }.Contains(metric.ToLower());
        }

        /// <summary>
        /// 验证时间范围是否有效
        /// </summary>
        /// <param name="timespan">时间范围</param>
        /// <returns>是否有效</returns>
        private bool IsValidTimespan(string timespan)
        {
            return new[] { "hour", "day", "week", "month" }.Contains(timespan.ToLower());
        }

        /// <summary>
        /// 验证采样间隔是否有效
        /// </summary>
        /// <param name="interval">采样间隔</param>
        /// <returns>是否有效</returns>
        private bool IsValidInterval(string interval)
        {
            return new[] { "minute", "hour", "day" }.Contains(interval.ToLower());
        }

        /// <summary>
        /// 验证告警级别是否有效
        /// </summary>
        /// <param name="severity">告警级别</param>
        /// <returns>是否有效</returns>
        private bool IsValidSeverity(string severity)
        {
            return new[] { "info", "warning", "error", "critical" }.Contains(severity.ToLower());
        }

        /// <summary>
        /// 根据时间范围获取默认采样间隔
        /// </summary>
        /// <param name="timespan">时间范围</param>
        /// <returns>默认采样间隔</returns>
        private string GetDefaultInterval(string timespan)
        {
            return timespan.ToLower() switch
            {
                "hour" => "minute",
                "day" => "hour",
                "week" => "day",
                "month" => "day",
                _ => "hour"
            };
        }

        #endregion
    }
}