using System;
using System.Net;
using System.Net.Sockets;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Security;

/// <summary>
/// IP CIDR范围实体，用于管理IP段的白名单和黑名单
/// </summary>
public class IpCidrRange : Entity
{
    /// <summary>
    /// 关联的IP访问控制ID（导航属性外键）
    /// </summary>
    public Guid? IpAccessControlId { get; private set; }

    /// <summary>
    /// 关联的IP访问控制（导航属性）
    /// </summary>
    public IpAccessControl IpAccessControl { get; private set; }

    /// <summary>
    /// CIDR表示法（如192.168.1.0/24）
    /// </summary>
    public string CidrNotation { get; private set; }

    /// <summary>
    /// 网络地址
    /// </summary>
    public string NetworkAddress { get; private set; }

    /// <summary>
    /// 子网掩码长度
    /// </summary>
    public int PrefixLength { get; private set; }

    /// <summary>
    /// 起始IP地址（用于计算范围）
    /// </summary>
    public string StartIp { get; private set; }

    /// <summary>
    /// 结束IP地址（用于计算范围）
    /// </summary>
    public string EndIp { get; private set; }

    /// <summary>
    /// 访问控制类型（白名单/黑名单）
    /// </summary>
    public IpAccessControlType ControlType { get; private set; }

    /// <summary>
    /// 描述/原因
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// 创建者ID（可选）
    /// </summary>
    public Guid? CreatedById { get; private set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdatedAt { get; private set; }

    /// <summary>
    /// 更新时间（UpdatedAt是LastUpdatedAt的别名）
    /// </summary>
    public DateTime UpdatedAt => LastUpdatedAt;

    /// <summary>
    /// 为ORM提供的保护构造函数
    /// </summary>
    protected IpCidrRange() { }

    /// <summary>
    /// 创建新的IP CIDR范围记录
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    /// <param name="controlType">访问控制类型</param>
    /// <param name="description">描述/原因</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <param name="ipAccessControlId">关联的IP访问控制ID（可选）</param>
    public IpCidrRange(
        string cidrNotation,
        IpAccessControlType controlType,
        string description = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        Guid? ipAccessControlId = null)
    {
        ValidateCidrNotation(cidrNotation);

        var (networkAddress, prefixLength) = ParseCidrNotation(cidrNotation);
        var (startIp, endIp) = CalculateIpRange(networkAddress, prefixLength);

        Id = Guid.NewGuid();
        IpAccessControlId = ipAccessControlId;
        CidrNotation = cidrNotation;
        NetworkAddress = networkAddress;
        PrefixLength = prefixLength;
        StartIp = startIp;
        EndIp = endIp;
        ControlType = controlType;
        Description = description ?? string.Empty;
        IsEnabled = true;
        CreatedAt = DateTime.UtcNow;
        LastUpdatedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        CreatedById = createdById;
    }

    /// <summary>
    /// 解析CIDR表示法
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    /// <returns>网络地址和前缀长度</returns>
    private (string, int) ParseCidrNotation(string cidrNotation)
    {
        string[] parts = cidrNotation.Split('/');
        string networkAddress = parts[0];
        int prefixLength = int.Parse(parts[1]);

        return (networkAddress, prefixLength);
    }

    /// <summary>
    /// 计算IP范围的起始和结束地址
    /// </summary>
    /// <param name="networkAddress">网络地址</param>
    /// <param name="prefixLength">前缀长度</param>
    /// <returns>起始IP和结束IP</returns>
    private (string, string) CalculateIpRange(string networkAddress, int prefixLength)
    {
        byte[] networkBytes = IPAddress.Parse(networkAddress).GetAddressBytes();
        byte[] maskBytes = CreateMaskBytes(prefixLength);
        
        // 计算网络地址（起始地址）
        byte[] startBytes = new byte[4];
        for (int i = 0; i < 4; i++)
        {
            startBytes[i] = (byte)(networkBytes[i] & maskBytes[i]);
        }
        
        // 计算广播地址（结束地址）
        byte[] endBytes = new byte[4];
        for (int i = 0; i < 4; i++)
        {
            endBytes[i] = (byte)(startBytes[i] | (~maskBytes[i] & 0xFF));
        }
        
        string startIp = new IPAddress(startBytes).ToString();
        string endIp = new IPAddress(endBytes).ToString();
        
        return (startIp, endIp);
    }

    /// <summary>
    /// 验证CIDR表示法是否有效
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    private void ValidateCidrNotation(string cidrNotation)
    {
        if (string.IsNullOrWhiteSpace(cidrNotation))
            throw new ArgumentException("CIDR表示法不能为空", nameof(cidrNotation));

        if (!IsValidCidrNotation(cidrNotation))
            throw new ArgumentException("无效的CIDR表示法格式", nameof(cidrNotation));
    }

    /// <summary>
    /// 检查CIDR表示法是否有效
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    /// <returns>是否有效</returns>
    private bool IsValidCidrNotation(string cidrNotation)
    {
        if (string.IsNullOrWhiteSpace(cidrNotation))
            return false;

        string[] parts = cidrNotation.Split('/');
        if (parts.Length != 2)
            return false;

        // 验证IP地址部分
        string ipPart = parts[0];
        if (!IsValidIpAddress(ipPart))
            return false;

        // 验证前缀长度部分
        if (!int.TryParse(parts[1], out int prefixLength))
            return false;

        if (prefixLength < 0 || prefixLength > 32)
            return false;

        return true;
    }

    /// <summary>
    /// 检查IP地址格式是否有效
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>是否有效</returns>
    private bool IsValidIpAddress(string ipAddress)
    {
        // 简化的IP验证，只验证基本格式
        if (string.IsNullOrWhiteSpace(ipAddress))
            return false;

        string[] parts = ipAddress.Split('.');
        if (parts.Length != 4)
            return false;

        foreach (string part in parts)
        {
            if (!int.TryParse(part, out int number))
                return false;

            if (number < 0 || number > 255)
                return false;
        }

        return true;
    }

    /// <summary>
    /// 更新IP CIDR范围记录
    /// </summary>
    /// <param name="description">描述/原因</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    public void Update(string description, DateTime? expiresAt = null)
    {
        Description = description ?? Description;
        ExpiresAt = expiresAt ?? ExpiresAt;
        LastUpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 启用IP CIDR范围记录
    /// </summary>
    public void Enable()
    {
        IsEnabled = true;
        LastUpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用IP CIDR范围记录
    /// </summary>
    public void Disable()
    {
        IsEnabled = false;
        LastUpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 延长过期时间
    /// </summary>
    /// <param name="newExpiresAt">新的过期时间</param>
    public void ExtendExpiration(DateTime newExpiresAt)
    {
        if (newExpiresAt <= DateTime.UtcNow)
            throw new ArgumentException("新的过期时间必须在当前时间之后", nameof(newExpiresAt));

        if (ExpiresAt.HasValue && newExpiresAt <= ExpiresAt.Value)
            throw new ArgumentException("新的过期时间必须晚于当前过期时间", nameof(newExpiresAt));

        ExpiresAt = newExpiresAt;
        LastUpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 移除过期时间，使记录永久有效
    /// </summary>
    public void MakePermanent()
    {
        ExpiresAt = null;
        LastUpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 检查记录是否已过期
    /// </summary>
    /// <returns>是否已过期</returns>
    public bool IsExpired()
    {
        return ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
    }

    /// <summary>
    /// 检查IP CIDR范围记录是否有效（已启用且未过期）
    /// </summary>
    /// <returns>是否有效</returns>
    public bool IsValid()
    {
        return IsEnabled && !IsExpired();
    }

    /// <summary>
    /// 检查指定IP是否在此CIDR范围内
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>是否在范围内</returns>
    public bool ContainsIp(string ipAddress)
    {
        if (!IsValidIpAddress(ipAddress))
            throw new ArgumentException("无效的IP地址格式", nameof(ipAddress));

        // 将IP地址转换为二进制
        byte[] ipBytes = IPAddress.Parse(ipAddress).GetAddressBytes();
        byte[] networkBytes = IPAddress.Parse(NetworkAddress).GetAddressBytes();

        // 计算网络掩码
        byte[] mask = CreateMaskBytes(PrefixLength);

        // 比较IP是否在网络范围内
        for (int i = 0; i < ipBytes.Length; i++)
        {
            if ((ipBytes[i] & mask[i]) != (networkBytes[i] & mask[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 创建网络掩码字节数组
    /// </summary>
    /// <param name="prefixLength">前缀长度</param>
    /// <returns>掩码字节数组</returns>
    private byte[] CreateMaskBytes(int prefixLength)
    {
        byte[] mask = new byte[4];

        // 填充掩码数组
        for (int i = 0; i < 4; i++)
        {
            if (prefixLength >= 8)
            {
                mask[i] = 255;
                prefixLength -= 8;
            }
            else if (prefixLength > 0)
            {
                mask[i] = (byte)(255 << (8 - prefixLength));
                prefixLength = 0;
            }
            else
            {
                mask[i] = 0;
            }
        }

        return mask;
    }

    /// <summary>
    /// 创建IP段黑名单记录
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    /// <param name="reason">原因</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <param name="ipAccessControlId">关联的IP访问控制ID（可选）</param>
    /// <returns>IP段黑名单记录</returns>
    public static IpCidrRange CreateBlacklist(
        string cidrNotation,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        Guid? ipAccessControlId = null)
    {
        return new IpCidrRange(
            cidrNotation,
            IpAccessControlType.Blacklist,
            reason,
            expiresAt,
            createdById,
            ipAccessControlId);
    }

    /// <summary>
    /// 创建IP段白名单记录
    /// </summary>
    /// <param name="cidrNotation">CIDR表示法（如192.168.1.0/24）</param>
    /// <param name="reason">原因</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <param name="ipAccessControlId">关联的IP访问控制ID（可选）</param>
    /// <returns>IP段白名单记录</returns>
    public static IpCidrRange CreateWhitelist(
        string cidrNotation,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null,
        Guid? ipAccessControlId = null)
    {
        return new IpCidrRange(
            cidrNotation,
            IpAccessControlType.Whitelist,
            reason,
            expiresAt,
            createdById,
            ipAccessControlId);
    }
}