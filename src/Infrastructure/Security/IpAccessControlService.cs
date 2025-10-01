// ******************************************************************
//       /\ /|       @file       IpAccessControlService.cs
//       \ V/        @brief      IP Access Control Service Implementation
//       | "")       @author     Claude, AI Assistant  
//       /  |
//      /  \\        @Modified   2025-09-28
//    *(__\_\        @Copyright  Copyright (c) , 2025-09-28 Claude
// ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Cache;
using GodApi.Domain.Services.Security;
using Microsoft.Extensions.Logging;

namespace GodApi.Infrastructure.Security;

/// <summary>
/// IP访问控制服务实现
/// </summary>
public class IpAccessControlService : IIpAccessControlService
{
    private readonly ILogger<IpAccessControlService> _logger;
    private readonly ICacheService _cacheService;
    private readonly ICustomRouteRepository _routeRepository;

    // 缓存键前缀
    private const string RouteWhitelistCachePrefix = "route_ip_whitelist:";
    private const int WhitelistCacheExpiryMinutes = 30;

    // 私有网络地址范围
    private static readonly List<CidrRange> PrivateNetworkRanges = new()
    {
        new CidrRange(IPAddress.Parse("10.0.0.0"), 8),         // 10.0.0.0/8
        new CidrRange(IPAddress.Parse("172.16.0.0"), 12),      // 172.16.0.0/12
        new CidrRange(IPAddress.Parse("192.168.0.0"), 16),     // 192.168.0.0/16
        new CidrRange(IPAddress.Parse("127.0.0.0"), 8),        // 127.0.0.0/8 (localhost)
    };

    public IpAccessControlService(
        ILogger<IpAccessControlService> logger,
        ICacheService cacheService,
        ICustomRouteRepository routeRepository)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _routeRepository = routeRepository ?? throw new ArgumentNullException(nameof(routeRepository));
    }

    /// <summary>
    /// 验证IP地址是否在白名单中
    /// </summary>
    public async Task<IpValidationResult> ValidateIpAsync(string ipAddress, IEnumerable<string> whitelist, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            _logger.LogWarning("IP地址验证失败：IP地址为空");
            return IpValidationResult.Failure("IP地址不能为空");
        }

        // 标准化IP地址
        var normalizedIp = NormalizeIpAddress(ipAddress);
        if (normalizedIp == null)
        {
            _logger.LogWarning("IP地址验证失败：IP地址格式无效 {IpAddress}", ipAddress);
            return IpValidationResult.Failure("IP地址格式无效", ipAddress);
        }

        if (!IPAddress.TryParse(normalizedIp, out var parsedIp))
        {
            _logger.LogWarning("IP地址验证失败：无法解析IP地址 {NormalizedIp}", normalizedIp);
            return IpValidationResult.Failure("无法解析IP地址", normalizedIp);
        }

        var ipType = parsedIp.AddressFamily == AddressFamily.InterNetwork ? "IPv4" : "IPv6";

        try
        {
            var whitelistRules = whitelist?.ToList() ?? new List<string>();
            
            if (!whitelistRules.Any())
            {
                _logger.LogWarning("IP地址验证失败：白名单为空 {NormalizedIp}", normalizedIp);
                return IpValidationResult.Failure("白名单为空", normalizedIp);
            }

            // 检查每个白名单规则
            foreach (var rule in whitelistRules)
            {
                if (string.IsNullOrWhiteSpace(rule))
                    continue;

                var trimmedRule = rule.Trim();

                // 检查精确匹配
                if (string.Equals(normalizedIp, trimmedRule, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogInformation("IP地址验证成功：精确匹配 {NormalizedIp} 规则:{Rule}", normalizedIp, trimmedRule);
                    return IpValidationResult.Success(trimmedRule, normalizedIp, ipType);
                }

                // 检查CIDR范围匹配
                if (trimmedRule.Contains('/'))
                {
                    var cidrRange = ParseCidr(trimmedRule);
                    if (cidrRange != null && IsIpInCidrRange(parsedIp, cidrRange))
                    {
                        _logger.LogInformation("IP地址验证成功：CIDR匹配 {NormalizedIp} 规则:{Rule}", normalizedIp, trimmedRule);
                        return IpValidationResult.Success(trimmedRule, normalizedIp, ipType);
                    }
                }

                // 检查通配符匹配（简单实现）
                if (trimmedRule.Contains('*'))
                {
                    if (IsWildcardMatch(normalizedIp, trimmedRule))
                    {
                        _logger.LogInformation("IP地址验证成功：通配符匹配 {NormalizedIp} 规则:{Rule}", normalizedIp, trimmedRule);
                        return IpValidationResult.Success(trimmedRule, normalizedIp, ipType);
                    }
                }
            }

            _logger.LogWarning("IP地址验证失败：未找到匹配规则 {NormalizedIp}", normalizedIp);
            return IpValidationResult.Failure("IP地址不在白名单中", normalizedIp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "IP地址验证过程中发生错误 {NormalizedIp}", normalizedIp);
            return IpValidationResult.Failure("IP地址验证过程中发生错误", normalizedIp);
        }
    }

    /// <summary>
    /// 验证IP地址是否在指定路由的白名单中
    /// </summary>
    public async Task<IpValidationResult> ValidateRouteIpAsync(string ipAddress, Guid routeId, CancellationToken cancellationToken = default)
    {
        try
        {
            // 从缓存获取路由白名单
            var cacheKey = $"{RouteWhitelistCachePrefix}{routeId}";
            var cachedWhitelist = await _cacheService.GetAsync<List<string>>(cacheKey, cancellationToken);

            List<string> whitelist;
            if (cachedWhitelist != null)
            {
                whitelist = cachedWhitelist;
            }
            else
            {
                // 从数据库获取路由白名单
                var route = await _routeRepository.GetByIdAsync(routeId, cancellationToken);
                if (route == null)
                {
                    _logger.LogWarning("路由IP验证失败：找不到路由 {RouteId}", routeId);
                    return IpValidationResult.Failure("找不到指定路由");
                }

                // 这里需要根据实际的路由实体结构来获取IP白名单
                // 假设路由实体有一个IpWhitelist属性或通过关联获取
                whitelist = await GetRouteIpWhitelistAsync(route, cancellationToken);

                // 缓存白名单
                if (whitelist.Any())
                {
                    await _cacheService.SetAsync(cacheKey, whitelist, 
                        TimeSpan.FromMinutes(WhitelistCacheExpiryMinutes), cancellationToken);
                }
            }

            return await ValidateIpAsync(ipAddress, whitelist, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "路由IP验证过程中发生错误 RouteId:{RouteId} IP:{IpAddress}", routeId, ipAddress);
            return IpValidationResult.Failure("路由IP验证过程中发生错误");
        }
    }

    /// <summary>
    /// 解析CIDR格式的IP地址段
    /// </summary>
    public CidrRange? ParseCidr(string cidr)
    {
        if (string.IsNullOrWhiteSpace(cidr))
            return null;

        try
        {
            var parts = cidr.Trim().Split('/');
            if (parts.Length != 2)
                return null;

            if (!IPAddress.TryParse(parts[0], out var networkAddress))
                return null;

            if (!int.TryParse(parts[1], out var prefixLength))
                return null;

            // 验证前缀长度范围
            var maxPrefixLength = networkAddress.AddressFamily == AddressFamily.InterNetwork ? 32 : 128;
            if (prefixLength < 0 || prefixLength > maxPrefixLength)
                return null;

            return new CidrRange(networkAddress, prefixLength);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "解析CIDR格式失败 {Cidr}", cidr);
            return null;
        }
    }

    /// <summary>
    /// 检查IP地址是否在CIDR范围内
    /// </summary>
    public bool IsIpInCidrRange(IPAddress ipAddress, CidrRange cidrRange)
    {
        if (ipAddress == null || cidrRange == null)
            return false;

        // 检查地址族是否匹配
        if (ipAddress.AddressFamily != cidrRange.AddressFamily)
            return false;

        try
        {
            if (ipAddress.AddressFamily == AddressFamily.InterNetwork)
            {
                // IPv4
                var ipBytes = ipAddress.GetAddressBytes();
                var networkBytes = cidrRange.NetworkAddress.GetAddressBytes();
                var maskBytes = cidrRange.SubnetMask.GetAddressBytes();

                for (int i = 0; i < 4; i++)
                {
                    if ((ipBytes[i] & maskBytes[i]) != (networkBytes[i] & maskBytes[i]))
                        return false;
                }
                return true;
            }
            else if (ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
            {
                // IPv6
                var ipBytes = ipAddress.GetAddressBytes();
                var networkBytes = cidrRange.NetworkAddress.GetAddressBytes();
                var maskBytes = cidrRange.SubnetMask.GetAddressBytes();

                for (int i = 0; i < 16; i++)
                {
                    if ((ipBytes[i] & maskBytes[i]) != (networkBytes[i] & maskBytes[i]))
                        return false;
                }
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "检查CIDR范围时发生错误 IP:{IpAddress} CIDR:{Cidr}", 
                ipAddress, cidrRange.ToString());
            return false;
        }
    }

    /// <summary>
    /// 验证IP地址格式
    /// </summary>
    public bool IsValidIpAddress(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            return false;

        return IPAddress.TryParse(ipAddress.Trim(), out _);
    }

    /// <summary>
    /// 标准化IP地址格式
    /// </summary>
    public string? NormalizeIpAddress(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            return null;

        var trimmed = ipAddress.Trim();

        // 处理IPv6地址的方括号
        if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
        {
            trimmed = trimmed.Substring(1, trimmed.Length - 2);
        }

        if (!IPAddress.TryParse(trimmed, out var parsedIp))
            return null;

        return parsedIp.ToString();
    }

    #region 私有方法

    /// <summary>
    /// 获取路由的IP白名单
    /// </summary>
    private async Task<List<string>> GetRouteIpWhitelistAsync(dynamic route, CancellationToken cancellationToken)
    {
        // 这里的实现取决于实际的数据模型
        // 可能需要从关联表或JSON字段中获取IP白名单
        
        // 示例实现：假设有一个IpAccessControls导航属性
        try
        {
            // 如果路由实体有IP访问控制配置，从那里获取
            // var ipControls = await _ipAccessControlRepository.GetByRouteIdAsync(route.Id, cancellationToken);
            // return ipControls.Select(c => c.IpAddress).ToList();
            
            // 临时实现：返回默认的私有网络白名单
            return new List<string>
            {
                "127.0.0.1",      // localhost
                "::1",            // IPv6 localhost
                "10.0.0.0/8",     // 私有网络A类
                "172.16.0.0/12",  // 私有网络B类
                "192.168.0.0/16"  // 私有网络C类
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由IP白名单时发生错误 RouteId:{RouteId}", route.Id);
            return new List<string>();
        }
    }

    /// <summary>
    /// 检查通配符匹配
    /// </summary>
    private bool IsWildcardMatch(string ipAddress, string pattern)
    {
        try
        {
            // 简单的通配符实现，支持*通配符
            // 将通配符模式转换为正则表达式
            var regexPattern = pattern.Replace(".", @"\.")
                                    .Replace("*", @"[0-9]+");

            return System.Text.RegularExpressions.Regex.IsMatch(ipAddress, $"^{regexPattern}$");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "通配符匹配时发生错误 IP:{IpAddress} Pattern:{Pattern}", ipAddress, pattern);
            return false;
        }
    }

    /// <summary>
    /// 检查是否为私有网络地址
    /// </summary>
    private bool IsPrivateNetworkAddress(IPAddress ipAddress)
    {
        if (ipAddress.AddressFamily != AddressFamily.InterNetwork)
            return false;

        return PrivateNetworkRanges.Any(range => IsIpInCidrRange(ipAddress, range));
    }

    #endregion
}