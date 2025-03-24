using System;
using System.Collections.Generic;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 命令验证错误
/// </summary>
public class ValidationError
{
    /// <summary>
    /// 属性名
    /// </summary>
    public string PropertyName { get; }
    
    /// <summary>
    /// 错误消息
    /// </summary>
    public string ErrorMessage { get; }
    
    /// <summary>
    /// 初始化验证错误
    /// </summary>
    /// <param name="propertyName">属性名</param>
    /// <param name="errorMessage">错误消息</param>
    public ValidationError(string propertyName, string errorMessage)
    {
        PropertyName = propertyName;
        ErrorMessage = errorMessage;
    }
}

/// <summary>
/// 命令验证异常
/// </summary>
public class CommandValidationException : ApplicationException
{
    /// <summary>
    /// 验证错误集合
    /// </summary>
    public IReadOnlyList<ValidationError> Errors { get; }
    
    /// <summary>
    /// 初始化命令验证异常
    /// </summary>
    /// <param name="errors">验证错误集合</param>
    public CommandValidationException(IEnumerable<ValidationError> errors)
        : base("命令验证失败", "COMMAND_VALIDATION_ERROR")
    {
        Errors = errors as IReadOnlyList<ValidationError> ?? new List<ValidationError>(errors);
    }
    
    /// <summary>
    /// 初始化命令验证异常
    /// </summary>
    /// <param name="propertyName">属性名</param>
    /// <param name="errorMessage">错误消息</param>
    public CommandValidationException(string propertyName, string errorMessage)
        : base($"命令验证失败: {propertyName} - {errorMessage}", "COMMAND_VALIDATION_ERROR")
    {
        Errors = new List<ValidationError> { new ValidationError(propertyName, errorMessage) };
    }
    
    /// <summary>
    /// 从领域验证异常创建命令验证异常
    /// </summary>
    /// <param name="domainValidationException">领域验证异常</param>
    /// <returns>命令验证异常</returns>
    public static CommandValidationException FromDomainValidationException(
        GodApi.Domain.Models.Technical.Validation.DomainValidationException domainValidationException)
    {
        var errors = new List<ValidationError>();
        
        foreach (var error in domainValidationException.Errors)
        {
            errors.Add(new ValidationError(error.PropertyName, error.ErrorMessage));
        }
        
        return new CommandValidationException(errors);
    }
} 