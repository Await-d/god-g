using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// VIP订阅实体
/// </summary>
public class VipSubscription : ValidationEntity
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; private set; }
    
    /// <summary>
    /// 订阅计划类型
    /// </summary>
    public VipPlanType PlanType { get; private set; }
    
    /// <summary>
    /// 订阅开始日期
    /// </summary>
    public DateTime StartDate { get; private set; }
    
    /// <summary>
    /// 订阅结束日期
    /// </summary>
    public DateTime EndDate { get; private set; }
    
    /// <summary>
    /// 是否自动续费
    /// </summary>
    public bool AutoRenew { get; private set; }
    
    /// <summary>
    /// 自定义路由数量限制
    /// </summary>
    public int CustomRouteLimit { get; private set; }
    
    /// <summary>
    /// 媒体存储大小限制（MB）
    /// </summary>
    public long MediaStorageLimit { get; private set; }
    
    /// <summary>
    /// 创建的订单ID
    /// </summary>
    public Guid? OrderId { get; private set; }
    
    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; private set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }
    
    /// <summary>
    /// 创建VIP订阅（供ORM使用）
    /// </summary>
    protected VipSubscription()
    {
    }
    
    /// <summary>
    /// 创建VIP订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="planType">订阅计划类型</param>
    /// <param name="startDate">订阅开始日期</param>
    /// <param name="endDate">订阅结束日期</param>
    /// <param name="autoRenew">是否自动续费</param>
    /// <param name="orderId">订单ID</param>
    public VipSubscription(
        Guid userId, 
        VipPlanType planType, 
        DateTime startDate, 
        DateTime endDate, 
        bool autoRenew = false,
        Guid? orderId = null)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        }
        
        if (endDate <= startDate)
        {
            throw new ArgumentException("结束日期必须晚于开始日期", nameof(endDate));
        }
        
        UserId = userId;
        PlanType = planType;
        StartDate = startDate;
        EndDate = endDate;
        AutoRenew = autoRenew;
        OrderId = orderId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        
        // 根据订阅计划设置配额
        SetQuotaByPlan(planType);
    }
    
    /// <summary>
    /// 根据计划类型设置配额
    /// </summary>
    /// <param name="planType">计划类型</param>
    private void SetQuotaByPlan(VipPlanType planType)
    {
        switch (planType)
        {
            case VipPlanType.Basic:
                CustomRouteLimit = 5;
                MediaStorageLimit = 100; // 100MB
                break;
            case VipPlanType.Standard:
                CustomRouteLimit = 20;
                MediaStorageLimit = 500; // 500MB
                break;
            case VipPlanType.Premium:
                CustomRouteLimit = 50;
                MediaStorageLimit = 2000; // 2GB
                break;
            case VipPlanType.Ultimate:
                CustomRouteLimit = 100;
                MediaStorageLimit = 10000; // 10GB
                break;
            default:
                CustomRouteLimit = 3;
                MediaStorageLimit = 50; // 50MB
                break;
        }
    }
    
    /// <summary>
    /// 更新订阅结束日期
    /// </summary>
    /// <param name="newEndDate">新的结束日期</param>
    public void ExtendSubscription(DateTime newEndDate)
    {
        if (newEndDate <= EndDate)
        {
            throw new ArgumentException("新的结束日期必须晚于当前结束日期", nameof(newEndDate));
        }
        
        EndDate = newEndDate;
        UpdatedAt = DateTime.UtcNow;
        
        // 如果之前已停用，现在重新激活
        if (!IsActive)
        {
            IsActive = true;
        }
    }
    
    /// <summary>
    /// 更改订阅计划
    /// </summary>
    /// <param name="newPlanType">新的订阅计划类型</param>
    public void ChangePlan(VipPlanType newPlanType)
    {
        PlanType = newPlanType;
        UpdatedAt = DateTime.UtcNow;
        
        // 更新配额
        SetQuotaByPlan(newPlanType);
    }
    
    /// <summary>
    /// 设置自动续费状态
    /// </summary>
    /// <param name="autoRenew">是否自动续费</param>
    public void SetAutoRenew(bool autoRenew)
    {
        AutoRenew = autoRenew;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 取消订阅
    /// </summary>
    public void Cancel()
    {
        IsActive = false;
        AutoRenew = false;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 检查订阅是否有效
    /// </summary>
    /// <returns>订阅是否有效</returns>
    public bool IsValid()
    {
        return IsActive && DateTime.UtcNow <= EndDate;
    }
    
    /// <summary>
    /// 检查是否即将到期（30天内）
    /// </summary>
    /// <returns>是否即将到期</returns>
    public bool IsExpiringSoon()
    {
        return IsActive && (EndDate - DateTime.UtcNow).TotalDays <= 30;
    }
    
    /// <summary>
    /// 验证实体
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();
        
        if (UserId == Guid.Empty)
        {
            result.AddError(nameof(UserId), "用户ID不能为空");
        }
        
        if (!Enum.IsDefined(typeof(VipPlanType), PlanType))
        {
            result.AddError(nameof(PlanType), "无效的订阅计划类型");
        }
        
        if (EndDate <= StartDate)
        {
            result.AddError(nameof(EndDate), "结束日期必须晚于开始日期");
        }
        
        if (CustomRouteLimit < 0)
        {
            result.AddError(nameof(CustomRouteLimit), "自定义路由数量限制不能为负数");
        }
        
        if (MediaStorageLimit < 0)
        {
            result.AddError(nameof(MediaStorageLimit), "媒体存储大小限制不能为负数");
        }
        
        return result;
    }
} 