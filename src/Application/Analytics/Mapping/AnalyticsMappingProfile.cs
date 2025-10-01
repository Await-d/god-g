using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.Analytics.Mapping;

/// <summary>
/// 分析模块的AutoMapper映射配置
/// </summary>
public class AnalyticsMappingProfile : Profile
{
    public AnalyticsMappingProfile()
    {
        // API访问日志映射
        CreateMap<ApiAccessLog, ApiAccessLogDto>();

        // 系统指标映射
        CreateMap<SystemMetric, SystemMetricDto>();

        // VIP相关映射
        CreateMap<VipSubscription, VipPlanStatisticsDto>()
            .ForMember(dest => dest.PlanType, opt => opt.MapFrom(src => src.PlanType.ToString()))
            .ForMember(dest => dest.UserCount, opt => opt.Ignore())
            .ForMember(dest => dest.Revenue, opt => opt.Ignore())
            .ForMember(dest => dest.ConversionRate, opt => opt.Ignore())
            .ForMember(dest => dest.AverageSubscriptionDays, opt => opt.Ignore())
            .ForMember(dest => dest.RenewalRate, opt => opt.Ignore());

        CreateMap<VipBenefit, VipBenefitUsageDto>()
            .ForMember(dest => dest.BenefitType, opt => opt.MapFrom(src => src.BenefitType.ToString()))
            .ForMember(dest => dest.BenefitName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.UsersCount, opt => opt.Ignore())
            .ForMember(dest => dest.TotalUsage, opt => opt.Ignore())
            .ForMember(dest => dest.AverageUsageRate, opt => opt.Ignore())
            .ForMember(dest => dest.QuotaUtilizationRate, opt => opt.Ignore())
            .ForMember(dest => dest.PopularityRank, opt => opt.Ignore());

        CreateMap<User, VipUserBehaviorAnalyticsDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.VipLevel, opt => opt.Ignore())
            .ForMember(dest => dest.AverageDailyActiveMinutes, opt => opt.Ignore())
            .ForMember(dest => dest.FeatureUsageFrequency, opt => opt.Ignore())
            .ForMember(dest => dest.BenefitSatisfactionScore, opt => opt.Ignore())
            .ForMember(dest => dest.ChurnRiskScore, opt => opt.Ignore())
            .ForMember(dest => dest.UpgradePotentialScore, opt => opt.Ignore());
    }
}