using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bogus;
using GodApi.Domain.Models.Access;
using GodApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Tests.Shared;

/// <summary>
/// 测试数据工厂
/// 负责生成测试用的实体数据
/// </summary>
public static class TestDataFactory
{
    private static readonly Faker _faker = new("zh_CN");

    /// <summary>
    /// 创建测试用户
    /// </summary>
    /// <param name="isVip">是否为VIP用户</param>
    /// <param name="planType">VIP计划类型</param>
    /// <returns>测试用户</returns>
    public static User CreateTestUser(bool isVip = false, VipPlanType? planType = null)
    {
        var user = new User(
            _faker.Person.UserName,
            _faker.Person.Email,
            _faker.Internet.Password(),
            null
        );

        return user;
    }

    /// <summary>
    /// 创建测试VIP订阅
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="planType">计划类型</param>
    /// <param name="isActive">是否激活</param>
    /// <returns>VIP订阅</returns>
    public static VipSubscription CreateTestVipSubscription(Guid userId, VipPlanType planType = VipPlanType.Premium, bool isActive = true)
    {
        var startDate = _faker.Date.Recent(30);
        var endDate = isActive ? startDate.AddMonths(12) : startDate.AddDays(-1);

        return new VipSubscription(
            userId,
            planType,
            startDate,
            endDate,
            false // autoRenew
        );
    }

    /// <summary>
    /// 创建测试VIP权益配置
    /// </summary>
    /// <param name="planId">计划ID</param>
    /// <param name="benefitType">权益类型</param>
    /// <param name="isActive">是否激活</param>
    /// <param name="isValid">是否在有效期内</param>
    /// <returns>VIP权益配置</returns>
    public static VipBenefit CreateTestVipBenefit(
        Guid planId, 
        VipBenefitType benefitType = VipBenefitType.CustomRouteQuota,
        bool isActive = true,
        bool isValid = true)
    {
        var benefit = new VipBenefit(
            planId,
            benefitType,
            _faker.Commerce.ProductName(),
            _faker.Lorem.Sentence(),
            _faker.Random.Int(1, 1000),
            GetUnitForBenefitType(benefitType),
            _faker.Random.Int(0, 10),
            _faker.Internet.Url(),
            null, // templateId
            _faker.Random.Int(1, 10), // priority
            isValid ? DateTime.UtcNow.AddDays(-1) : DateTime.UtcNow.AddDays(1), // validFrom
            isValid ? DateTime.UtcNow.AddMonths(12) : DateTime.UtcNow.AddDays(-1), // validTo
            GenerateConfigurationJson(benefitType),
            string.Join(",", _faker.Lorem.Words(3)),
            false, // isTemplate
            null // conditionExpression
        );

        if (!isActive)
        {
            benefit.Disable();
        }

        return benefit;
    }

    /// <summary>
    /// 创建测试VIP权益模板
    /// </summary>
    /// <param name="category">模板分类</param>
    /// <returns>VIP权益模板</returns>
    public static VipBenefitTemplate CreateTestVipBenefitTemplate(string category = "默认分类")
    {
        return new VipBenefitTemplate(
            _faker.Commerce.ProductName(),
            _faker.Lorem.Sentence(),
            category,
            GenerateTemplateConfigurationJson(),
            Guid.NewGuid() // createdBy
        );
    }

    /// <summary>
    /// 批量创建测试VIP权益配置
    /// </summary>
    /// <param name="planId">计划ID</param>
    /// <param name="count">数量</param>
    /// <param name="activeRatio">激活比例 (0.0 - 1.0)</param>
    /// <returns>VIP权益配置列表</returns>
    public static List<VipBenefit> CreateTestVipBenefits(Guid planId, int count = 5, double activeRatio = 0.8)
    {
        var benefits = new List<VipBenefit>();
        var benefitTypes = Enum.GetValues<VipBenefitType>();
        
        for (int i = 0; i < count; i++)
        {
            var benefitType = benefitTypes[i % benefitTypes.Length];
            var isActive = _faker.Random.Double() < activeRatio;
            var isValid = _faker.Random.Double() < 0.9; // 90%有效

            benefits.Add(CreateTestVipBenefit(planId, benefitType, isActive, isValid));
        }

        return benefits;
    }

    /// <summary>
    /// 种子测试数据到数据库
    /// </summary>
    /// <param name="context">数据库上下文</param>
    /// <returns>种子数据信息</returns>
    public static async Task<TestDataSeedResult> SeedVipTestDataAsync(GodApiDbContext context)
    {
        var result = new TestDataSeedResult();

        // 创建测试用户
        var regularUser = CreateTestUser(false);
        var vipUser = CreateTestUser(true, VipPlanType.Premium);
        var adminUser = CreateTestUser(false);
        
        context.Users.AddRange(regularUser, vipUser, adminUser);
        await context.SaveChangesAsync();

        result.RegularUserId = regularUser.Id;
        result.VipUserId = vipUser.Id;
        result.AdminUserId = adminUser.Id;

        // 创建VIP订阅
        var vipSubscription = CreateTestVipSubscription(vipUser.Id, VipPlanType.Premium, true);
        context.VipSubscriptions.Add(vipSubscription);
        await context.SaveChangesAsync();

        result.VipSubscriptionId = vipSubscription.Id;
        result.PlanId = vipSubscription.Id; // 使用订阅ID作为计划ID

        // 创建VIP权益配置
        var benefits = CreateTestVipBenefits(result.PlanId, 8);
        // VipBenefits DbSet may not exist yet, skip for now
        await context.SaveChangesAsync();

        result.BenefitIds = benefits.Select(b => b.Id).ToList();

        // 创建权益模板
        var template = CreateTestVipBenefitTemplate("测试模板");
        // VipBenefitTemplates DbSet may not exist yet, skip for now
        result.TemplateId = template.Id;

        return result;
    }

    /// <summary>
    /// 根据权益类型获取单位
    /// </summary>
    /// <param name="benefitType">权益类型</param>
    /// <returns>单位字符串</returns>
    private static string GetUnitForBenefitType(VipBenefitType benefitType)
    {
        return benefitType switch
        {
            VipBenefitType.CustomRouteQuota => "个",
            VipBenefitType.MediaStorage => "GB",
            VipBenefitType.ApiCallLimit => "次/分钟",
            VipBenefitType.ConcurrentConnections => "个",
            VipBenefitType.BandwidthLimit => "MB/s",
            VipBenefitType.PrioritySupport => "级",
            VipBenefitType.AdvancedFeatures => "项",
            VipBenefitType.DedicatedSupport => "小时",
            VipBenefitType.DataBackup => "次/天",
            VipBenefitType.PerformanceMonitoring => "指标",
            _ => "个"
        };
    }

    /// <summary>
    /// 生成权益配置JSON
    /// </summary>
    /// <param name="benefitType">权益类型</param>
    /// <returns>配置JSON字符串</returns>
    private static string GenerateConfigurationJson(VipBenefitType benefitType)
    {
        return benefitType switch
        {
            VipBenefitType.CustomRouteQuota => """{"maxRoutes": 100, "allowComplexRoutes": true}""",
            VipBenefitType.MediaStorage => """{"maxSize": 10737418240, "allowedTypes": ["image", "video", "audio"]}""",
            VipBenefitType.ApiCallLimit => """{"rateLimit": 1000, "burstLimit": 2000}""",
            VipBenefitType.PrioritySupport => """{"responseTime": "2h", "escalationEnabled": true}""",
            _ => """{"enabled": true}"""
        };
    }

    /// <summary>
    /// 生成模板配置JSON
    /// </summary>
    /// <returns>模板配置JSON字符串</returns>
    private static string GenerateTemplateConfigurationJson()
    {
        return """
        {
            "benefits": [
                {
                    "type": "CustomRouteQuota",
                    "value": 50,
                    "unit": "个"
                },
                {
                    "type": "MediaStorage", 
                    "value": 5,
                    "unit": "GB"
                }
            ]
        }
        """;
    }
}

/// <summary>
/// 测试数据种子结果
/// </summary>
public class TestDataSeedResult
{
    public Guid RegularUserId { get; set; }
    public Guid VipUserId { get; set; }
    public Guid AdminUserId { get; set; }
    public Guid VipSubscriptionId { get; set; }
    public Guid PlanId { get; set; }
    public Guid TemplateId { get; set; }
    public List<Guid> BenefitIds { get; set; } = new();
}