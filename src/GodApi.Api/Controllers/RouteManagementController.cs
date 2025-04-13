using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses.Routes;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Content;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers;

/// <summary>
/// 路由管理控制器 - 提供获取路由列表等API
/// </summary>
[ApiController]
[Route("api/route-management")]
[Authorize]
public class RouteManagementController : ControllerBase
{
    private readonly ICustomRouteService _customRouteService;
    private readonly ILogger<RouteManagementController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="logger">日志记录器</param>
    public RouteManagementController(
        ICustomRouteService customRouteService,
        ILogger<RouteManagementController> logger)
    {
        _customRouteService = customRouteService;
        _logger = logger;
    }

    /// <summary>
    /// 获取路由列表
    /// </summary>
    /// <param name="searchTerm">搜索词</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<PaginatedList<CustomRouteDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoutes(
        [FromQuery] string searchTerm = null,
        [FromQuery] string responseType = null,
        [FromQuery] string targetType = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] bool includeInactive = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取当前用户ID
            var userId = (Guid?)null;
            if (User.Identity?.IsAuthenticated == true &&
                Guid.TryParse(User.FindFirst("sub")?.Value, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            // 转换响应类型和目标类型参数
            CustomRouteResponseType? responseTypeEnum = null;
            if (!string.IsNullOrEmpty(responseType) && Enum.TryParse<CustomRouteResponseType>(responseType, out var parsedResponseType))
            {
                responseTypeEnum = parsedResponseType;
            }

            CustomRouteTargetType? targetTypeEnum = null;
            if (!string.IsNullOrEmpty(targetType) && Enum.TryParse<CustomRouteTargetType>(targetType, out var parsedTargetType))
            {
                targetTypeEnum = parsedTargetType;
            }

            // 搜索路由
            var (routes, totalCount) = await _customRouteService.SearchRoutesAsync(
                searchTerm,
                userId,
                responseTypeEnum,
                targetTypeEnum,
                categoryId,
                includeInactive,
                page,
                pageSize,
                cancellationToken);

            // 构造分页响应
            var result = new PaginatedList<CustomRouteDto>
            {
                Items = routes,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Ok(ApiResult<PaginatedList<CustomRouteDto>>.CreateSuccess(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由列表失败");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<PaginatedList<CustomRouteDto>>.CreateFail("获取路由列表失败: " + ex.Message, 500));
        }
    }

    /// <summary>
    /// 获取当前用户的路由列表
    /// </summary>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    [HttpGet("my-routes")]
    [ProducesResponseType(typeof(ApiResult<List<CustomRouteDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyRoutes(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取当前用户ID
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized(ApiResult<List<CustomRouteDto>>.CreateFail("用户未登录", 401));
            }

            if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var userId))
            {
                return BadRequest(ApiResult<List<CustomRouteDto>>.CreateFail("用户ID格式无效", 400));
            }

            // 获取用户的路由
            var routes = await _customRouteService.GetUserRoutesAsync(userId, includeInactive, cancellationToken);

            return Ok(ApiResult<List<CustomRouteDto>>.CreateSuccess(routes));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取用户路由列表失败");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<List<CustomRouteDto>>.CreateFail("获取用户路由列表失败: " + ex.Message, 500));
        }
    }

    /// <summary>
    /// 检查路径是否存在
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="excludeId">排除的路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    [HttpGet("path-exists")]
    [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> PathExists(
        [FromQuery] string path,
        [FromQuery] Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(path))
            {
                return BadRequest(ApiResult<bool>.CreateFail("路径不能为空", 400));
            }

            var exists = await _customRouteService.PathExistsAsync(path, excludeId, cancellationToken);

            return Ok(ApiResult<bool>.CreateSuccess(exists));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查路径存在性失败: {Path}", path);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<bool>.CreateFail("检查路径存在性失败: " + ex.Message, 500));
        }
    }
}

/// <summary>
/// 分页列表响应
/// </summary>
/// <typeparam name="T">列表项类型</typeparam>
public class PaginatedList<T>
{
    /// <summary>
    /// 列表项
    /// </summary>
    public List<T> Items { get; set; } = new List<T>();

    /// <summary>
    /// 当前页码
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// 每页大小
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 总记录数
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 总页数
    /// </summary>
    public int TotalPages { get; set; }
}