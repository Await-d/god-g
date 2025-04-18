using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Models.Requests.Routes;
using GodApi.Api.Models.Responses;
using GodApi.Api.Models.Responses.Routes;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace GodApi.Api.Controllers;

/// <summary>
/// 自定义路由控制器
/// </summary>
[ApiController]
[Route("api/routes")]
public class RouteController : ControllerBase
{
    private readonly IRouteExecutionService _routeExecutionService;
    private readonly ICustomRouteService _customRouteService;
    private readonly ILogger<RouteController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routeExecutionService">路由执行服务</param>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="logger">日志记录器</param>
    public RouteController(
        IRouteExecutionService routeExecutionService,
        ICustomRouteService customRouteService,
        ILogger<RouteController> logger)
    {
        _routeExecutionService = routeExecutionService;
        _customRouteService = customRouteService;
        _logger = logger;
    }

    /// <summary>
    /// 获取路由列表
    /// </summary>
    /// <param name="request">查询请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表及总数</returns>
    [HttpPost("list")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResult<PaginatedResponse<CustomRouteDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRouteList(
        [FromBody] RouteListRequestVo request,
        CancellationToken cancellationToken)
    {
        try
        {
            Guid? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var parsedUserId))
                {
                    userId = parsedUserId;
                }
            }

            var searchResult = await _customRouteService.SearchRoutesAsync(
                request.Name,
                userId,
                null, // responseType
                null, // targetType
                null, // categoryId
                false, // includeInactive
                request.Page,
                request.PageSize,
                cancellationToken);

            var routes = searchResult.Routes;
            var totalCount = searchResult.TotalCount;

            // 构建分页响应
            var response = new PaginatedResponse<CustomRouteDto>
            {
                Items = routes,
                Total = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
            };

            return Ok(ApiResult<PaginatedResponse<CustomRouteDto>>.CreateSuccess(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由列表异常");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<PaginatedResponse<CustomRouteDto>>.CreateFail("获取路由列表时发生内部错误", 500));
        }
    }

    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="excludeId">排除的路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在的结果</returns>
    [HttpGet("check-path")]
    [ProducesResponseType(typeof(ApiResult<dynamic>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckPathExists(
        [FromQuery] string path,
        [FromQuery] Guid? excludeId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(path))
        {
            return BadRequest(ApiResult<dynamic>.CreateFail("路径不能为空", 400));
        }

        try
        {
            var exists = await _customRouteService.PathExistsAsync(path, excludeId, cancellationToken);
            return Ok(ApiResult<dynamic>.CreateSuccess(new { exists }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查路径是否存在失败: {Path}", path);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<dynamic>.CreateFail("检查路径是否存在时发生内部错误", 500));
        }
    }

    /// <summary>
    /// 执行路由
    /// </summary>
    /// <param name="requestVo">路由执行请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由执行结果</returns>
    [HttpPost("execute")]
    [ProducesResponseType(typeof(ApiResult<RouteExecuteResponseVo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExecuteRoute(
        [FromBody] RouteExecuteRequestVo requestVo,
        CancellationToken cancellationToken)
    {
        try
        {
            // 获取请求相关信息
            Guid? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var parsedUserId))
                {
                    userId = parsedUserId;
                }
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = HttpContext.Request.Headers.UserAgent.ToString();
            var referrer = HttpContext.Request.Headers.Referer.ToString();

            // 如果请求中有密码参数，但没有在专用字段中提供，添加到参数字典
            if (requestVo.Parameters == null)
            {
                requestVo.Parameters = new System.Collections.Generic.Dictionary<string, string>();
            }

            if (!string.IsNullOrEmpty(requestVo.AccessPassword) &&
                !requestVo.Parameters.ContainsKey("password"))
            {
                requestVo.Parameters["password"] = requestVo.AccessPassword;
            }

            // 执行路由
            var result = await _routeExecutionService.ExecuteRouteAsync(
                requestVo.Path,
                requestVo.Parameters,
                userId,
                ipAddress,
                userAgent,
                referrer,
                cancellationToken);

            // 转换结果为响应模型
            var responseVo = MapToResponseVo(result);

            // 根据响应类型返回不同的结果
            switch (result.ResponseType)
            {
                case Domain.Models.Content.CustomRouteResponseType.Json:
                    return Content(result.Content ?? result.JsonData ?? "{}", "application/json");

                case Domain.Models.Content.CustomRouteResponseType.Html:
                    return Content(result.Content ?? "", "text/html");

                case Domain.Models.Content.CustomRouteResponseType.Text:
                    return Content(result.Content ?? "", "text/plain");

                case Domain.Models.Content.CustomRouteResponseType.Xml:
                    return Content(result.Content ?? "", "application/xml");

                // 对于媒体文件类型，通常由专门的接口处理
                case Domain.Models.Content.CustomRouteResponseType.Image:
                case Domain.Models.Content.CustomRouteResponseType.Video:
                case Domain.Models.Content.CustomRouteResponseType.Audio:
                case Domain.Models.Content.CustomRouteResponseType.FileStream:
                    // 返回标准响应，前端可根据需要获取文件
                    return Ok(ApiResult<RouteExecuteResponseVo>.CreateSuccess(responseVo));

                default:
                    return Ok(ApiResult<RouteExecuteResponseVo>.CreateSuccess(responseVo));
            }

            // 默认返回标准响应
            return Ok(ApiResult<RouteExecuteResponseVo>.CreateSuccess(responseVo));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "路由执行访问被拒绝: {Path}", requestVo.Path);
            return Unauthorized(ApiResult.CreateFail("访问被拒绝: " + ex.Message, 401));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "找不到路由: {Path}", requestVo.Path);
            return NotFound(ApiResult.CreateFail("找不到路由: " + ex.Message, 404));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "路由参数验证失败: {Path}", requestVo.Path);
            return BadRequest(ApiResult.CreateFail("参数验证失败: " + ex.Message, 400));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "路由执行异常: {Path}", requestVo.Path);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult.CreateFail("执行路由时发生内部错误", 500));
        }
    }

    /// <summary>
    /// 通过ID获取路由详情
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由详情</returns>
    [HttpGet("{id}")]
    [Authorize] // 需要登录才能查看路由详情
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRouteById(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var route = await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
            if (route == null)
            {
                return NotFound(ApiResult<CustomRouteDto>.CreateFail($"找不到ID为 {id} 的路由", 404));
            }

            return Ok(ApiResult<CustomRouteDto>.CreateSuccess(route));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由异常: {RouteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<CustomRouteDto>.CreateFail("获取路由详情时发生内部错误", 500));
        }
    }

    /// <summary>
    /// 检查路由访问权限
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="password">访问密码（可选）</param>
    /// <param name="token">访问令牌（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问检查结果</returns>
    [HttpGet("{id}/access-check")]
    [ProducesResponseType(typeof(ApiResult<dynamic>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CheckRouteAccess(
        Guid id,
        [FromQuery] string password,
        [FromQuery] string token,
        CancellationToken cancellationToken)
    {
        try
        {
            Guid? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var parsedUserId))
                {
                    userId = parsedUserId;
                }
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var referrer = HttpContext.Request.Headers.Referer.ToString();

            var hasAccess = await _routeExecutionService.CheckRouteAccessAsync(
                id,
                userId,
                ipAddress,
                token,
                password,
                referrer,
                cancellationToken);

            return Ok(ApiResult<dynamic>.CreateSuccess(new { hasAccess }));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "检查路由访问权限时找不到路由: {RouteId}", id);
            return NotFound(ApiResult<dynamic>.CreateFail("找不到路由: " + ex.Message, 404));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查路由访问权限异常: {RouteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<dynamic>.CreateFail("检查路由访问权限时发生内部错误", 500));
        }
    }

    /// <summary>
    /// 创建自定义路由
    /// </summary>
    /// <param name="requestVo">创建路由请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的路由</returns>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateRoute(
        [FromBody] CreateRouteRequestVo requestVo,
        CancellationToken cancellationToken)
    {
        try
        {
            // 确保用户已登录
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized(ApiResult<CustomRouteDto>.CreateFail("用户未登录", 401));
            }

            // 使用多种方式尝试获取用户ID
            Guid userId;
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out userId))
            {
                _logger.LogWarning("无法从令牌中获取用户ID，当前令牌信息: {@Claims}",
                    User.Claims.Select(c => new { Type = c.Type, Value = c.Value }));
                return Unauthorized(ApiResult<CustomRouteDto>.CreateFail("无法验证用户身份", 401));
            }

            // 检查路径是否已存在
            var pathExists = await _customRouteService.PathExistsAsync(requestVo.Path, null, cancellationToken);
            if (pathExists)
            {
                return Conflict(ApiResult<CustomRouteDto>.CreateFail($"路径 '{requestVo.Path}' 已被使用", 409));
            }

            // 转换请求到DTO
            var createDto = new CreateCustomRouteDto
            {
                Name = requestVo.Name,
                Path = requestVo.Path,
                ResponseType = requestVo.ResponseType,
                TargetType = requestVo.TargetType,
                CategoryId = requestVo.CategoryId,
                TargetUrl = requestVo.TargetUrl,
                Content = requestVo.Content,
                IsRandom = requestVo.IsRandom,
                CacheSeconds = requestVo.CacheSeconds,
                AccessControl = requestVo.AccessControl,
                AccessPassword = requestVo.AccessPassword,
                AccessLimit = requestVo.AccessLimit,
                ResponseTemplate = requestVo.ResponseTemplate,
                IsActive = requestVo.IsActive,
                Parameters = requestVo.Parameters?.Select(p => new CreateCustomRouteParameterDto
                {
                    Name = p.Name,
                    Type = (Domain.Models.Content.RouteParameterType)Enum.Parse(typeof(Domain.Models.Content.RouteParameterType), p.Type.ToString()),
                    DefaultValue = p.DefaultValue,
                    IsRequired = p.IsRequired,
                    ValidationRule = p.ValidationRule,
                    Description = p.Description,
                    SortOrder = 0
                }).ToList() ?? new List<CreateCustomRouteParameterDto>()
            };

            // 添加过滤器
            if (requestVo.Filter != null)
            {
                createDto.Filter = new CreateCustomRouteFilterDto
                {
                    FileTypeFilter = requestVo.Filter.FileTypeFilter,
                    FileNameFilter = requestVo.Filter.FileNameFilter,
                    TagFilter = requestVo.Filter.TagFilter,
                    MinSize = requestVo.Filter.MinSize,
                    MaxSize = requestVo.Filter.MaxSize,
                    MinCreatedAt = requestVo.Filter.MinCreatedAt,
                    MaxCreatedAt = requestVo.Filter.MaxCreatedAt,
                    MaxResults = requestVo.Filter.MaxResults,
                    OrderBy = requestVo.Filter.OrderBy,
                    IsAscending = requestVo.Filter.IsAscending
                };
            }

            // 添加响应策略
            if (requestVo.ResponseStrategy != null)
            {
                createDto.ResponseStrategy = new CreateCustomRouteResponseStrategyDto
                {
                    SelectionStrategy = requestVo.ResponseStrategy.SelectionStrategy,
                    EnsureDistinct = requestVo.ResponseStrategy.EnsureDistinct,
                    UseWeightedRandom = requestVo.ResponseStrategy.UseWeightedRandom,
                    WeightField = requestVo.ResponseStrategy.WeightField,
                    RotationIntervalSeconds = requestVo.ResponseStrategy.RotationIntervalSeconds,
                    CacheDurationSeconds = requestVo.ResponseStrategy.CacheDurationSeconds,
                    CacheKey = requestVo.ResponseStrategy.CacheKey,
                    SupportPagination = requestVo.ResponseStrategy.SupportPagination,
                    DefaultPageSize = requestVo.ResponseStrategy.DefaultPageSize.HasValue ? requestVo.ResponseStrategy.DefaultPageSize.Value : 10,
                    UsePopularityBased = requestVo.ResponseStrategy.UsePopularityBased,
                    PopularityField = requestVo.ResponseStrategy.PopularityField,
                    TimeSpecificRules = requestVo.ResponseStrategy.TimeSpecificRules,
                    UseSeasonalRules = requestVo.ResponseStrategy.UseSeasonalRules,
                    SeasonalRulesConfig = requestVo.ResponseStrategy.SeasonalRulesConfig,
                    SessionSticky = requestVo.ResponseStrategy.SessionSticky,
                    UserSticky = requestVo.ResponseStrategy.UserSticky
                };
            }

            // 创建路由
            var createdRoute = await _customRouteService.CreateRouteAsync(userId, createDto, cancellationToken);

            _logger.LogInformation("用户 {UserId} 创建了路由 {RouteId}: {RoutePath}", userId, createdRoute.Id, createdRoute.Path);

            // 返回创建的路由
            var successResult = ApiResult<CustomRouteDto>.CreateSuccess(createdRoute, "路由创建成功");
            return CreatedAtAction(nameof(GetRouteById), new { id = createdRoute.Id }, successResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建路由失败: {RouteNameOrPath}", requestVo.Name ?? requestVo.Path);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<CustomRouteDto>.CreateFail("创建路由时发生内部错误: " + ex.Message, 500));
        }
    }

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteRoute(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            // 确保用户已登录
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized(ApiResult<bool>.CreateFail("用户未登录", 401));
            }

            // 获取用户ID
            Guid userId;
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out userId))
            {
                _logger.LogWarning("无法从令牌中获取用户ID，当前令牌信息: {@Claims}",
                    User.Claims.Select(c => new { Type = c.Type, Value = c.Value }));
                return Unauthorized(ApiResult<bool>.CreateFail("无法验证用户身份", 401));
            }

            // 首先检查路由是否存在
            var route = await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
            if (route == null)
            {
                return NotFound(ApiResult<bool>.CreateFail($"找不到ID为 {id} 的路由", 404));
            }

            // 调用服务删除路由
            var result = await _customRouteService.DeleteRouteAsync(id, userId, cancellationToken);

            if (result)
            {
                _logger.LogInformation("用户 {UserId} 成功删除了路由 {RouteId}", userId, id);
                return Ok(ApiResult<bool>.CreateSuccess(true, "路由删除成功"));
            }
            else
            {
                _logger.LogWarning("用户 {UserId} 尝试删除路由 {RouteId} 失败", userId, id);
                return BadRequest(ApiResult<bool>.CreateFail("删除路由失败", 400));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除路由时发生错误: {RouteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<bool>.CreateFail($"删除路由时发生内部错误: {ex.Message}", 500));
        }
    }

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="requestVo">更新路由请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的路由</returns>
    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateRoute(
        Guid id,
        [FromBody] UpdateRouteRequestVo requestVo,
        CancellationToken cancellationToken)
    {
        try
        {
            // 确保用户已登录
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized(ApiResult<CustomRouteDto>.CreateFail("用户未登录", 401));
            }

            // 获取用户ID
            Guid userId;
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out userId))
            {
                _logger.LogWarning("无法从令牌中获取用户ID，当前令牌信息: {@Claims}",
                    User.Claims.Select(c => new { Type = c.Type, Value = c.Value }));
                return Unauthorized(ApiResult<CustomRouteDto>.CreateFail("无法验证用户身份", 401));
            }

            // 检查路由是否存在
            var existingRoute = await _customRouteService.GetRouteByIdAsync(id, cancellationToken);
            if (existingRoute == null)
            {
                return NotFound(ApiResult<CustomRouteDto>.CreateFail($"找不到ID为 {id} 的路由", 404));
            }

            // 检查路径是否与其他路由冲突
            if (requestVo.Path != existingRoute.Path)
            {
                var pathExists = await _customRouteService.PathExistsAsync(requestVo.Path, id, cancellationToken);
                if (pathExists)
                {
                    return Conflict(ApiResult<CustomRouteDto>.CreateFail($"路径 '{requestVo.Path}' 已被使用", 409));
                }
            }

            // 转换请求到DTO
            var updateDto = new UpdateCustomRouteDto
            {
                Name = requestVo.Name,
                Path = requestVo.Path,
                ResponseType = requestVo.ResponseType,
                TargetType = requestVo.TargetType,
                CategoryId = requestVo.CategoryId,
                TargetUrl = requestVo.TargetUrl,
                Content = requestVo.Content,
                IsRandom = requestVo.IsRandom,
                CacheSeconds = requestVo.CacheSeconds,
                AccessControl = requestVo.AccessControl,
                AccessPassword = requestVo.AccessPassword,
                AccessLimit = requestVo.AccessLimit,
                ResponseTemplate = requestVo.ResponseTemplate,
                IsActive = requestVo.IsActive,
                Parameters = requestVo.Parameters?.Select(p => new CreateCustomRouteParameterDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Type = (Domain.Models.Content.RouteParameterType)Enum.Parse(typeof(Domain.Models.Content.RouteParameterType), p.Type.ToString()),
                    DefaultValue = p.DefaultValue,
                    IsRequired = p.IsRequired,
                    ValidationRule = p.ValidationRule,
                    Description = p.Description,
                    SortOrder = p.SortOrder ?? 0
                }).ToList() ?? new List<CreateCustomRouteParameterDto>()
            };

            // 添加过滤器
            if (requestVo.Filter != null)
            {
                updateDto.Filter = new CreateCustomRouteFilterDto
                {
                    Id = requestVo.Filter.Id,
                    FileTypeFilter = requestVo.Filter.FileTypeFilter,
                    FileNameFilter = requestVo.Filter.FileNameFilter,
                    TagFilter = requestVo.Filter.TagFilter,
                    MinSize = requestVo.Filter.MinSize,
                    MaxSize = requestVo.Filter.MaxSize,
                    MinCreatedAt = requestVo.Filter.MinCreatedAt,
                    MaxCreatedAt = requestVo.Filter.MaxCreatedAt,
                    MaxResults = requestVo.Filter.MaxResults,
                    OrderBy = requestVo.Filter.OrderBy,
                    IsAscending = requestVo.Filter.IsAscending
                };
            }

            // 添加响应策略
            if (requestVo.ResponseStrategy != null)
            {
                updateDto.ResponseStrategy = new CreateCustomRouteResponseStrategyDto
                {
                    Id = requestVo.ResponseStrategy.Id,
                    SelectionStrategy = requestVo.ResponseStrategy.SelectionStrategy,
                    EnsureDistinct = requestVo.ResponseStrategy.EnsureDistinct,
                    UseWeightedRandom = requestVo.ResponseStrategy.UseWeightedRandom,
                    WeightField = requestVo.ResponseStrategy.WeightField,
                    RotationIntervalSeconds = requestVo.ResponseStrategy.RotationIntervalSeconds,
                    CacheDurationSeconds = requestVo.ResponseStrategy.CacheDurationSeconds,
                    CacheKey = requestVo.ResponseStrategy.CacheKey,
                    SupportPagination = requestVo.ResponseStrategy.SupportPagination,
                    DefaultPageSize = requestVo.ResponseStrategy.DefaultPageSize.HasValue ? requestVo.ResponseStrategy.DefaultPageSize.Value : 10,
                    UsePopularityBased = requestVo.ResponseStrategy.UsePopularityBased,
                    PopularityField = requestVo.ResponseStrategy.PopularityField,
                    TimeSpecificRules = requestVo.ResponseStrategy.TimeSpecificRules,
                    UseSeasonalRules = requestVo.ResponseStrategy.UseSeasonalRules,
                    SeasonalRulesConfig = requestVo.ResponseStrategy.SeasonalRulesConfig,
                    SessionSticky = requestVo.ResponseStrategy.SessionSticky,
                    UserSticky = requestVo.ResponseStrategy.UserSticky
                };
            }

            // 更新路由
            var updatedRoute = await _customRouteService.UpdateRouteAsync(id, userId, updateDto, cancellationToken);

            _logger.LogInformation("用户 {UserId} 更新了路由 {RouteId}: {RoutePath}", userId, updatedRoute.Id, updatedRoute.Path);

            // 返回更新后的路由
            return Ok(ApiResult<CustomRouteDto>.CreateSuccess(updatedRoute, "路由更新成功"));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "更新路由时找不到资源: {RouteId}", id);
            return NotFound(ApiResult<CustomRouteDto>.CreateFail($"找不到路由: {ex.Message}", 404));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "用户无权更新路由: {RouteId}", id);
            return Unauthorized(ApiResult<CustomRouteDto>.CreateFail($"无权更新此路由: {ex.Message}", 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新路由失败: {RouteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<CustomRouteDto>.CreateFail("更新路由时发生内部错误: " + ex.Message, 500));
        }
    }

    /// <summary>
    /// 将DTO映射为响应模型
    /// </summary>
    /// <param name="dto">路由结果DTO</param>
    /// <returns>响应模型</returns>
    private RouteExecuteResponseVo MapToResponseVo(RouteResultDto dto)
    {
        return new RouteExecuteResponseVo
        {
            RouteId = dto.RouteId,
            Path = dto.Path,
            ResponseType = dto.ResponseType,
            ResponseTypeName = dto.ResponseType.ToString(),
            ContentType = dto.ContentType ?? "text/plain",
            Content = dto.Content ?? string.Empty,
            FilePaths = dto.FilePaths ?? new System.Collections.Generic.List<string>(),
            RedirectUrl = dto.RedirectUrl ?? string.Empty,
            JsonData = dto.JsonData != null ? JsonSerializer.Deserialize<object>(dto.JsonData) : null,
            IsFromCache = dto.IsFromCache,
            ExecutionTimeMs = dto.ExecutionTimeMs
        };
    }
}