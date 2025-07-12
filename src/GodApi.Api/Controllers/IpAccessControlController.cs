using Microsoft.AspNetCore.Mvc;
using GodApi.Domain.Services.Security;
using GodApi.Application.Responses;

namespace GodApi.Api.Controllers;

/// <summary>
/// IP访问控制管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class IpAccessControlController : ControllerBase
{
    private readonly IIpAccessControlService _ipAccessControlService;
    private readonly ILogger<IpAccessControlController> _logger;

    public IpAccessControlController(
        IIpAccessControlService ipAccessControlService,
        ILogger<IpAccessControlController> logger)
    {
        _ipAccessControlService = ipAccessControlService;
        _logger = logger;
    }

    /// <summary>
    /// 测试当前IP是否可以访问
    /// </summary>
    [HttpGet("test")]
    public async Task<ActionResult<ApiResult<object>>> TestCurrentIpAccess()
    {
        try
        {
            var clientIp = GetClientIpAddress();
            if (string.IsNullOrEmpty(clientIp))
            {
                return BadRequest(ApiResult<object>.CreateFail("无法获取客户端IP地址"));
            }

            var isAllowed = await _ipAccessControlService.IsIpAllowedAsync(clientIp);
            var isWhitelisted = await _ipAccessControlService.IsIpWhitelistedAsync(clientIp);
            var isBlacklisted = await _ipAccessControlService.IsIpBlacklistedAsync(clientIp);

            var result = new
            {
                ClientIp = clientIp,
                IsAllowed = isAllowed,
                IsWhitelisted = isWhitelisted,
                IsBlacklisted = isBlacklisted,
                Message = isAllowed ? "IP被允许访问" : "IP被拒绝访问"
            };

            return Ok(ApiResult<object>.CreateSuccess(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "测试IP访问控制时发生错误");
            return StatusCode(500, ApiResult<object>.CreateFail("内部服务器错误"));
        }
    }

    /// <summary>
    /// 将IP添加到白名单
    /// </summary>
    [HttpPost("whitelist")]
    public async Task<ActionResult<ApiResult<object>>> AddToWhitelist([FromBody] AddIpRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.IpAddress))
            {
                return BadRequest(ApiResult<object>.CreateFail("IP地址不能为空"));
            }

            var result = await _ipAccessControlService.AddToWhitelistAsync(
                request.IpAddress,
                request.Reason,
                request.ExpiresAt);

            return Ok(ApiResult<object>.CreateSuccess(new
            {
                Id = result.Id,
                IpAddress = result.IpAddress,
                ControlType = result.ControlType.ToString(),
                Description = result.Description,
                IsEnabled = result.IsEnabled,
                ExpiresAt = result.ExpiresAt,
                CreatedAt = result.CreatedAt
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加IP到白名单时发生错误: {IpAddress}", request.IpAddress);
            return StatusCode(500, ApiResult<object>.CreateFail("内部服务器错误"));
        }
    }

    /// <summary>
    /// 将IP添加到黑名单
    /// </summary>
    [HttpPost("blacklist")]
    public async Task<ActionResult<ApiResult<object>>> AddToBlacklist([FromBody] AddIpRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.IpAddress))
            {
                return BadRequest(ApiResult<object>.CreateFail("IP地址不能为空"));
            }

            var result = await _ipAccessControlService.AddToBlacklistAsync(
                request.IpAddress,
                request.Reason,
                request.ExpiresAt);

            return Ok(ApiResult<object>.CreateSuccess(new
            {
                Id = result.Id,
                IpAddress = result.IpAddress,
                ControlType = result.ControlType.ToString(),
                Description = result.Description,
                IsEnabled = result.IsEnabled,
                ExpiresAt = result.ExpiresAt,
                CreatedAt = result.CreatedAt
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加IP到黑名单时发生错误: {IpAddress}", request.IpAddress);
            return StatusCode(500, ApiResult<object>.CreateFail("内部服务器错误"));
        }
    }

    /// <summary>
    /// 从白名单移除IP
    /// </summary>
    [HttpDelete("whitelist/{ipAddress}")]
    public async Task<ActionResult<ApiResult<object>>> RemoveFromWhitelist(string ipAddress)
    {
        try
        {
            var result = await _ipAccessControlService.RemoveFromWhitelistAsync(ipAddress);
            
            return Ok(ApiResult<object>.CreateSuccess(new
            {
                IpAddress = ipAddress,
                Removed = result,
                Message = result ? "成功从白名单移除" : "IP不在白名单中"
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "从白名单移除IP时发生错误: {IpAddress}", ipAddress);
            return StatusCode(500, ApiResult<object>.CreateFail("内部服务器错误"));
        }
    }

    /// <summary>
    /// 从黑名单移除IP
    /// </summary>
    [HttpDelete("blacklist/{ipAddress}")]
    public async Task<ActionResult<ApiResult<object>>> RemoveFromBlacklist(string ipAddress)
    {
        try
        {
            var result = await _ipAccessControlService.RemoveFromBlacklistAsync(ipAddress);
            
            return Ok(ApiResult<object>.CreateSuccess(new
            {
                IpAddress = ipAddress,
                Removed = result,
                Message = result ? "成功从黑名单移除" : "IP不在黑名单中"
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "从黑名单移除IP时发生错误: {IpAddress}", ipAddress);
            return StatusCode(500, ApiResult<object>.CreateFail("内部服务器错误"));
        }
    }

    /// <summary>
    /// 获取客户端真实IP地址
    /// </summary>
    private string GetClientIpAddress()
    {
        // 检查转发头部
        var xForwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xForwardedFor))
        {
            return xForwardedFor.Split(',')[0].Trim();
        }

        var xRealIp = Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(xRealIp))
        {
            return xRealIp;
        }

        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }
}

/// <summary>
/// 添加IP请求模型
/// </summary>
public class AddIpRequest
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 原因或描述
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}