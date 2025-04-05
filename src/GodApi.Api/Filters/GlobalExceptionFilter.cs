using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using FluentValidation;
using GodApi.Api.Models.Responses;
using GodApi.Application.Responses;

namespace GodApi.Api.Filters
{
    /// <summary>
    /// 全局异常过滤器 - 捕获并处理所有未处理的异常
    /// </summary>
    public class GlobalExceptionFilter : IExceptionFilter, IOrderedFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;
        private readonly IWebHostEnvironment _environment;

        /// <summary>
        /// 执行顺序，越小越先执行
        /// </summary>
        public int Order => -2000;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger">日志记录器</param>
        /// <param name="environment">环境信息</param>
        public GlobalExceptionFilter(
            ILogger<GlobalExceptionFilter> logger,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        /// <summary>
        /// 异常处理
        /// </summary>
        public void OnException(ExceptionContext context)
        {
            // 记录异常
            _logger.LogError(context.Exception, "API请求处理异常: {Message}", context.Exception.Message);

            // 根据异常类型设置不同的状态码和错误信息
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
            string errorCode = "INTERNAL_ERROR";
            string message = "服务器内部错误";
            string details = null;

            // 根据异常类型处理
            var exception = context.Exception;

            // 领域异常
            if (exception is DomainException domainException)
            {
                statusCode = HttpStatusCode.BadRequest;
                errorCode = domainException.Code;
                message = domainException.Message;
            }
            // 实体验证异常
            else if (exception is ValidationException validationException)
            {
                statusCode = HttpStatusCode.BadRequest;
                errorCode = "VALIDATION_ERROR";
                message = "输入验证失败";

                var errors = new Dictionary<string, string[]>();
                foreach (var error in validationException.Errors)
                {
                    var propertyName = error.PropertyName;
                    if (!errors.ContainsKey(propertyName))
                    {
                        errors[propertyName] = new string[] { error.ErrorMessage };
                    }
                    else
                    {
                        var messages = errors[propertyName].ToList();
                        messages.Add(error.ErrorMessage);
                        errors[propertyName] = messages.ToArray();
                    }
                }

                var result = ApiResult.CreateFail(message, 400);
                result.Details = errors;

                context.Result = new ObjectResult(result)
                {
                    StatusCode = (int)statusCode
                };
                context.ExceptionHandled = true;
                return;
            }
            // 未找到资源异常
            else if (exception is KeyNotFoundException)
            {
                statusCode = HttpStatusCode.NotFound;
                errorCode = "RESOURCE_NOT_FOUND";
                message = "未找到请求的资源";
            }
            // 未授权异常
            else if (exception is UnauthorizedAccessException)
            {
                statusCode = HttpStatusCode.Unauthorized;
                errorCode = "UNAUTHORIZED";
                message = "未授权的访问";
            }
            // 参数异常
            else if (exception is ArgumentException)
            {
                statusCode = HttpStatusCode.BadRequest;
                errorCode = "INVALID_ARGUMENT";
                message = exception.Message;
            }
            // 其他异常
            else
            {
                // 在开发环境下返回详细错误信息
                if (_environment.IsDevelopment())
                {
                    details = exception.ToString();
                }
            }

            // 创建API结果
            var apiResult = ApiResult.CreateFail(message, (int)statusCode, details);

            // 设置响应
            context.Result = new ObjectResult(apiResult)
            {
                StatusCode = (int)statusCode
            };

            // 标记异常已处理
            context.ExceptionHandled = true;
        }
    }
}