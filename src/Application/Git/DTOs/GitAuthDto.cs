using System;
using System.ComponentModel.DataAnnotations;
using GodApi.Domain.Services.Git;

namespace GodApi.Application.Git.DTOs;

/// <summary>
/// Git认证DTO
/// </summary>
public class GitAuthDto
{
    /// <summary>
    /// 凭据ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 仓库URL
    /// </summary>
    public string? RepositoryUrl { get; set; }

    /// <summary>
    /// 认证类型
    /// </summary>
    public GitAuthType AuthType { get; set; }

    /// <summary>
    /// 凭据描述
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Description { get; set; } = "";

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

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
    /// 使用次数
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    public string? Scope { get; set; }

    /// <summary>
    /// 是否即将过期
    /// </summary>
    public bool IsExpiringSoon { get; set; }

    /// <summary>
    /// 剩余有效天数
    /// </summary>
    public int? RemainingDays { get; set; }
}

/// <summary>
/// 创建Git凭据DTO
/// </summary>
public class CreateGitCredentialDto
{
    /// <summary>
    /// 仓库URL（可选）
    /// </summary>
    [StringLength(500)]
    public string? RepositoryUrl { get; set; }

    /// <summary>
    /// 认证类型
    /// </summary>
    [Required]
    public GitAuthType AuthType { get; set; }

    /// <summary>
    /// 凭据数据（明文，将被加密存储）
    /// </summary>
    [Required]
    public string CredentialData { get; set; } = "";

    /// <summary>
    /// 凭据描述
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Description { get; set; } = "";

    /// <summary>
    /// 过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    [StringLength(1000)]
    public string? Scope { get; set; }
}

/// <summary>
/// 更新Git凭据DTO
/// </summary>
public class UpdateGitCredentialDto
{
    /// <summary>
    /// 凭据数据（如需更新）
    /// </summary>
    public string? CredentialData { get; set; }

    /// <summary>
    /// 凭据描述
    /// </summary>
    [StringLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    [StringLength(1000)]
    public string? Scope { get; set; }
}

/// <summary>
/// Git认证结果DTO
/// </summary>
public class GitAuthResultDto
{
    /// <summary>
    /// 认证是否成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 错误消息
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 用户标识
    /// </summary>
    public string? UserIdentifier { get; set; }

    /// <summary>
    /// 认证类型
    /// </summary>
    public GitAuthType? AuthType { get; set; }

    /// <summary>
    /// 权限范围
    /// </summary>
    public string? Scope { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 是否需要刷新
    /// </summary>
    public bool RequiresRefresh { get; set; }
}

/// <summary>
/// Git凭据统计DTO
/// </summary>
public class GitCredentialStatisticsDto
{
    /// <summary>
    /// 总数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 活跃数量
    /// </summary>
    public int ActiveCount { get; set; }

    /// <summary>
    /// 过期数量
    /// </summary>
    public int ExpiredCount { get; set; }

    /// <summary>
    /// 即将过期数量
    /// </summary>
    public int ExpiringSoonCount { get; set; }

    /// <summary>
    /// 最后使用时间
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// 总使用次数
    /// </summary>
    public int TotalUsageCount { get; set; }

    /// <summary>
    /// 最常用认证类型
    /// </summary>
    public GitAuthType? MostUsedAuthType { get; set; }
}