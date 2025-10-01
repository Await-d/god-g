// ******************************************************************
//       /\ /|       @file       IIpAccessControlService.cs
//       \ V/        @brief      IP Access Control Service Interface
//       | "")       @author     Claude, AI Assistant  
//       /  |
//      /  \\        @Modified   2025-09-28
//    *(__\_\        @Copyright  Copyright (c) , 2025-09-28 Claude
// ******************************************************************

using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Security;

/// <summary>
/// IP访问控制服务接口
/// </summary>
public interface IIpAccessControlService : IDomainService
{
    /// <summary>
    /// 验证IP地址是否在白名单中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="whitelist">白名单列表（支持CIDR格式）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<IpValidationResult> ValidateIpAsync(string ipAddress, IEnumerable<string> whitelist, CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证IP地址是否在指定路由的白名单中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<IpValidationResult> ValidateRouteIpAsync(string ipAddress, Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 解析CIDR格式的IP地址段
    /// </summary>
    /// <param name="cidr">CIDR格式字符串（如：192.168.1.0/24）</param>
    /// <returns>解析结果</returns>
    CidrRange? ParseCidr(string cidr);

    /// <summary>
    /// 检查IP地址是否在CIDR范围内
    /// </summary>
    /// <param name="ipAddress">要检查的IP地址</param>
    /// <param name="cidrRange">CIDR范围</param>
    /// <returns>是否在范围内</returns>
    bool IsIpInCidrRange(IPAddress ipAddress, CidrRange cidrRange);

    /// <summary>
    /// 验证IP地址格式
    /// </summary>
    /// <param name="ipAddress">IP地址字符串</param>
    /// <returns>是否为有效格式</returns>
    bool IsValidIpAddress(string ipAddress);

    /// <summary>
    /// 标准化IP地址格式
    /// </summary>
    /// <param name="ipAddress">IP地址字符串</param>
    /// <returns>标准化后的IP地址</returns>
    string? NormalizeIpAddress(string ipAddress);
}

/// <summary>
/// IP验证结果
/// </summary>
public class IpValidationResult
{
    /// <summary>
    /// 验证是否通过
    /// </summary>
    public bool IsAllowed { get; set; }

    /// <summary>
    /// 失败原因
    /// </summary>
    public string? FailureReason { get; set; }

    /// <summary>
    /// 匹配的白名单规则
    /// </summary>
    public string? MatchedRule { get; set; }

    /// <summary>
    /// 标准化后的IP地址
    /// </summary>
    public string? NormalizedIp { get; set; }

    /// <summary>
    /// IP地址类型（IPv4/IPv6）
    /// </summary>
    public string? IpType { get; set; }

    /// <summary>
    /// 创建成功结果
    /// </summary>
    public static IpValidationResult Success(string matchedRule, string normalizedIp, string ipType)
    {
        return new IpValidationResult
        {
            IsAllowed = true,
            MatchedRule = matchedRule,
            NormalizedIp = normalizedIp,
            IpType = ipType
        };
    }

    /// <summary>
    /// 创建失败结果
    /// </summary>
    public static IpValidationResult Failure(string reason, string? normalizedIp = null)
    {
        return new IpValidationResult
        {
            IsAllowed = false,
            FailureReason = reason,
            NormalizedIp = normalizedIp
        };
    }
}

/// <summary>
/// CIDR地址范围
/// </summary>
public class CidrRange
{
    /// <summary>
    /// 网络地址
    /// </summary>
    public IPAddress NetworkAddress { get; set; } = null!;

    /// <summary>
    /// 子网掩码长度
    /// </summary>
    public int PrefixLength { get; set; }

    /// <summary>
    /// 子网掩码
    /// </summary>
    public IPAddress SubnetMask { get; set; } = null!;

    /// <summary>
    /// 地址族（IPv4/IPv6）
    /// </summary>
    public System.Net.Sockets.AddressFamily AddressFamily { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public CidrRange(IPAddress networkAddress, int prefixLength)
    {
        NetworkAddress = networkAddress ?? throw new ArgumentNullException(nameof(networkAddress));
        PrefixLength = prefixLength;
        AddressFamily = networkAddress.AddressFamily;
        SubnetMask = CreateSubnetMask(prefixLength, AddressFamily);
    }

    /// <summary>
    /// 创建子网掩码
    /// </summary>
    private static IPAddress CreateSubnetMask(int prefixLength, System.Net.Sockets.AddressFamily addressFamily)
    {
        if (addressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        {
            // IPv4
            if (prefixLength < 0 || prefixLength > 32)
                throw new ArgumentOutOfRangeException(nameof(prefixLength), "IPv4 prefix length must be between 0 and 32");

            uint mask = prefixLength == 0 ? 0 : (0xFFFFFFFF << (32 - prefixLength));
            return new IPAddress(new byte[]
            {
                (byte)(mask >> 24),
                (byte)((mask >> 16) & 0xFF),
                (byte)((mask >> 8) & 0xFF),
                (byte)(mask & 0xFF)
            });
        }
        else if (addressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
        {
            // IPv6
            if (prefixLength < 0 || prefixLength > 128)
                throw new ArgumentOutOfRangeException(nameof(prefixLength), "IPv6 prefix length must be between 0 and 128");

            var maskBytes = new byte[16];
            var fullBytes = prefixLength / 8;
            var remainingBits = prefixLength % 8;

            // 设置完整的字节
            for (int i = 0; i < fullBytes; i++)
            {
                maskBytes[i] = 0xFF;
            }

            // 设置部分字节
            if (remainingBits > 0 && fullBytes < 16)
            {
                maskBytes[fullBytes] = (byte)(0xFF << (8 - remainingBits));
            }

            return new IPAddress(maskBytes);
        }
        else
        {
            throw new ArgumentException("Unsupported address family", nameof(addressFamily));
        }
    }

    /// <summary>
    /// 转换为字符串
    /// </summary>
    public override string ToString()
    {
        return $"{NetworkAddress}/{PrefixLength}";
    }
}