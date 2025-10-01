using System;
using System.Linq;
using GodApi.Domain.Models.Git;
using GodApi.Domain.Services.Git;

namespace GodApi.Api.Models.Git;

/// <summary>
/// Git凭据DTO
/// </summary>
public class GitCredentialDto
{
    public string Id { get; set; } = "";
    public string? RepositoryUrl { get; set; }
    public GitAuthType AuthType { get; set; }
    public string Description { get; set; } = "";
    public string? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public string? LastUsedAt { get; set; }
    public string CreatedAt { get; set; } = "";
    public int UsageCount { get; set; }
    public string? Scope { get; set; }
    public bool IsExpiringSoon { get; set; }
    public int? RemainingDays { get; set; }
}

/// <summary>
/// 创建Git凭据请求
/// </summary>
public class CreateGitCredentialRequest
{
    public string? RepositoryUrl { get; set; }
    public GitAuthType AuthType { get; set; }
    public string CredentialData { get; set; } = "";
    public string Description { get; set; } = "";
    public string? ExpiresAt { get; set; }
    public string? Scope { get; set; }
}

/// <summary>
/// 更新Git凭据请求
/// </summary>
public class UpdateGitCredentialRequest
{
    public string? CredentialData { get; set; }
    public string? Description { get; set; }
    public string? ExpiresAt { get; set; }
    public string? Scope { get; set; }
}

/// <summary>
/// 测试凭据请求
/// </summary>
public class TestCredentialRequest
{
    public string RepositoryUrl { get; set; } = "";
}

/// <summary>
/// Git认证请求DTO
/// </summary>
public class GitAuthRequestDto
{
    public string RepositoryUrl { get; set; } = "";
    public GitOperation Operation { get; set; }
    public GitAuthType? PreferredAuthType { get; set; }
}

/// <summary>
/// Git权限测试请求DTO
/// </summary>
public class GitPermissionTestRequestDto
{
    public string RepositoryUrl { get; set; } = "";
    public GitPermission RequiredPermissions { get; set; }
    public GitAuthType? AuthType { get; set; }
}

/// <summary>
/// Git认证结果DTO
/// </summary>
public class GitAuthResultDto
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public string? UserIdentifier { get; set; }
    public GitAuthType? AuthType { get; set; }
    public string? Scope { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool RequiresRefresh { get; set; }
}

/// <summary>
/// Git权限结果DTO
/// </summary>
public class GitPermissionResultDto
{
    public bool HasPermission { get; set; }
    public GitPermission ActualPermissions { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Git凭据统计DTO
/// </summary>
public class GitCredentialStatisticsDto
{
    public int TotalCount { get; set; }
    public int ActiveCount { get; set; }
    public int ExpiredCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public int TotalUsageCount { get; set; }
    public GitAuthType? MostUsedAuthType { get; set; }
}