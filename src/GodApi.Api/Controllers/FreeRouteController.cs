using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Controllers;

/// <summary>
/// 免费路由管理控制器
/// </summary>
/// <remarks>
/// 提供免费路由配额配置、使用情况查询和统计分析的API接口
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class FreeRouteController : ControllerBase
{
    private readonly IFreeRouteApplicationService _freeRouteService;
    private readonly ILogger<FreeRouteController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    public FreeRouteController(
        IFreeRouteApplicationService freeRouteService,
        ILogger<FreeRouteController> logger)
    {
        _freeRouteService = freeRouteService ?? throw new ArgumentNullException(nameof(freeRouteService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region 配额配置管理

    /// <summary>
    /// 配置免费路由配额
    /// </summary>
    /// <param name="request">配置请求</param>
    /// <returns>配置结果</returns>
    [HttpPost("configure")]
    [ProducesResponseType(typeof(FreeRouteQuotaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfigureFreeRoute([FromBody] CreateFreeRouteQuotaDto request)
    {
        try
        {
            _logger.LogInformation("配置免费路由配额 - RouteId: {RouteId}", request.RouteId);

            var result = await _freeRouteService.ConfigureFreeRouteAsync(request);

            return CreatedAtAction(nameof(GetFreeRouteConfiguration), 
                new { routeId = result.RouteId }, result);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "免费路由配置验证失败");
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "配置免费路由失败");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "配置免费路由时发生内部错误" });
        }
    }

    /// <summary>
    /// 获取免费路由配置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>路由配置</returns>
    [HttpGet("{routeId:guid}")]
    [ProducesResponseType(typeof(FreeRouteQuotaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFreeRouteConfiguration([FromRoute] Guid routeId)
    {
        try
        {
            var result = await _freeRouteService.GetFreeRouteConfigurationAsync(routeId);

            if (result == null)
            {
                return NotFound(new { message = $"免费路由配置不存在: {routeId}" });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由配置失败 - RouteId: {RouteId}", routeId);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "获取免费路由配置时发生内部错误" });
        }
    }

    /// <summary>
    /// 更新免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="request">更新请求</param>
    /// <returns>更新结果</returns>
    [HttpPut("{routeId:guid}")]
    [ProducesResponseType(typeof(FreeRouteQuotaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFreeRouteQuota([FromRoute] Guid routeId, [FromBody] UpdateFreeRouteQuotaDto request)
    {
        try
        {
            _logger.LogInformation("更新免费路由配额 - RouteId: {RouteId}", routeId);

            var result = await _freeRouteService.UpdateFreeRouteQuotaAsync(routeId, request);

            return Ok(result);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "免费路由配额更新验证失败");
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "免费路由配置不存在 - RouteId: {RouteId}", routeId);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新免费路由配额失败 - RouteId: {RouteId}", routeId);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "更新免费路由配额时发生内部错误" });
        }
    }

    /// <summary>
    /// 删除免费路由配置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>删除结果</returns>
    [HttpDelete("{routeId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFreeRouteConfiguration([FromRoute] Guid routeId)
    {
        try
        {
            _logger.LogInformation("删除免费路由配置 - RouteId: {RouteId}", routeId);

            var result = await _freeRouteService.RemoveFreeRouteConfigurationAsync(routeId);

            if (!result)
            {
                return NotFound(new { message = $"免费路由配置不存在: {routeId}" });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除免费路由配置失败 - RouteId: {RouteId}", routeId);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "删除免费路由配置时发生内部错误" });
        }
    }

    #endregion

    #region 配额检查和使用统计

    /// <summary>
    /// 检查路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <returns>配额检查结果</returns>
    [HttpGet("{routeId:guid}/quota-check")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(QuotaCheckResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CheckQuota(
        [FromRoute] Guid routeId,
        [FromQuery, Required] string ipAddress,
        [FromQuery] Guid? userId = null)
    {
        try
        {
            var result = await _freeRouteService.CheckQuotaAsync(routeId, ipAddress, userId);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查配额失败 - RouteId: {RouteId}, IP: {IpAddress}", routeId, ipAddress);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "检查配额时发生内部错误" });
        }
    }

    /// <summary>
    /// 获取路由使用统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <returns>使用统计</returns>
    [HttpGet("{routeId:guid}/statistics")]
    [ProducesResponseType(typeof(RouteUsageStatisticsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsageStatistics(
        [FromRoute] Guid routeId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var result = await _freeRouteService.GetUsageStatisticsAsync(routeId);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取使用统计失败 - RouteId: {RouteId}", routeId);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "获取使用统计时发生内部错误" });
        }
    }

    #endregion
}