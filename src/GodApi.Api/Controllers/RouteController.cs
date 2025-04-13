using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Models.Requests;
using GodApi.Api.Models.Requests.Routes;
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
            var userId = User.Identity?.IsAuthenticated == true ?
                Guid.Parse(User.FindFirst("sub")?.Value ?? string.Empty) :
                (Guid?)null;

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
                case Domain.Models.Content.CustomRouteResponseType.Redirect:
                    if (!string.IsNullOrEmpty(result.RedirectUrl))
                    {
                        return Redirect(result.RedirectUrl);
                    }
                    break;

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
            var userId = User.Identity?.IsAuthenticated == true ?
                Guid.Parse(User.FindFirst("sub")?.Value ?? string.Empty) :
                (Guid?)null;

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
    /// <param name="container">包含创建路由请求的容器</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的路由</returns>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateRoute(
        [FromBody] RequestContainer<CreateRouteRequestVo> container,
        CancellationToken cancellationToken)
    {
        try
        {
            var requestVo = container.requestVo;
            if (requestVo == null)
            {
                return BadRequest(ApiResult<CustomRouteDto>.CreateFail("请求数据不能为空", 400));
            }

            // 确保用户已登录
            if (!User.Identity.IsAuthenticated || !Guid.TryParse(User.FindFirst("sub")?.Value, out var userId))
            {
                return Unauthorized(ApiResult<CustomRouteDto>.CreateFail("用户未登录或身份无效", 401));
            }

            // 检查路径是否已存在
            var pathExists = await _customRouteService.PathExistsAsync(requestVo.path, null, cancellationToken);
            if (pathExists)
            {
                return Conflict(ApiResult<CustomRouteDto>.CreateFail($"路径 '{requestVo.path}' 已被使用", 409));
            }

            // 转换请求到DTO
            var createDto = new CreateCustomRouteDto
            {
                Name = requestVo.name,
                Path = requestVo.path,
                ResponseType = requestVo.responseType,
                TargetType = requestVo.targetType,
                CategoryId = requestVo.categoryId,
                TargetUrl = requestVo.targetUrl,
                Content = requestVo.content,
                IsRandom = requestVo.isRandom,
                CacheSeconds = requestVo.cacheSeconds,
                AccessControl = requestVo.accessControl,
                AccessPassword = requestVo.accessPassword,
                AccessLimit = requestVo.accessLimit,
                ResponseTemplate = requestVo.responseTemplate,
                IsActive = requestVo.isActive,
                Parameters = requestVo.parameters?.Select(p => new CreateCustomRouteParameterDto
                {
                    Name = p.name,
                    Type = (Domain.Models.Content.RouteParameterType)Enum.Parse(typeof(Domain.Models.Content.RouteParameterType), p.type.ToString()),
                    DefaultValue = p.defaultValue,
                    IsRequired = p.isRequired,
                    ValidationRule = p.validationRule,
                    Description = p.description,
                    SortOrder = 0
                }).ToList() ?? new List<CreateCustomRouteParameterDto>()
            };

            // 添加过滤器
            if (requestVo.filter != null)
            {
                createDto.Filter = new CreateCustomRouteFilterDto
                {
                    FileTypeFilter = requestVo.filter.fileTypeFilter,
                    FileNameFilter = requestVo.filter.fileNameFilter,
                    TagFilter = requestVo.filter.tagFilter,
                    MinSize = requestVo.filter.minSize,
                    MaxSize = requestVo.filter.maxSize,
                    MinCreatedAt = requestVo.filter.minCreatedAt,
                    MaxCreatedAt = requestVo.filter.maxCreatedAt,
                    MaxResults = requestVo.filter.maxResults,
                    OrderBy = requestVo.filter.orderBy,
                    IsAscending = requestVo.filter.isAscending
                };
            }

            // 添加响应策略
            if (requestVo.responseStrategy != null)
            {
                createDto.ResponseStrategy = new CreateCustomRouteResponseStrategyDto
                {
                    SelectionStrategy = requestVo.responseStrategy.selectionStrategy,
                    EnsureDistinct = requestVo.responseStrategy.ensureDistinct,
                    UseWeightedRandom = requestVo.responseStrategy.useWeightedRandom,
                    WeightField = requestVo.responseStrategy.weightField,
                    RotationIntervalSeconds = requestVo.responseStrategy.rotationIntervalSeconds,
                    CacheDurationSeconds = requestVo.responseStrategy.cacheDurationSeconds,
                    CacheKey = requestVo.responseStrategy.cacheKey,
                    SupportPagination = requestVo.responseStrategy.supportPagination,
                    DefaultPageSize = requestVo.responseStrategy.defaultPageSize.HasValue ? requestVo.responseStrategy.defaultPageSize.Value : 10,
                    UsePopularityBased = requestVo.responseStrategy.usePopularityBased,
                    PopularityField = requestVo.responseStrategy.popularityField,
                    TimeSpecificRules = requestVo.responseStrategy.timeSpecificRules,
                    UseSeasonalRules = requestVo.responseStrategy.useSeasonalRules,
                    SeasonalRulesConfig = requestVo.responseStrategy.seasonalRulesConfig,
                    SessionSticky = requestVo.responseStrategy.sessionSticky,
                    UserSticky = requestVo.responseStrategy.userSticky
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
            _logger.LogError(ex, "创建路由失败: {RouteNameOrPath}", container.requestVo?.name ?? container.requestVo?.path);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult<CustomRouteDto>.CreateFail("创建路由时发生内部错误: " + ex.Message, 500));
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