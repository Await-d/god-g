using System.ComponentModel;

namespace GodApi.Domain.Models.License;

/// <summary>
/// 激活码类型枚举
/// 定义不同的激活场景和业务模式
/// </summary>
public enum ActivationCodeType
{
    /// <summary>
    /// 个人VIP激活码
    /// 单用户使用，绑定设备
    /// </summary>
    [Description("个人VIP")]
    Individual = 1,

    /// <summary>
    /// 企业团队激活码
    /// 可供多个用户使用，有使用配额限制
    /// </summary>
    [Description("企业团队")]
    Enterprise = 2,

    /// <summary>
    /// 试用激活码
    /// 临时使用，功能和时间受限
    /// </summary>
    [Description("试用版")]
    Trial = 3,

    /// <summary>
    /// 批量激活码
    /// 用于批量分发，每次激活生成独立许可
    /// </summary>
    [Description("批量激活")]
    Bulk = 4,

    /// <summary>
    /// 临时激活码
    /// 短期使用，通常用于演示或临时访问
    /// </summary>
    [Description("临时激活")]
    Temporary = 5,

    /// <summary>
    /// 升级激活码
    /// 用于现有用户升级VIP等级
    /// </summary>
    [Description("升级激活")]
    Upgrade = 6,

    /// <summary>
    /// 续费激活码
    /// 用于延长现有VIP服务期限
    /// </summary>
    [Description("续费激活")]
    Renewal = 7,

    /// <summary>
    /// 礼品激活码
    /// 作为礼品赠送给其他用户
    /// </summary>
    [Description("礼品码")]
    Gift = 8,

    /// <summary>
    /// 推广激活码
    /// 用于营销推广活动
    /// </summary>
    [Description("推广码")]
    Promotional = 9,

    /// <summary>
    /// 开发测试激活码
    /// 仅用于开发和测试环境
    /// </summary>
    [Description("测试码")]
    Development = 10
}

/// <summary>
/// 激活码类型扩展方法
/// </summary>
public static class ActivationCodeTypeExtensions
{
    /// <summary>
    /// 获取激活码类型的显示名称
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>显示名称</returns>
    public static string GetDisplayName(this ActivationCodeType codeType)
    {
        var field = codeType.GetType().GetField(codeType.ToString());
        if (field == null) return codeType.ToString();

        var attribute = (DescriptionAttribute)System.Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
        return attribute?.Description ?? codeType.ToString();
    }

    /// <summary>
    /// 检查激活码类型是否支持多用户
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>是否支持多用户</returns>
    public static bool SupportsMultipleUsers(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Enterprise => true,
            ActivationCodeType.Bulk => true,
            ActivationCodeType.Promotional => true,
            _ => false
        };
    }

    /// <summary>
    /// 检查激活码类型是否需要设备绑定
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>是否需要设备绑定</returns>
    public static bool RequiresDeviceBinding(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Individual => true,
            ActivationCodeType.Trial => true,
            ActivationCodeType.Temporary => false,
            ActivationCodeType.Development => false,
            _ => true
        };
    }

    /// <summary>
    /// 获取激活码类型的默认使用限制
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>默认使用限制</returns>
    public static int GetDefaultUsageLimit(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Individual => 1,
            ActivationCodeType.Enterprise => 50,
            ActivationCodeType.Trial => 1,
            ActivationCodeType.Bulk => 100,
            ActivationCodeType.Temporary => 5,
            ActivationCodeType.Upgrade => 1,
            ActivationCodeType.Renewal => 1,
            ActivationCodeType.Gift => 1,
            ActivationCodeType.Promotional => 10,
            ActivationCodeType.Development => -1, // 无限制
            _ => 1
        };
    }

    /// <summary>
    /// 获取激活码类型的默认有效期（天数）
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>默认有效期天数，null表示永久有效</returns>
    public static int? GetDefaultValidityDays(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Individual => null,
            ActivationCodeType.Enterprise => null,
            ActivationCodeType.Trial => 30,
            ActivationCodeType.Bulk => 365,
            ActivationCodeType.Temporary => 7,
            ActivationCodeType.Upgrade => null,
            ActivationCodeType.Renewal => null,
            ActivationCodeType.Gift => 365,
            ActivationCodeType.Promotional => 90,
            ActivationCodeType.Development => 365,
            _ => 30
        };
    }

    /// <summary>
    /// 检查激活码类型是否允许离线验证
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>是否允许离线验证</returns>
    public static bool AllowsOfflineValidation(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Individual => true,
            ActivationCodeType.Enterprise => true,
            ActivationCodeType.Trial => false,
            ActivationCodeType.Temporary => false,
            ActivationCodeType.Development => true,
            _ => true
        };
    }

    /// <summary>
    /// 获取激活码类型的优先级（数字越小优先级越高）
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>优先级</returns>
    public static int GetPriority(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Development => 1,
            ActivationCodeType.Individual => 2,
            ActivationCodeType.Enterprise => 3,
            ActivationCodeType.Upgrade => 4,
            ActivationCodeType.Renewal => 5,
            ActivationCodeType.Gift => 6,
            ActivationCodeType.Trial => 7,
            ActivationCodeType.Promotional => 8,
            ActivationCodeType.Bulk => 9,
            ActivationCodeType.Temporary => 10,
            _ => 999
        };
    }

    /// <summary>
    /// 检查激活码类型是否可以延期
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>是否可以延期</returns>
    public static bool CanExtend(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Temporary => false,
            ActivationCodeType.Development => false,
            _ => true
        };
    }

    /// <summary>
    /// 检查激活码类型是否需要管理员权限创建
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <returns>是否需要管理员权限</returns>
    public static bool RequiresAdminPermission(this ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Enterprise => true,
            ActivationCodeType.Bulk => true,
            ActivationCodeType.Development => true,
            ActivationCodeType.Promotional => true,
            _ => false
        };
    }
}