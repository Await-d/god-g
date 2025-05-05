// // ******************************************************************
// //       /\ /|       @file       AlertService.cs
// //       \ V/        @brief      系统告警服务实现
// //       | "")       @author     Claude
// //       /  |
// //      /  \\        @Modified   2023-07-20 10:30
// //    *(__\_\        @Copyright  Copyright (c) 2023
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Responses;
using GodApi.Application.Analytics.Interfaces;
using GodApi.Application.Analytics.DTOs;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Repositories.Analytics;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Analytics.Services
{
    /// <summary>
    /// 告警服务实现
    /// </summary>
    public class AlertService : IAlertService
    {
        private readonly IUserActivityRepository _activityRepository;
        private readonly ILogger<AlertService> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        public AlertService(
            IUserActivityRepository activityRepository,
            ILogger<AlertService> logger)
        {
            _activityRepository = activityRepository ?? throw new ArgumentNullException(nameof(activityRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 获取系统告警历史
        /// </summary>
        public async Task<GodApi.Application.Responses.PagedResult<SystemAlertDto>> GetSystemAlertsAsync(
            string severity,
            DateTime? startTime,
            DateTime? endTime,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("获取系统告警历史，级别：{Severity}，页码：{Page}，每页数量：{PageSize}",
                severity, page, pageSize);

            try
            {
                // 默认时间范围：最近30天
                var effectiveStartTime = startTime ?? DateTime.UtcNow.AddDays(-30);
                var effectiveEndTime = endTime ?? DateTime.UtcNow;

                // 获取系统错误记录
                var recentErrors = await _activityRepository.GetRecentErrorsAsync(1000);

                // 从错误记录中创建告警列表
                var allAlerts = ConvertErrorsToAlerts(recentErrors);

                // 过滤数据
                var filteredAlerts = allAlerts.AsQueryable();

                // 根据告警级别过滤
                if (!string.IsNullOrEmpty(severity))
                {
                    filteredAlerts = filteredAlerts.Where(a => a.Severity.Equals(severity, StringComparison.OrdinalIgnoreCase));
                }

                // 根据时间范围过滤
                filteredAlerts = filteredAlerts.Where(a => a.Timestamp >= effectiveStartTime && a.Timestamp <= effectiveEndTime);

                // 计算总记录数
                var total = filteredAlerts.Count();

                // 计算总页数
                var totalPages = (int)Math.Ceiling(total / (double)pageSize);

                // 获取分页数据
                var items = filteredAlerts
                    .OrderByDescending(a => a.Timestamp)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // 返回分页结果
                return new GodApi.Application.Responses.PagedResult<SystemAlertDto>
                {
                    Items = items,
                    TotalCount = total,
                    PageIndex = page,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    HasPreviousPage = page > 1,
                    HasNextPage = page < totalPages
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取系统告警历史失败");
                throw;
            }
        }

        #region 辅助方法

        /// <summary>
        /// 将系统错误转换为系统告警
        /// </summary>
        private List<SystemAlertDto> ConvertErrorsToAlerts(List<SystemError> errors)
        {
            var result = new List<SystemAlertDto>();

            // 将系统错误转换为告警
            foreach (var error in errors)
            {
                var alert = new SystemAlertDto
                {
                    Id = error.Id.ToString(),
                    Timestamp = error.Timestamp,
                    Category = DetermineAlertCategory(error),
                    Metric = "error",
                    Severity = GetErrorSeverity(error),
                    Message = error.Message ?? "未知错误",
                    Details = error.StackTrace ?? "",
                    Status = "active",
                    ResolvedAt = null // 未解决
                };

                result.Add(alert);
            }

            return result;
        }

        /// <summary>
        /// 确定告警类别
        /// </summary>
        private string DetermineAlertCategory(SystemError error)
        {
            // 根据错误来源和类型确定告警类别
            if (error.Source?.Contains("Database") == true ||
                error.ErrorType?.Contains("Sql") == true ||
                error.ErrorType?.Contains("Database") == true ||
                error.Message?.Contains("数据库") == true)
            {
                return "database";
            }

            if (error.Source?.Contains("Network") == true ||
                error.ErrorType?.Contains("Http") == true ||
                error.ErrorType?.Contains("Network") == true ||
                error.Message?.Contains("网络") == true)
            {
                return "network";
            }

            if (error.Source?.Contains("System") == true ||
                error.ErrorType?.Contains("System") == true ||
                error.Message?.Contains("系统") == true)
            {
                return "system";
            }

            // 默认为应用程序类别
            return "application";
        }

        /// <summary>
        /// 根据错误信息确定告警级别
        /// </summary>
        private string GetErrorSeverity(SystemError error)
        {
            // 根据错误类型和消息确定告警级别
            if (error.ErrorType?.Contains("Exception") == true)
            {
                if (error.Message?.Contains("OutOfMemory") == true ||
                    error.Message?.Contains("Critical") == true ||
                    error.Message?.Contains("Fatal") == true)
                {
                    return "critical";
                }

                return "error";
            }

            if (error.StatusCode.HasValue)
            {
                if (error.StatusCode >= 500)
                {
                    return "error";
                }

                if (error.StatusCode >= 400)
                {
                    return "warning";
                }
            }

            return "warning";
        }

        #endregion
    }
}