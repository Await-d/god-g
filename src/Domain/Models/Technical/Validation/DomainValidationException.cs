using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical.Exceptions;

namespace GodApi.Domain.Models.Technical.Validation;

/// <summary>
/// 领域验证异常
/// </summary>
public class DomainValidationException : DomainException
{
    /// <summary>
    /// 验证错误信息集合
    /// </summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>
    /// 初始化领域验证异常
    /// </summary>
    /// <param name="message">异常消息</param>
    public DomainValidationException(string message) 
        : base(message, "VALIDATION_ERROR", false)
    {
        Errors = new List<ValidationError>();
    }

    /// <summary>
    /// 初始化领域验证异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="errors">验证错误信息集合</param>
    public DomainValidationException(string message, IReadOnlyList<ValidationError> errors) 
        : base(message, "VALIDATION_ERROR", false)
    {
        Errors = errors;
    }
    
    /// <summary>
    /// 初始化领域验证异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <param name="propertyName">属性名</param>
    /// <param name="errorMessage">错误消息</param>
    public DomainValidationException(string message, string propertyName, string errorMessage) 
        : base(message, "VALIDATION_ERROR", false)
    {
        var error = new ValidationError(propertyName, errorMessage);
        Errors = new List<ValidationError> { error };
    }
}

/// <summary>
/// 验证错误信息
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
    /// 初始化验证错误信息
    /// </summary>
    /// <param name="propertyName">属性名</param>
    /// <param name="errorMessage">错误消息</param>
    public ValidationError(string propertyName, string errorMessage)
    {
        PropertyName = propertyName;
        ErrorMessage = errorMessage;
    }
} 