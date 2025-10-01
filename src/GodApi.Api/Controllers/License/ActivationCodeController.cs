using System;
using System.Collections.Generic;
using System.Linq;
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
using GodApi.Domain.Models.License;
using ApiSearchRequest = GodApi.Api.Models.Requests.License.SearchActivationCodesRequest;
using ApiExportRequest = GodApi.Api.Models.Requests.License.ExportActivationCodesRequest;
using DtoSearchRequest = GodApi.Application.License.DTOs.SearchActivationCodesRequestDto;
using DtoExportRequest = GodApi.Application.License.DTOs.ExportActivationCodesRequestDto;

namespace GodApi.Api.Controllers.License;

/// <summary>
/// 激活码管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ActivationCodeController : ControllerBase
{
    private readonly IActivationCodeService _activationCodeService;

    /// <summary>
    /// 初始化激活码控制器
    /// </summary>
    public ActivationCodeController(IActivationCodeService activationCodeService)
    {
        _activationCodeService = activationCodeService;
    }

    /// <summary>
    /// 创建单个激活码
    /// </summary>
    /// <param name="request">创建请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码信息</returns>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ActivationCodeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ActivationCodeResponse>> CreateAsync(
        [FromBody] CreateActivationCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        var createRequest = new CreateActivationCodeRequestDto
        {
            CodeType = request.CodeType,
            ValidUntil = request.ValidUntil,
            BenefitType = request.BenefitType,
            MaxUsageCount = request.MaxUsageCount ?? 1,
            CodeLength = request.CodeLength ?? 16,
            Metadata = request.Metadata,
            Notes = request.Notes
        };

        var result = await _activationCodeService.GenerateAsync(createRequest, cancellationToken);
        var response = ActivationCodeResponse.From(result);

        return CreatedAtAction(
            nameof(GetByIdAsync),
            new { id = response.Id },
            response);
    }

    /// <summary>
    /// 批量创建激活码
    /// </summary>
    /// <param name="request">批量创建请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    [HttpPost("batch")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(List<ActivationCodeResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<ActivationCodeResponse>>> BatchCreateAsync(
        [FromBody] BatchCreateActivationCodesRequest request,
        CancellationToken cancellationToken = default)
    {
        var batchRequest = new BatchCreateActivationCodesRequestDto
        {
            CodeType = request.CodeType,
            Count = request.Count,
            ValidUntil = request.ValidUntil,
            BenefitType = request.BenefitType,
            MaxUsageCount = request.MaxUsageCount ?? 1,
            CodeLength = request.CodeLength ?? 16,
            Metadata = request.Metadata,
            Notes = request.Notes
        };

        var results = await _activationCodeService.BatchGenerateAsync(batchRequest, cancellationToken);
        var responses = results.Select(ActivationCodeResponse.From).ToList();

        return CreatedAtAction(
            nameof(SearchAsync),
            new { batchId = results.FirstOrDefault()?.BatchId },
            responses);
    }

    /// <summary>
    /// 根据ID获取激活码
    /// </summary>
    /// <param name="id">激活码ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码信息</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ActivationCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ActivationCodeResponse>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var dto = await _activationCodeService.GetByIdAsync(id, cancellationToken);
        if (dto == null)
        {
            return NotFound($"激活码 {id} 不存在");
        }

        return Ok(ActivationCodeResponse.From(dto));
    }

    /// <summary>
    /// 根据激活码值获取信息
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码信息</returns>
    [HttpGet("by-value/{codeValue}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ActivationCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ActivationCodeResponse>> GetByCodeValueAsync(
        string codeValue,
        CancellationToken cancellationToken = default)
    {
        var dto = await _activationCodeService.GetByCodeValueAsync(codeValue, false, cancellationToken);
        if (dto == null)
        {
            return NotFound($"激活码 {codeValue} 不存在");
        }

        return Ok(ActivationCodeResponse.From(dto));
    }

    /// <summary>
    /// 搜索激活码
    /// </summary>
    /// <param name="request">搜索请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页激活码列表</returns>
    [HttpGet("search")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(PagedActivationCodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedActivationCodeResponse>> SearchAsync(
        [FromQuery] ApiSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var searchRequest = new GodApi.Application.License.DTOs.SearchActivationCodesRequest
        {
            CodeValue = request.CodeValue,
            CodeType = request.CodeType,
            IsActive = request.IsActive,
            CreatedBy = request.CreatedBy,
            BatchId = request.BatchId,
            BenefitType = request.BenefitType,
            CreatedFrom = request.CreatedFrom,
            CreatedTo = request.CreatedTo,
            ExpiresFrom = request.ExpiresFrom,
            ExpiresTo = request.ExpiresTo,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            SortBy = request.SortBy,
            IsDescending = request.IsDescending
        };

        var result = await _activationCodeService.SearchActivationCodesAsync(searchRequest, cancellationToken);
        return Ok(PagedActivationCodeResponse.From(result));
    }

    /// <summary>
    /// 停用激活码
    /// </summary>
    /// <param name="id">激活码ID</param>
    /// <param name="reason">停用原因</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] string reason,
        CancellationToken cancellationToken = default)
    {
        var operatorId = User.GetUserId();
        var result = await _activationCodeService.DeactivateAsync(id, reason, operatorId, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result.Message);
        }

        return Ok(new { message = "激活码已成功停用" });
    }

    /// <summary>
    /// 删除激活码
    /// </summary>
    /// <param name="id">激活码ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var operatorId = User.GetUserId();
        var result = await _activationCodeService.DeleteAsync(id, operatorId, cancellationToken);

        if (!result.Success)
        {
            return BadRequest(result.Message);
        }

        return Ok(new { message = "激活码已成功删除" });
    }

    /// <summary>
    /// 获取激活码统计信息
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="codeType">激活码类型过滤</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>统计信息</returns>
    [HttpGet("statistics")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ActivationCodeStatisticsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ActivationCodeStatisticsResponse>> GetStatisticsAsync(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] Domain.Models.License.ActivationCodeType? codeType,
        CancellationToken cancellationToken = default)
    {
        var start = startDate ?? DateTime.UtcNow.AddDays(-30);
        var end = endDate ?? DateTime.UtcNow;

        var statistics = await _activationCodeService.GetUsageStatisticsAsync(start, end, codeType, cancellationToken);
        return Ok(ActivationCodeStatisticsResponse.From(statistics));
    }

    /// <summary>
    /// 导出激活码
    /// </summary>
    /// <param name="request">导出请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导出文件</returns>
    [HttpPost("export")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ExportAsync(
        [FromBody] ApiExportRequest request,
        CancellationToken cancellationToken = default)
    {
        var exportRequest = new GodApi.Application.License.DTOs.ExportActivationCodesRequest
        {
            Format = (GodApi.Application.License.DTOs.ExportFormat)request.Format,
            SearchCriteria = new GodApi.Application.License.DTOs.SearchActivationCodesRequest
            {
                CodeType = request.CodeType,
                IsActive = request.IsActive,
                CreatedBy = request.CreatedBy,
                BenefitType = request.BenefitType,
                CreatedFrom = request.CreatedFrom,
                CreatedTo = request.CreatedTo,
                ExpiresFrom = request.ExpiresFrom,
                ExpiresTo = request.ExpiresTo
            },
            IncludeActivationRecords = false,
            OperatorId = Guid.NewGuid() // TODO: Get from current user
        };

        var result = await _activationCodeService.ExportActivationCodesAsync(exportRequest, cancellationToken);

        var contentType = request.Format switch
        {
            Models.Requests.License.ExportFormat.Csv => "text/csv",
            Models.Requests.License.ExportFormat.Excel => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            Models.Requests.License.ExportFormat.Json => "application/json",
            _ => "application/octet-stream"
        };

        var fileName = $"activation_codes_{DateTime.UtcNow:yyyyMMdd_HHmmss}.{request.Format.ToString().ToLower()}";

        return File(Convert.FromBase64String(result.FileContent), contentType, fileName);
    }

    /// <summary>
    /// 获取激活记录
    /// </summary>
    /// <param name="codeId">激活码ID</param>
    /// <param name="pageNumber">页码</param>
    /// <param name="pageSize">页面大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活记录列表</returns>
    [HttpGet("{codeId:guid}/activation-records")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(PagedResult<ActivationRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> GetActivationRecordsAsync(
        Guid codeId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var records = await _activationCodeService.GetActivationRecordsAsync(codeId, pageNumber, pageSize, cancellationToken);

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
}