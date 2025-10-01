// // ******************************************************************
// //       /\ /|       @file       RouteService.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 21:03
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-19 11:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Content.VOs;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Services.Content;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Content.Services;

/// <summary>
/// 路由服务实现，处理路由相关的业务逻辑
/// </summary>
public class RouteService : IRouteService
{
    private readonly ICustomRouteService _customRouteService;
    private readonly ILogger<RouteService> _logger;
    private readonly IRouteExecutionService _routeExecutionService;
    private readonly IFreeRouteService _freeRouteService;
    private readonly IMapper _mapper;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routeExecutionService">路由执行服务</param>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="freeRouteService">免费路由服务</param>
    /// <param name="mapper">对象映射器</param>
    /// <param name="logger">日志记录器</param>
    public RouteService(
        IRouteExecutionService routeExecutionService,
        ICustomRouteService customRouteService,
        IFreeRouteService freeRouteService,
        IMapper mapper,
        ILogger<RouteService> logger)
    {
        _routeExecutionService = routeExecutionService ?? throw new ArgumentNullException(nameof(routeExecutionService));
        _customRouteService = customRouteService ?? throw new ArgumentNullException(nameof(customRouteService));
        _freeRouteService = freeRouteService ?? throw new ArgumentNullException(nameof(freeRouteService));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 切换路由激活状态
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="isActive">是否激活</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的路由</returns>
    public async Task<CustomRouteDto> ToggleRouteActiveAsync(
        Guid id,
        Guid userId,
        bool isActive,
        CancellationToken cancellationToken)
    {
        try
        {
            // 检查路由是否存在
            var route = await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
            if (route == null) throw new KeyNotFoundException($"找不到ID为 {id} 的路由");

            // 根据目标状态调用相应方法
            bool result;
            if (isActive)
            {
                result = await _customRouteService.ActivateRouteAsync(id, userId, cancellationToken);
                if (result) _logger.LogInformation("用户 {UserId} 激活了路由 {RouteId}", userId, id);
            }
            else
            {
                result = await _customRouteService.DeactivateRouteAsync(id, userId, cancellationToken);
                if (result) _logger.LogInformation("用户 {UserId} 禁用了路由 {RouteId}", userId, id);
            }

            if (!result) throw new InvalidOperationException($"切换路由状态失败，可能是权限不足");

            // 返回更新后的路由
            return await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "用户 {UserId} 无权切换路由 {RouteId} 的状态", userId, id);
            throw;
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "切换路由状态失败: 找不到路由 {RouteId}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "切换路由状态时发生错误 {RouteId}, {IsActive}", id, isActive);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<(List<CustomRouteDto> Routes, int TotalCount)> GetRouteListAsync(
        string name,
        Guid? userId,
        int page,
        int pageSize,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var searchResult = await _customRouteService.SearchRoutesAsync(
            name,
            userId,
            null,            // responseType
            null,            // targetType
            null,            // categoryId
            includeInactive, // 使用传入的includeInactive参数
            page,
            pageSize,
            cancellationToken);

        return (searchResult.Routes, searchResult.TotalCount);
    }

    /// <inheritdoc />
    public async Task<bool> CheckPathExistsAsync(
        string path,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(path)) throw new ArgumentException("路径不能为空", nameof(path));

        return await _customRouteService.PathExistsAsync(path, excludeId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<RouteResultDto> ExecuteRouteAsync(
        string path,
        Dictionary<string, string> parameters,
        Guid? userId,
        string ipAddress,
        string userAgent,
        string referrer,
        CancellationToken cancellationToken)
    {
        return await _routeExecutionService.ExecuteRouteAsync(
            path,
            parameters,
            userId,
            ipAddress,
            userAgent,
            referrer,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<CustomRouteDto> GetRouteByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var route = await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
        if (route == null) throw new KeyNotFoundException($"找不到ID为 {id} 的路由");

        return route;
    }

    /// <inheritdoc />
    public async Task<bool> CheckRouteAccessAsync(
        Guid id,
        Guid? userId,
        string ipAddress,
        string token,
        string password,
        string referrer,
        CancellationToken cancellationToken)
    {
        return await _routeExecutionService.CheckRouteAccessAsync(
            id,
            userId,
            ipAddress,
            token,
            password,
            referrer,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<CustomRouteDto> CreateRouteAsync(
        Guid userId,
        CreateCustomRouteDto createDto,
        CancellationToken cancellationToken)
    {
        // 检查路径是否已存在
        var pathExists = await _customRouteService.PathExistsAsync(createDto.Path, null, cancellationToken);
        if (pathExists) throw new InvalidOperationException($"路径 '{createDto.Path}' 已被使用");

        // 创建路由
        var createdRoute = await _customRouteService.CreateRouteAsync(userId, createDto, cancellationToken);
        _logger.LogInformation("用户 {UserId} 创建了路由 {RouteId}: {RoutePath}", userId, createdRoute.Id, createdRoute.Path);

        return createdRoute;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken)
    {
        // 首先检查路由是否存在
        var route = await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
        if (route == null) throw new KeyNotFoundException($"找不到ID为 {id} 的路由");

        // 调用服务删除路由
        var result = await _customRouteService.DeleteRouteAsync(id, userId, cancellationToken);
        if (result)
            _logger.LogInformation("用户 {UserId} 成功删除了路由 {RouteId}", userId, id);
        else
            _logger.LogWarning("用户 {UserId} 尝试删除路由 {RouteId} 失败", userId, id);

        return result;
    }

    /// <inheritdoc />
    public async Task<CustomRouteDto> UpdateRouteAsync(
        Guid id,
        Guid userId,
        UpdateCustomRouteDto updateDto,
        CancellationToken cancellationToken)
    {
        // 检查路由是否存在
        var existingRoute = await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
        if (existingRoute == null) throw new KeyNotFoundException($"找不到ID为 {id} 的路由");

        // 检查路径是否与其他路由冲突
        if (updateDto.Path != existingRoute.Path)
        {
            var pathExists = await _customRouteService.PathExistsAsync(updateDto.Path, id, cancellationToken);
            if (pathExists) throw new InvalidOperationException($"路径 '{updateDto.Path}' 已被使用");
        }

        // 更新路由
        var updatedRoute = await _customRouteService.UpdateRouteAsync(id, userId, updateDto, cancellationToken);
        _logger.LogInformation("用户 {UserId} 更新了路由 {RouteId}: {RoutePath}", userId, updatedRoute.Id, updatedRoute.Path);

        return updatedRoute;
    }

    /// <summary>
    /// 将DTO映射为响应模型
    /// </summary>
    public RouteExecuteResponseVo MapRouteResultToResponseObject(RouteResultDto dto)
    {
        return new RouteExecuteResponseVo
        {
            RouteId = dto.RouteId,
            Path = dto.Path,
            ResponseType = dto.ResponseType,
            ResponseTypeName = dto.ResponseType.ToString(),
            ContentType = dto.ContentType ?? "text/plain",
            Content = dto.Content ?? string.Empty,
            FilePaths = dto.FilePaths ?? new List<string>(),
            RedirectUrl = dto.RedirectUrl ?? string.Empty,
            JsonData = dto.JsonData != null ? JsonSerializer.Deserialize<object>(dto.JsonData) : null,
            IsFromCache = dto.IsFromCache,
            ExecutionTimeMs = dto.ExecutionTimeMs
        };
    }

    /// <summary>
    /// 提取用户ID
    /// </summary>
    public Guid? ExtractUserIdFromClaims(IEnumerable<Claim> userClaims)
    {
        if (userClaims == null || !userClaims.Any()) return null;

        var userIdClaim = userClaims.FirstOrDefault(c => c.Type == "sub") ??
                          userClaims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var parsedUserId)) return parsedUserId;

        return null;
    }

    #region 免费路由管理功能

    /// <inheritdoc />
    public async Task<FreeRouteQuotaDto> ConfigureFreeRouteAsync(
        Guid routeId,
        Guid userId,
        CreateFreeRouteQuotaDto createDto,
        CancellationToken cancellationToken)
    {
        try
        {
            // 验证路由是否存在和用户权限
            var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
            if (route == null)
            {
                throw new KeyNotFoundException($"找不到ID为 {routeId} 的路由");
            }

            // 验证用户权限（只能配置自己创建的路由）
            if (route.UserId != userId)
            {
                throw new UnauthorizedAccessException("只能配置自己创建的路由为免费路由");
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

            var quotaDto = _mapper.Map<FreeRouteQuotaDto>(quota);
            quotaDto.RouteName = route.Name;
            quotaDto.RoutePath = route.Path;

            _logger.LogInformation("用户 {UserId} 为路由 {RouteId} 配置了免费路由", userId, routeId);

            return quotaDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "配置免费路由失败 - RouteId: {RouteId}, UserId: {UserId}", routeId, userId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<FreeRouteQuotaDto> UpdateFreeRouteQuotaAsync(
        Guid routeId,
        Guid userId,
        UpdateFreeRouteQuotaDto updateDto,
        CancellationToken cancellationToken)
    {
        try
        {
            // 验证路由权限
            var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
            if (route == null)
            {
                throw new KeyNotFoundException($"找不到ID为 {routeId} 的路由");
            }

            if (route.UserId != userId)
            {
                throw new UnauthorizedAccessException("只能更新自己创建的路由的免费配额");
            }

            // 更新免费路由配额
            await _freeRouteService.UpdateFreeRouteQuotaAsync(
                routeId,
                updateDto.DailyLimit,
                updateDto.WeeklyLimit,
                updateDto.MonthlyLimit,
                updateDto.IpDailyLimit,
                updateDto.RequireAuth,
                updateDto.IsActive,
                cancellationToken);

            // 获取更新后的配额
            var quota = await _freeRouteService.GetFreeRouteConfigurationAsync(routeId, cancellationToken);
            if (quota == null)
            {
                throw new InvalidOperationException("更新后无法找到免费路由配额配置");
            }

            var quotaDto = _mapper.Map<FreeRouteQuotaDto>(quota);
            quotaDto.RouteName = route.Name;
            quotaDto.RoutePath = route.Path;

            _logger.LogInformation("用户 {UserId} 更新了路由 {RouteId} 的免费路由配额", userId, routeId);

            return quotaDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新免费路由配额失败 - RouteId: {RouteId}, UserId: {UserId}", routeId, userId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> RemoveFreeRouteConfigurationAsync(
        Guid routeId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        try
        {
            // 验证路由权限
            var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
            if (route == null)
            {
                return false; // 路由不存在
            }

            if (route.UserId != userId)
            {
                throw new UnauthorizedAccessException("只能移除自己创建的路由的免费配额");
            }

            // 移除免费路由配置
            await _freeRouteService.RemoveFreeRouteConfigurationAsync(routeId, cancellationToken);

            _logger.LogInformation("用户 {UserId} 移除了路由 {RouteId} 的免费路由配置", userId, routeId);

            return true;
        }
        catch (UnauthorizedAccessException)
        {
            throw; // 重新抛出权限异常
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "移除免费路由配置失败 - RouteId: {RouteId}, UserId: {UserId}", routeId, userId);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<FreeRouteQuotaDto?> GetFreeRouteConfigurationAsync(
        Guid routeId,
        CancellationToken cancellationToken)
    {
        try
        {
            var quota = await _freeRouteService.GetFreeRouteConfigurationAsync(routeId, cancellationToken);
            if (quota == null)
            {
                return null;
            }

            var quotaDto = _mapper.Map<FreeRouteQuotaDto>(quota);

            // 获取路由基本信息
            var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
            if (route != null)
            {
                quotaDto.RouteName = route.Name;
                quotaDto.RoutePath = route.Path;
            }

            return quotaDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由配置失败 - RouteId: {RouteId}", routeId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<QuotaCheckResultDto> CheckFreeRouteQuotaAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _freeRouteService.CheckQuotaAsync(routeId, ipAddress, userId, cancellationToken);
            return _mapper.Map<QuotaCheckResultDto>(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查免费路由配额失败 - RouteId: {RouteId}, IP: {IpAddress}", routeId, ipAddress);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task RecordFreeRouteUsageAsync(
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
            // 记录使用失败不应该影响主要流程，仅记录警告日志
            _logger.LogWarning(ex, "记录免费路由使用失败 - RouteId: {RouteId}, IP: {IpAddress}", routeId, ipAddress);
        }
    }

    /// <inheritdoc />
    public async Task<RouteUsageStatisticsDto> GetFreeRouteUsageStatisticsAsync(
        Guid routeId,
        CancellationToken cancellationToken)
    {
        try
        {
            var statistics = await _freeRouteService.GetUsageStatisticsAsync(routeId, cancellationToken);
            var statisticsDto = _mapper.Map<RouteUsageStatisticsDto>(statistics);

            // 获取路由基本信息
            var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
            if (route != null)
            {
                statisticsDto.RouteName = route.Name;
                statisticsDto.RoutePath = route.Path;
            }

            return statisticsDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由使用统计失败 - RouteId: {RouteId}", routeId);
            throw;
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
            var quotaDtos = new List<FreeRouteQuotaDto>();

            foreach (var quota in quotas)
            {
                var quotaDto = _mapper.Map<FreeRouteQuotaDto>(quota);

                // 获取路由基本信息
                var route = await _customRouteService.GetRouteByIdAsync(quota.RouteId, cancellationToken);
                if (route != null)
                {
                    quotaDto.RouteName = route.Name;
                    quotaDto.RoutePath = route.Path;
                }

                quotaDtos.Add(quotaDto);
            }

            return quotaDtos;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有免费路由失败");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<FreeRouteUsageDto>> GetFreeRouteUsageHistoryAsync(
        FreeRouteUsageQueryDto queryDto,
        CancellationToken cancellationToken)
    {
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
            var route = await _customRouteService.GetRouteByIdAsync(queryDto.RouteId, cancellationToken);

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
            _logger.LogError(ex, "获取免费路由使用历史失败 - RouteId: {RouteId}", queryDto.RouteId);
            throw;
        }
    }

    #endregion
}