// // ******************************************************************
// //       /\ /|       @file       FreeRouteApplicationService.cs
// //       \ V/        @brief      免费路由应用服务
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Common;
using GodApi.Application.Content.DTOs;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Content;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Content.Services;

/// <summary>
/// 免费路由应用服务接口
/// </summary>
public interface IFreeRouteApplicationService : IApplicationService
{
    /// <summary>
    /// 配置免费路由
    /// </summary>
    /// <param name="createDto">配置请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配置结果</returns>
    Task<FreeRouteQuotaDto> ConfigureFreeRouteAsync(
        CreateFreeRouteQuotaDto createDto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="updateDto">更新请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新结果</returns>
    Task<FreeRouteQuotaDto> UpdateFreeRouteQuotaAsync(
        Guid routeId,
        UpdateFreeRouteQuotaDto updateDto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 移除免费路由配置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功</returns>
    Task<bool> RemoveFreeRouteConfigurationAsync(
        Guid routeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取免费路由配置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配置信息</returns>
    Task<FreeRouteQuotaDto?> GetFreeRouteConfigurationAsync(
        Guid routeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额检查结果</returns>
    Task<QuotaCheckResultDto> CheckQuotaAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 记录免费路由使用
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="requestMethod">请求方法</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="responseStatus">响应状态</param>
    /// <param name="responseTime">响应时间</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RecordUsageAsync(
        Guid routeId,
        string ipAddress,
        string requestMethod,
        string requestPath,
        int responseStatus,
        long responseTime,
        string? userAgent = null,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取使用统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用统计</returns>
    Task<RouteUsageStatisticsDto> GetUsageStatisticsAsync(
        Guid routeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有免费路由
    /// </summary>
    /// <param name="isActive">是否仅查询激活的</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>免费路由列表</returns>
    Task<IEnumerable<FreeRouteQuotaDto>> GetAllFreeRoutesAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取使用历史记录
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用历史</returns>
    Task<PagedResultDto<FreeRouteUsageDto>> GetUsageHistoryAsync(
        FreeRouteUsageQueryDto queryDto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量配置免费路由
    /// </summary>
    /// <param name="batchDto">批量配置请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配置结果</returns>
    Task<BatchOperationResultDto> BatchConfigureFreeRoutesAsync(
        BatchConfigureFreeRoutesDto batchDto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 重置配额计数器
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="resetType">重置类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功</returns>
    Task<bool> ResetQuotaCountersAsync(
        Guid routeId,
        QuotaResetTypeDto resetType,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 免费路由应用服务实现
/// </summary>
/// <remarks>
/// 提供免费路由管理的应用层服务，包括配额配置、使用记录和统计分析。
/// 实现事务管理、错误处理和业务逻辑编排。
/// </remarks>
public class FreeRouteApplicationService : IFreeRouteApplicationService
{
    private readonly IFreeRouteService _freeRouteService;
    private readonly ICustomRouteRepository _customRouteRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FreeRouteApplicationService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="freeRouteService">免费路由领域服务</param>
    /// <param name="customRouteRepository">自定义路由仓储</param>
    /// <param name="mapper">对象映射器</param>
    /// <param name="unitOfWork">工作单元</param>
    /// <param name="logger">日志记录器</param>
    public FreeRouteApplicationService(
        IFreeRouteService freeRouteService,
        ICustomRouteRepository customRouteRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        ILogger<FreeRouteApplicationService> logger)
    {
        _freeRouteService = freeRouteService ?? throw new ArgumentNullException(nameof(freeRouteService));
        _customRouteRepository = customRouteRepository ?? throw new ArgumentNullException(nameof(customRouteRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<FreeRouteQuotaDto> ConfigureFreeRouteAsync(
        CreateFreeRouteQuotaDto createDto,
        CancellationToken cancellationToken = default)
    {
        // 验证输入参数
        ValidateDto(createDto);

        try
        {
            var transactionId = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // 检查路由是否存在
                var route = await _customRouteRepository.GetByIdAsync(createDto.RouteId, cancellationToken);
                if (route == null)
                {
                    throw new ArgumentException($"路由ID {createDto.RouteId} 不存在");
                }

                // 检查路由是否已配置为免费路由
                var existingQuota = await _freeRouteService.GetFreeRouteConfigurationAsync(createDto.RouteId, cancellationToken);
                if (existingQuota != null)
                {
                    throw new GodApi.Domain.Models.Technical.Exceptions.BusinessRuleViolationException($"路由 {createDto.RouteId} 已配置为免费路由");
                }

                // 配置免费路由
                var quota = await _freeRouteService.ConfigureFreeRouteAsync(
                    createDto.RouteId,
                    createDto.DailyLimit,
                    createDto.WeeklyLimit,
                    createDto.MonthlyLimit,
                    createDto.IpDailyLimit,
                    createDto.RequireAuth,
                    cancellationToken);

                await _unitOfWork.CommitTransactionAsync(transactionId, cancellationToken);

                var result = _mapper.Map<FreeRouteQuotaDto>(quota);
                result.RouteName = route.Name;
                result.RoutePath = route.Path;

                _logger.LogInformation("成功配置免费路由 - RouteId: {RouteId}, RouteName: {RouteName}", 
                    createDto.RouteId, route.Name);

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(transactionId, cancellationToken);
                throw;
            }
        }
        catch (Exception ex) when (!(ex is GodApi.Domain.Models.Technical.Exceptions.DomainException || ex is ArgumentException))
        {
            _logger.LogError(ex, "配置免费路由时发生未预期错误 - RouteId: {RouteId}", createDto.RouteId);
            throw new ApplicationException("配置免费路由失败，请稍后重试");
        }
    }

    /// <inheritdoc />
    public async Task<FreeRouteQuotaDto> UpdateFreeRouteQuotaAsync(
        Guid routeId,
        UpdateFreeRouteQuotaDto updateDto,
        CancellationToken cancellationToken = default)
    {
        ValidateDto(updateDto);

        try
        {
            var transactionId = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // 检查配额是否存在
                var existingQuota = await _freeRouteService.GetFreeRouteConfigurationAsync(routeId, cancellationToken);
                if (existingQuota == null)
                {
                    throw new ArgumentException($"路由 {routeId} 的免费路由配额配置不存在");
                }

                // 更新配额
                await _freeRouteService.UpdateFreeRouteQuotaAsync(
                    routeId,
                    updateDto.DailyLimit,
                    updateDto.WeeklyLimit,
                    updateDto.MonthlyLimit,
                    updateDto.IpDailyLimit,
                    updateDto.RequireAuth,
                    updateDto.IsActive,
                    cancellationToken);

                await _unitOfWork.CommitTransactionAsync(transactionId, cancellationToken);

                // 获取更新后的配额
                var updatedQuota = await _freeRouteService.GetFreeRouteConfigurationAsync(routeId, cancellationToken);
                var result = _mapper.Map<FreeRouteQuotaDto>(updatedQuota);

                // 补充路由信息
                var route = await _customRouteRepository.GetByIdAsync(routeId, cancellationToken);
                if (route != null)
                {
                    result.RouteName = route.Name;
                    result.RoutePath = route.Path;
                }

                _logger.LogInformation("成功更新免费路由配额 - RouteId: {RouteId}", routeId);

                return result;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(transactionId, cancellationToken);
                throw;
            }
        }
        catch (Exception ex) when (!(ex is GodApi.Domain.Models.Technical.Exceptions.DomainException || ex is ArgumentException))
        {
            _logger.LogError(ex, "更新免费路由配额时发生未预期错误 - RouteId: {RouteId}", routeId);
            throw new ApplicationException("更新免费路由配额失败，请稍后重试");
        }
    }

    /// <inheritdoc />
    public async Task<bool> RemoveFreeRouteConfigurationAsync(
        Guid routeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var transactionId = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                await _freeRouteService.RemoveFreeRouteConfigurationAsync(routeId, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(transactionId, cancellationToken);

                _logger.LogInformation("成功移除免费路由配置 - RouteId: {RouteId}", routeId);
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(transactionId, cancellationToken);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "移除免费路由配置时发生错误 - RouteId: {RouteId}", routeId);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<FreeRouteQuotaDto?> GetFreeRouteConfigurationAsync(
        Guid routeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var quota = await _freeRouteService.GetFreeRouteConfigurationAsync(routeId, cancellationToken);
            if (quota == null)
            {
                return null;
            }

            var result = _mapper.Map<FreeRouteQuotaDto>(quota);

            // 补充路由信息
            var route = await _customRouteRepository.GetByIdAsync(routeId, cancellationToken);
            if (route != null)
            {
                result.RouteName = route.Name;
                result.RoutePath = route.Path;
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由配置时发生错误 - RouteId: {RouteId}", routeId);
            throw new ApplicationException("获取免费路由配置失败");
        }
    }

    /// <inheritdoc />
    public async Task<QuotaCheckResultDto> CheckQuotaAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        try
        {
            var result = await _freeRouteService.CheckQuotaAsync(routeId, ipAddress, userId, cancellationToken);
            return _mapper.Map<QuotaCheckResultDto>(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查免费路由配额时发生错误 - RouteId: {RouteId}, IP: {IpAddress}", routeId, ipAddress);
            throw new ApplicationException("检查配额失败");
        }
    }

    /// <inheritdoc />
    public async Task RecordUsageAsync(
        Guid routeId,
        string ipAddress,
        string requestMethod,
        string requestPath,
        int responseStatus,
        long responseTime,
        string? userAgent = null,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _freeRouteService.RecordUsageAsync(
                routeId,
                ipAddress,
                requestMethod,
                requestPath,
                responseStatus,
                responseTime,
                userAgent,
                userId,
                cancellationToken);
        }
        catch (Exception ex)
        {
            // 记录使用失败不应影响主流程，仅记录日志
            _logger.LogWarning(ex, "记录免费路由使用失败 - RouteId: {RouteId}, IP: {IpAddress}", routeId, ipAddress);
        }
    }

    /// <inheritdoc />
    public async Task<RouteUsageStatisticsDto> GetUsageStatisticsAsync(
        Guid routeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var statistics = await _freeRouteService.GetUsageStatisticsAsync(routeId, cancellationToken);
            var result = _mapper.Map<RouteUsageStatisticsDto>(statistics);

            // 补充路由信息
            var route = await _customRouteRepository.GetByIdAsync(routeId, cancellationToken);
            if (route != null)
            {
                result.RouteName = route.Name;
                result.RoutePath = route.Path;
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由使用统计时发生错误 - RouteId: {RouteId}", routeId);
            throw new ApplicationException("获取使用统计失败");
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<FreeRouteQuotaDto>> GetAllFreeRoutesAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var quotas = await _freeRouteService.GetAllFreeRoutesAsync(isActive, cancellationToken);
            var results = new List<FreeRouteQuotaDto>();

            foreach (var quota in quotas)
            {
                var result = _mapper.Map<FreeRouteQuotaDto>(quota);

                // 补充路由信息
                var route = await _customRouteRepository.GetByIdAsync(quota.RouteId, cancellationToken);
                if (route != null)
                {
                    result.RouteName = route.Name;
                    result.RoutePath = route.Path;
                }

                results.Add(result);
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有免费路由时发生错误");
            throw new ApplicationException("获取免费路由列表失败");
        }
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<FreeRouteUsageDto>> GetUsageHistoryAsync(
        FreeRouteUsageQueryDto queryDto,
        CancellationToken cancellationToken = default)
    {
        ValidateDto(queryDto);

        try
        {
            var result = await _freeRouteService.GetUsageHistoryAsync(
                queryDto.RouteId,
                queryDto.StartTime,
                queryDto.EndTime,
                queryDto.IpAddress,
                queryDto.PageSize,
                queryDto.PageNumber,
                cancellationToken);

            var usageDtos = new List<FreeRouteUsageDto>();
            var route = await _customRouteRepository.GetByIdAsync(queryDto.RouteId, cancellationToken);

            foreach (var usage in result.Items)
            {
                var usageDto = _mapper.Map<FreeRouteUsageDto>(usage);
                if (route != null)
                {
                    usageDto.RouteName = route.Name;
                    usageDto.RoutePath = route.Path;
                }
                usageDtos.Add(usageDto);
            }

            return new PagedResultDto<FreeRouteUsageDto>
            {
                Items = usageDtos,
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由使用历史时发生错误 - RouteId: {RouteId}", queryDto.RouteId);
            throw new ApplicationException("获取使用历史失败");
        }
    }

    /// <inheritdoc />
    public async Task<BatchOperationResultDto> BatchConfigureFreeRoutesAsync(
        BatchConfigureFreeRoutesDto batchDto,
        CancellationToken cancellationToken = default)
    {
        ValidateDto(batchDto);

        var results = new List<BatchOperationItemResultDto>();
        var successCount = 0;

        var transactionId = await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            foreach (var item in batchDto.Items)
            {
                try
                {
                    var quota = await _freeRouteService.ConfigureFreeRouteAsync(
                        item.RouteId,
                        item.DailyLimit,
                        item.WeeklyLimit,
                        item.MonthlyLimit,
                        item.IpDailyLimit,
                        item.RequireAuth,
                        cancellationToken);

                    results.Add(new BatchOperationItemResultDto
                    {
                        Id = item.RouteId,
                        IsSuccess = true,
                        Message = "配置成功"
                    });

                    successCount++;
                    _logger.LogInformation("批量配置免费路由成功 - RouteId: {RouteId}", item.RouteId);
                }
                catch (Exception ex)
                {
                    results.Add(new BatchOperationItemResultDto
                    {
                        Id = item.RouteId,
                        IsSuccess = false,
                        Message = ex.Message
                    });

                    _logger.LogWarning(ex, "批量配置免费路由失败 - RouteId: {RouteId}", item.RouteId);
                }
            }

            await _unitOfWork.CommitTransactionAsync(transactionId, cancellationToken);

            return new BatchOperationResultDto
            {
                TotalCount = batchDto.Items.Count,
                SuccessCount = successCount,
                FailedCount = batchDto.Items.Count - successCount,
                Items = results
            };
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(transactionId, cancellationToken);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> ResetQuotaCountersAsync(
        Guid routeId,
        QuotaResetTypeDto resetType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var transactionId = await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var domainResetType = _mapper.Map<QuotaResetType>(resetType);
                await _freeRouteService.ResetQuotaCountersAsync(routeId, domainResetType, cancellationToken);

                await _unitOfWork.CommitTransactionAsync(transactionId, cancellationToken);

                _logger.LogInformation("成功重置配额计数器 - RouteId: {RouteId}, ResetType: {ResetType}", 
                    routeId, resetType);

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(transactionId, cancellationToken);
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重置配额计数器时发生错误 - RouteId: {RouteId}", routeId);
            return false;
        }
    }

    #region 私有方法

    /// <summary>
    /// 验证DTO有效性
    /// </summary>
    /// <param name="dto">DTO对象</param>
    private static void ValidateDto(object dto)
    {
        if (dto == null)
        {
            throw new ArgumentNullException(nameof(dto));
        }

        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();

        if (!Validator.TryValidateObject(dto, context, results, true))
        {
            var errors = string.Join("; ", results.Select(r => r.ErrorMessage));
            throw new ValidationException($"数据验证失败: {errors}");
        }
    }

    #endregion
}

/// <summary>
/// 批量配置免费路由请求DTO
/// </summary>
public class BatchConfigureFreeRoutesDto
{
    /// <summary>
    /// 配置项列表
    /// </summary>
    [Required]
    public List<CreateFreeRouteQuotaDto> Items { get; set; } = new();
}

/// <summary>
/// 批量操作结果DTO
/// </summary>
public class BatchOperationResultDto
{
    /// <summary>
    /// 总数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 成功数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 失败数量
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// 操作结果明细
    /// </summary>
    public List<BatchOperationItemResultDto> Items { get; set; } = new();
}

/// <summary>
/// 批量操作项结果DTO
/// </summary>
public class BatchOperationItemResultDto
{
    /// <summary>
    /// 项目ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 配额重置类型DTO
/// </summary>
public enum QuotaResetTypeDto
{
    /// <summary>
    /// 每日重置
    /// </summary>
    Daily,

    /// <summary>
    /// 每周重置
    /// </summary>
    Weekly,

    /// <summary>
    /// 每月重置
    /// </summary>
    Monthly
}