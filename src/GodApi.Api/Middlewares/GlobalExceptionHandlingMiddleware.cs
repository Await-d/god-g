using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Technical.Exceptions;
using GodApi.Domain.Models.Technical.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Middlewares;

/// <summary>
/// 全局异常处理中间件
/// </summary>
public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
    
    /// <summary>
    /// 初始化全局异常处理中间件
    /// </summary>
    /// <param name="next">请求委托</param>
    /// <param name="logger">日志记录器</param>
    public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    /// <summary>
    /// 处理请求
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
    
    /// <summary>
    /// 处理异常
    /// </summary>
    /// <param name="context">HTTP上下文</param>
    /// <param name="exception">异常</param>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An unhandled exception has occurred: {Message}", exception.Message);
        
        context.Response.ContentType = "application/json";
        
        var statusCode = HttpStatusCode.InternalServerError;
        var response = new ApiResult();
        
        // 根据异常类型设置响应状态码和消息
        switch (exception)
        {
            case ValidationException validationException:
                statusCode = HttpStatusCode.BadRequest;
                response = ApiResult.CreateFail(validationException.Message, (int)statusCode);
                break;
            
            case DomainValidationException domainValidationException:
                statusCode = HttpStatusCode.BadRequest;
                response = ApiResult.CreateFail(domainValidationException.Message, (int)statusCode);
                break;
            
            case EntityNotFoundException notFoundException:
                statusCode = HttpStatusCode.NotFound;
                response = ApiResult.CreateFail(notFoundException.Message, (int)statusCode);
                break;
                
            case BusinessRuleViolationException ruleException:
                statusCode = HttpStatusCode.BadRequest;
                response = ApiResult.CreateFail(ruleException.Message, (int)statusCode);
                break;
                
            case AuthorizationException authException:
                statusCode = HttpStatusCode.Forbidden;
                response = ApiResult.CreateFail(authException.Message, (int)statusCode);
                break;
                
            case ConcurrencyException concurrencyException:
                statusCode = HttpStatusCode.Conflict;
                response = ApiResult.CreateFail(concurrencyException.Message, (int)statusCode);
                break;
                
            default:
                statusCode = HttpStatusCode.InternalServerError;
                response = ApiResult.CreateFail("发生了内部服务器错误，请稍后再试", (int)statusCode);
                
                // 在开发环境中可以返回更详细的错误信息
                #if DEBUG
                response = ApiResult.CreateFail(exception.Message, (int)statusCode, new
                {
                    ExceptionType = exception.GetType().Name,
                    StackTrace = exception.StackTrace
                });
                #endif
                break;
        }
        
        var serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        var json = JsonSerializer.Serialize(response, serializerOptions);
        await context.Response.WriteAsync(json);
    }
}