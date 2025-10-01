using AutoMapper;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Services;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Services.Content;
using GodApi.Domain.Repositories;

namespace GodApi.Application.Content.Mapping;

/// <summary>
/// 内容模块的AutoMapper映射配置
/// </summary>
public class ContentMappingProfile : Profile
{
    public ContentMappingProfile()
    {
        // 媒体分类映射
        CreateMap<MediaCategory, MediaCategoryDto>()
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children))
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null));

        // 免费路由配额映射
        CreateMap<FreeRouteQuota, FreeRouteQuotaDto>()
            .ForMember(dest => dest.RouteName, opt => opt.MapFrom(src => src.Route != null ? src.Route.Name : null))
            .ForMember(dest => dest.RoutePath, opt => opt.MapFrom(src => src.Route != null ? src.Route.Path : null));

        CreateMap<CreateFreeRouteQuotaDto, FreeRouteQuota>()
            .ForCtorParam("routeId", opt => opt.MapFrom(src => src.RouteId))
            .ForCtorParam("dailyLimit", opt => opt.MapFrom(src => src.DailyLimit))
            .ForCtorParam("weeklyLimit", opt => opt.MapFrom(src => src.WeeklyLimit))
            .ForCtorParam("monthlyLimit", opt => opt.MapFrom(src => src.MonthlyLimit))
            .ForCtorParam("ipDailyLimit", opt => opt.MapFrom(src => src.IpDailyLimit))
            .ForCtorParam("requireAuth", opt => opt.MapFrom(src => src.RequireAuth))
            .ForCtorParam("isActive", opt => opt.MapFrom(src => src.IsActive));

        // 免费路由使用记录映射
        CreateMap<FreeRouteUsage, FreeRouteUsageDto>()
            .ForMember(dest => dest.RouteName, opt => opt.MapFrom(src => src.Route != null ? src.Route.Name : null))
            .ForMember(dest => dest.RoutePath, opt => opt.MapFrom(src => src.Route != null ? src.Route.Path : null))
            .ForMember(dest => dest.UserName, opt => opt.Ignore()); // 需要在应用层手动映射用户名

        // 配额检查结果映射
        CreateMap<QuotaCheckResult, QuotaCheckResultDto>();

        // 路由使用统计映射
        CreateMap<RouteUsageStatistics, RouteUsageStatisticsDto>()
            .ForMember(dest => dest.RouteName, opt => opt.Ignore()) // 需要在应用层手动映射
            .ForMember(dest => dest.RoutePath, opt => opt.Ignore()); // 需要在应用层手动映射

        // 使用趋势数据映射
        CreateMap<UsageTrendData, UsageTrendDataDto>();

        // IP使用统计映射
        CreateMap<IpUsageStatistic, IpUsageStatisticDto>();

        // 响应状态统计映射
        CreateMap<ResponseStatusStatistic, ResponseStatusStatisticDto>();

        // 分页结果映射
        CreateMap(typeof(GodApi.Domain.Common.PagedResult<>), typeof(PagedResultDto<>));

        // 时间粒度映射
        CreateMap<TimeGranularity, TimeGranularityDto>();
        CreateMap<TimeGranularityDto, TimeGranularity>();

        // 配额重置类型映射
        CreateMap<QuotaResetType, QuotaResetTypeDto>();
        CreateMap<QuotaResetTypeDto, QuotaResetType>();
    }
}