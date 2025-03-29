using System;

namespace GodApi.Domain.Models.Route;

/// <summary>
/// 免费路由配额模型
/// </summary>
public class FreeRouteQuota
{
    /// <summary>
    /// 唯一标识符
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 关联的路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 每日访问限制
    /// </summary>
    public int DailyLimit { get; private set; }

    /// <summary>
    /// 每周访问限制
    /// </summary>
    public int WeeklyLimit { get; private set; }

    /// <summary>
    /// 每月访问限制
    /// </summary>
    public int MonthlyLimit { get; private set; }

    /// <summary>
    /// 每个IP每日访问限制
    /// </summary>
    public int DailyLimitPerIp { get; private set; }

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuthentication { get; private set; }

    /// <summary>
    /// 是否启用白名单
    /// </summary>
    public bool EnableWhitelist { get; private set; }

    /// <summary>
    /// 开始生效时间
    /// </summary>
    public DateTime? EffectiveFrom { get; private set; }

    /// <summary>
    /// 结束生效时间
    /// </summary>
    public DateTime? EffectiveTo { get; private set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private FreeRouteQuota()
    {
    }

    /// <summary>
    /// 创建新的免费路由配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="dailyLimit">每日访问限制</param>
    /// <param name="weeklyLimit">每周访问限制</param>
    /// <param name="monthlyLimit">每月访问限制</param>
    /// <param name="dailyLimitPerIp">每个IP每日访问限制</param>
    /// <param name="requireAuthentication">是否需要用户认证</param>
    /// <param name="enableWhitelist">是否启用白名单</param>
    /// <param name="effectiveFrom">开始生效时间</param>
    /// <param name="effectiveTo">结束生效时间</param>
    public FreeRouteQuota(
        Guid routeId,
        int dailyLimit = 1000,
        int weeklyLimit = 5000,
        int monthlyLimit = 20000,
        int dailyLimitPerIp = 10,
        bool requireAuthentication = false,
        bool enableWhitelist = false,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (dailyLimit <= 0)
        {
            throw new ArgumentException("每日访问限制必须大于0", nameof(dailyLimit));
        }

        if (weeklyLimit <= 0)
        {
            throw new ArgumentException("每周访问限制必须大于0", nameof(weeklyLimit));
        }

        if (monthlyLimit <= 0)
        {
            throw new ArgumentException("每月访问限制必须大于0", nameof(monthlyLimit));
        }

        if (dailyLimitPerIp <= 0)
        {
            throw new ArgumentException("每个IP每日访问限制必须大于0", nameof(dailyLimitPerIp));
        }

        if (effectiveFrom.HasValue && effectiveTo.HasValue && effectiveFrom.Value > effectiveTo.Value)
        {
            throw new ArgumentException("开始生效时间不能晚于结束生效时间");
        }

        Id = Guid.NewGuid();
        RouteId = routeId;
        DailyLimit = dailyLimit;
        WeeklyLimit = weeklyLimit;
        MonthlyLimit = monthlyLimit;
        DailyLimitPerIp = dailyLimitPerIp;
        RequireAuthentication = requireAuthentication;
        EnableWhitelist = enableWhitelist;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新免费路由配额
    /// </summary>
    /// <param name="dailyLimit">每日访问限制</param>
    /// <param name="weeklyLimit">每周访问限制</param>
    /// <param name="monthlyLimit">每月访问限制</param>
    /// <param name="dailyLimitPerIp">每个IP每日访问限制</param>
    /// <param name="requireAuthentication">是否需要用户认证</param>
    /// <param name="enableWhitelist">是否启用白名单</param>
    /// <param name="effectiveFrom">开始生效时间</param>
    /// <param name="effectiveTo">结束生效时间</param>
    public void Update(
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int dailyLimitPerIp,
        bool requireAuthentication,
        bool enableWhitelist,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null)
    {
        if (dailyLimit <= 0)
        {
            throw new ArgumentException("每日访问限制必须大于0", nameof(dailyLimit));
        }

        if (weeklyLimit <= 0)
        {
            throw new ArgumentException("每周访问限制必须大于0", nameof(weeklyLimit));
        }

        if (monthlyLimit <= 0)
        {
            throw new ArgumentException("每月访问限制必须大于0", nameof(monthlyLimit));
        }

        if (dailyLimitPerIp <= 0)
        {
            throw new ArgumentException("每个IP每日访问限制必须大于0", nameof(dailyLimitPerIp));
        }

        if (effectiveFrom.HasValue && effectiveTo.HasValue && effectiveFrom.Value > effectiveTo.Value)
        {
            throw new ArgumentException("开始生效时间不能晚于结束生效时间");
        }

        DailyLimit = dailyLimit;
        WeeklyLimit = weeklyLimit;
        MonthlyLimit = monthlyLimit;
        DailyLimitPerIp = dailyLimitPerIp;
        RequireAuthentication = requireAuthentication;
        EnableWhitelist = enableWhitelist;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 检查免费路由是否在有效期内
    /// </summary>
    /// <returns>是否在有效期内</returns>
    public bool IsEffective()
    {
        var now = DateTime.UtcNow;

        if (EffectiveFrom.HasValue && now < EffectiveFrom.Value)
        {
            return false;
        }

        if (EffectiveTo.HasValue && now > EffectiveTo.Value)
        {
            return false;
        }

        return true;
    }
}