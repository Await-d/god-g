namespace GodApi.Domain.Models.Technical.Validation;

/// <summary>
/// 验证器接口
/// </summary>
/// <typeparam name="T">被验证的实体类型</typeparam>
public interface IValidator<in T>
{
    /// <summary>
    /// 验证实体
    /// </summary>
    /// <param name="entity">待验证的实体</param>
    /// <returns>验证结果</returns>
    ValidationResult Validate(T entity);
} 