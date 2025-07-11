namespace GodApi.Domain.Models.Technical.Validation;

/// <summary>
/// 可验证接口
/// </summary>
public interface IValidatable
{
    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    ValidationResult Validate();
} 