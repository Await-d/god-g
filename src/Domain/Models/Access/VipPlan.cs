using System;
using System.Collections.Generic;
using System.Linq;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// VIP计划实体
/// 定义完整的VIP订阅计划，包括定价、周期和权益配置
/// </summary>
public class VipPlan : ValidationEntity
{
    private readonly List<VipBenefit> _benefits = new();

    /// <summary>
    /// 计划代码（唯一标识）
    /// </summary>
    public string Code { get; private set; }
    
    /// <summary>
    /// 计划名称
    /// </summary>
    public string Name { get; private set; }
    
    /// <summary>
    /// 计划描述
    /// </summary>
    public string Description { get; private set; }
    
    /// <summary>
    /// 计划类型（保持与现有系统兼容）
    /// </summary>
    public VipPlanType PlanType { get; private set; }
    
    /// <summary>
    /// 月付价格
    /// </summary>
    public decimal MonthlyPrice { get; private set; }
    
    /// <summary>
    /// 年付价格
    /// </summary>
    public decimal YearlyPrice { get; private set; }
    
    /// <summary>
    /// 货币单位
    /// </summary>
    public string Currency { get; private set; }
    
    /// <summary>
    /// 试用天数
    /// </summary>
    public int TrialDays { get; private set; }
    
    /// <summary>
    /// 是否支持年付折扣
    /// </summary>
    public bool SupportsYearlyDiscount { get; private set; }
    
    /// <summary>
    /// 年付折扣百分比（0-100）
    /// </summary>
    public decimal YearlyDiscountPercent { get; private set; }
    
    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; private set; }
    
    /// <summary>
    /// 是否推荐计划
    /// </summary>
    public bool IsRecommended { get; private set; }
    
    /// <summary>
    /// 是否为热门计划
    /// </summary>
    public bool IsPopular { get; private set; }
    
    /// <summary>
    /// 排序顺序
    /// </summary>
    public int SortOrder { get; private set; }
    
    /// <summary>
    /// 计划颜色（HEX格式）
    /// </summary>
    public string Color { get; private set; }
    
    /// <summary>
    /// 计划图标URL
    /// </summary>
    public string IconUrl { get; private set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// 计划包含的权益列表
    /// </summary>
    public IReadOnlyList<VipBenefit> Benefits => _benefits.AsReadOnly();

    /// <summary>
    /// EF构造函数
    /// </summary>
    protected VipPlan()
    {
    }

    /// <summary>
    /// 创建VIP计划
    /// </summary>
    /// <param name="code">计划代码</param>
    /// <param name="name">计划名称</param>
    /// <param name="planType">计划类型</param>
    /// <param name="monthlyPrice">月付价格</param>
    /// <param name="yearlyPrice">年付价格</param>
    /// <param name="currency">货币单位</param>
    /// <param name="description">计划描述</param>
    /// <param name="trialDays">试用天数</param>
    /// <param name="sortOrder">排序顺序</param>
    public VipPlan(
        string code,
        string name,
        VipPlanType planType,
        decimal monthlyPrice,
        decimal yearlyPrice,
        string currency = "CNY",
        string description = null,
        int trialDays = 0,
        int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("计划代码不能为空", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("计划名称不能为空", nameof(name));
        if (monthlyPrice < 0)
            throw new ArgumentException("月付价格不能为负数", nameof(monthlyPrice));
        if (yearlyPrice < 0)
            throw new ArgumentException("年付价格不能为负数", nameof(yearlyPrice));

        Code = code.Trim().ToUpper();
        Name = name.Trim();
        PlanType = planType;
        MonthlyPrice = monthlyPrice;
        YearlyPrice = yearlyPrice;
        Currency = currency?.Trim() ?? "CNY";
        Description = description?.Trim();
        TrialDays = Math.Max(0, trialDays);
        SortOrder = sortOrder;
        
        // 自动计算年付折扣
        if (yearlyPrice > 0 && monthlyPrice > 0)
        {
            var yearlyFromMonthly = monthlyPrice * 12;
            if (yearlyPrice < yearlyFromMonthly)
            {
                SupportsYearlyDiscount = true;
                YearlyDiscountPercent = Math.Round((yearlyFromMonthly - yearlyPrice) / yearlyFromMonthly * 100, 2);
            }
        }

        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        
        // 设置默认颜色和图标
        SetDefaultAppearance();
    }

    /// <summary>
    /// 更新计划基本信息
    /// </summary>
    /// <param name="name">计划名称</param>
    /// <param name="description">计划描述</param>
    /// <param name="monthlyPrice">月付价格</param>
    /// <param name="yearlyPrice">年付价格</param>
    /// <param name="trialDays">试用天数</param>
    public void UpdateBasicInfo(string name, string description, decimal monthlyPrice, decimal yearlyPrice, int trialDays = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("计划名称不能为空", nameof(name));
        if (monthlyPrice < 0)
            throw new ArgumentException("月付价格不能为负数", nameof(monthlyPrice));
        if (yearlyPrice < 0)
            throw new ArgumentException("年付价格不能为负数", nameof(yearlyPrice));

        Name = name.Trim();
        Description = description?.Trim();
        MonthlyPrice = monthlyPrice;
        YearlyPrice = yearlyPrice;
        TrialDays = Math.Max(0, trialDays);
        
        // 重新计算年付折扣
        RecalculateYearlyDiscount();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置计划外观
    /// </summary>
    /// <param name="color">计划颜色</param>
    /// <param name="iconUrl">图标URL</param>
    public void SetAppearance(string color, string iconUrl = null)
    {
        Color = color?.Trim();
        IconUrl = iconUrl?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置计划标记
    /// </summary>
    /// <param name="isRecommended">是否推荐</param>
    /// <param name="isPopular">是否热门</param>
    public void SetLabels(bool isRecommended, bool isPopular)
    {
        IsRecommended = isRecommended;
        IsPopular = isPopular;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 启用计划
    /// </summary>
    public void Enable()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用计划
    /// </summary>
    public void Disable()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置排序顺序
    /// </summary>
    /// <param name="sortOrder">排序顺序</param>
    public void SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 添加权益
    /// </summary>
    /// <param name="benefit">权益实体</param>
    public void AddBenefit(VipBenefit benefit)
    {
        if (benefit == null)
            throw new ArgumentNullException(nameof(benefit));
        
        if (_benefits.Any(b => b.BenefitType == benefit.BenefitType))
            throw new InvalidOperationException($"计划中已存在类型为 {benefit.BenefitType} 的权益");

        _benefits.Add(benefit);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 移除权益
    /// </summary>
    /// <param name="benefitType">权益类型</param>
    public void RemoveBenefit(VipBenefitType benefitType)
    {
        var benefit = _benefits.FirstOrDefault(b => b.BenefitType == benefitType);
        if (benefit != null)
        {
            _benefits.Remove(benefit);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 获取指定类型的权益
    /// </summary>
    /// <param name="benefitType">权益类型</param>
    /// <returns>权益实体</returns>
    public VipBenefit GetBenefit(VipBenefitType benefitType)
    {
        return _benefits.FirstOrDefault(b => b.BenefitType == benefitType);
    }

    /// <summary>
    /// 检查是否包含指定权益
    /// </summary>
    /// <param name="benefitType">权益类型</param>
    /// <returns>是否包含</returns>
    public bool HasBenefit(VipBenefitType benefitType)
    {
        return _benefits.Any(b => b.BenefitType == benefitType && b.IsActive);
    }

    /// <summary>
    /// 获取权益值
    /// </summary>
    /// <param name="benefitType">权益类型</param>
    /// <returns>权益值</returns>
    public int GetBenefitValue(VipBenefitType benefitType)
    {
        var benefit = GetBenefit(benefitType);
        return benefit?.IsActive == true ? benefit.BenefitValue : 0;
    }

    /// <summary>
    /// 计算年付节省金额
    /// </summary>
    /// <returns>节省金额</returns>
    public decimal GetYearlySavings()
    {
        if (!SupportsYearlyDiscount) return 0;
        return MonthlyPrice * 12 - YearlyPrice;
    }

    /// <summary>
    /// 重新计算年付折扣
    /// </summary>
    private void RecalculateYearlyDiscount()
    {
        if (YearlyPrice > 0 && MonthlyPrice > 0)
        {
            var yearlyFromMonthly = MonthlyPrice * 12;
            if (YearlyPrice < yearlyFromMonthly)
            {
                SupportsYearlyDiscount = true;
                YearlyDiscountPercent = Math.Round((yearlyFromMonthly - YearlyPrice) / yearlyFromMonthly * 100, 2);
            }
            else
            {
                SupportsYearlyDiscount = false;
                YearlyDiscountPercent = 0;
            }
        }
        else
        {
            SupportsYearlyDiscount = false;
            YearlyDiscountPercent = 0;
        }
    }

    /// <summary>
    /// 设置默认外观
    /// </summary>
    private void SetDefaultAppearance()
    {
        Color = PlanType switch
        {
            VipPlanType.Basic => "#52C41A",      // 绿色
            VipPlanType.Standard => "#1890FF",   // 蓝色  
            VipPlanType.Premium => "#FA8C16",    // 橙色
            VipPlanType.Ultimate => "#722ED1",   // 紫色
            _ => "#8C8C8C"                       // 灰色
        };
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();

        if (string.IsNullOrWhiteSpace(Code))
            result.AddError(nameof(Code), "计划代码不能为空");

        if (Code?.Length > 20)
            result.AddError(nameof(Code), "计划代码不能超过20个字符");

        if (string.IsNullOrWhiteSpace(Name))
            result.AddError(nameof(Name), "计划名称不能为空");

        if (Name?.Length > 100)
            result.AddError(nameof(Name), "计划名称不能超过100个字符");

        if (Description?.Length > 1000)
            result.AddError(nameof(Description), "计划描述不能超过1000个字符");

        if (!Enum.IsDefined(typeof(VipPlanType), PlanType))
            result.AddError(nameof(PlanType), "无效的计划类型");

        if (MonthlyPrice < 0)
            result.AddError(nameof(MonthlyPrice), "月付价格不能为负数");

        if (YearlyPrice < 0)
            result.AddError(nameof(YearlyPrice), "年付价格不能为负数");

        if (TrialDays < 0)
            result.AddError(nameof(TrialDays), "试用天数不能为负数");

        if (YearlyDiscountPercent < 0 || YearlyDiscountPercent > 100)
            result.AddError(nameof(YearlyDiscountPercent), "年付折扣百分比必须在0-100之间");

        if (string.IsNullOrWhiteSpace(Currency))
            result.AddError(nameof(Currency), "货币单位不能为空");

        return result;
    }
}