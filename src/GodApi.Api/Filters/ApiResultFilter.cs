using GodApi.Api.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace GodApi.Api.Filters
{
    /// <summary>
    /// API结果过滤器 - 统一处理API响应格式
    /// </summary>
    public class ApiResultFilter : IActionFilter, IOrderedFilter
    {
        /// <summary>
        /// 执行顺序，数值越小越先执行
        /// </summary>
        public int Order => -1000;

        /// <summary>
        /// 在执行操作结果之前调用
        /// </summary>
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 在操作执行之前，ModelState验证不通过的情况处理
            if (!context.ModelState.IsValid)
            {
                var errors = new Dictionary<string, string[]>();

                // 收集验证错误信息
                foreach (var key in context.ModelState.Keys)
                {
                    var entry = context.ModelState[key];
                    if (entry.Errors.Count > 0)
                    {
                        var errorMessages = entry.Errors
                            .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "验证错误" : e.ErrorMessage)
                            .ToArray();

                        errors[key] = errorMessages;
                    }
                }

                // 创建包含验证错误的ApiResult
                var result = ApiResult.CreateFail("请求参数验证失败", "VALIDATION_ERROR");
                result.Error.ValidationErrors = errors;

                // 设置响应结果
                context.Result = new BadRequestObjectResult(result);
            }
        }

        /// <summary>
        /// 在执行操作结果之后调用
        /// </summary>
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // 操作执行后，处理异常情况
            if (context.Exception != null && !context.ExceptionHandled)
            {
                // 已被其他过滤器处理的异常不再处理
                return;
            }

            // 如果结果为null，则返回204 No Content
            if (context.Result == null)
            {
                context.Result = new NoContentResult();
                return;
            }

            // 处理不同类型的结果
            if (context.Result is ObjectResult objectResult)
            {
                // 如果返回值已经是ApiResult类型，则不做处理
                if (objectResult.Value is ApiResult ||
                    (objectResult.Value != null && objectResult.Value.GetType().IsGenericType &&
                     objectResult.Value.GetType().GetGenericTypeDefinition() == typeof(ApiResult<>)))
                {
                    return;
                }

                // 其他情况，包装成ApiResult
                var statusCode = objectResult.StatusCode ?? (int)HttpStatusCode.OK;

                // 成功状态码 (2xx)
                if (statusCode >= 200 && statusCode < 300)
                {
                    if (objectResult.Value == null)
                    {
                        context.Result = new ObjectResult(ApiResult.CreateSuccess())
                        {
                            StatusCode = statusCode
                        };
                    }
                    else
                    {
                        var resultType = typeof(ApiResult<>).MakeGenericType(objectResult.Value.GetType());
                        var method = resultType.GetMethod("CreateSuccess", new[] { objectResult.Value.GetType(), typeof(string) });
                        var result = method.Invoke(null, new[] { objectResult.Value, "操作成功" });

                        context.Result = new ObjectResult(result)
                        {
                            StatusCode = statusCode
                        };
                    }
                }
                // 错误状态码
                else
                {
                    context.Result = new ObjectResult(ApiResult.CreateFail("请求处理失败", $"HTTP_{statusCode}"))
                    {
                        StatusCode = statusCode
                    };
                }
            }
            // 处理其他类型的结果
            else if (context.Result is StatusCodeResult statusCodeResult)
            {
                var statusCode = statusCodeResult.StatusCode;

                // 成功状态码 (2xx)
                if (statusCode >= 200 && statusCode < 300)
                {
                    context.Result = new ObjectResult(ApiResult.CreateSuccess())
                    {
                        StatusCode = statusCode
                    };
                }
                // 错误状态码
                else
                {
                    context.Result = new ObjectResult(ApiResult.CreateFail("请求处理失败", $"HTTP_{statusCode}"))
                    {
                        StatusCode = statusCode
                    };
                }
            }
        }
    }
}