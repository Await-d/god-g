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
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Content.VOs;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Content;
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

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routeExecutionService">路由执行服务</param>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="logger">日志记录器</param>
    public RouteService(
        IRouteExecutionService routeExecutionService,
        ICustomRouteService customRouteService,
        ILogger<RouteService> logger)
    {
        _routeExecutionService = routeExecutionService;
        _customRouteService = customRouteService;
        _logger = logger;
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
}