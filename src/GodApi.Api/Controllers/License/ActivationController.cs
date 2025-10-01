using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GodApi.Application.License.Interfaces;
using GodApi.Application.License.DTOs;
using GodApi.Api.Models.Requests.License;
using GodApi.Api.Models.Responses.License;
using GodApi.Api.Extensions;
using GodApi.Application.Responses;
using ApiValidateRequest = GodApi.Api.Models.Requests.License.ValidateActivationCodeRequest;
using DtoValidateRequest = GodApi.Application.License.DTOs.ValidateActivationCodeRequestDto;

namespace GodApi.Api.Controllers.License;

/// <summary>
/// 激活验证控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ActivationController : ControllerBase
{
    private readonly IActivationCodeService _activationCodeService;

    /// <summary>
    /// 初始化激活控制器
    /// </summary>
    public ActivationController(IActivationCodeService activationCodeService)
    {
        _activationCodeService = activationCodeService;
    }

    /// <summary>
    /// 验证激活码
    /// </summary>
    /// <param name="request">验证请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    [HttpPost("validate")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ActivationCodeValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ActivationCodeValidationResponse>> ValidateAsync(
        [FromBody] ApiValidateRequest request,
        CancellationToken cancellationToken = default)
    {
        var ipAddress = HttpContext.GetClientIpAddress();
        var userAgent = request.UserAgent ?? Request.Headers["User-Agent"].ToString();

        var validationRequest = new ValidateActivationCodeRequestDto
        {
            CodeValue = request.CodeValue,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            AdditionalData = request.AdditionalData != null ?
                new Dictionary<string, object> { ["data"] = request.AdditionalData } : null
        };

        var result = await _activationCodeService.ValidateActivationCodeAsync(validationRequest, cancellationToken);
        return Ok(ActivationCodeValidationResponse.From(result));
    }

    /// <summary>
    /// 使用激活码
    /// </summary>
    /// <param name="request">使用请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用结果</returns>
    [HttpPost("use")]
    [Authorize]
    [ProducesResponseType(typeof(ActivationCodeUsageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ActivationCodeUsageResponse>> UseAsync(
        [FromBody] UseActivationCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var ipAddress = HttpContext.GetClientIpAddress();
        var userAgent = request.UserAgent ?? Request.Headers["User-Agent"].ToString();

        var useRequest = new UseActivationCodeRequestDto
        {
            CodeValue = request.CodeValue,
            UserId = userId,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            AdditionalData = request.AdditionalData != null ?
                new Dictionary<string, object> { ["data"] = request.AdditionalData } : null
        };

        var result = await _activationCodeService.UseActivationCodeAsync(useRequest, cancellationToken);
        return Ok(ActivationCodeUsageResponse.From(result));
    }

    /// <summary>
    /// 检查激活码可用性
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>可用性检查结果</returns>
    [HttpGet("check/{codeValue}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> CheckAvailabilityAsync(
        string codeValue,
        CancellationToken cancellationToken = default)
    {
        var dto = await _activationCodeService.GetByCodeValueAsync(codeValue, false, cancellationToken);
        if (dto == null)
        {
            return NotFound(new { available = false, message = "激活码不存在" });
        }

        var isAvailable = dto.IsActive && !dto.IsExpired &&
                         dto.CanActivate;

        var message = dto.IsActive switch
        {
            false => "激活码已停用",
            true when dto.IsExpired => "激活码已过期",
            true when !dto.CanActivate => "激活码使用次数已达上限",
            _ => "激活码可用"
        };

        return Ok(new
        {
            available = isAvailable,
            message = message,
            codeType = dto.CodeType.ToString(),
            benefitType = dto.BenefitType?.ToString(),
            validUntil = dto.ExpiresAt,
            usedCount = dto.CurrentUsage,
            maxUsageCount = dto.UsageLimit
        });
    }

    /// <summary>
    /// 获取用户的激活记录
    /// </summary>
    /// <param name="pageNumber">页码</param>
    /// <param name="pageSize">页面大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活记录列表</returns>
    [HttpGet("my-activations")]
    [Authorize]
    [ProducesResponseType(typeof(PagedResult<ActivationRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetMyActivationsAsync(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var records = await _activationCodeService.GetUserActivationRecordsAsync(userId, pageNumber, pageSize, cancellationToken);

        var response = new PagedResult<ActivationRecordResponse>
        {
            Items = records.Items.Select(ActivationRecordResponse.From).ToList(),
            TotalCount = records.TotalCount,
            PageIndex = records.PageIndex,
            PageSize = records.PageSize,
            TotalPages = records.TotalPages,
            HasPreviousPage = records.HasPreviousPage,
            HasNextPage = records.HasNextPage
        };

        return Ok(response);
    }

    /// <summary>
    /// 生成离线验证令牌
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="validDays">有效天数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>离线令牌</returns>
    [HttpPost("offline-token/{codeValue}")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GenerateOfflineTokenAsync(
        string codeValue,
        [FromQuery] int validDays = 30,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var ipAddress = HttpContext.GetClientIpAddress();
        var userAgent = Request.Headers["User-Agent"].ToString();

        var request = new GenerateOfflineTokenRequestDto
        {
            CodeValue = codeValue,
            UserId = userId,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            ValidDays = validDays
        };

        var result = await _activationCodeService.GenerateOfflineTokenAsync(request, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(new
        {
            token = result.Token,
            validUntil = result.ValidUntil,
            deviceFingerprint = result.DeviceFingerprint,
            message = "离线验证令牌生成成功"
        });
    }

    /// <summary>
    /// 验证离线令牌
    /// </summary>
    /// <param name="request">离线令牌验证请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    [HttpPost("validate-offline-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> ValidateOfflineTokenAsync(
        [FromBody] ValidateOfflineTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _activationCodeService.ValidateOfflineTokenAsync(request.Token, cancellationToken);

        return Ok(new
        {
            isValid = result.IsValid,
            codeValue = result.CodeValue,
            userId = result.UserId,
            deviceFingerprint = result.DeviceFingerprint,
            validUntil = result.ValidUntil,
            isExpired = result.IsExpired,
            errorMessage = result.ErrorMessage
        });
    }
}