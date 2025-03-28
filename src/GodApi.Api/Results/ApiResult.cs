using System;
using System.Text.Json.Serialization;

namespace GodApi.Api.Results
{
    /// <summary>
    /// API返回结果包装类（泛型版本，包含数据）
    /// </summary>
    /// <typeparam name="T">返回数据类型</typeparam>
    public class ApiResult<T>
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 返回数据
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// 错误详情（仅在失败时返回）
        /// </summary>
        public ErrorDetails Error { get; set; }

        /// <summary>
        /// 创建成功结果
        /// </summary>
        /// <param name="data">返回数据</param>
        /// <param name="message">成功消息</param>
        /// <returns>API结果</returns>
        public static ApiResult<T> CreateSuccess(T data, string message = "操作成功")
        {
            return new ApiResult<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Error = null
            };
        }

        /// <summary>
        /// 创建失败结果
        /// </summary>
        /// <param name="message">错误消息</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="errorDetails">错误详情</param>
        /// <returns>API结果</returns>
        public static ApiResult<T> CreateFail(string message, string errorCode = null, string errorDetails = null)
        {
            return new ApiResult<T>
            {
                Success = false,
                Message = message,
                Data = default,
                Error = new ErrorDetails
                {
                    ErrorCode = errorCode ?? "UNKNOWN_ERROR",
                    ErrorMessage = message,
                    Details = errorDetails
                }
            };
        }

        /// <summary>
        /// 从非泛型ApiResult创建
        /// </summary>
        /// <param name="result">非泛型ApiResult</param>
        /// <returns>泛型ApiResult，数据为默认值</returns>
        public static ApiResult<T> FromApiResult(ApiResult result)
        {
            return new ApiResult<T>
            {
                Success = result.Success,
                Message = result.Message,
                Data = default,
                Error = result.Error
            };
        }
    }

    /// <summary>
    /// API返回结果包装类（非泛型版本，不包含数据）
    /// </summary>
    public class ApiResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 错误详情（仅在失败时返回）
        /// </summary>
        public ErrorDetails Error { get; set; }

        /// <summary>
        /// 创建成功结果
        /// </summary>
        /// <param name="message">成功消息</param>
        /// <returns>API结果</returns>
        public static ApiResult CreateSuccess(string message = "操作成功")
        {
            return new ApiResult
            {
                Success = true,
                Message = message,
                Error = null
            };
        }

        /// <summary>
        /// 创建失败结果
        /// </summary>
        /// <param name="message">错误消息</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="errorDetails">错误详情</param>
        /// <returns>API结果</returns>
        public static ApiResult CreateFail(string message, string errorCode = null, string errorDetails = null)
        {
            return new ApiResult
            {
                Success = false,
                Message = message,
                Error = new ErrorDetails
                {
                    ErrorCode = errorCode ?? "UNKNOWN_ERROR",
                    ErrorMessage = message,
                    Details = errorDetails
                }
            };
        }
    }

    /// <summary>
    /// 错误详情类
    /// </summary>
    public class ErrorDetails
    {
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrorCode { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 详细错误信息
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// 验证错误信息（对应字段的错误）
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string[]> ValidationErrors { get; set; }
    }
}