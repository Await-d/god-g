using System.Collections.Generic;
using System.Linq;

namespace GodApi.Domain.Models.Technical.Validation;

/// <summary>
/// 验证结果
/// </summary>
public class ValidationResult
{
    private readonly List<ValidationError> _errors = new List<ValidationError>();

    /// <summary>
    /// 验证错误集合
    /// </summary>
    public IReadOnlyList<ValidationError> Errors => _errors.AsReadOnly();

    /// <summary>
    /// 是否有错误
    /// </summary>
    public bool HasErrors => _errors.Any();

    /// <summary>
    /// 添加错误
    /// </summary>
    /// <param name="propertyName">属性名</param>
    /// <param name="errorMessage">错误消息</param>
    public void AddError(string propertyName, string errorMessage)
    {
        _errors.Add(new ValidationError(propertyName, errorMessage));
    }

    /// <summary>
    /// 添加多个错误
    /// </summary>
    /// <param name="errors">错误集合</param>
    public void AddErrors(IEnumerable<ValidationError> errors)
    {
        _errors.AddRange(errors);
    }

    /// <summary>
    /// 创建成功的验证结果
    /// </summary>
    /// <returns>验证结果</returns>
    public static ValidationResult Success()
    {
        return new ValidationResult();
    }

    /// <summary>
    /// 创建失败的验证结果
    /// </summary>
    /// <param name="propertyName">属性名</param>
    /// <param name="errorMessage">错误消息</param>
    /// <returns>验证结果</returns>
    public static ValidationResult Failure(string propertyName, string errorMessage)
    {
        var result = new ValidationResult();
        result.AddError(propertyName, errorMessage);
        return result;
    }

    /// <summary>
    /// 抛出验证异常（如果有错误）
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <exception cref="DomainValidationException">验证异常</exception>
    public void ThrowIfInvalid(string message = "验证失败")
    {
        if (HasErrors)
        {
            throw new DomainValidationException(message, Errors);
        }
    }

    /// <summary>
    /// 组合多个验证结果
    /// </summary>
    /// <param name="results">验证结果集合</param>
    /// <returns>合并后的验证结果</returns>
    public static ValidationResult Combine(params ValidationResult[] results)
    {
        var combinedResult = new ValidationResult();
        
        foreach (var result in results)
        {
            if (result.HasErrors)
            {
                combinedResult.AddErrors(result.Errors);
            }
        }
        
        return combinedResult;
    }
} 