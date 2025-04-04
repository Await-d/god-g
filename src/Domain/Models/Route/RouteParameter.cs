using System;

namespace GodApi.Domain.Models.Route;

public class RouteParameter
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public bool IsRequired { get; private set; }
    public string? DefaultValue { get; private set; }
    public string ValidationRule { get; private set; }
    public Guid DynamicRouteId { get; private set; }

    private RouteParameter()
    {
        // For EF Core
    }

    public RouteParameter(string name, string description, bool isRequired, string defaultValue = null, string validationRule = null)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? "";
        IsRequired = isRequired;
        DefaultValue = defaultValue;
        ValidationRule = validationRule;
    }

    /// <summary>
    /// 验证参数值
    /// </summary>
    /// <param name="value">参数值</param>
    /// <returns>是否有效</returns>
    public bool ValidateValue(string value)
    {
        // 检查必需参数
        if (IsRequired && string.IsNullOrEmpty(value))
        {
            return false;
        }

        // 如果有验证规则，则使用正则表达式验证
        if (!string.IsNullOrEmpty(ValidationRule) && !string.IsNullOrEmpty(value))
        {
            try
            {
                var regex = new System.Text.RegularExpressions.Regex(ValidationRule);
                return regex.IsMatch(value);
            }
            catch
            {
                // 如果正则表达式无效，则忽略验证
                return true;
            }
        }

        return true;
    }
}