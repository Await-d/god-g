// // ******************************************************************
// //       /\ /|       @file       ApiMonitorController.cs
// //       \ V/        @brief      API调用监控控制器
// //       | "")       @author     Claude
// //       /  |
// //      /  \\        @Modified   2023-07-20 10:30
// //    *(__\_\        @Copyright  Copyright (c) 2023
// // ******************************************************************

using System;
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
    /// API调用监控控制器
    /// </summary>
    [ApiController]
    [Route("api/monitor/api-usage")]
    [Authorize(Policy = "MonitorPolicy")]
    public class ApiMonitorController : ControllerBase
    {
        private readonly ILogger<ApiMonitorController> _logger;
        private readonly IApiAccessAnalyticsService _apiAnalyticsService;
        private readonly IUserActivityService _userActivityService;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ApiMonitorController(
            ILogger<ApiMonitorController> logger,
            IApiAccessAnalyticsService apiAnalyticsService,
            IUserActivityService userActivityService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _apiAnalyticsService = apiAnalyticsService ?? throw new ArgumentNullException(nameof(apiAnalyticsService));
            _userActivityService = userActivityService ?? throw new ArgumentNullException(nameof(userActivityService));
        }

        /// <summary>
        /// 获取API调用概览数据
        /// </summary>
        /// <param name="timespan">时间范围: day, week, month。默认为day</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>API调用概览数据</returns>
        [HttpGet("overview")]
        [ProducesResponseType(typeof(ApiResult<ApiUsageOverviewDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetApiUsageOverview(
            [FromQuery] string timespan = "day",
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("获取API调用概览数据，时间范围: {Timespan}", timespan);

                // 验证时间范围
                if (!IsValidTimespan(timespan))
                {
                    return BadRequest(ApiResult.CreateFail("无效的时间范围", 400));
                }

                // 获取时间范围
                var endTime = DateTime.UtcNow;
                var startTime = GetStartTimeFromTimespan(endTime, timespan);

                // 获取API调用统计数据
                var statistics = await _apiAnalyticsService.GetApiAccessStatisticsAsync(startTime, endTime);

                // 获取平均响应时间
                var avgResponseTime = await _userActivityService.GetAverageResponseTimeAsync(startTime, endTime);

                // 获取错误率
                var totalRequests = statistics.TotalRequests;
                var errorRequests = statistics.ErrorCount;
                double errorRate = totalRequests > 0 ? (double)errorRequests / totalRequests * 100 : 0;

                // 组装结果
                var result = new ApiUsageOverviewDto
                {
                    Timespan = timespan,
                    TotalRequests = statistics.TotalRequests,
                    UniqueUsers = statistics.UniqueUsers,
                    AverageResponseTime = avgResponseTime,
                    ErrorCount = statistics.ErrorCount,
                    ErrorRate = Math.Round(errorRate, 2),
                    TopEndpoints = statistics.TopEndpoints,
                    RequestsPerHour = statistics.RequestsPerHour
                };

                return Ok(ApiResult<ApiUsageOverviewDto>.CreateSuccess(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取API调用概览数据失败");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult.CreateFail("获取API调用概览数据失败", 500));
            }
        }

        /// <summary>
        /// 获取热门API调用统计
        /// </summary>
        /// <param name="timespan">时间范围: day, week, month。默认为day</param>
        /// <param name="limit">返回数量，默认10，最大100</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>热门API调用统计数据</returns>
        [HttpGet("popular")]
        [ProducesResponseType(typeof(ApiResult<List<PopularRouteDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPopularApiCalls(
            [FromQuery] string timespan = "day",
            [FromQuery] int limit = 10,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("获取热门API调用统计，时间范围: {Timespan}，数量: {Limit}", timespan, limit);

                // 验证时间范围
                if (!IsValidTimespan(timespan))
                {
                    return BadRequest(ApiResult.CreateFail("无效的时间范围", 400));
                }

                // 验证返回数量
                if (limit < 1 || limit > 100)
                {
                    return BadRequest(ApiResult.CreateFail("返回数量必须在1-100之间", 400));
                }

                // 获取热门路由
                var popularRoutes = await _userActivityService.GetPopularRoutesAsync(limit);

                return Ok(ApiResult<List<PopularRouteDto>>.CreateSuccess(popularRoutes));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取热门API调用统计失败");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult.CreateFail("获取热门API调用统计失败", 500));
            }
        }

        /// <summary>
        /// 获取API响应时间历史
        /// </summary>
        /// <param name="timespan">时间范围: day, week, month。默认为day</param>
        /// <param name="interval">采样间隔: minute, hour, day。默认根据timespan自动选择</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>API响应时间历史数据</returns>
        [HttpGet("response-time")]
        [ProducesResponseType(typeof(ApiResult<PerformanceHistoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetApiResponseTimeHistory(
            [FromQuery] string timespan = "day",
            [FromQuery] string interval = "",
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("获取API响应时间历史，时间范围: {Timespan}，间隔: {Interval}", timespan, interval);

                // 验证时间范围
                if (!IsValidTimespan(timespan))
                {
                    return BadRequest(ApiResult.CreateFail("无效的时间范围", 400));
                }

                // 获取时间范围
                var endTime = DateTime.UtcNow;
                var startTime = GetStartTimeFromTimespan(endTime, timespan);

                // 如果未指定间隔，根据时间范围自动选择
                if (string.IsNullOrEmpty(interval))
                {
                    interval = GetDefaultInterval(timespan);
                }
                else if (!IsValidInterval(interval))
                {
                    return BadRequest(ApiResult.CreateFail("无效的采样间隔", 400));
                }

                // 获取响应时间历史数据
                var history = await _apiAnalyticsService.GetResponseTimeHistoryAsync(startTime, endTime, interval);

                // 构造结果
                var result = new PerformanceHistoryDto
                {
                    Metric = "response_time",
                    Unit = "ms",
                    Timespan = timespan,
                    Interval = interval,
                    Timestamps = history.Select(h => h.Timestamp).ToList(),
                    Values = history.Select(h => h.Value).ToList()
                };

                return Ok(ApiResult<PerformanceHistoryDto>.CreateSuccess(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取API响应时间历史失败");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult.CreateFail("获取API响应时间历史失败", 500));
            }
        }

        /// <summary>
        /// 获取API错误分析
        /// </summary>
        /// <param name="timespan">时间范围: day, week, month。默认为day</param>
        /// <param name="limit">返回数量，默认10，最大50</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>API错误分析数据</returns>
        [HttpGet("errors")]
        [ProducesResponseType(typeof(ApiResult<ApiErrorAnalysisDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetApiErrorAnalysis(
            [FromQuery] string timespan = "day",
            [FromQuery] int limit = 10,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("获取API错误分析，时间范围: {Timespan}，数量: {Limit}", timespan, limit);

                // 验证时间范围
                if (!IsValidTimespan(timespan))
                {
                    return BadRequest(ApiResult.CreateFail("无效的时间范围", 400));
                }

                // 验证返回数量
                if (limit < 1 || limit > 50)
                {
                    return BadRequest(ApiResult.CreateFail("返回数量必须在1-50之间", 400));
                }

                // 获取时间范围
                var endTime = DateTime.UtcNow;
                var startTime = GetStartTimeFromTimespan(endTime, timespan);

                // 获取API错误分析数据
                var errorAnalysis = await _apiAnalyticsService.GetApiErrorAnalysisAsync(startTime, endTime, limit);

                return Ok(ApiResult<ApiErrorAnalysisDto>.CreateSuccess(errorAnalysis));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取API错误分析失败");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResult.CreateFail("获取API错误分析失败", 500));
            }
        }

        #region 辅助方法

        /// <summary>
        /// 验证时间范围是否有效
        /// </summary>
        private bool IsValidTimespan(string timespan)
        {
            return new[] { "day", "week", "month", "all" }.Contains(timespan.ToLower());
        }

        /// <summary>
        /// 验证采样间隔是否有效
        /// </summary>
        private bool IsValidInterval(string interval)
        {
            return new[] { "minute", "hour", "day" }.Contains(interval.ToLower());
        }

        /// <summary>
        /// 根据时间范围获取默认采样间隔
        /// </summary>
        private string GetDefaultInterval(string timespan)
        {
            return timespan.ToLower() switch
            {
                "day" => "hour",
                "week" => "day",
                "month" => "day",
                "all" => "day",
                _ => "hour"
            };
        }

        /// <summary>
        /// 根据时间范围类型计算开始时间
        /// </summary>
        private DateTime GetStartTimeFromTimespan(DateTime endTime, string timespan)
        {
            return timespan.ToLower() switch
            {
                "day" => endTime.AddDays(-1),
                "week" => endTime.AddDays(-7),
                "month" => endTime.AddMonths(-1),
                "all" => endTime.AddYears(-10), // 使用一个很久以前的时间表示"全部"
                _ => endTime.AddDays(-1) // 默认为一天
            };
        }

        #endregion
    }
}