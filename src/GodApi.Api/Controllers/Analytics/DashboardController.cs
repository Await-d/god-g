using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Attributes;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Analytics.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GodApi.Api.Controllers.Analytics
{
    /// <summary>
    /// 仪表盘控制器
    /// </summary>
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly IApiAccessAnalyticsService _apiAccessAnalyticsService;
        private readonly IUserActivityService _userActivityService;

        /// <summary>
        /// 构造函数
        /// </summary>
        public DashboardController(
            IAnalyticsService analyticsService,
            IApiAccessAnalyticsService apiAccessAnalyticsService,
            IUserActivityService userActivityService)
        {
            _analyticsService = analyticsService ?? throw new ArgumentNullException(nameof(analyticsService));
            _apiAccessAnalyticsService = apiAccessAnalyticsService ?? throw new ArgumentNullException(nameof(apiAccessAnalyticsService));
            _userActivityService = userActivityService ?? throw new ArgumentNullException(nameof(userActivityService));
        }

        /// <summary>
        /// 获取系统概览统计数据
        /// </summary>
        /// <param name="timespan">统计时间范围，可选值: day, week, month, all。默认为day</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>系统概览统计数据</returns>
        [HttpGet("statistics")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [AuthorizeRoles("Admin")]
        public async Task<IActionResult> GetStatistics(
            [FromQuery] string timespan = "day",
            CancellationToken cancellationToken = default)
        {
            // 计算时间范围
            var endTime = DateTime.UtcNow;
            var startTime = GetStartTimeFromTimespan(endTime, timespan);

            // 获取系统指标
            var cpuMetric = await _analyticsService.GetLatestSystemMetricAsync("cpu_usage", cancellationToken);
            var memoryMetric = await _analyticsService.GetLatestSystemMetricAsync("memory_usage", cancellationToken);

            // 获取路由统计
            var apiStats = await _apiAccessAnalyticsService.GetApiAccessStatisticsAsync(startTime, endTime);

            // 获取用户统计
            var userStats = await _userActivityService.GetActivityStatisticsAsync(startTime, endTime);

            // 获取系统状态
            var systemStatus = "normal"; // 这里可以根据一定规则设置状态
            if (cpuMetric != null && double.TryParse(cpuMetric.Value, out var cpuUsage) && cpuUsage > 80)
            {
                systemStatus = "warning";
            }

            if (memoryMetric != null && double.TryParse(memoryMetric.Value, out var memoryUsage) && memoryUsage > 90)
            {
                systemStatus = "error";
            }

            // 构建响应数据
            var result = new
            {
                code = 200,
                message = "success",
                data = new
                {
                    totalRoutes = await GetTotalRoutesCount(),
                    activeRoutes = await GetActiveRoutesCount(startTime, endTime),
                    totalAccess = apiStats.TotalRequests,
                    avgResponseTime = apiStats.AverageResponseTime,
                    newUsers = await GetNewUsersCount(startTime, endTime),
                    totalUsers = await GetTotalUsersCount(),
                    cpuUsage = cpuMetric != null && double.TryParse(cpuMetric.Value, out var cpu) ? (int)cpu : 0,
                    memoryUsage = memoryMetric != null && double.TryParse(memoryMetric.Value, out var memory) ? (int)memory : 0,
                    systemStatus = systemStatus,
                    lastUpdateTime = await GetLastSystemUpdateTime()
                }
            };

            return Ok(result);
        }

        /// <summary>
        /// 获取热门路由访问统计
        /// </summary>
        /// <param name="timespan">统计时间范围，可选值: day, week, month。默认为day</param>
        /// <param name="limit">返回记录数量，默认10条，最大50</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>热门路由访问统计数据</returns>
        [HttpGet("routes/popular")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [AuthorizeRoles("Admin")]
        public async Task<IActionResult> GetPopularRoutes(
            [FromQuery] string timespan = "day",
            [FromQuery] int limit = 10,
            CancellationToken cancellationToken = default)
        {
            // 参数验证
            if (limit < 1) limit = 10;
            if (limit > 50) limit = 50;

            // 计算时间范围
            var endTime = DateTime.UtcNow;
            var startTime = GetStartTimeFromTimespan(endTime, timespan);

            // 获取API访问统计
            var apiStats = await _apiAccessAnalyticsService.GetApiAccessStatisticsAsync(startTime, endTime);

            // 获取热门路由数据
            var popularRoutes = apiStats.EndpointStatistics
                .Take(limit)
                .Select(endpoint => new
                {
                    id = Guid.NewGuid().ToString(), // 这里示例使用GUID，实际应使用数据库ID
                    routeName = GetRouteNameFromPath(endpoint.Path),
                    path = endpoint.Path,
                    accessCount = endpoint.RequestCount,
                    responseTime = (int)endpoint.AverageResponseTime,
                    successRate = CalculateSuccessRate(endpoint.Path, apiStats),
                    errorCount = CalculateErrorCount(endpoint.Path, apiStats)
                })
                .ToList();

            // 构建响应数据
            var result = new
            {
                code = 200,
                message = "success",
                data = new
                {
                    items = popularRoutes,
                    total = await GetTotalRoutesCount()
                }
            };

            return Ok(result);
        }

        /// <summary>
        /// 获取系统状态数据
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>系统状态数据</returns>
        [HttpGet("system/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [AuthorizeRoles("Admin")]
        public async Task<IActionResult> GetSystemStatus(CancellationToken cancellationToken = default)
        {
            // 获取系统指标
            var cpuMetric = await _analyticsService.GetLatestSystemMetricAsync("cpu_usage", cancellationToken);
            var memoryMetric = await _analyticsService.GetLatestSystemMetricAsync("memory_usage", cancellationToken);
            var diskMetric = await _analyticsService.GetLatestSystemMetricAsync("disk_usage", cancellationToken);

            // 获取当天请求数据
            var todayStart = DateTime.UtcNow.Date;
            var todayEnd = DateTime.UtcNow;
            var todayStats = await _apiAccessAnalyticsService.GetApiAccessStatisticsAsync(todayStart, todayEnd);

            // 获取服务组件状态
            var services = await GetServiceComponentsStatus();

            // 计算错误率
            var errorRate = todayStats.TotalRequests > 0
                ? (double)todayStats.FailedRequests / todayStats.TotalRequests * 100
                : 0;

            // 构建响应数据
            var result = new
            {
                code = 200,
                message = "success",
                data = new
                {
                    onlineUsers = await GetOnlineUsersCount(),
                    todayRequests = todayStats.TotalRequests,
                    errorRate = Math.Round(errorRate, 1),
                    cpuUsage = cpuMetric != null && double.TryParse(cpuMetric.Value, out var cpu) ? (int)cpu : 0,
                    memoryUsage = memoryMetric != null && double.TryParse(memoryMetric.Value, out var memory) ? (int)memory : 0,
                    diskUsage = diskMetric != null && double.TryParse(diskMetric.Value, out var disk) ? (int)disk : 0,
                    services = services
                }
            };

            return Ok(result);
        }

        /// <summary>
        /// 获取访问趋势数据
        /// </summary>
        /// <param name="timespan">统计时间范围，可选值: day, week, month。默认为day</param>
        /// <param name="interval">时间间隔，可选值: hour, day。默认根据timespan自动选择</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>访问趋势数据</returns>
        [HttpGet("access/trend")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [AuthorizeRoles("Admin")]
        public async Task<IActionResult> GetAccessTrend(
            [FromQuery] string timespan = "day",
            [FromQuery] string interval = null,
            CancellationToken cancellationToken = default)
        {
            // 计算时间范围
            var endTime = DateTime.UtcNow;
            var startTime = GetStartTimeFromTimespan(endTime, timespan);

            // 如果未指定间隔，根据时间范围自动选择
            if (string.IsNullOrEmpty(interval))
            {
                interval = timespan == "day" ? "hour" : "day";
            }

            // 获取时间段内的访问统计数据
            var timestamps = new List<string>();
            var accessCounts = new List<int>();
            var responseTimes = new List<int>();
            var errorRates = new List<double>();

            // 根据interval生成时间点
            var timePoints = GenerateTimePoints(startTime, endTime, interval);

            // 遍历时间点，获取每个时间点的统计数据
            for (int i = 0; i < timePoints.Count - 1; i++)
            {
                var pointStart = timePoints[i];
                var pointEnd = timePoints[i + 1];

                // 获取该时间段的统计数据
                var stats = await _apiAccessAnalyticsService.GetApiAccessStatisticsAsync(pointStart, pointEnd);

                // 添加数据点
                timestamps.Add(pointStart.ToString("yyyy-MM-ddTHH:mm:ssZ"));
                accessCounts.Add(stats.TotalRequests);
                responseTimes.Add((int)stats.AverageResponseTime);

                // 计算错误率
                var errorRate = stats.TotalRequests > 0
                    ? (double)stats.FailedRequests / stats.TotalRequests * 100
                    : 0;
                errorRates.Add(Math.Round(errorRate, 1));
            }

            // 构建响应数据
            var result = new
            {
                code = 200,
                message = "success",
                data = new
                {
                    timestamps,
                    accessCounts,
                    responseTimes,
                    errorRates
                }
            };

            return Ok(result);
        }

        #region 辅助方法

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

        /// <summary>
        /// 获取总路由数量
        /// </summary>
        private Task<int> GetTotalRoutesCount()
        {
            // 实际实现应该查询数据库或调用服务
            return Task.FromResult(127); // 示例数据
        }

        /// <summary>
        /// 获取活跃路由数量
        /// </summary>
        private Task<int> GetActiveRoutesCount(DateTime startTime, DateTime endTime)
        {
            // 实际实现应该查询数据库或调用服务
            return Task.FromResult(98); // 示例数据
        }

        /// <summary>
        /// 获取新增用户数量
        /// </summary>
        private Task<int> GetNewUsersCount(DateTime startTime, DateTime endTime)
        {
            // 实际实现应该查询数据库或调用服务
            return Task.FromResult(142); // 示例数据
        }

        /// <summary>
        /// 获取总用户数量
        /// </summary>
        private Task<int> GetTotalUsersCount()
        {
            // 实际实现应该查询数据库或调用服务
            return Task.FromResult(4328); // 示例数据
        }

        /// <summary>
        /// 获取最后系统更新时间
        /// </summary>
        private Task<DateTime> GetLastSystemUpdateTime()
        {
            // 实际实现应该查询数据库或调用服务
            return Task.FromResult(DateTime.Parse("2023-07-15T10:30:00Z")); // 示例数据
        }

        /// <summary>
        /// 根据路径获取路由名称
        /// </summary>
        private string GetRouteNameFromPath(string path)
        {
            // 实际实现应该查询数据库获取路由名称
            // 这里使用简单逻辑模拟
            if (path == "/api/auth/login") return "用户登录";
            if (path == "/api/users") return "用户列表";
            if (path == "/api/files/upload") return "文件上传";

            // 从路径生成名称
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            return segments.Length >= 2 ? $"{segments[^2]}/{segments[^1]}" : path;
        }

        /// <summary>
        /// 计算路由成功率
        /// </summary>
        private double CalculateSuccessRate(string path, ApiAccessStatisticsDto apiStats)
        {
            // 实际实现应该根据统计数据计算
            // 这里简单返回一个模拟值
            return 99.8; // 示例数据
        }

        /// <summary>
        /// 计算路由错误次数
        /// </summary>
        private int CalculateErrorCount(string path, ApiAccessStatisticsDto apiStats)
        {
            // 实际实现应该根据统计数据计算
            // 这里简单返回一个模拟值
            return 3; // 示例数据
        }

        /// <summary>
        /// 获取在线用户数量
        /// </summary>
        private Task<int> GetOnlineUsersCount()
        {
            // 实际实现应该查询在线用户统计
            return Task.FromResult(237); // 示例数据
        }

        /// <summary>
        /// 获取服务组件状态
        /// </summary>
        private Task<List<object>> GetServiceComponentsStatus()
        {
            // 实际实现应该查询各服务组件的运行状态
            var services = new List<object>
            {
                new { name = "API服务", status = "running", uptime = 345600 },
                new { name = "数据库服务", status = "running", uptime = 432000 },
                new { name = "缓存服务", status = "running", uptime = 259200 }
            };

            return Task.FromResult(services);
        }

        /// <summary>
        /// 生成时间点列表
        /// </summary>
        private List<DateTime> GenerateTimePoints(DateTime startTime, DateTime endTime, string interval)
        {
            var points = new List<DateTime>();
            var current = startTime;

            while (current <= endTime)
            {
                points.Add(current);

                if (interval.ToLower() == "hour")
                {
                    current = current.AddHours(1);
                }
                else
                {
                    current = current.AddDays(1);
                }
            }

            // 确保最后一个点是endTime
            if (points.Count == 0 || points[^1] < endTime)
            {
                points.Add(endTime);
            }

            return points;
        }

        #endregion
    }
}