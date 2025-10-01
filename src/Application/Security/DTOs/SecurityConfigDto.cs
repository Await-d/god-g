using System;

namespace GodApi.Application.Security.DTOs;

/// <summary>
/// 安全配置DTO
/// </summary>
public class SecurityConfigDto
{
    /// <summary>
    /// 是否启用IP访问控制
    /// </summary>
    public bool EnableIpAccessControl { get; set; } = true;

    /// <summary>
    /// 是否启用频率限制
    /// </summary>
    public bool EnableRateLimit { get; set; } = true;

    /// <summary>
    /// 默认频率限制规则 - 时间窗口（分钟）
    /// </summary>
    public int DefaultRateLimitWindow { get; set; } = 1;

    /// <summary>
    /// 默认频率限制规则 - 最大请求数
    /// </summary>
    public int DefaultRateLimitMaxRequests { get; set; } = 100;

    /// <summary>
    /// 自动封禁阈值 - 连续违规次数
    /// </summary>
    public int AutoBlockThreshold { get; set; } = 5;

    /// <summary>
    /// 自动封禁持续时间（分钟）
    /// </summary>
    public int AutoBlockDuration { get; set; } = 60;

    /// <summary>
    /// 是否记录访问日志
    /// </summary>
    public bool EnableAccessLogging { get; set; } = true;

    /// <summary>
    /// 日志保留天数
    /// </summary>
    public int LogRetentionDays { get; set; } = 30;

    /// <summary>
    /// 白名单模式（true=仅允许白名单，false=仅阻止黑名单）
    /// </summary>
    public bool WhitelistMode { get; set; } = false;

    /// <summary>
    /// 信任的代理IP列表（用于获取真实客户端IP）
    /// </summary>
    public string TrustedProxyIps { get; set; } = string.Empty;

    /// <summary>
    /// 是否启用地理位置检查
    /// </summary>
    public bool EnableGeoLocationCheck { get; set; } = false;

    /// <summary>
    /// 允许的国家代码列表（逗号分隔）
    /// </summary>
    public string AllowedCountries { get; set; } = string.Empty;

    /// <summary>
    /// 禁止的国家代码列表（逗号分隔）
    /// </summary>
    public string BlockedCountries { get; set; } = string.Empty;

    /// <summary>
    /// 是否启用用户代理检查
    /// </summary>
    public bool EnableUserAgentCheck { get; set; } = false;

    /// <summary>
    /// 禁止的用户代理模式列表（逗号分隔）
    /// </summary>
    public string BlockedUserAgentPatterns { get; set; } = string.Empty;

    /// <summary>
    /// 最大并发连接数（每IP）
    /// </summary>
    public int MaxConcurrentConnections { get; set; } = 10;

    /// <summary>
    /// 是否启用暴力破解保护
    /// </summary>
    public bool EnableBruteForceProtection { get; set; } = true;

    /// <summary>
    /// 暴力破解检测窗口（分钟）
    /// </summary>
    public int BruteForceWindow { get; set; } = 10;

    /// <summary>
    /// 暴力破解失败次数阈值
    /// </summary>
    public int BruteForceThreshold { get; set; } = 5;

    /// <summary>
    /// 暴力破解封禁持续时间（分钟）
    /// </summary>
    public int BruteForceBlockDuration { get; set; } = 30;

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// 更新者ID
    /// </summary>
    public Guid? UpdatedById { get; set; }
}

/// <summary>
/// 更新安全配置DTO
/// </summary>
public class UpdateSecurityConfigDto
{
    /// <summary>
    /// 是否启用IP访问控制
    /// </summary>
    public bool? EnableIpAccessControl { get; set; }

    /// <summary>
    /// 是否启用频率限制
    /// </summary>
    public bool? EnableRateLimit { get; set; }

    /// <summary>
    /// 默认频率限制规则 - 时间窗口（分钟）
    /// </summary>
    public int? DefaultRateLimitWindow { get; set; }

    /// <summary>
    /// 默认频率限制规则 - 最大请求数
    /// </summary>
    public int? DefaultRateLimitMaxRequests { get; set; }

    /// <summary>
    /// 自动封禁阈值 - 连续违规次数
    /// </summary>
    public int? AutoBlockThreshold { get; set; }

    /// <summary>
    /// 自动封禁持续时间（分钟）
    /// </summary>
    public int? AutoBlockDuration { get; set; }

    /// <summary>
    /// 是否记录访问日志
    /// </summary>
    public bool? EnableAccessLogging { get; set; }

    /// <summary>
    /// 日志保留天数
    /// </summary>
    public int? LogRetentionDays { get; set; }

    /// <summary>
    /// 白名单模式（true=仅允许白名单，false=仅阻止黑名单）
    /// </summary>
    public bool? WhitelistMode { get; set; }

    /// <summary>
    /// 信任的代理IP列表（用于获取真实客户端IP）
    /// </summary>
    public string? TrustedProxyIps { get; set; }

    /// <summary>
    /// 是否启用地理位置检查
    /// </summary>
    public bool? EnableGeoLocationCheck { get; set; }

    /// <summary>
    /// 允许的国家代码列表（逗号分隔）
    /// </summary>
    public string? AllowedCountries { get; set; }

    /// <summary>
    /// 禁止的国家代码列表（逗号分隔）
    /// </summary>
    public string? BlockedCountries { get; set; }

    /// <summary>
    /// 是否启用用户代理检查
    /// </summary>
    public bool? EnableUserAgentCheck { get; set; }

    /// <summary>
    /// 禁止的用户代理模式列表（逗号分隔）
    /// </summary>
    public string? BlockedUserAgentPatterns { get; set; }

    /// <summary>
    /// 最大并发连接数（每IP）
    /// </summary>
    public int? MaxConcurrentConnections { get; set; }

    /// <summary>
    /// 是否启用暴力破解保护
    /// </summary>
    public bool? EnableBruteForceProtection { get; set; }

    /// <summary>
    /// 暴力破解检测窗口（分钟）
    /// </summary>
    public int? BruteForceWindow { get; set; }

    /// <summary>
    /// 暴力破解失败次数阈值
    /// </summary>
    public int? BruteForceThreshold { get; set; }

    /// <summary>
    /// 暴力破解封禁持续时间（分钟）
    /// </summary>
    public int? BruteForceBlockDuration { get; set; }
}