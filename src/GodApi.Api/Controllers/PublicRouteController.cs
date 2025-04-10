using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses.Routes;
using GodApi.Application.Content.Interfaces;
using GodApi.Application.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace GodApi.Api.Controllers;

/// <summary>
/// 公共路由控制器 - 用于直接通过URL路径执行路由
/// </summary>
[ApiController]
[Route("r")]
public class PublicRouteController : ControllerBase
{
    private readonly IRouteExecutionService _routeExecutionService;
    private readonly ILogger<PublicRouteController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routeExecutionService">路由执行服务</param>
    /// <param name="logger">日志记录器</param>
    public PublicRouteController(
        IRouteExecutionService routeExecutionService,
        ILogger<PublicRouteController> logger)
    {
        _routeExecutionService = routeExecutionService;
        _logger = logger;
    }

    /// <summary>
    /// 执行路由 - 处理任何路径
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由执行结果</returns>
    [HttpGet("{*path}")]
    [ProducesResponseType(typeof(ApiResult<RouteExecuteResponseVo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExecuteRoute(
        string path,
        CancellationToken cancellationToken)
    {
        // 将 IQueryCollection 转换为 Dictionary<string, string>
        var parameters = new Dictionary<string, string>();
        foreach (var key in Request.Query.Keys)
        {
            parameters[key] = Request.Query[key];
        }

        return await ProcessRouteRequest(path, parameters, cancellationToken);
    }

    /// <summary>
    /// 执行路由 - POST方法
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由执行结果</returns>
    [HttpPost("{*path}")]
    [ProducesResponseType(typeof(ApiResult<RouteExecuteResponseVo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExecuteRoutePost(
        string path,
        CancellationToken cancellationToken)
    {
        // 从POST请求的Form表单中获取参数
        Dictionary<string, string> parameters = new Dictionary<string, string>();

        foreach (var key in Request.Form.Keys)
        {
            parameters[key] = Request.Form[key];
        }

        return await ProcessRouteRequest(path, parameters, cancellationToken);
    }

    /// <summary>
    /// 处理路由请求
    /// </summary>
    private async Task<IActionResult> ProcessRouteRequest(
        string path,
        Dictionary<string, string> parameters,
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

            // 执行路由
            var result = await _routeExecutionService.ExecuteRouteAsync(
                path,
                parameters,
                userId,
                ipAddress,
                userAgent,
                referrer,
                cancellationToken);

            // 根据响应类型处理结果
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

                case Domain.Models.Content.CustomRouteResponseType.Image:
                    if (result.FilePaths?.Count > 0)
                    {
                        // 返回第一个文件
                        return PhysicalFile(result.FilePaths[0], result.ContentType ?? "image/jpeg");
                    }
                    break;

                case Domain.Models.Content.CustomRouteResponseType.Video:
                case Domain.Models.Content.CustomRouteResponseType.Audio:
                case Domain.Models.Content.CustomRouteResponseType.FileStream:
                    if (result.FilePaths?.Count > 0)
                    {
                        return PhysicalFile(result.FilePaths[0], result.ContentType ?? "application/octet-stream");
                    }
                    break;
            }

            // 如果没有特殊处理，返回一个通用响应
            if (!string.IsNullOrEmpty(result.Content))
            {
                return Content(result.Content, result.ContentType ?? "text/plain");
            }
            else if (result.FilePaths?.Count > 0)
            {
                return PhysicalFile(result.FilePaths[0], result.ContentType ?? "application/octet-stream");
            }
            else
            {
                // 如果没有内容，返回一个空响应
                return NoContent();
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "路由执行访问被拒绝: {Path}", path);
            return Unauthorized(ApiResult.CreateFail("访问被拒绝: " + ex.Message, 401));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "找不到路由: {Path}", path);
            return NotFound(ApiResult.CreateFail("找不到路由: " + ex.Message, 404));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "路由参数验证失败: {Path}", path);
            return BadRequest(ApiResult.CreateFail("参数验证失败: " + ex.Message, 400));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "路由执行异常: {Path}", path);
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResult.CreateFail("执行路由时发生内部错误", 500));
        }
    }
}