using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories;

namespace GodApi.Application.Analytics.Services
{
    /// <summary>
    /// 分析服务实现
    /// </summary>
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IApiAccessLogRepository _apiAccessLogRepository;
        private readonly ISystemMetricRepository _systemMetricRepository;
        private readonly IMapper _mapper;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="apiAccessLogRepository">API访问日志仓储</param>
        /// <param name="systemMetricRepository">系统指标仓储</param>
        /// <param name="mapper">AutoMapper映射器</param>
        public AnalyticsService(
            IApiAccessLogRepository apiAccessLogRepository,
            ISystemMetricRepository systemMetricRepository,
            IMapper mapper)
        {
            _apiAccessLogRepository = apiAccessLogRepository ?? throw new ArgumentNullException(nameof(apiAccessLogRepository));
            _systemMetricRepository = systemMetricRepository ?? throw new ArgumentNullException(nameof(systemMetricRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        /// <inheritdoc />
        public async Task<List<ApiAccessLogDto>> GetApiAccessLogsAsync(
            DateTime startDate,
            DateTime endDate,
            string routePath = null,
            CancellationToken cancellationToken = default)
        {
            var logs = await _apiAccessLogRepository.GetByDateRangeAsync(
                startDate,
                endDate,
                routePath,
                cancellationToken);

            return _mapper.Map<List<ApiAccessLogDto>>(logs);
        }

        /// <inheritdoc />
        public async Task<List<ApiAccessLogDto>> GetApiTokenAccessLogsAsync(
            Guid apiTokenId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            CancellationToken cancellationToken = default)
        {
            var logs = await _apiAccessLogRepository.GetByApiTokenIdAsync(
                apiTokenId,
                startDate,
                endDate,
                cancellationToken);

            return _mapper.Map<List<ApiAccessLogDto>>(logs);
        }

        /// <inheritdoc />
        public async Task<AccessStatisticsDto> GetApiAccessStatisticsAsync(
            DateTime startDate,
            DateTime endDate,
            string groupBy = "day",
            string routePath = null,
            CancellationToken cancellationToken = default)
        {
            var accessCounts = await _apiAccessLogRepository.GetAccessCountsAsync(
                startDate,
                endDate,
                groupBy,
                routePath,
                cancellationToken);

            var responseTimeStats = await _apiAccessLogRepository.GetResponseTimeStatsAsync(
                startDate,
                endDate,
                routePath,
                cancellationToken);

            var errorRates = await _apiAccessLogRepository.GetErrorRateAsync(
                startDate,
                endDate,
                routePath,
                cancellationToken);

            var geoStats = await _apiAccessLogRepository.GetGeographicalStatsAsync(
                startDate,
                endDate,
                cancellationToken);

            return new AccessStatisticsDto
            {
                StartDate = startDate,
                EndDate = endDate,
                AccessCounts = accessCounts,
                AverageResponseTime = responseTimeStats.Average,
                MaxResponseTime = responseTimeStats.Max,
                MinResponseTime = responseTimeStats.Min,
                TotalAccess = errorRates.Total,
                SuccessfulRequests = errorRates.Success,
                FailedRequests = errorRates.Failed,
                ErrorRate = errorRates.ErrorRate,
                GeographicalStats = geoStats
            };
        }

        /// <inheritdoc />
        public async Task<Guid> LogApiAccessAsync(
            Guid? apiTokenId,
            string routePath,
            string httpMethod,
            string ipAddress,
            string userAgent,
            string country,
            string city,
            int statusCode,
            long responseTime,
            CancellationToken cancellationToken = default)
        {
            var accessLog = new ApiAccessLog(
                apiTokenId,
                routePath,
                httpMethod,
                ipAddress,
                userAgent,
                country,
                city,
                statusCode,
                responseTime);

            await _apiAccessLogRepository.AddAsync(accessLog, cancellationToken);
            return accessLog.Id;
        }

        /// <inheritdoc />
        public async Task<List<SystemMetricDto>> GetSystemMetricsAsync(
            DateTime startDate,
            DateTime endDate,
            string category = null,
            CancellationToken cancellationToken = default)
        {
            var metrics = await _systemMetricRepository.GetByDateRangeAsync(
                startDate,
                endDate,
                category,
                cancellationToken);

            return _mapper.Map<List<SystemMetricDto>>(metrics);
        }

        /// <inheritdoc />
        public async Task<SystemMetricDto> GetLatestSystemMetricAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            var metric = await _systemMetricRepository.GetLatestByNameAsync(name, cancellationToken);
            return _mapper.Map<SystemMetricDto>(metric);
        }

        /// <inheritdoc />
        public async Task<List<SystemMetricDto>> GetLatestSystemMetricsByCategoryAsync(
            string category,
            CancellationToken cancellationToken = default)
        {
            var metrics = await _systemMetricRepository.GetLatestByCategoryAsync(category, cancellationToken);
            return _mapper.Map<List<SystemMetricDto>>(metrics);
        }

        /// <inheritdoc />
        public async Task<SystemMetricStatisticsDto> GetSystemMetricStatisticsAsync(
            string name,
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default)
        {
            // 获取指标历史数据
            var metrics = await _systemMetricRepository.GetHistoryByNameAsync(
                name, startDate, endDate, cancellationToken);

            if (metrics == null || !metrics.Any())
            {
                return null;
            }

            // 获取指标统计信息
            var metricStats = await _systemMetricRepository.GetMetricStatisticsAsync(
                name, startDate, endDate, cancellationToken);

            var statistics = new SystemMetricStatisticsDto
            {
                MetricName = name,
                Category = metrics.First().Category,
                Unit = metrics.First().Unit,
                AverageValue = metricStats.Average,
                MaxValue = metricStats.Max,
                MinValue = metricStats.Min,
                TimeSeries = metrics.Select(m => new SystemMetricTimeSeriesDto
                {
                    Timestamp = m.Timestamp,
                    Value = m.Value
                }).ToList()
            };

            return statistics;
        }

        /// <inheritdoc />
        public async Task<Guid> LogSystemMetricAsync(
            string name,
            string value,
            string unit,
            string category,
            CancellationToken cancellationToken = default)
        {
            var metric = new SystemMetric(name, value, unit, category);
            await _systemMetricRepository.AddAsync(metric, cancellationToken);
            return metric.Id;
        }

        /// <inheritdoc />
        public async Task<List<string>> GetAllSystemMetricCategoriesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _systemMetricRepository.GetAllCategoriesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<List<string>> GetAllSystemMetricNamesAsync(
            string category = null,
            CancellationToken cancellationToken = default)
        {
            return await _systemMetricRepository.GetAllMetricNamesAsync(category, cancellationToken);
        }
    }
}