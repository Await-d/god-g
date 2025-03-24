using System;
using System.Collections.Generic;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 查询验证异常
/// </summary>
public class QueryValidationException : ApplicationException
{
    /// <summary>
    /// 验证错误集合
    /// </summary>
    public IReadOnlyList<ValidationError> Errors { get; }
    
    /// <summary>
    /// 初始化查询验证异常
    /// </summary>
    /// <param name="errors">验证错误集合</param>
    public QueryValidationException(IEnumerable<ValidationError> errors)
        : base("查询验证失败", "QUERY_VALIDATION_ERROR")
    {
        Errors = errors as IReadOnlyList<ValidationError> ?? new List<ValidationError>(errors);
    }
    
    /// <summary>
    /// 初始化查询验证异常
    /// </summary>
    /// <param name="propertyName">属性名</param>
    /// <param name="errorMessage">错误消息</param>
    public QueryValidationException(string propertyName, string errorMessage)
        : base($"查询验证失败: {propertyName} - {errorMessage}", "QUERY_VALIDATION_ERROR")
    {
        Errors = new List<ValidationError> { new ValidationError(propertyName, errorMessage) };
    }
} 