using AutoMapper;
using GodApi.Application.Security.DTOs;
using GodApi.Domain.Models.Security;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Application.Security.Mapping;

/// <summary>
/// 安全模块AutoMapper映射配置
/// </summary>
public class SecurityMappingProfile : Profile
{
    /// <summary>
    /// 初始化映射配置
    /// </summary>
    public SecurityMappingProfile()
    {
        CreateIpAccessControlMaps();
        CreateIpCidrRangeMaps();
        CreateRateLimitRuleMaps();
        CreateRateLimitViolationMaps();
    }

    /// <summary>
    /// 创建IP访问控制映射
    /// </summary>
    private void CreateIpAccessControlMaps()
    {
        // IpAccessControl -> IpAccessControlDto
        CreateMap<IpAccessControl, IpAccessControlDto>()
            .ForMember(dest => dest.ControlType, opt => opt.MapFrom(src => (int)src.ControlType))
            .ForMember(dest => dest.CidrRanges, opt => opt.MapFrom(src => src.CidrRanges));

        // CreateIpAccessControlDto -> IpAccessControl
        CreateMap<CreateIpAccessControlDto, IpAccessControl>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ControlType, opt => opt.MapFrom(src => (IpAccessControlType)src.ControlType))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
            .ForMember(dest => dest.CidrRanges, opt => opt.Ignore())
            .ForMember(dest => dest.DomainEvents, opt => opt.Ignore());

        // UpdateIpAccessControlDto -> IpAccessControl (用于更新现有实体)
        CreateMap<UpdateIpAccessControlDto, IpAccessControl>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ControlType, opt => opt.MapFrom((src, dest) => 
                src.ControlType.HasValue ? (IpAccessControlType)src.ControlType.Value : dest.ControlType))
            .ForMember(dest => dest.IpAddress, opt => opt.MapFrom((src, dest) => 
                !string.IsNullOrEmpty(src.IpAddress) ? src.IpAddress : dest.IpAddress))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest) => 
                src.Description != null ? src.Description : dest.Description))
            .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom((src, dest) => 
                src.IsEnabled.HasValue ? src.IsEnabled.Value : dest.IsEnabled))
            .ForMember(dest => dest.ExpiresAt, opt => opt.MapFrom((src, dest) => 
                src.ExpiresAt != null ? src.ExpiresAt : dest.ExpiresAt))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
            .ForMember(dest => dest.CidrRanges, opt => opt.Ignore())
            .ForMember(dest => dest.DomainEvents, opt => opt.Ignore());
    }

    /// <summary>
    /// 创建IP CIDR范围映射
    /// </summary>
    private void CreateIpCidrRangeMaps()
    {
        // IpCidrRange -> IpCidrRangeDto
        CreateMap<IpCidrRange, IpCidrRangeDto>();

        // CreateIpCidrRangeDto -> IpCidrRange
        CreateMap<CreateIpCidrRangeDto, IpCidrRange>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.StartIp, opt => opt.Ignore())
            .ForMember(dest => dest.EndIp, opt => opt.Ignore())
            .ForMember(dest => dest.PrefixLength, opt => opt.Ignore())
            .ForMember(dest => dest.NetworkAddress, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IpAccessControl, opt => opt.Ignore())
            .ForMember(dest => dest.IpAccessControlId, opt => opt.Ignore())
            .ForMember(dest => dest.DomainEvents, opt => opt.Ignore());

        // UpdateIpCidrRangeDto -> IpCidrRange
        CreateMap<UpdateIpCidrRangeDto, IpCidrRange>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.IpAccessControlId, opt => opt.Ignore())
            .ForMember(dest => dest.CidrNotation, opt => opt.MapFrom((src, dest) => 
                !string.IsNullOrEmpty(src.CidrNotation) ? src.CidrNotation : dest.CidrNotation))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest) => 
                src.Description != null ? src.Description : dest.Description))
            .ForMember(dest => dest.StartIp, opt => opt.Ignore())
            .ForMember(dest => dest.EndIp, opt => opt.Ignore())
            .ForMember(dest => dest.PrefixLength, opt => opt.Ignore())
            .ForMember(dest => dest.NetworkAddress, opt => opt.Ignore())
            .ForMember(dest => dest.ControlType, opt => opt.Ignore())
            .ForMember(dest => dest.IsEnabled, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.ExpiresAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
            .ForMember(dest => dest.IpAccessControl, opt => opt.Ignore())
            .ForMember(dest => dest.DomainEvents, opt => opt.Ignore());
    }

    /// <summary>
    /// 创建频率限制规则映射
    /// </summary>
    private void CreateRateLimitRuleMaps()
    {
        // RateLimitRule -> RateLimitRuleDto
        CreateMap<RateLimitRule, RateLimitRuleDto>()
            .ForMember(dest => dest.TimeWindowUnit, opt => opt.MapFrom(src => (int)src.TimeWindowUnit))
            .ForMember(dest => dest.PolicyType, opt => opt.MapFrom(src => (int)src.PolicyType));

        // CreateRateLimitRuleDto -> RateLimitRule
        CreateMap<CreateRateLimitRuleDto, RateLimitRule>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.TimeWindowUnit, opt => opt.MapFrom(src => (TimeWindowUnit)src.TimeWindowUnit))
            .ForMember(dest => dest.PolicyType, opt => opt.MapFrom(src => (RateLimitPolicyType)src.PolicyType))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.DomainEvents, opt => opt.Ignore());

        // UpdateRateLimitRuleDto -> RateLimitRule
        CreateMap<UpdateRateLimitRuleDto, RateLimitRule>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest) => 
                !string.IsNullOrEmpty(src.Name) ? src.Name : dest.Name))
            .ForMember(dest => dest.PathPattern, opt => opt.MapFrom((src, dest) => 
                !string.IsNullOrEmpty(src.PathPattern) ? src.PathPattern : dest.PathPattern))
            .ForMember(dest => dest.ApiTokenId, opt => opt.MapFrom((src, dest) => 
                src.ApiTokenId != null ? src.ApiTokenId : dest.ApiTokenId))
            .ForMember(dest => dest.IpAddress, opt => opt.MapFrom((src, dest) => 
                src.IpAddress != null ? src.IpAddress : dest.IpAddress))
            .ForMember(dest => dest.HttpMethod, opt => opt.MapFrom((src, dest) => 
                src.HttpMethod != null ? src.HttpMethod : dest.HttpMethod))
            .ForMember(dest => dest.TimeWindow, opt => opt.MapFrom((src, dest) => 
                src.TimeWindow.HasValue ? src.TimeWindow.Value : dest.TimeWindow))
            .ForMember(dest => dest.TimeWindowUnit, opt => opt.MapFrom((src, dest) => 
                src.TimeWindowUnit.HasValue ? (TimeWindowUnit)src.TimeWindowUnit.Value : dest.TimeWindowUnit))
            .ForMember(dest => dest.PolicyType, opt => opt.MapFrom((src, dest) => 
                src.PolicyType.HasValue ? (RateLimitPolicyType)src.PolicyType.Value : dest.PolicyType))
            .ForMember(dest => dest.MaxRequests, opt => opt.MapFrom((src, dest) => 
                src.MaxRequests.HasValue ? src.MaxRequests.Value : dest.MaxRequests))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom((src, dest) => 
                src.Priority.HasValue ? src.Priority.Value : dest.Priority))
            .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom((src, dest) => 
                src.IsEnabled.HasValue ? src.IsEnabled.Value : dest.IsEnabled))
            .ForMember(dest => dest.Description, opt => opt.MapFrom((src, dest) => 
                src.Description != null ? src.Description : dest.Description))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.DomainEvents, opt => opt.Ignore());
    }

    /// <summary>
    /// 创建频率限制违规记录映射
    /// </summary>
    private void CreateRateLimitViolationMaps()
    {
        // RateLimitViolation -> RateLimitViolationDto
        CreateMap<RateLimitViolation, RateLimitViolationDto>()
            .ForMember(dest => dest.Rule, opt => opt.MapFrom(src => src.Rule));

        // CreateRateLimitViolationDto -> RateLimitViolation
        CreateMap<CreateRateLimitViolationDto, RateLimitViolation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UnblockedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Rule, opt => opt.Ignore())
            .ForMember(dest => dest.ViolationTime, opt => opt.Ignore())
            .ForMember(dest => dest.DomainEvents, opt => opt.Ignore());
    }
}