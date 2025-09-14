using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// VIP权益实体
/// 定义VIP用户可享受的具体权益内容
/// </summary>
public class VipBenefit : ValidationEntity
{
    /// <summary>
    /// 关联的VIP计划ID
    /// </summary>
    public Guid PlanId { get; private set; }
    
    /// <summary>
    /// 权益类型
    /// </summary>
    public VipBenefitType BenefitType { get; private set; }
    
    /// <summary>
    /// 权益名称
    /// </summary>
    public string Name { get; private set; }
    
    /// <summary>
    /// 权益描述
    /// </summary>
    public string Description { get; private set; }
    
    /// <summary>
    /// 权益数值（如：配额数量、存储大小等）
    /// </summary>
    public int BenefitValue { get; private set; }
    
    /// <summary>
    /// 权益单位（如：GB、次数、个等）
    /// </summary>
    public string Unit { get; private set; }
    
    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; private set; }
    
    /// <summary>
    /// 排序顺序
    /// </summary>
    public int SortOrder { get; private set; }
    
    /// <summary>
    /// 权益图标URL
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
    /// 配置模板ID
    /// </summary>
    public Guid? TemplateId { get; private set; }

    /// <summary>
    /// 配置优先级（数字越大优先级越高）
    /// </summary>
    public int Priority { get; private set; }

    /// <summary>
    /// 生效开始时间
    /// </summary>
    public DateTime? ValidFrom { get; private set; }

    /// <summary>
    /// 生效结束时间
    /// </summary>
    public DateTime? ValidTo { get; private set; }

    /// <summary>
    /// 高级配置JSON（存储复杂配置参数）
    /// </summary>
    public string ConfigurationJson { get; private set; }

    /// <summary>
    /// 标签（用于分类和搜索）
    /// </summary>
    public string Tags { get; private set; }

    /// <summary>
    /// 是否为模板配置
    /// </summary>
    public bool IsTemplate { get; private set; }

    /// <summary>
    /// 条件表达式（JSON格式，用于条件性权益）
    /// </summary>
    public string ConditionExpression { get; private set; }

    /// <summary>
    /// EF构造函数
    /// </summary>
    protected VipBenefit()
    {
    }

    /// <summary>
    /// 创建VIP权益
    /// </summary>
    /// <param name="planId">计划ID</param>
    /// <param name="benefitType">权益类型</param>
    /// <param name="name">权益名称</param>
    /// <param name="description">权益描述</param>
    /// <param name="benefitValue">权益数值</param>
    /// <param name="unit">权益单位</param>
    /// <param name="sortOrder">排序顺序</param>
    /// <param name="iconUrl">图标URL</param>
    /// <param name="templateId">配置模板ID</param>
    /// <param name="priority">优先级</param>
    /// <param name="validFrom">生效开始时间</param>
    /// <param name="validTo">生效结束时间</param>
    /// <param name="configurationJson">高级配置JSON</param>
    /// <param name="tags">标签</param>
    /// <param name="isTemplate">是否为模板</param>
    /// <param name="conditionExpression">条件表达式</param>
    public VipBenefit(
        Guid planId,
        VipBenefitType benefitType,
        string name,
        string description,
        int benefitValue,
        string unit = null,
        int sortOrder = 0,
        string iconUrl = null,
        Guid? templateId = null,
        int priority = 0,
        DateTime? validFrom = null,
        DateTime? validTo = null,
        string configurationJson = null,
        string tags = null,
        bool isTemplate = false,
        string conditionExpression = null)
    {
        if (planId == Guid.Empty)
            throw new ArgumentException("计划ID不能为空", nameof(planId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("权益名称不能为空", nameof(name));
        if (benefitValue < 0)
            throw new ArgumentException("权益数值不能为负数", nameof(benefitValue));

        PlanId = planId;
        BenefitType = benefitType;
        Name = name.Trim();
        Description = description?.Trim();
        BenefitValue = benefitValue;
        Unit = unit?.Trim();
        SortOrder = sortOrder;
        IconUrl = iconUrl?.Trim();
        TemplateId = templateId;
        Priority = priority;
        ValidFrom = validFrom;
        ValidTo = validTo;
        ConfigurationJson = configurationJson?.Trim();
        Tags = tags?.Trim();
        IsTemplate = isTemplate;
        ConditionExpression = conditionExpression?.Trim();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新权益信息
    /// </summary>
    /// <param name="name">权益名称</param>
    /// <param name="description">权益描述</param>
    /// <param name="benefitValue">权益数值</param>
    /// <param name="unit">权益单位</param>
    /// <param name="iconUrl">图标URL</param>
    public void Update(string name, string description, int benefitValue, string unit = null, string iconUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("权益名称不能为空", nameof(name));
        if (benefitValue < 0)
            throw new ArgumentException("权益数值不能为负数", nameof(benefitValue));

        Name = name.Trim();
        Description = description?.Trim();
        BenefitValue = benefitValue;
        Unit = unit?.Trim();
        IconUrl = iconUrl?.Trim();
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
    /// 启用权益
    /// </summary>
    public void Enable()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用权益
    /// </summary>
    public void Disable()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置配置模板
    /// </summary>
    /// <param name="templateId">模板ID</param>
    public void SetTemplate(Guid? templateId)
    {
        TemplateId = templateId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置优先级
    /// </summary>
    /// <param name="priority">优先级</param>
    public void SetPriority(int priority)
    {
        Priority = priority;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置生效时间范围
    /// </summary>
    /// <param name="validFrom">生效开始时间</param>
    /// <param name="validTo">生效结束时间</param>
    public void SetValidityPeriod(DateTime? validFrom, DateTime? validTo)
    {
        if (validFrom.HasValue && validTo.HasValue && validFrom > validTo)
            throw new ArgumentException("生效开始时间不能晚于结束时间");

        ValidFrom = validFrom;
        ValidTo = validTo;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新高级配置
    /// </summary>
    /// <param name="configurationJson">配置JSON</param>
    public void UpdateConfiguration(string configurationJson)
    {
        ConfigurationJson = configurationJson?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置标签
    /// </summary>
    /// <param name="tags">标签</param>
    public void SetTags(string tags)
    {
        Tags = tags?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 标记为模板
    /// </summary>
    /// <param name="isTemplate">是否为模板</param>
    public void SetAsTemplate(bool isTemplate)
    {
        IsTemplate = isTemplate;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置条件表达式
    /// </summary>
    /// <param name="conditionExpression">条件表达式</param>
    public void SetConditionExpression(string conditionExpression)
    {
        ConditionExpression = conditionExpression?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 检查权益是否在有效期内
    /// </summary>
    /// <param name="checkTime">检查时间，默认为当前时间</param>
    /// <returns>是否有效</returns>
    public bool IsValidAt(DateTime? checkTime = null)
    {
        var time = checkTime ?? DateTime.UtcNow;
        
        if (!IsActive)
            return false;

        if (ValidFrom.HasValue && time < ValidFrom.Value)
            return false;

        if (ValidTo.HasValue && time > ValidTo.Value)
            return false;

        return true;
    }

    /// <summary>
    /// 复制权益配置（用于模板复制）
    /// </summary>
    /// <param name="newPlanId">新的计划ID</param>
    /// <param name="includeTemplate">是否包含模板信息</param>
    /// <returns>新的权益实例</returns>
    public VipBenefit Clone(Guid newPlanId, bool includeTemplate = false)
    {
        return new VipBenefit(
            newPlanId,
            BenefitType,
            Name,
            Description,
            BenefitValue,
            Unit,
            SortOrder,
            IconUrl,
            includeTemplate ? TemplateId : null,
            Priority,
            ValidFrom,
            ValidTo,
            ConfigurationJson,
            Tags,
            includeTemplate ? IsTemplate : false,
            ConditionExpression);
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();

        if (PlanId == Guid.Empty)
            result.AddError(nameof(PlanId), "计划ID不能为空");

        if (string.IsNullOrWhiteSpace(Name))
            result.AddError(nameof(Name), "权益名称不能为空");

        if (Name?.Length > 100)
            result.AddError(nameof(Name), "权益名称不能超过100个字符");

        if (Description?.Length > 500)
            result.AddError(nameof(Description), "权益描述不能超过500个字符");

        if (BenefitValue < 0)
            result.AddError(nameof(BenefitValue), "权益数值不能为负数");

        if (!Enum.IsDefined(typeof(VipBenefitType), BenefitType))
            result.AddError(nameof(BenefitType), "无效的权益类型");

        if (Unit?.Length > 20)
            result.AddError(nameof(Unit), "权益单位不能超过20个字符");

        // 验证新增的配置管理属性
        if (ValidFrom.HasValue && ValidTo.HasValue && ValidFrom > ValidTo)
            result.AddError(nameof(ValidFrom), "生效开始时间不能晚于结束时间");

        if (ConfigurationJson?.Length > 2000)
            result.AddError(nameof(ConfigurationJson), "高级配置JSON不能超过2000个字符");

        if (Tags?.Length > 200)
            result.AddError(nameof(Tags), "标签不能超过200个字符");

        if (ConditionExpression?.Length > 1000)
            result.AddError(nameof(ConditionExpression), "条件表达式不能超过1000个字符");

        if (Priority < 0)
            result.AddError(nameof(Priority), "优先级不能为负数");

        // 验证JSON格式（如果有值）
        if (!string.IsNullOrWhiteSpace(ConfigurationJson))
        {
            try
            {
                System.Text.Json.JsonDocument.Parse(ConfigurationJson);
            }
            catch
            {
                result.AddError(nameof(ConfigurationJson), "高级配置JSON格式无效");
            }
        }

        if (!string.IsNullOrWhiteSpace(ConditionExpression))
        {
            try
            {
                System.Text.Json.JsonDocument.Parse(ConditionExpression);
            }
            catch
            {
                result.AddError(nameof(ConditionExpression), "条件表达式JSON格式无效");
            }
        }

        return result;
    }
}

/// <summary>
/// VIP权益类型枚举
/// </summary>
public enum VipBenefitType
{
    /// <summary>
    /// 自定义路由配额
    /// </summary>
    CustomRouteQuota = 1,
    
    /// <summary>
    /// 媒体存储空间
    /// </summary>
    MediaStorage = 2,
    
    /// <summary>
    /// API调用频次
    /// </summary>
    ApiCallLimit = 3,
    
    /// <summary>
    /// 并发连接数
    /// </summary>
    ConcurrentConnections = 4,
    
    /// <summary>
    /// 数据传输带宽
    /// </summary>
    BandwidthLimit = 5,
    
    /// <summary>
    /// 优先级支持
    /// </summary>
    PrioritySupport = 6,
    
    /// <summary>
    /// 高级功能访问
    /// </summary>
    AdvancedFeatures = 7,
    
    /// <summary>
    /// 专属客服
    /// </summary>
    DedicatedSupport = 8,
    
    /// <summary>
    /// 数据备份
    /// </summary>
    DataBackup = 9,
    
    /// <summary>
    /// 性能监控
    /// </summary>
    PerformanceMonitoring = 10
}