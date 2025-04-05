using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Api.Models.Requests.Routes;
using GodApi.Api.Models.Responses;
using GodApi.Api.Models.Responses.Routes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GodApi.Application.Routes.Interfaces;
using GodApi.Application.Routes.DTOs;
using System.Linq;
using System.Security.Claims;
using GodApi.Application.Responses;
using Microsoft.Extensions.Logging;
using GodApi.Domain.Models.Route;

namespace GodApi.Api.Controllers;

/// <summary>
/// 自定义路由控制器
/// </summary>
/// <remarks>
/// 自定义路由API允许用户创建、查询、更新和删除自定义路由。
/// 自定义路由可以定义自己的路径、响应类型和模板，以及所需的参数。
/// </remarks>
[ApiController]
[Route("api/routes")]
[Authorize]
public class CustomRouteController : ControllerBase
{
    private readonly ICustomRouteService _customRouteService;
    private readonly ILogger<CustomRouteController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="logger">日志器</param>
    public CustomRouteController(ICustomRouteService customRouteService, ILogger<CustomRouteController> logger)
    {
        _customRouteService = customRouteService ?? throw new ArgumentNullException(nameof(customRouteService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 获取当前用户ID
    /// </summary>
    /// <returns>用户ID</returns>
    private Guid GetCurrentUserId()
    {
        // 从ClaimTypes.NameIdentifier (sub)声明中获取用户ID
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("无法从令牌中获取用户ID，用户可能未正确授权");
            throw new UnauthorizedAccessException("无法获取用户ID");
        }
        return userId;
    }

    /// <summary>
    /// 获取当前用户的所有自定义路由
    /// </summary>
    /// <returns>自定义路由列表</returns>
    /// <response code="200">返回当前用户的所有自定义路由</response>
    /// <response code="401">未授权访问</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<List<CustomRouteDto>>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<List<CustomRouteDto>>>> GetAllRoutes()
    {
        try
        {
            var userId = GetCurrentUserId();
            var routes = await _customRouteService.GetCustomRoutesByUserIdAsync(userId);

            return Ok(ApiResult<List<CustomRouteDto>>.CreateSuccess(routes, "获取自定义路由列表成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权访问自定义路由列表");
            return Unauthorized(ApiResult<List<CustomRouteDto>>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取自定义路由列表时发生错误");
            return BadRequest(ApiResult<List<CustomRouteDto>>.CreateFail("获取自定义路由列表失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 根据ID获取自定义路由详情
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <returns>自定义路由详情</returns>
    /// <response code="200">返回指定ID的自定义路由详情</response>
    /// <response code="404">未找到指定ID的自定义路由</response>
    /// <response code="401">未授权访问</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<CustomRouteDto>>> GetRouteById(Guid id)
    {
        try
        {
            var route = await _customRouteService.GetCustomRouteByIdAsync(id);
            if (route == null)
            {
                return NotFound(ApiResult<CustomRouteDto>.CreateFail($"找不到ID为 {id} 的自定义路由", 404));
            }

            return Ok(ApiResult<CustomRouteDto>.CreateSuccess(route, "获取自定义路由成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权访问自定义路由");
            return Unauthorized(ApiResult<CustomRouteDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取自定义路由详情时发生错误，路由ID: {RouteId}", id);
            return BadRequest(ApiResult<CustomRouteDto>.CreateFail("获取自定义路由详情失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 创建自定义路由
    /// </summary>
    /// <param name="request">创建路由请求</param>
    /// <returns>创建的自定义路由详情</returns>
    /// <remarks>
    /// 请求示例:
    /// 
    ///     POST /api/CustomRoute
    ///     {
    ///        "name": "示例路由",
    ///        "path": "/api/example/{id}",
    ///        "target": "https://example.com/api",
    ///        "description": "示例路由描述",
    ///        "responseType": "json",
    ///        "responseTemplate": "{ \"id\": \"{id}\", \"message\": \"Hello, world!\" }",
    ///        "parameters": [
    ///           {
    ///              "name": "id",
    ///              "description": "资源ID",
    ///              "isRequired": true,
    ///              "defaultValue": "",
    ///              "validationRule": "^[0-9]+$"
    ///           }
    ///        ],
    ///        "requiresReview": true
    ///     }
    /// </remarks>
    /// <response code="201">返回新创建的自定义路由</response>
    /// <response code="400">请求数据验证失败</response>
    /// <response code="401">未授权访问</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<CustomRouteDto>>> CreateRoute([FromBody] CreateCustomRouteRequestVo request)
    {
        try
        {
            var userId = GetCurrentUserId();

            var routeId = await _customRouteService.CreateCustomRouteAsync(
                userId,
                request.Name,
                request.Path,
                request.Target,
                request.Description,
                request.Parameters.Select(MapToParameterDto).ToList(),
                request.ResponseType,
                request.ResponseTemplate);

            var createdRoute = await _customRouteService.GetCustomRouteByIdAsync(routeId);

            return CreatedAtAction(
                nameof(GetRouteById),
                new { id = routeId },
                ApiResult<CustomRouteDto>.CreateSuccess(createdRoute, "创建自定义路由成功")
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权创建自定义路由");
            return Unauthorized(ApiResult<CustomRouteDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建自定义路由时发生错误");
            return BadRequest(ApiResult<CustomRouteDto>.CreateFail("创建自定义路由失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="request">更新路由请求</param>
    /// <returns>更新后的自定义路由详情</returns>
    /// <remarks>
    /// 请求示例:
    /// 
    ///     PUT /api/CustomRoute/{id}
    ///     {
    ///        "id": "7e9c9f0a-e88c-43e7-8c17-18c45a121420",
    ///        "name": "更新的路由名称",
    ///        "path": "/api/updated/{id}",
    ///        "target": "https://example.com/api/v2",
    ///        "description": "更新的路由描述",
    ///        "responseType": "json",
    ///        "responseTemplate": "{ \"id\": \"{id}\", \"message\": \"Updated!\" }",
    ///        "parameters": [
    ///           {
    ///              "id": "7e9c9f0a-e88c-43e7-8c17-18c45a121421",
    ///              "name": "id",
    ///              "description": "资源ID",
    ///              "isRequired": true,
    ///              "defaultValue": "",
    ///              "validationRule": "^[0-9]+$"
    ///           }
    ///        ]
    ///     }
    /// </remarks>
    /// <response code="200">返回更新后的自定义路由</response>
    /// <response code="400">请求数据验证失败或路由ID不匹配</response>
    /// <response code="404">未找到指定ID的自定义路由</response>
    /// <response code="401">未授权访问</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<CustomRouteDto>>> UpdateRoute(Guid id, [FromBody] UpdateCustomRouteRequestVo request)
    {
        try
        {
            if (id != request.Id)
            {
                return BadRequest(ApiResult<CustomRouteDto>.CreateFail("路由ID不匹配"));
            }

            var userId = GetCurrentUserId();
            var success = await _customRouteService.UpdateCustomRouteAsync(
                id,
                userId,
                request.Name,
                request.Path,
                request.Target,
                request.Description,
                request.Parameters.Select(MapToParameterDto).ToList(),
                request.ResponseType,
                request.ResponseTemplate);

            if (!success)
            {
                return NotFound(ApiResult<CustomRouteDto>.CreateFail($"找不到ID为 {id} 的自定义路由", 404));
            }

            var updatedRoute = await _customRouteService.GetCustomRouteByIdAsync(id);
            return Ok(ApiResult<CustomRouteDto>.CreateSuccess(updatedRoute, "更新自定义路由成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权更新自定义路由, 路由ID: {RouteId}", id);
            return Unauthorized(ApiResult<CustomRouteDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新自定义路由时发生错误, 路由ID: {RouteId}", id);
            return BadRequest(ApiResult<CustomRouteDto>.CreateFail("更新自定义路由失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <returns>无内容</returns>
    /// <response code="200">成功删除自定义路由</response>
    /// <response code="404">未找到指定ID的自定义路由</response>
    /// <response code="401">未授权访问</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult>> DeleteRoute(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _customRouteService.DeleteCustomRouteAsync(id, userId);

            if (!success)
            {
                return NotFound(ApiResult.CreateFail($"找不到ID为 {id} 的自定义路由", 404));
            }

            return Ok(ApiResult.CreateSuccess("删除自定义路由成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权删除自定义路由, 路由ID: {RouteId}", id);
            return Unauthorized(ApiResult.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除自定义路由时发生错误, 路由ID: {RouteId}", id);
            return BadRequest(ApiResult.CreateFail("删除自定义路由失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 激活或停用自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="isActive">激活状态</param>
    /// <returns>更新后的自定义路由详情</returns>
    /// <remarks>
    /// 请求示例:
    /// 
    ///     PATCH /api/CustomRoute/{id}/status
    ///     true
    /// 
    /// 或
    /// 
    ///     PATCH /api/CustomRoute/{id}/status
    ///     false
    /// </remarks>
    /// <response code="200">返回更新状态后的自定义路由</response>
    /// <response code="404">未找到指定ID的自定义路由</response>
    /// <response code="401">未授权访问</response>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<CustomRouteDto>>> UpdateRouteStatus(Guid id, [FromBody] bool isActive)
    {
        try
        {
            var userId = GetCurrentUserId();
            bool success;

            if (isActive)
            {
                success = await _customRouteService.ActivateCustomRouteAsync(id, userId);
            }
            else
            {
                success = await _customRouteService.DeactivateCustomRouteAsync(id, userId);
            }

            if (!success)
            {
                return NotFound(ApiResult<CustomRouteDto>.CreateFail($"找不到ID为 {id} 的自定义路由", 404));
            }

            var updatedRoute = await _customRouteService.GetCustomRouteByIdAsync(id);
            return Ok(ApiResult<CustomRouteDto>.CreateSuccess(updatedRoute, $"自定义路由已{(isActive ? "激活" : "停用")}"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权更新自定义路由状态, 路由ID: {RouteId}", id);
            return Unauthorized(ApiResult<CustomRouteDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新自定义路由状态时发生错误, 路由ID: {RouteId}", id);
            return BadRequest(ApiResult<CustomRouteDto>.CreateFail("更新自定义路由状态失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 验证路由参数
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="parameters">参数字典</param>
    /// <returns>验证结果</returns>
    /// <remarks>
    /// 请求示例:
    /// 
    ///     POST /api/CustomRoute/{id}/validate
    ///     {
    ///        "id": "123",
    ///        "name": "test"
    ///     }
    /// </remarks>
    /// <response code="200">返回参数验证结果</response>
    /// <response code="404">未找到指定ID的自定义路由</response>
    /// <response code="401">未授权访问</response>
    [HttpPost("{id}/validate")]
    [ProducesResponseType(typeof(ApiResult<object>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<object>>> ValidateRouteParameters(Guid id, [FromBody] Dictionary<string, string> parameters)
    {
        try
        {
            var result = await _customRouteService.ValidateRouteParametersAsync(id, parameters);
            return Ok(ApiResult<object>.CreateSuccess(result, "参数验证完成"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权验证路由参数, 路由ID: {RouteId}", id);
            return Unauthorized(ApiResult<object>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证路由参数时发生错误, 路由ID: {RouteId}", id);
            return BadRequest(ApiResult<object>.CreateFail("验证路由参数失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 提交路由审核请求
    /// </summary>
    /// <param name="request">审核请求信息</param>
    /// <returns>审核请求结果</returns>
    /// <remarks>
    /// 请求示例:
    /// 
    ///     POST /api/routes/review
    ///     {
    ///        "routeId": "7e9c9f0a-e88c-43e7-8c17-18c45a121420",
    ///        "note": "申请启用此路由，用于集成第三方API"
    ///     }
    /// </remarks>
    /// <response code="200">返回审核请求结果</response>
    /// <response code="404">未找到指定ID的自定义路由</response>
    /// <response code="401">未授权访问</response>
    /// <response code="400">请求数据验证失败</response>
    [HttpPost("review")]
    [ProducesResponseType(typeof(ApiResult<RouteReviewDto>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<ApiResult<RouteReviewDto>>> CreateRouteReviewRequest([FromBody] CreateRouteReviewRequestVo request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var reviewId = await _customRouteService.CreateRouteReviewRequestAsync(
                request.RouteId,
                userId,
                request.Note);

            // 创建审核请求的基本信息返回
            var reviewDto = new RouteReviewDto
            {
                Id = reviewId,
                RouteId = request.RouteId,
                UserId = userId,
                Status = RouteReviewStatus.Pending,
                RequestNote = request.Note,
                RequestedAt = DateTime.UtcNow
            };

            return Ok(ApiResult<RouteReviewDto>.CreateSuccess(reviewDto, "审核请求提交成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权提交路由审核请求");
            return Unauthorized(ApiResult<RouteReviewDto>.CreateFail(ex.Message, 401));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "路由审核请求找不到指定路由");
            return NotFound(ApiResult<RouteReviewDto>.CreateFail(ex.Message, 404));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "路由审核请求无效操作");
            return BadRequest(ApiResult<RouteReviewDto>.CreateFail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "提交路由审核请求时发生错误");
            return BadRequest(ApiResult<RouteReviewDto>.CreateFail("提交路由审核请求失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 获取路由模板列表
    /// </summary>
    /// <returns>路由模板列表</returns>
    /// <response code="200">返回路由模板列表</response>
    /// <response code="401">未授权访问</response>
    [HttpGet("templates")]
    [ProducesResponseType(typeof(ApiResult<List<RouteTemplateDto>>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<List<RouteTemplateDto>>>> GetRouteTemplates()
    {
        try
        {
            var templates = await _customRouteService.GetRouteTemplatesAsync();
            return Ok(ApiResult<List<RouteTemplateDto>>.CreateSuccess(templates, "获取路由模板列表成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权访问路由模板列表");
            return Unauthorized(ApiResult<List<RouteTemplateDto>>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由模板列表时发生错误");
            return BadRequest(ApiResult<List<RouteTemplateDto>>.CreateFail("获取路由模板列表失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 获取待审核的路由列表
    /// </summary>
    /// <returns>待审核的路由列表</returns>
    /// <remarks>
    /// 此API仅供管理员使用，用于获取所有待审核的路由请求
    /// </remarks>
    /// <response code="200">返回待审核的路由列表</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">无权访问</response>
    [HttpGet("reviews/pending")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(ApiResult<List<RouteReviewDto>>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<ApiResult<List<RouteReviewDto>>>> GetPendingRouteReviews()
    {
        try
        {
            var reviews = await _customRouteService.GetPendingRouteReviewsAsync();
            return Ok(ApiResult<List<RouteReviewDto>>.CreateSuccess(reviews, "获取待审核路由列表成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权访问待审核路由列表");
            return Unauthorized(ApiResult<List<RouteReviewDto>>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取待审核路由列表时发生错误");
            return BadRequest(ApiResult<List<RouteReviewDto>>.CreateFail("获取待审核路由列表失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 批准路由审核请求
    /// </summary>
    /// <param name="id">审核请求ID</param>
    /// <param name="request">审核请求</param>
    /// <returns>操作结果</returns>
    /// <remarks>
    /// 此API仅供管理员使用，用于批准路由审核请求
    /// 
    /// 请求示例:
    /// 
    ///     PATCH /api/routes/reviews/{id}/approve
    ///     {
    ///        "comment": "审核通过，符合规范"
    ///     }
    /// </remarks>
    /// <response code="200">操作成功</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">无权访问</response>
    /// <response code="404">未找到审核请求</response>
    [HttpPatch("reviews/{id}/approve")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResult), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResult>> ApproveRouteReview(Guid id, [FromBody] ReviewRouteRequestVo request)
    {
        try
        {
            var reviewerId = GetCurrentUserId();
            var success = await _customRouteService.ApproveRouteReviewAsync(id, reviewerId, request?.Comment);

            if (!success)
            {
                return NotFound(ApiResult.CreateFail($"找不到ID为 {id} 的审核请求", 404));
            }

            return Ok(ApiResult.CreateSuccess("审核请求已批准"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权批准路由审核请求, 审核ID: {ReviewId}", id);
            return Unauthorized(ApiResult.CreateFail(ex.Message, 401));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("不存在"))
        {
            _logger.LogWarning(ex, "批准路由审核请求时找不到审核记录, 审核ID: {ReviewId}", id);
            return NotFound(ApiResult.CreateFail(ex.Message, 404));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批准路由审核请求时发生错误, 审核ID: {ReviewId}", id);
            return BadRequest(ApiResult.CreateFail("批准审核请求失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 拒绝路由审核请求
    /// </summary>
    /// <param name="id">审核请求ID</param>
    /// <param name="request">审核请求</param>
    /// <returns>操作结果</returns>
    /// <remarks>
    /// 此API仅供管理员使用，用于拒绝路由审核请求
    /// 
    /// 请求示例:
    /// 
    ///     PATCH /api/routes/reviews/{id}/reject
    ///     {
    ///        "comment": "审核拒绝，原因：路由路径不符合规范"
    ///     }
    /// </remarks>
    /// <response code="200">操作成功</response>
    /// <response code="400">请求数据验证失败</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">无权访问</response>
    /// <response code="404">未找到审核请求</response>
    [HttpPatch("reviews/{id}/reject")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResult), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ApiResult>> RejectRouteReview(Guid id, [FromBody] ReviewRouteRequestVo request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Comment))
        {
            return BadRequest(ApiResult.CreateFail("拒绝审核必须提供审核意见", 400));
        }

        try
        {
            var reviewerId = GetCurrentUserId();
            var success = await _customRouteService.RejectRouteReviewAsync(id, reviewerId, request.Comment);

            if (!success)
            {
                return NotFound(ApiResult.CreateFail($"找不到ID为 {id} 的审核请求", 404));
            }

            return Ok(ApiResult.CreateSuccess("审核请求已拒绝"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权拒绝路由审核请求, 审核ID: {ReviewId}", id);
            return Unauthorized(ApiResult.CreateFail(ex.Message, 401));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("不存在"))
        {
            _logger.LogWarning(ex, "拒绝路由审核请求时找不到审核记录, 审核ID: {ReviewId}", id);
            return NotFound(ApiResult.CreateFail(ex.Message, 404));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "拒绝路由审核请求参数无效, 审核ID: {ReviewId}", id);
            return BadRequest(ApiResult.CreateFail(ex.Message, 400));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "拒绝路由审核请求时发生错误, 审核ID: {ReviewId}", id);
            return BadRequest(ApiResult.CreateFail("拒绝审核请求失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 基于模板创建自定义路由
    /// </summary>
    /// <param name="request">模板请求</param>
    /// <returns>创建的自定义路由详情</returns>
    /// <remarks>
    /// 请求示例:
    /// 
    ///     POST /api/routes/from-template
    ///     {
    ///        "templateId": "7e9c9f0a-e88c-43e7-8c17-18c45a121420",
    ///        "name": "我的API集成",
    ///        "description": "基于REST API模板创建的自定义路由",
    ///        "parameterValues": {
    ///           "apiKey": "my-api-key",
    ///           "baseUrl": "https://api.example.com"
    ///        }
    ///     }
    /// </remarks>
    /// <response code="201">返回新创建的自定义路由</response>
    /// <response code="400">请求数据验证失败</response>
    /// <response code="404">未找到指定ID的模板</response>
    /// <response code="401">未授权访问</response>
    [HttpPost("from-template")]
    [ProducesResponseType(typeof(ApiResult<CustomRouteDto>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<ApiResult<CustomRouteDto>>> CreateRouteFromTemplate([FromBody] RouteTemplateRequestVo request)
    {
        try
        {
            var userId = GetCurrentUserId();

            // 获取模板
            var templates = await _customRouteService.GetRouteTemplatesAsync();
            var template = templates.FirstOrDefault(t => t.Id == request.TemplateId);

            if (template == null)
            {
                return NotFound(ApiResult<CustomRouteDto>.CreateFail($"找不到ID为 {request.TemplateId} 的路由模板", 404));
            }

            // 替换模板中的参数占位符
            var path = template.PathPattern;
            var target = template.DefaultResponseType;
            var responseTemplate = template.DefaultResponseTemplate;

            // 对模板进行参数替换
            foreach (var param in request.ParameterValues)
            {
                // 替换路径、目标和响应模板中的参数
                path = path.Replace($"{{{param.Key}}}", param.Value);
                target = target.Replace($"{{{param.Key}}}", param.Value);
                responseTemplate = responseTemplate.Replace($"{{{param.Key}}}", param.Value);
            }

            // 创建路由
            var routeId = await _customRouteService.CreateCustomRouteAsync(
                userId,
                request.Name,
                path,
                target,
                request.Description ?? template.Description,
                template.Parameters,
                template.DefaultResponseType,
                responseTemplate);

            var createdRoute = await _customRouteService.GetCustomRouteByIdAsync(routeId);

            return CreatedAtAction(
                nameof(GetRouteById),
                new { id = routeId },
                ApiResult<CustomRouteDto>.CreateSuccess(createdRoute, "基于模板创建自定义路由成功")
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权基于模板创建自定义路由");
            return Unauthorized(ApiResult<CustomRouteDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "基于模板创建自定义路由时发生错误");
            return BadRequest(ApiResult<CustomRouteDto>.CreateFail("基于模板创建自定义路由失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 将参数请求映射为DTO
    /// </summary>
    /// <param name="vo">参数请求</param>
    /// <returns>参数DTO</returns>
    private static RouteParameterDto MapToParameterDto(RouteParameterVo vo)
    {
        return new RouteParameterDto
        {
            Id = vo.Id,
            Name = vo.Name,
            Description = vo.Description,
            IsRequired = vo.IsRequired,
            DefaultValue = vo.DefaultValue,
            ValidationRule = vo.ValidationRule
        };
    }
}