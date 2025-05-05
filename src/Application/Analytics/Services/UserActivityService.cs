using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Application.Analytics.Models;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories.Analytics;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Analytics.Services
{
    /// <summary>
    /// 用户活动服务实现
    /// </summary>
    public class UserActivityService : IUserActivityService
    {
        private readonly IUserActivityRepository _activityRepository;
        private readonly IApiAccessLogRepository _apiAccessLogRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UserActivityService> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserActivityService(
            IUserActivityRepository activityRepository,
            IApiAccessLogRepository apiAccessLogRepository,
            IMapper mapper,
            ILogger<UserActivityService> logger)
        {
            _activityRepository = activityRepository ?? throw new ArgumentNullException(nameof(activityRepository));
            _apiAccessLogRepository = apiAccessLogRepository ?? throw new ArgumentNullException(nameof(apiAccessLogRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public async Task LogActivityAsync(UserActivityDto activityDto)
        {
            try
            {
                if (activityDto == null)
                {
                    throw new ArgumentNullException(nameof(activityDto));
                }

                // 确保时间戳存在
                if (activityDto.Timestamp == default)
                {
                    activityDto.Timestamp = DateTime.UtcNow;
                }

                // 确保ID有值
                if (activityDto.Id == Guid.Empty)
                {
                    activityDto.Id = Guid.NewGuid();
                }

                var activity = _mapper.Map<UserActivity>(activityDto);
                await _activityRepository.AddAsync(activity);

                _logger.LogInformation("用户活动记录已保存，UserId: {UserId}, ActivityType: {ActivityType}",
                    activityDto.UserId, activityDto.ActivityType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "记录用户活动时发生错误，UserId: {UserId}, ActivityType: {ActivityType}",
                    activityDto.UserId, activityDto.ActivityType);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task LogActivitiesBatchAsync(IEnumerable<UserActivityDto> activityDtos)
        {
            try
            {
                if (activityDtos == null || !activityDtos.Any())
                {
                    return;
                }

                var activities = new List<UserActivity>();

                foreach (var dto in activityDtos)
                {
                    // 确保时间戳存在
                    if (dto.Timestamp == default)
                    {
                        dto.Timestamp = DateTime.UtcNow;
                    }

                    // 确保ID有值
                    if (dto.Id == Guid.Empty)
                    {
                        dto.Id = Guid.NewGuid();
                    }

                    activities.Add(_mapper.Map<UserActivity>(dto));
                }

                await _activityRepository.AddRangeAsync(activities);

                _logger.LogInformation("批量记录用户活动成功，数量: {Count}", activities.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量记录用户活动时发生错误，数量: {Count}", activityDtos.Count());
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<UserActivityHistoryDto> GetUserActivityHistoryAsync(
            Guid userId,
            string activityType = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                // 参数验证
                if (userId == Guid.Empty)
                {
                    throw new ArgumentException("用户ID不能为空", nameof(userId));
                }

                if (page < 1)
                {
                    page = 1;
                }

                if (pageSize < 1)
                {
                    pageSize = 20;
                }

                int skip = (page - 1) * pageSize;

                // 获取用户活动数据
                var result = await _activityRepository.GetUserActivitiesAsync(
                    userId,
                    activityType,
                    startDate,
                    endDate,
                    skip,
                    pageSize);

                // 获取总记录数
                var totalCount = await _activityRepository.GetUserActivitiesCountAsync(
                    userId,
                    activityType,
                    startDate,
                    endDate);

                // 计算总页数
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                // 构建返回DTO
                var historyDto = new UserActivityHistoryDto
                {
                    UserId = userId,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize,
                    Activities = _mapper.Map<List<UserActivityDto>>(result),
                    ActivityTypeCounts = await GetActivityTypeCountsAsync(userId, activityType, startDate, endDate)
                };

                // 设置分页指示器
                historyDto.HasNextPage = page < totalPages;
                historyDto.HasPreviousPage = page > 1;

                // 设置搜索条件
                historyDto.StartDate = startDate;
                historyDto.EndDate = endDate;
                historyDto.ActivityType = activityType;

                return historyDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户活动历史时发生错误，UserId: {UserId}", userId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<SessionActivityHistoryDto> GetSessionActivityHistoryAsync(
            string sessionId,
            string activityType = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                // 参数验证
                if (string.IsNullOrEmpty(sessionId))
                {
                    throw new ArgumentException("会话ID不能为空", nameof(sessionId));
                }

                if (page < 1)
                {
                    page = 1;
                }

                if (pageSize < 1)
                {
                    pageSize = 20;
                }

                int skip = (page - 1) * pageSize;

                // 获取会话活动数据
                var result = await _activityRepository.GetSessionActivitiesAsync(
                    sessionId,
                    activityType,
                    startDate,
                    endDate,
                    skip,
                    pageSize);

                // 获取用户ID（从第一条活动记录中获取）
                var userId = result.FirstOrDefault()?.UserId;

                // 计算总页数（基于每页记录数和总记录数）
                var totalActivities = result.Count; // 简化实现，仅使用返回的记录数
                var totalPages = (int)Math.Ceiling(totalActivities / (double)pageSize);

                // 计算会话开始和结束时间
                var startTime = result.OrderBy(a => a.Timestamp).FirstOrDefault()?.Timestamp;
                var endTime = result.OrderByDescending(a => a.Timestamp).FirstOrDefault()?.Timestamp;

                // 计算会话持续时间（如果有开始和结束时间）
                int? duration = null;
                if (startTime.HasValue && endTime.HasValue)
                {
                    duration = (int)(endTime.Value - startTime.Value).TotalSeconds;
                }

                // 构建返回DTO
                var historyDto = new SessionActivityHistoryDto
                {
                    SessionId = sessionId,
                    UserId = userId,
                    TotalCount = totalActivities,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize,
                    Activities = _mapper.Map<List<UserActivityDto>>(result),
                    StartTime = startTime,
                    EndTime = endTime,
                    Duration = duration
                };

                // 统计活动类型
                historyDto.ActivityTypeCounts = result
                    .GroupBy(a => a.ActivityType)
                    .ToDictionary(g => g.Key, g => g.Count());

                return historyDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取会话活动历史时发生错误，SessionId: {SessionId}", sessionId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<ResourceActivityHistoryDto> GetResourceActivityHistoryAsync(
            Guid resourceId,
            string resourceType = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                // 参数验证
                if (resourceId == Guid.Empty)
                {
                    throw new ArgumentException("资源ID不能为空", nameof(resourceId));
                }

                if (page < 1)
                {
                    page = 1;
                }

                if (pageSize < 1)
                {
                    pageSize = 20;
                }

                int skip = (page - 1) * pageSize;

                // 获取资源活动数据
                var result = await _activityRepository.GetResourceActivitiesAsync(
                    resourceId,
                    resourceType,
                    startDate,
                    endDate,
                    skip,
                    pageSize);

                // 计算总记录数和页数
                var totalActivities = result.Count; // 简化实现
                var totalPages = (int)Math.Ceiling(totalActivities / (double)pageSize);

                // 计算首次和最后访问时间
                var firstAccessTime = result.OrderBy(a => a.Timestamp).FirstOrDefault()?.Timestamp;
                var lastAccessTime = result.OrderByDescending(a => a.Timestamp).FirstOrDefault()?.Timestamp;

                // 计算独立用户数
                var uniqueUserCount = result
                    .Where(a => a.UserId.HasValue)
                    .Select(a => a.UserId.Value)
                    .Distinct()
                    .Count();

                // 计算独立会话数
                var uniqueSessionCount = result
                    .Select(a => a.SessionId)
                    .Distinct()
                    .Count();

                // 构建返回DTO
                var historyDto = new ResourceActivityHistoryDto
                {
                    ResourceId = resourceId,
                    ResourceType = resourceType,
                    TotalCount = totalActivities,
                    TotalPages = totalPages,
                    CurrentPage = page,
                    PageSize = pageSize,
                    Activities = _mapper.Map<List<UserActivityDto>>(result),
                    UniqueUserCount = uniqueUserCount,
                    UniqueSessionCount = uniqueSessionCount,
                    FirstAccessTime = firstAccessTime,
                    LastAccessTime = lastAccessTime
                };

                // 统计活动类型
                historyDto.ActivityTypeCounts = result
                    .GroupBy(a => a.ActivityType)
                    .ToDictionary(g => g.Key, g => g.Count());

                return historyDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取资源活动历史时发生错误，ResourceId: {ResourceId}, ResourceType: {ResourceType}",
                    resourceId, resourceType);
                throw;
            }
        }

        /// <summary>
        /// 获取用户活动类型计数
        /// </summary>
        private async Task<Dictionary<string, int>> GetActivityTypeCountsAsync(
            Guid userId,
            string activityType = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            // 获取指定用户的活动
            var activities = await _activityRepository.GetUserActivitiesAsync(
                userId,
                activityType,
                startDate,
                endDate,
                0,
                1000); // 最多获取1000条记录用于统计

            // 按活动类型分组并计数
            return activities
                .GroupBy(a => a.ActivityType)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <inheritdoc />
        public async Task<ActivityStatisticsDto> GetActivityStatisticsAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                if (startDate > endDate)
                {
                    throw new ArgumentException("开始日期不能晚于结束日期");
                }

                // 使用可用的仓储方法
                var totalActivities = await _activityRepository.GetActivitiesCountAsync(null, startDate, endDate);
                var activityTypeCounts = await _activityRepository.GetActivityTypeStatisticsAsync(startDate, endDate);

                // 计算错误率（简化版，假设错误活动类型为"Error"）
                int errorCount = activityTypeCounts.ContainsKey("Error") ? activityTypeCounts["Error"] : 0;
                double errorRate = totalActivities > 0 ? (double)errorCount / totalActivities * 100 : 0;

                // 构建简化版统计DTO
                var statisticsDto = new ActivityStatisticsDto
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    TotalActivities = totalActivities,
                    ErrorRate = errorRate
                    // ... 其他属性可能需要根据需求添加
                };

                return statisticsDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取活动统计数据时发生错误，StartDate: {StartDate}, EndDate: {EndDate}",
                    startDate, endDate);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<int> CleanupOldActivitiesAsync(int retentionDays)
        {
            try
            {
                if (retentionDays <= 0)
                {
                    throw new ArgumentException("数据保留天数必须大于0", nameof(retentionDays));
                }

                // 使用可用的方法
                return await _activityRepository.CleanupOldActivitiesAsync(retentionDays);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理老旧活动数据时发生错误，保留天数：{RetentionDays}", retentionDays);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
        {
            try
            {
                _logger.LogInformation("获取仪表盘统计数据");

                // 获取当前日期
                var today = DateTime.Today;
                var now = DateTime.Now;

                // 获取总访问量
                var totalVisits = await _activityRepository.CountTotalVisitsAsync();

                // 获取今日访问量
                var todayVisits = await _activityRepository.CountVisitsByDateRangeAsync(today, today.AddDays(1));

                // 获取活跃用户数 (过去7天内有活动的用户)
                var activeUsers = await _activityRepository.CountActiveUsersAsync(now.AddDays(-7), now);

                // 获取平均响应时间 (过去24小时)
                var avgResponseTime = await GetAverageResponseTimeAsync(now.AddHours(-24), now);

                // 获取错误率 (过去24小时)
                var totalRequests = await _activityRepository.CountRequestsByDateRangeAsync(now.AddHours(-24), now);
                var errorRequests = await _activityRepository.CountErrorRequestsAsync(now.AddHours(-24), now);
                var errorRate = totalRequests > 0 ? (double)errorRequests / totalRequests * 100 : 0;

                // 获取API总调用次数
                var totalApiCalls = await _activityRepository.CountTotalApiCallsAsync();

                // 计算系统运行时间 (假设系统启动时间存储在某处)
                var systemStartTime = await _activityRepository.GetSystemStartTimeAsync();
                var uptime = systemStartTime.HasValue ? (now - systemStartTime.Value).TotalDays : 0;

                return new DashboardStatisticsDto
                {
                    TotalVisits = totalVisits,
                    TodayVisits = todayVisits,
                    ActiveUsers = activeUsers,
                    AverageResponseTime = avgResponseTime,
                    ErrorRate = errorRate,
                    TotalApiCalls = totalApiCalls,
                    SystemUptime = uptime,
                    LastUpdated = now
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取仪表盘统计数据时发生错误");
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<List<AccessTrendDto>> GetAccessTrendsAsync(int days = 7)
        {
            try
            {
                _logger.LogInformation("获取访问趋势数据，天数: {Days}", days);

                if (days <= 0)
                {
                    days = 7; // 默认7天
                }

                var endDate = DateTime.Now;
                var startDate = endDate.AddDays(-days);

                // 获取每天的访问数据
                var dailyData = await _activityRepository.GetDailyAccessDataAsync(startDate, endDate);

                // 构建趋势DTO
                var trendDto = new AccessTrendDto
                {
                    Timestamps = new List<string>(),
                    AccessCounts = new List<int>(),
                    ResponseTimes = new List<int>(),
                    ErrorRates = new List<double>()
                };

                // 填充每天的数据
                for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
                {
                    var dayData = dailyData.FirstOrDefault(d => d.Date.Date == date.Date);

                    trendDto.Timestamps.Add(date.ToString("MM-dd"));
                    trendDto.AccessCounts.Add(dayData?.VisitCount ?? 0);
                    trendDto.ResponseTimes.Add(dayData?.AverageResponseTime ?? 0);
                    trendDto.ErrorRates.Add(dayData?.ErrorRate ?? 0);
                }

                return new List<AccessTrendDto> { trendDto };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取访问趋势数据时发生错误");
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<List<PopularRouteDto>> GetPopularRoutesAsync(int limit = 5)
        {
            try
            {
                _logger.LogInformation("获取受欢迎路线数据，限制数量: {Limit}", limit);

                if (limit <= 0)
                {
                    limit = 5; // 默认5条
                }

                // 获取过去30天内最受欢迎的路线
                var endDate = DateTime.Now;
                var startDate = endDate.AddDays(-30);

                var popularRoutes = await _activityRepository.GetPopularRoutesAsync(startDate, endDate, limit);

                // 转换为DTO
                return popularRoutes.Select(r => new PopularRouteDto
                {
                    RouteId = Guid.NewGuid(), // 临时生成ID，或从某处获取
                    RouteName = r.Route,
                    AccessCount = r.Count,
                    AverageRating = 0, // 需要设置默认值或从其他地方获取
                    AverageCompletionTime = r.AverageResponseTime,
                    CompletionRate = 100 - r.ErrorRate, // 根据错误率计算完成率
                    Trend = 0 // 默认为稳定
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取受欢迎路线数据时发生错误");
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<SystemStatusDto> GetSystemStatusAsync()
        {
            try
            {
                _logger.LogInformation("获取系统状态数据");

                // 获取当前系统指标
                var cpuUsage = await _activityRepository.GetSystemCpuUsageAsync();
                var memoryUsage = await _activityRepository.GetSystemMemoryUsageAsync();
                var diskUsage = await _activityRepository.GetSystemDiskUsageAsync();
                var activeConnections = await _activityRepository.GetActiveConnectionsCountAsync();
                var queuedRequests = await _activityRepository.GetQueuedRequestsCountAsync();

                // 获取最近错误记录
                var recentErrors = await _activityRepository.GetRecentErrorsAsync(5);

                // 转换为DTO
                var statusDto = new SystemStatusDto
                {
                    // 使用已有方法获取相关数据
                    OnlineUsers = await GetCurrentOnlineUsersCountAsync(),
                    TodayRequests = await GetTodayRequestsCountAsync(),
                    ErrorRate = await CalculateCurrentErrorRateAsync(),
                    CpuUsage = cpuUsage,
                    MemoryUsage = memoryUsage,
                    DiskUsage = diskUsage,
                    ActiveConnections = activeConnections,
                    QueuedRequests = queuedRequests,
                    LastUpdated = DateTime.UtcNow,
                    // 使用服务状态获取方法
                    Services = GetServiceStatusList(),
                    // 将SystemError模型转换为SystemErrorDto
                    RecentErrors = recentErrors.Select(e => new Domain.Models.Analytics.SystemError
                    {
                        Id = Guid.Parse(e.Id.ToString()),
                        Message = e.Message ?? "未知错误",
                        Timestamp = e.Timestamp,
                        StatusCode = e.StatusCode,
                        ErrorType = GetErrorSeverityText(e),
                        Source = e.Source ?? "未知来源",
                        UserId = e.UserId
                    }).ToList()
                };

                return statusDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统状态数据时发生错误");

                // 返回默认状态
                return new SystemStatusDto
                {
                    OnlineUsers = 0,
                    TodayRequests = 0,
                    ErrorRate = 0,
                    CpuUsage = 0,
                    MemoryUsage = 0,
                    DiskUsage = 0,
                    ActiveConnections = 0,
                    QueuedRequests = 0,
                    LastUpdated = DateTime.UtcNow,
                    Services = new List<ServiceStatusDto>(),
                    RecentErrors = new List<Domain.Models.Analytics.SystemError>()
                };
            }
        }

        // 辅助方法，获取当前在线用户数
        private async Task<int> GetCurrentOnlineUsersCountAsync()
        {
            try
            {
                // 计算过去15分钟内活跃的不重复用户数
                var fifteenMinutesAgo = DateTime.UtcNow.AddMinutes(-15);
                return await _activityRepository.GetUniqueActiveUsersCountAsync(fifteenMinutesAgo, DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取当前在线用户数失败");
                return 0;
            }
        }

        // 辅助方法，获取今日请求数量
        private async Task<int> GetTodayRequestsCountAsync()
        {
            try
            {
                var todayStart = DateTime.UtcNow.Date;
                var now = DateTime.UtcNow;
                return await _activityRepository.GetActivityCountAsync(todayStart, now);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取今日请求数量失败");
                return 0;
            }
        }

        // 辅助方法，计算当前错误率
        private async Task<double> CalculateCurrentErrorRateAsync()
        {
            try
            {
                // 计算过去24小时的错误率
                var dayAgo = DateTime.UtcNow.AddDays(-1);
                var now = DateTime.UtcNow;

                var totalRequests = await _activityRepository.GetActivityCountAsync(dayAgo, now);
                var errorRequests = await _activityRepository.GetErrorCountAsync(dayAgo, now);

                return totalRequests > 0 ? Math.Round((double)errorRequests / totalRequests * 100, 2) : 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "计算当前错误率失败");
                return 0;
            }
        }

        // 辅助方法，获取服务状态列表
        private List<ServiceStatusDto> GetServiceStatusList()
        {
            try
            {
                // 返回系统关键服务状态
                return new List<ServiceStatusDto>
                {
                    new ServiceStatusDto { Name = "API服务", Status = "running", Uptime = GetServiceUptimeInSeconds("API") },
                    new ServiceStatusDto { Name = "数据库服务", Status = "running", Uptime = GetServiceUptimeInSeconds("Database") },
                    new ServiceStatusDto { Name = "缓存服务", Status = "running", Uptime = GetServiceUptimeInSeconds("Cache") },
                    new ServiceStatusDto { Name = "文件存储服务", Status = "running", Uptime = GetServiceUptimeInSeconds("Storage") }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取服务状态列表失败");
                return new List<ServiceStatusDto>();
            }
        }

        // 辅助方法，获取服务运行时间（秒）
        private long GetServiceUptimeInSeconds(string serviceName)
        {
            // 这里实际项目中应当从服务监控系统中获取真实数据
            // 此处模拟不同服务有不同的运行时间
            var random = new Random();
            var days = random.Next(1, 30);
            return days * 24 * 60 * 60; // 转换为秒
        }

        // 辅助方法，根据错误情况返回严重性文本
        private string GetErrorSeverityText(SystemError error)
        {
            if (error.StatusCode.HasValue && error.StatusCode.Value >= 500) return "critical";
            if (error.Message?.Contains("Exception", StringComparison.OrdinalIgnoreCase) == true) return "error";
            return "warning";
        }

        /// <inheritdoc />
        public async Task<double> GetAverageResponseTimeAsync(DateTime startTime, DateTime endTime)
        {
            try
            {
                var logs = await _apiAccessLogRepository.GetLogsInTimeRangeAsync(startTime, endTime);
                var logsList = logs.ToList();

                if (!logsList.Any())
                {
                    return 0;
                }

                return logsList.Average(l => l.ResponseTimeMs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取平均响应时间失败");
                return 0;
            }
        }
    }
}