using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Technical;

/// <summary>
/// 支持验证的实体基类
/// </summary>
public abstract class ValidationEntity : Entity, IValidatable
{
    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    public abstract ValidationResult Validate();
    
    /// <summary>
    /// 验证实体并在无效时抛出异常
    /// </summary>
    /// <param name="message">异常消息</param>
    /// <exception cref="DomainValidationException">验证异常</exception>
    protected void ValidateAndThrow(string message = "实体验证失败")
    {
        var validationResult = Validate();
        validationResult.ThrowIfInvalid(message);
    }
} 