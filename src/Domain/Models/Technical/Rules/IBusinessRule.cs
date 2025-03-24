namespace GodApi.Domain.Models.Technical.Rules;

/// <summary>
/// 业务规则接口
/// </summary>
public interface IBusinessRule
{
    /// <summary>
    /// 检查业务规则是否被满足
    /// </summary>
    /// <returns>是否满足</returns>
    bool IsSatisfiedBy();
    
    /// <summary>
    /// 获取违反规则时的错误消息
    /// </summary>
    /// <returns>错误消息</returns>
    string Message { get; }
} 