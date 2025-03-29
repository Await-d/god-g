using System.Collections.Generic;

namespace GodApi.Application.Routes.DTOs;

/// <summary>
/// 路由验证结果数据传输对象
/// </summary>
public class RouteValidationResultDto
{
    /// <summary>
    /// 是否验证通过
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 错误消息列表
    /// </summary>
    public Dictionary<string, string> Errors { get; set; } = new Dictionary<string, string>();

    /// <summary>
    /// 创建一个验证成功的结果
    /// </summary>
    /// <returns>验证结果</returns>
    public static RouteValidationResultDto Success()
    {
        return new RouteValidationResultDto
        {
            IsValid = true
        };
    }

    /// <summary>
    /// 创建一个验证失败的结果
    /// </summary>
    /// <param name="errors">错误消息字典</param>
    /// <returns>验证结果</returns>
    public static RouteValidationResultDto Fail(Dictionary<string, string> errors)
    {
        return new RouteValidationResultDto
        {
            IsValid = false,
            Errors = errors
        };
    }

    /// <summary>
    /// 添加错误消息
    /// </summary>
    /// <param name="parameterName">参数名称</param>
    /// <param name="errorMessage">错误消息</param>
    public void AddError(string parameterName, string errorMessage)
    {
        IsValid = false;
        Errors[parameterName] = errorMessage;
    }
}