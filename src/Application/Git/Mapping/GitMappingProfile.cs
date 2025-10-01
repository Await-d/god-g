using AutoMapper;
using GodApi.Application.Git.DTOs;
using GodApi.Domain.Models.Git;
using GodApi.Domain.Services.Git;
using System.Text.Json;

namespace GodApi.Application.Git.Mapping;

/// <summary>
/// Git模块的AutoMapper映射配置
/// </summary>
public class GitMappingProfile : Profile
{
    public GitMappingProfile()
    {
        // Git凭据映射 - 从实体到DTO
        CreateMap<GitCredential, GitAuthDto>()
            .ForMember(dest => dest.IsExpiringSoon, opt => opt.MapFrom(src =>
                src.ExpiresAt.HasValue && src.ExpiresAt.Value <= DateTime.UtcNow.AddDays(7)))
            .ForMember(dest => dest.RemainingDays, opt => opt.MapFrom(src =>
                src.ExpiresAt.HasValue ? (int)(src.ExpiresAt.Value - DateTime.UtcNow).TotalDays : (int?)null));

        // 创建Git凭据映射 - 从DTO到实体
        CreateMap<CreateGitCredentialDto, GitCredential>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore()) // 从上下文中获取
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // 由实体自动设置
            .ForMember(dest => dest.LastUsedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UsageCount, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

        // Git认证结果映射
        CreateMap<GitAuthResult, GitAuthResultDto>()
            .ForMember(dest => dest.UserIdentifier, opt => opt.MapFrom(src => src.AuthContext != null ? src.AuthContext.UserIdentifier : null))
            .ForMember(dest => dest.AuthType, opt => opt.MapFrom(src => src.AuthContext != null ? src.AuthContext.AuthType : (GitAuthType?)null))
            .ForMember(dest => dest.Scope, opt => opt.MapFrom(src => src.AuthContext != null ? src.AuthContext.Scope : null));

        // Git权限结果映射
        CreateMap<GitPermissionResult, GitPermissionResultDto>()
            .ForMember(dest => dest.HasPermission, opt => opt.MapFrom(src => src.HasPermission))
            .ForMember(dest => dest.ActualPermissions, opt => opt.MapFrom(src => src.ActualPermissions))
            .ForMember(dest => dest.ErrorMessage, opt => opt.MapFrom(src => src.ErrorMessage));

        // Git认证配置映射
        CreateMap<GitAuthConfiguration, GitAuthConfigurationDto>()
            .ForMember(dest => dest.FallbackAuthTypes, opt => opt.MapFrom(src =>
                src.FallbackAuthTypesJson != null ?
                System.Text.Json.JsonSerializer.Deserialize<List<GitAuthType>>(src.FallbackAuthTypesJson, (JsonSerializerOptions)null) :
                new List<GitAuthType>()));

        CreateMap<GitAuthConfigurationDto, GitAuthConfiguration>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.FallbackAuthTypesJson, opt => opt.MapFrom(src =>
                src.FallbackAuthTypes != null && src.FallbackAuthTypes.Any() ?
                System.Text.Json.JsonSerializer.Serialize(src.FallbackAuthTypes, (JsonSerializerOptions)null) :
                null));
    }
}

/// <summary>
/// Git认证配置DTO
/// </summary>
public class GitAuthConfigurationDto
{
    /// <summary>
    /// 配置ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 主要认证类型
    /// </summary>
    public GitAuthType PrimaryAuthType { get; set; }

    /// <summary>
    /// 配置描述
    /// </summary>
    public string Description { get; set; } = "";

    /// <summary>
    /// 是否启用自动回退
    /// </summary>
    public bool EnableAutoFallback { get; set; }

    /// <summary>
    /// 回退认证类型列表
    /// </summary>
    public List<GitAuthType> FallbackAuthTypes { get; set; } = new();

    /// <summary>
    /// 最大重试次数
    /// </summary>
    public int MaxRetryAttempts { get; set; }

    /// <summary>
    /// 重试间隔（秒）
    /// </summary>
    public int RetryIntervalSeconds { get; set; }

    /// <summary>
    /// 凭据缓存过期时间（分钟）
    /// </summary>
    public int CredentialCacheExpiryMinutes { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Git权限结果DTO
/// </summary>
public class GitPermissionResultDto
{
    /// <summary>
    /// 是否有权限
    /// </summary>
    public bool HasPermission { get; set; }

    /// <summary>
    /// 实际拥有的权限
    /// </summary>
    public GitPermission ActualPermissions { get; set; }

    /// <summary>
    /// 错误消息（如果权限检查失败）
    /// </summary>
    public string? ErrorMessage { get; set; }
}