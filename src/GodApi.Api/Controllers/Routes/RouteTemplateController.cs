using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using GodApi.Api.Models.Responses;
using GodApi.Api.Models.Requests.Routes;
using GodApi.Application.Routes.DTOs;
using GodApi.Application.Routes.Interfaces;
using System.Linq;
using GodApi.Application.Responses;

namespace GodApi.Api.Controllers.Routes;

/// <summary>
/// 路由模板控制器
/// </summary>
/// <remarks>
/// 路由模板API允许管理员创建、查询、更新和删除路由模板。
/// 路由模板可以被用户用于快速创建自定义路由。
/// </remarks>
[ApiController]
[Route("api/route-templates")]
[Authorize(Roles = "Admin")]
public class RouteTemplateController : ControllerBase
{
    private readonly IRouteTemplateService _routeTemplateService;
    private readonly ILogger<RouteTemplateController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routeTemplateService">路由模板服务</param>
    /// <param name="logger">日志器</param>
    public RouteTemplateController(IRouteTemplateService routeTemplateService, ILogger<RouteTemplateController> logger)
    {
        _routeTemplateService = routeTemplateService ?? throw new ArgumentNullException(nameof(routeTemplateService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 获取所有路由模板
    /// </summary>
    /// <returns>路由模板列表</returns>
    /// <response code="200">返回所有路由模板</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">没有权限访问</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<List<RouteTemplateDto>>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<ApiResult<List<RouteTemplateDto>>>> GetAllTemplates()
    {
        try
        {
            var templates = await _routeTemplateService.GetAllTemplatesAsync();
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
    /// 根据名称获取路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <returns>路由模板详情</returns>
    /// <response code="200">返回指定名称的路由模板</response>
    /// <response code="404">未找到指定名称的路由模板</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">没有权限访问</response>
    [HttpGet("{name}")]
    [ProducesResponseType(typeof(ApiResult<RouteTemplateDto>), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<ApiResult<RouteTemplateDto>>> GetTemplateByName(string name)
    {
        try
        {
            var template = await _routeTemplateService.GetTemplateByNameAsync(name);
            if (template == null)
            {
                return NotFound(ApiResult<RouteTemplateDto>.CreateFail($"找不到名称为 {name} 的路由模板", 404));
            }

            return Ok(ApiResult<RouteTemplateDto>.CreateSuccess(template, "获取路由模板成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权访问路由模板");
            return Unauthorized(ApiResult<RouteTemplateDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由模板详情时发生错误，模板名称: {TemplateName}", name);
            return BadRequest(ApiResult<RouteTemplateDto>.CreateFail("获取路由模板详情失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 创建路由模板
    /// </summary>
    /// <param name="request">创建模板请求</param>
    /// <returns>创建的路由模板详情</returns>
    /// <response code="201">返回新创建的路由模板</response>
    /// <response code="400">请求数据验证失败</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">没有权限访问</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<RouteTemplateDto>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<ApiResult<RouteTemplateDto>>> CreateTemplate([FromBody] CreateRouteTemplateRequestVo request)
    {
        try
        {
            var templateName = await _routeTemplateService.CreateTemplateAsync(
                request.Name,
                request.Description,
                request.PathPattern,
                request.TargetType,
                request.DefaultResponseType,
                request.DefaultResponseTemplate,
                request.Parameters?.Select(MapToParameterDto).ToList() ?? new List<RouteParameterDto>());

            var createdTemplate = await _routeTemplateService.GetTemplateByNameAsync(templateName);

            return CreatedAtAction(
                nameof(GetTemplateByName),
                new { name = templateName },
                ApiResult<RouteTemplateDto>.CreateSuccess(createdTemplate, "创建路由模板成功")
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权创建路由模板");
            return Unauthorized(ApiResult<RouteTemplateDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建路由模板时发生错误");
            return BadRequest(ApiResult<RouteTemplateDto>.CreateFail("创建路由模板失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 更新路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="request">更新模板请求</param>
    /// <returns>更新后的路由模板详情</returns>
    /// <response code="200">返回更新后的路由模板</response>
    /// <response code="400">请求数据验证失败</response>
    /// <response code="404">未找到指定名称的路由模板</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">没有权限访问</response>
    [HttpPut("{name}")]
    [ProducesResponseType(typeof(ApiResult<RouteTemplateDto>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<ApiResult<RouteTemplateDto>>> UpdateTemplate(string name, [FromBody] CreateRouteTemplateRequestVo request)
    {
        try
        {
            var success = await _routeTemplateService.UpdateTemplateAsync(
                name,
                request.Description,
                request.PathPattern,
                request.TargetType,
                request.DefaultResponseType,
                request.DefaultResponseTemplate,
                request.Parameters?.Select(MapToParameterDto).ToList() ?? new List<RouteParameterDto>());

            if (!success)
            {
                return NotFound(ApiResult<RouteTemplateDto>.CreateFail($"找不到名称为 {name} 的路由模板", 404));
            }

            var updatedTemplate = await _routeTemplateService.GetTemplateByNameAsync(name);

            return Ok(ApiResult<RouteTemplateDto>.CreateSuccess(updatedTemplate, "更新路由模板成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权更新路由模板");
            return Unauthorized(ApiResult<RouteTemplateDto>.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新路由模板时发生错误，模板名称: {TemplateName}", name);
            return BadRequest(ApiResult<RouteTemplateDto>.CreateFail("更新路由模板失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 删除路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <returns>操作结果</returns>
    /// <response code="200">成功删除路由模板</response>
    /// <response code="404">未找到指定名称的路由模板</response>
    /// <response code="401">未授权访问</response>
    /// <response code="403">没有权限访问</response>
    [HttpDelete("{name}")]
    [ProducesResponseType(typeof(ApiResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<ApiResult>> DeleteTemplate(string name)
    {
        try
        {
            var success = await _routeTemplateService.DeleteTemplateAsync(name);

            if (!success)
            {
                return NotFound(ApiResult.CreateFail($"找不到名称为 {name} 的路由模板", 404));
            }

            return Ok(ApiResult.CreateSuccess("删除路由模板成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "未授权删除路由模板");
            return Unauthorized(ApiResult.CreateFail(ex.Message, 401));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除路由模板时发生错误，模板名称: {TemplateName}", name);
            return BadRequest(ApiResult.CreateFail("删除路由模板失败: " + ex.Message));
        }
    }

    /// <summary>
    /// 将路由参数VO映射为DTO
    /// </summary>
    /// <param name="vo">路由参数VO</param>
    /// <returns>路由参数DTO</returns>
    private static RouteParameterDto MapToParameterDto(RouteParameterVo vo)
    {
        return new RouteParameterDto
        {
            Name = vo.Name,
            Description = vo.Description,
            IsRequired = vo.IsRequired,
            DefaultValue = vo.DefaultValue,
            ValidationRule = vo.ValidationRule
        };
    }
}