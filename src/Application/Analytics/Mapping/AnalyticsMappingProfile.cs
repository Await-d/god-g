using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Domain.Models.Analytics;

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
    }
}