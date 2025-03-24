using System.Text.Json.Serialization;

namespace GodApi.Api.Models.Responses;

/// <summary>
/// API统一返回结果
/// </summary>
/// <typeparam name="T">返回数据类型</typeparam>
public class ApiResult<T>
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// 状态码
    /// </summary>
    public int Code { get; set; }
    
    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// 数据
    /// </summary>
    public T? Data { get; set; }
    
    /// <summary>
    /// 创建成功结果
    /// </summary>
    /// <param name="data">数据</param>
    /// <param name="message">消息</param>
    /// <returns>API结果</returns>
    public static ApiResult<T> CreateSuccess(T data, string message = "操作成功")
    {
        return new ApiResult<T>
        {
            Success = true,
            Code = 200,
            Message = message,
            Data = data
        };
    }
    
    /// <summary>
    /// 创建失败结果
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="code">错误码</param>
    /// <returns>API结果</returns>
    public static ApiResult<T> CreateFail(string message = "操作失败", int code = 400)
    {
        return new ApiResult<T>
        {
            Success = false,
            Code = code,
            Message = message,
            Data = default
        };
    }
}

/// <summary>
/// API统一返回结果（无数据）
/// </summary>
public class ApiResult
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// 状态码
    /// </summary>
    public int Code { get; set; }
    
    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 详细信息
    /// </summary>
    public object? Details { get; set; }
    
    /// <summary>
    /// 创建成功结果
    /// </summary>
    /// <param name="message">消息</param>
    /// <returns>API结果</returns>
    public static ApiResult CreateSuccess(string message = "操作成功")
    {
        return new ApiResult
        {
            Success = true,
            Code = 200,
            Message = message
        };
    }
    
    /// <summary>
    /// 创建失败结果
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="code">错误码</param>
    /// <param name="details">错误详情</param>
    /// <returns>API结果</returns>
    public static ApiResult CreateFail(string message = "操作失败", int code = 400, object? details = null)
    {
        return new ApiResult
        {
            Success = false,
            Code = code,
            Message = message,
            Details = details
        };
    }
} 