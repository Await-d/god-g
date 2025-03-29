using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using GodApi.Application.Routes.DTOs;
using GodApi.Application.Routes.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers.Routes;

/// <summary>
/// 免费路由控制器
/// </summary>
[ApiController]
[Route("api/routes/free")]
[Authorize(Roles = "Admin,Manager")]
public class FreeRouteController : ControllerBase
{
    private readonly IFreeRouteApplicationService _freeRouteService;
    private readonly ILogger<FreeRouteController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="freeRouteService">免费路由应用服务</param>
    /// <param name="logger">日志记录器</param>
    public FreeRouteController(
        IFreeRouteApplicationService freeRouteService,
        ILogger<FreeRouteController> logger)
    {
        _freeRouteService = freeRouteService;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有免费路由
    /// </summary>
    /// <param name="includeInactive">是否包含非活动的路由</param>
    /// <returns>免费路由列表</returns>
    [HttpGet]
    public async Task<ActionResult<List<FreeRouteDto>>> GetAllFreeRoutes([FromQuery] bool includeInactive = false)
    {
        try
        {
            var routes = await _freeRouteService.GetAllFreeRoutesAsync(includeInactive);
            return Ok(new { success = true, data = routes });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由列表失败");
            return StatusCode(500, new { success = false, message = "获取免费路由列表失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 获取特定免费路由信息
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>免费路由信息</returns>
    [HttpGet("{routeId}")]
    public async Task<ActionResult<FreeRouteDto>> GetFreeRoute(Guid routeId)
    {
        try
        {
            var route = await _freeRouteService.GetFreeRouteAsync(routeId);
            if (route == null)
            {
                return NotFound(new { success = false, message = "免费路由不存在" });
            }
            return Ok(new { success = true, data = route });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由信息失败，路由ID：{RouteId}", routeId);
            return StatusCode(500, new { success = false, message = "获取免费路由信息失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 将路由设置为免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="model">免费路由配置</param>
    /// <returns>操作结果</returns>
    [HttpPost("{routeId}/set-free")]
    public async Task<ActionResult> SetRouteFree(
        Guid routeId,
        [FromBody] SetFreeRouteRequest model)
    {
        try
        {
            var result = await _freeRouteService.SetRouteAsFreeAsync(
                routeId,
                model.DailyLimit,
                model.WeeklyLimit,
                model.MonthlyLimit,
                model.DailyLimitPerIp,
                model.RequireAuthentication,
                model.EnableWhitelist,
                model.EffectiveFrom,
                model.EffectiveTo,
                model.Remarks);

            if (result)
            {
                return Ok(new { success = true, message = "路由已设置为免费" });
            }

            return BadRequest(new { success = false, message = "设置免费路由失败" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "设置免费路由失败，路由ID：{RouteId}", routeId);
            return StatusCode(500, new { success = false, message = "设置免费路由失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 取消免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>操作结果</returns>
    [HttpPost("{routeId}/cancel")]
    public async Task<ActionResult> CancelFreeRoute(Guid routeId)
    {
        try
        {
            var result = await _freeRouteService.CancelFreeRouteAsync(routeId);
            if (result)
            {
                return Ok(new { success = true, message = "已取消免费路由" });
            }

            return BadRequest(new { success = false, message = "取消免费路由失败" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "取消免费路由失败，路由ID：{RouteId}", routeId);
            return StatusCode(500, new { success = false, message = "取消免费路由失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 更新免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="model">免费路由配置</param>
    /// <returns>操作结果</returns>
    [HttpPut("{routeId}/quota")]
    public async Task<ActionResult> UpdateFreeRouteQuota(
        Guid routeId,
        [FromBody] UpdateFreeRouteQuotaRequest model)
    {
        try
        {
            var result = await _freeRouteService.UpdateFreeRouteQuotaAsync(
                routeId,
                model.DailyLimit,
                model.WeeklyLimit,
                model.MonthlyLimit,
                model.DailyLimitPerIp,
                model.RequireAuthentication,
                model.EnableWhitelist,
                model.EffectiveFrom,
                model.EffectiveTo);

            if (result)
            {
                return Ok(new { success = true, message = "免费路由配额已更新" });
            }

            return BadRequest(new { success = false, message = "更新免费路由配额失败" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新免费路由配额失败，路由ID：{RouteId}", routeId);
            return StatusCode(500, new { success = false, message = "更新免费路由配额失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 获取免费路由使用统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>使用统计</returns>
    [HttpGet("{routeId}/statistics")]
    public async Task<ActionResult<FreeRouteUsageStatisticsDto>> GetFreeRouteStatistics(Guid routeId)
    {
        try
        {
            var statistics = await _freeRouteService.GetFreeRouteUsageStatisticsAsync(routeId);
            if (statistics == null)
            {
                return NotFound(new { success = false, message = "免费路由不存在" });
            }
            return Ok(new { success = true, data = statistics });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由使用统计失败，路由ID：{RouteId}", routeId);
            return StatusCode(500, new { success = false, message = "获取免费路由使用统计失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 获取所有免费路由使用统计
    /// </summary>
    /// <param name="includeInactive">是否包含非活动的路由</param>
    /// <returns>使用统计列表</returns>
    [HttpGet("statistics")]
    public async Task<ActionResult<List<FreeRouteUsageStatisticsDto>>> GetAllFreeRouteStatistics(
        [FromQuery] bool includeInactive = false)
    {
        try
        {
            var statistics = await _freeRouteService.GetAllFreeRouteUsageStatisticsAsync(includeInactive);
            return Ok(new { success = true, data = statistics });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有免费路由使用统计失败");
            return StatusCode(500, new { success = false, message = "获取所有免费路由使用统计失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 获取免费路由IP白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <returns>IP白名单列表</returns>
    [HttpGet("{routeId}/whitelist")]
    public async Task<ActionResult<List<FreeRouteWhitelistDto>>> GetFreeRouteWhitelist(Guid routeId)
    {
        try
        {
            var whitelist = await _freeRouteService.GetWhitelistAsync(routeId);
            return Ok(new { success = true, data = whitelist });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取免费路由IP白名单失败，路由ID：{RouteId}", routeId);
            return StatusCode(500, new { success = false, message = "获取免费路由IP白名单失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 添加IP白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="model">IP白名单信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("{routeId}/whitelist")]
    public async Task<ActionResult> AddIpToWhitelist(
        Guid routeId,
        [FromBody] AddIpWhitelistRequest model)
    {
        try
        {
            var result = await _freeRouteService.AddIpToWhitelistAsync(routeId, model.IpAddress, model.Description);
            if (result)
            {
                return Ok(new { success = true, message = "IP已添加到白名单" });
            }

            return BadRequest(new { success = false, message = "添加IP白名单失败" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加IP白名单失败，路由ID：{RouteId}, IP：{IpAddress}", routeId, model.IpAddress);
            return StatusCode(500, new { success = false, message = "添加IP白名单失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 删除IP白名单
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{routeId}/whitelist/{ipAddress}")]
    public async Task<ActionResult> RemoveIpFromWhitelist(Guid routeId, string ipAddress)
    {
        try
        {
            var result = await _freeRouteService.RemoveIpFromWhitelistAsync(routeId, ipAddress);
            if (result)
            {
                return Ok(new { success = true, message = "IP已从白名单中移除" });
            }

            return BadRequest(new { success = false, message = "移除IP白名单失败" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "移除IP白名单失败，路由ID：{RouteId}, IP：{IpAddress}", routeId, ipAddress);
            return StatusCode(500, new { success = false, message = "移除IP白名单失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 检查IP是否在白名单中
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>检查结果</returns>
    [HttpGet("{routeId}/whitelist/check/{ipAddress}")]
    public async Task<ActionResult> CheckIpInWhitelist(Guid routeId, string ipAddress)
    {
        try
        {
            var result = await _freeRouteService.IsIpInWhitelistAsync(routeId, ipAddress);
            return Ok(new { success = true, data = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查IP白名单失败，路由ID：{RouteId}, IP：{IpAddress}", routeId, ipAddress);
            return StatusCode(500, new { success = false, message = "检查IP白名单失败", error = ex.Message });
        }
    }

    /// <summary>
    /// 检查访问权限（不需要认证访问）
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>检查结果</returns>
    [HttpGet("{routeId}/check-access")]
    [AllowAnonymous]
    public async Task<ActionResult> CheckAccess(Guid routeId, [FromQuery] string ipAddress)
    {
        try
        {
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
            }

            Guid? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst("sub")?.Value;
                if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
                {
                    userId = parsedUserId;
                }
            }

            var (allowed, reason) = await _freeRouteService.CheckFreeRouteAccessAsync(routeId, ipAddress, userId);
            return Ok(new { success = true, data = new { allowed, reason } });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查免费路由访问权限失败，路由ID：{RouteId}, IP：{IpAddress}", routeId, ipAddress);
            return StatusCode(500, new { success = false, message = "检查免费路由访问权限失败", error = ex.Message });
        }
    }
}

/// <summary>
/// 设置免费路由请求模型
/// </summary>
public class SetFreeRouteRequest
{
    /// <summary>
    /// 每日访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int DailyLimit { get; set; } = 1000;

    /// <summary>
    /// 每周访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int WeeklyLimit { get; set; } = 5000;

    /// <summary>
    /// 每月访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int MonthlyLimit { get; set; } = 20000;

    /// <summary>
    /// 每个IP每日访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int DailyLimitPerIp { get; set; } = 10;

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuthentication { get; set; } = false;

    /// <summary>
    /// 是否启用白名单
    /// </summary>
    public bool EnableWhitelist { get; set; } = false;

    /// <summary>
    /// 开始生效时间
    /// </summary>
    public DateTime? EffectiveFrom { get; set; }

    /// <summary>
    /// 结束生效时间
    /// </summary>
    public DateTime? EffectiveTo { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remarks { get; set; }
}

/// <summary>
/// 更新免费路由配额请求模型
/// </summary>
public class UpdateFreeRouteQuotaRequest
{
    /// <summary>
    /// 每日访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int DailyLimit { get; set; }

    /// <summary>
    /// 每周访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int WeeklyLimit { get; set; }

    /// <summary>
    /// 每月访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int MonthlyLimit { get; set; }

    /// <summary>
    /// 每个IP每日访问限制
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int DailyLimitPerIp { get; set; }

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuthentication { get; set; }

    /// <summary>
    /// 是否启用白名单
    /// </summary>
    public bool EnableWhitelist { get; set; }

    /// <summary>
    /// 开始生效时间
    /// </summary>
    public DateTime? EffectiveFrom { get; set; }

    /// <summary>
    /// 结束生效时间
    /// </summary>
    public DateTime? EffectiveTo { get; set; }
}

/// <summary>
/// 添加IP白名单请求模型
/// </summary>
public class AddIpWhitelistRequest
{
    /// <summary>
    /// IP地址
    /// </summary>
    [Required]
    public string IpAddress { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }
}