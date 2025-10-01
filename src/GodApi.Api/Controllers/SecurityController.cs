using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using GodApi.Application.Responses;
using GodApi.Application.Security.DTOs;
using GodApi.Application.Security.Interfaces;

namespace GodApi.Api.Controllers;

/// <summary>
/// 安全管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SecurityController : ControllerBase
{
    private readonly ISecurityApplicationService _securityApplicationService;
    private readonly ILogger<SecurityController> _logger;

    /// <summary>
    /// 初始化安全控制器
    /// </summary>
    public SecurityController(
        ISecurityApplicationService securityApplicationService,
        ILogger<SecurityController> logger)
    {
        _securityApplicationService = securityApplicationService;
        _logger = logger;
    }

    #region IP访问控制管理

    /// <summary>
    /// 创建IP访问控制规则
    /// </summary>
    [HttpPost("ip-access")]
    public async Task<ApiResult<IpAccessControlDto>> CreateIpAccessControl(
        [FromBody] CreateIpAccessControlDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.CreateIpAccessControlAsync(dto, null, cancellationToken);
            return ApiResult<IpAccessControlDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create IP access control for {IpAddress}", dto.IpAddress);
            return ApiResult<IpAccessControlDto>.CreateFail("创建IP访问控制规则失败");
        }
    }

    /// <summary>
    /// 更新IP访问控制规则
    /// </summary>
    [HttpPut("ip-access/{id:guid}")]
    public async Task<ApiResult<IpAccessControlDto>> UpdateIpAccessControl(
        Guid id,
        [FromBody] UpdateIpAccessControlDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.UpdateIpAccessControlAsync(id, dto, cancellationToken);
            return ApiResult<IpAccessControlDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update IP access control {Id}", id);
            return ApiResult<IpAccessControlDto>.CreateFail("更新IP访问控制规则失败");
        }
    }

    /// <summary>
    /// 删除IP访问控制规则
    /// </summary>
    [HttpDelete("ip-access/{id:guid}")]
    public async Task<ApiResult<bool>> DeleteIpAccessControl(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.DeleteIpAccessControlAsync(id, cancellationToken);
            return ApiResult<bool>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete IP access control {Id}", id);
            return ApiResult<bool>.CreateFail("删除IP访问控制规则失败");
        }
    }

    /// <summary>
    /// 获取IP访问控制规则
    /// </summary>
    [HttpGet("ip-access/{id:guid}")]
    public async Task<ApiResult<IpAccessControlDto>> GetIpAccessControl(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetIpAccessControlAsync(id, cancellationToken);
            if (result == null)
            {
                return ApiResult<IpAccessControlDto>.CreateFail("IP访问控制规则不存在");
            }
            return ApiResult<IpAccessControlDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get IP access control {Id}", id);
            return ApiResult<IpAccessControlDto>.CreateFail("获取IP访问控制规则失败");
        }
    }

    /// <summary>
    /// 获取IP访问控制规则列表
    /// </summary>
    [HttpGet("ip-access")]
    public async Task<ApiResult<PagedResult<IpAccessControlDto>>> GetIpAccessControls(
        [FromQuery] int? controlType = null,
        [FromQuery] bool? isEnabled = null,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetIpAccessControlsAsync(
                controlType, isEnabled, pageIndex, pageSize, cancellationToken);
            return ApiResult<PagedResult<IpAccessControlDto>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get IP access controls");
            return ApiResult<PagedResult<IpAccessControlDto>>.CreateFail("获取IP访问控制规则列表失败");
        }
    }

    /// <summary>
    /// 检查IP访问权限
    /// </summary>
    [HttpPost("ip-access/check")]
    [AllowAnonymous]
    public async Task<ApiResult<IpAccessCheckResultDto>> CheckIpAccess(
        [FromBody] string ipAddress,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.CheckIpAccessAsync(ipAddress, cancellationToken);
            return ApiResult<IpAccessCheckResultDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check IP access for {IpAddress}", ipAddress);
            return ApiResult<IpAccessCheckResultDto>.CreateFail("检查IP访问权限失败");
        }
    }

    /// <summary>
    /// 批量创建IP访问控制规则
    /// </summary>
    [HttpPost("ip-access/batch")]
    public async Task<ApiResult<BatchOperationResultDto<IpAccessControlDto>>> BatchCreateIpAccessControls(
        [FromBody] List<CreateIpAccessControlDto> dtos,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.BatchCreateIpAccessControlsAsync(dtos, null, cancellationToken);
            return ApiResult<BatchOperationResultDto<IpAccessControlDto>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to batch create IP access controls");
            return ApiResult<BatchOperationResultDto<IpAccessControlDto>>.CreateFail("批量创建IP访问控制规则失败");
        }
    }

    /// <summary>
    /// 批量删除IP访问控制规则
    /// </summary>
    [HttpDelete("ip-access/batch")]
    public async Task<ApiResult<BatchOperationResultDto<Guid>>> BatchDeleteIpAccessControls(
        [FromBody] List<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.BatchDeleteIpAccessControlsAsync(ids, cancellationToken);
            return ApiResult<BatchOperationResultDto<Guid>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to batch delete IP access controls");
            return ApiResult<BatchOperationResultDto<Guid>>.CreateFail("批量删除IP访问控制规则失败");
        }
    }

    #endregion

    #region CIDR范围管理

    /// <summary>
    /// 创建CIDR范围
    /// </summary>
    [HttpPost("cidr-ranges")]
    public async Task<ApiResult<IpCidrRangeDto>> CreateIpCidrRange(
        [FromBody] CreateIpCidrRangeDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.CreateIpCidrRangeAsync(dto, cancellationToken);
            return ApiResult<IpCidrRangeDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create CIDR range {CidrNotation}", dto.CidrNotation);
            return ApiResult<IpCidrRangeDto>.CreateFail("创建CIDR范围失败");
        }
    }

    /// <summary>
    /// 更新CIDR范围
    /// </summary>
    [HttpPut("cidr-ranges/{id:guid}")]
    public async Task<ApiResult<IpCidrRangeDto>> UpdateIpCidrRange(
        Guid id,
        [FromBody] UpdateIpCidrRangeDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.UpdateIpCidrRangeAsync(id, dto, cancellationToken);
            return ApiResult<IpCidrRangeDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update CIDR range {Id}", id);
            return ApiResult<IpCidrRangeDto>.CreateFail("更新CIDR范围失败");
        }
    }

    /// <summary>
    /// 删除CIDR范围
    /// </summary>
    [HttpDelete("cidr-ranges/{id:guid}")]
    public async Task<ApiResult<bool>> DeleteIpCidrRange(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.DeleteIpCidrRangeAsync(id, cancellationToken);
            return ApiResult<bool>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete CIDR range {Id}", id);
            return ApiResult<bool>.CreateFail("删除CIDR范围失败");
        }
    }

    /// <summary>
    /// 获取指定访问控制的所有CIDR范围
    /// </summary>
    [HttpGet("ip-access/{ipAccessControlId:guid}/cidr-ranges")]
    public async Task<ApiResult<List<IpCidrRangeDto>>> GetIpCidrRangesByAccessControl(
        Guid ipAccessControlId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetIpCidrRangesByAccessControlAsync(ipAccessControlId, cancellationToken);
            return ApiResult<List<IpCidrRangeDto>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get CIDR ranges for access control {IpAccessControlId}", ipAccessControlId);
            return ApiResult<List<IpCidrRangeDto>>.CreateFail("获取CIDR范围列表失败");
        }
    }

    #endregion

    #region 频率限制规则管理

    /// <summary>
    /// 创建频率限制规则
    /// </summary>
    [HttpPost("rate-limit/rules")]
    public async Task<ApiResult<RateLimitRuleDto>> CreateRateLimitRule(
        [FromBody] CreateRateLimitRuleDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.CreateRateLimitRuleAsync(dto, cancellationToken);
            return ApiResult<RateLimitRuleDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create rate limit rule {Name}", dto.Name);
            return ApiResult<RateLimitRuleDto>.CreateFail("创建频率限制规则失败");
        }
    }

    /// <summary>
    /// 更新频率限制规则
    /// </summary>
    [HttpPut("rate-limit/rules/{id:guid}")]
    public async Task<ApiResult<RateLimitRuleDto>> UpdateRateLimitRule(
        Guid id,
        [FromBody] UpdateRateLimitRuleDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.UpdateRateLimitRuleAsync(id, dto, cancellationToken);
            return ApiResult<RateLimitRuleDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update rate limit rule {Id}", id);
            return ApiResult<RateLimitRuleDto>.CreateFail("更新频率限制规则失败");
        }
    }

    /// <summary>
    /// 删除频率限制规则
    /// </summary>
    [HttpDelete("rate-limit/rules/{id:guid}")]
    public async Task<ApiResult<bool>> DeleteRateLimitRule(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.DeleteRateLimitRuleAsync(id, cancellationToken);
            return ApiResult<bool>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete rate limit rule {Id}", id);
            return ApiResult<bool>.CreateFail("删除频率限制规则失败");
        }
    }

    /// <summary>
    /// 获取频率限制规则
    /// </summary>
    [HttpGet("rate-limit/rules/{id:guid}")]
    public async Task<ApiResult<RateLimitRuleDto>> GetRateLimitRule(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetRateLimitRuleAsync(id, cancellationToken);
            if (result == null)
            {
                return ApiResult<RateLimitRuleDto>.CreateFail("频率限制规则不存在");
            }
            return ApiResult<RateLimitRuleDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get rate limit rule {Id}", id);
            return ApiResult<RateLimitRuleDto>.CreateFail("获取频率限制规则失败");
        }
    }

    /// <summary>
    /// 获取频率限制规则列表
    /// </summary>
    [HttpGet("rate-limit/rules")]
    public async Task<ApiResult<PagedResult<RateLimitRuleDto>>> GetRateLimitRules(
        [FromQuery] bool? isEnabled = null,
        [FromQuery] string pathPattern = null,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetRateLimitRulesAsync(
                isEnabled, pathPattern, pageIndex, pageSize, cancellationToken);
            return ApiResult<PagedResult<RateLimitRuleDto>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get rate limit rules");
            return ApiResult<PagedResult<RateLimitRuleDto>>.CreateFail("获取频率限制规则列表失败");
        }
    }

    /// <summary>
    /// 启用/禁用频率限制规则
    /// </summary>
    [HttpPut("rate-limit/rules/{id:guid}/toggle")]
    public async Task<ApiResult<bool>> ToggleRateLimitRule(
        Guid id,
        [FromBody] bool enabled,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.ToggleRateLimitRuleAsync(id, enabled, cancellationToken);
            return ApiResult<bool>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to toggle rate limit rule {Id}", id);
            return ApiResult<bool>.CreateFail("切换频率限制规则状态失败");
        }
    }

    /// <summary>
    /// 批量启用/禁用频率限制规则
    /// </summary>
    [HttpPut("rate-limit/rules/batch/toggle")]
    public async Task<ApiResult<BatchOperationResultDto<Guid>>> BatchToggleRateLimitRules(
        [FromBody] BatchToggleRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.BatchToggleRateLimitRulesAsync(
                request.Ids, request.Enabled, cancellationToken);
            return ApiResult<BatchOperationResultDto<Guid>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to batch toggle rate limit rules");
            return ApiResult<BatchOperationResultDto<Guid>>.CreateFail("批量切换频率限制规则状态失败");
        }
    }

    #endregion

    #region 频率限制违规记录

    /// <summary>
    /// 获取频率限制违规记录
    /// </summary>
    [HttpGet("rate-limit/violations")]
    public async Task<ApiResult<PagedResult<RateLimitViolationDto>>> GetRateLimitViolations(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string ipAddress = null,
        [FromQuery] Guid? ruleId = null,
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetRateLimitViolationsAsync(
                startDate, endDate, ipAddress, ruleId, pageIndex, pageSize, cancellationToken);
            return ApiResult<PagedResult<RateLimitViolationDto>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get rate limit violations");
            return ApiResult<PagedResult<RateLimitViolationDto>>.CreateFail("获取频率限制违规记录失败");
        }
    }

    /// <summary>
    /// 获取IP封禁状态
    /// </summary>
    [HttpGet("rate-limit/ip-status/{ipAddress}")]
    public async Task<ApiResult<IpBlockStatusDto>> GetIpBlockStatus(
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetIpBlockStatusAsync(ipAddress, cancellationToken);
            return ApiResult<IpBlockStatusDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get IP block status for {IpAddress}", ipAddress);
            return ApiResult<IpBlockStatusDto>.CreateFail("获取IP封禁状态失败");
        }
    }

    /// <summary>
    /// 解除IP封禁
    /// </summary>
    [HttpPost("rate-limit/unblock/{ipAddress}")]
    public async Task<ApiResult<bool>> UnblockIp(
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.UnblockIpAsync(ipAddress, cancellationToken);
            return ApiResult<bool>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unblock IP {IpAddress}", ipAddress);
            return ApiResult<bool>.CreateFail("解除IP封禁失败");
        }
    }

    #endregion

    #region 安全统计

    /// <summary>
    /// 获取安全统计概览
    /// </summary>
    [HttpGet("statistics/overview")]
    public async Task<ApiResult<SecurityOverviewDto>> GetSecurityOverview(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetSecurityOverviewAsync(startDate, endDate, cancellationToken);
            return ApiResult<SecurityOverviewDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get security overview");
            return ApiResult<SecurityOverviewDto>.CreateFail("获取安全统计概览失败");
        }
    }

    /// <summary>
    /// 获取频率限制统计
    /// </summary>
    [HttpGet("statistics/rate-limit")]
    public async Task<ApiResult<RateLimitStatisticsDto>> GetRateLimitStatistics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetRateLimitStatisticsAsync(startDate, endDate, cancellationToken);
            return ApiResult<RateLimitStatisticsDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get rate limit statistics");
            return ApiResult<RateLimitStatisticsDto>.CreateFail("获取频率限制统计失败");
        }
    }

    /// <summary>
    /// 获取IP访问统计
    /// </summary>
    [HttpGet("statistics/ip-access")]
    public async Task<ApiResult<IpAccessStatisticsDto>> GetIpAccessStatistics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetIpAccessStatisticsAsync(startDate, endDate, cancellationToken);
            return ApiResult<IpAccessStatisticsDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get IP access statistics");
            return ApiResult<IpAccessStatisticsDto>.CreateFail("获取IP访问统计失败");
        }
    }

    /// <summary>
    /// 获取最活跃的违规IP列表
    /// </summary>
    [HttpGet("statistics/top-violation-ips")]
    public async Task<ApiResult<List<IpViolationStatsDto>>> GetTopViolationIps(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int topCount = 10,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetTopViolationIpsAsync(startDate, endDate, topCount, cancellationToken);
            return ApiResult<List<IpViolationStatsDto>>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get top violation IPs");
            return ApiResult<List<IpViolationStatsDto>>.CreateFail("获取违规IP排行失败");
        }
    }

    #endregion

    #region 安全配置

    /// <summary>
    /// 获取安全配置
    /// </summary>
    [HttpGet("config")]
    public async Task<ApiResult<SecurityConfigDto>> GetSecurityConfig(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.GetSecurityConfigAsync(cancellationToken);
            return ApiResult<SecurityConfigDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get security config");
            return ApiResult<SecurityConfigDto>.CreateFail("获取安全配置失败");
        }
    }

    /// <summary>
    /// 更新安全配置
    /// </summary>
    [HttpPut("config")]
    public async Task<ApiResult<SecurityConfigDto>> UpdateSecurityConfig(
        [FromBody] UpdateSecurityConfigDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.UpdateSecurityConfigAsync(dto, cancellationToken);
            return ApiResult<SecurityConfigDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update security config");
            return ApiResult<SecurityConfigDto>.CreateFail("更新安全配置失败");
        }
    }

    /// <summary>
    /// 重置安全配置
    /// </summary>
    [HttpPost("config/reset")]
    public async Task<ApiResult<SecurityConfigDto>> ResetSecurityConfig(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _securityApplicationService.ResetSecurityConfigAsync(cancellationToken);
            return ApiResult<SecurityConfigDto>.CreateSuccess(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reset security config");
            return ApiResult<SecurityConfigDto>.CreateFail("重置安全配置失败");
        }
    }

    #endregion
}

/// <summary>
/// 批量切换请求模型
/// </summary>
public class BatchToggleRequest
{
    /// <summary>
    /// ID列表
    /// </summary>
    public List<Guid> Ids { get; set; } = new();

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Enabled { get; set; }
}