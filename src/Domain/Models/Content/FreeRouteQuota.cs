// // ******************************************************************
// //       /\ /|       @file       FreeRouteQuota.cs
// //       \ V/        @brief      免费路由配额实体
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Content;

/// <summary>
/// 免费路由配额配置
/// </summary>
public class FreeRouteQuota : ValidationEntity, IAuditableEntity
{
    protected FreeRouteQuota()
    {
    }

    public FreeRouteQuota(
        Guid routeId,
        int dailyLimit = 1000,
        int weeklyLimit = 5000,
        int monthlyLimit = 20000,
        int ipDailyLimit = 100,
        bool requireAuth = false,
        bool isActive = true)
    {
        Id = Guid.NewGuid();
        RouteId = routeId;
        DailyLimit = dailyLimit;
        WeeklyLimit = weeklyLimit;
        MonthlyLimit = monthlyLimit;
        IpDailyLimit = ipDailyLimit;
        RequireAuth = requireAuth;
        IsActive = isActive;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        // 验证创建的配额配置
        ValidateAndThrow("创建配额配置失败：配置无效");
    }

    /// <summary>
    /// 关联路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 关联的自定义路由
    /// </summary>
    public virtual CustomRoute Route { get; private set; }

    /// <summary>
    /// 每日请求限制
    /// </summary>
    public int DailyLimit { get; private set; }

    /// <summary>
    /// 每周请求限制
    /// </summary>
    public int WeeklyLimit { get; private set; }

    /// <summary>
    /// 每月请求限制
    /// </summary>
    public int MonthlyLimit { get; private set; }

    /// <summary>
    /// 每IP每日请求限制
    /// </summary>
    public int IpDailyLimit { get; private set; }

    /// <summary>
    /// 是否需要用户认证
    /// </summary>
    public bool RequireAuth { get; private set; }

    /// <summary>
    /// 配额配置是否启用
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 更新配额设置
    /// </summary>
    /// <param name="dailyLimit">每日限制</param>
    /// <param name="weeklyLimit">每周限制</param>
    /// <param name="monthlyLimit">每月限制</param>
    /// <param name="ipDailyLimit">每IP每日限制</param>
    /// <param name="requireAuth">是否需要认证</param>
    /// <param name="isActive">是否启用</param>
    public void UpdateQuota(
        int dailyLimit,
        int weeklyLimit,
        int monthlyLimit,
        int ipDailyLimit,
        bool requireAuth,
        bool isActive)
    {
        DailyLimit = dailyLimit;
        WeeklyLimit = weeklyLimit;
        MonthlyLimit = monthlyLimit;
        IpDailyLimit = ipDailyLimit;
        RequireAuth = requireAuth;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;

        // 验证更新后的配额设置
        ValidateAndThrow("配额更新失败：配置无效");
    }

    /// <summary>
    /// 启用配额
    /// </summary>
    public void Enable()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用配额
    /// </summary>
    public void Disable()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证配额配置有效性
    /// </summary>
    /// <returns>验证是否通过</returns>
    public bool ValidateQuotaConfiguration()
    {
        // 限制值必须大于0
        if (DailyLimit <= 0 || WeeklyLimit <= 0 || MonthlyLimit <= 0 || IpDailyLimit <= 0)
            return false;

        // 每周限制应该大于或等于每日限制
        if (WeeklyLimit < DailyLimit)
            return false;

        // 每月限制应该大于或等于每周限制
        if (MonthlyLimit < WeeklyLimit)
            return false;

        // 每IP每日限制不应该超过总每日限制
        if (IpDailyLimit > DailyLimit)
            return false;

        return true;
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = new ValidationResult();

        // 验证配额限制值必须大于0
        if (DailyLimit <= 0)
        {
            result.AddError(nameof(DailyLimit), "每日限制必须大于0");
        }

        if (WeeklyLimit <= 0)
        {
            result.AddError(nameof(WeeklyLimit), "每周限制必须大于0");
        }

        if (MonthlyLimit <= 0)
        {
            result.AddError(nameof(MonthlyLimit), "每月限制必须大于0");
        }

        if (IpDailyLimit <= 0)
        {
            result.AddError(nameof(IpDailyLimit), "每IP每日限制必须大于0");
        }

        // 验证时间段限制递增关系
        if (WeeklyLimit < DailyLimit)
        {
            result.AddError(nameof(WeeklyLimit), "每周限制不能小于每日限制");
        }

        if (MonthlyLimit < WeeklyLimit)
        {
            result.AddError(nameof(MonthlyLimit), "每月限制不能小于每周限制");
        }

        // 验证单IP限制不超过总限制
        if (IpDailyLimit > DailyLimit)
        {
            result.AddError(nameof(IpDailyLimit), "每IP每日限制不能超过总每日限制");
        }

        // 验证路由ID有效性
        if (RouteId == Guid.Empty)
        {
            result.AddError(nameof(RouteId), "路由ID不能为空");
        }

        return result;
    }
}