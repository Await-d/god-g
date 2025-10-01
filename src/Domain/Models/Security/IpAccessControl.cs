using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Security;

/// <summary>
/// IP访问控制类型
/// </summary>
public enum IpAccessControlType
{
    /// <summary>
    /// 黑名单 - 禁止访问
    /// </summary>
    Blacklist = 0,

    /// <summary>
    /// 白名单 - 允许访问
    /// </summary>
    Whitelist = 1
}

/// <summary>
/// IP访问控制实体，用于管理IP白名单和黑名单
/// </summary>
public class IpAccessControl : Entity
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; private set; }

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
    /// 关联的CIDR范围集合（导航属性）
    /// </summary>
    public List<IpCidrRange> CidrRanges { get; private set; }

    /// <summary>
    /// 为ORM提供的保护构造函数
    /// </summary>
    protected IpAccessControl() 
    { 
        CidrRanges = new List<IpCidrRange>();
    }

    /// <summary>
    /// 创建新的IP访问控制记录
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="controlType">访问控制类型</param>
    /// <param name="description">描述/原因</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    public IpAccessControl(
        string ipAddress,
        IpAccessControlType controlType,
        string description = null,
        DateTime? expiresAt = null,
        Guid? createdById = null)
    {
        ValidateIpAddress(ipAddress);

        Id = Guid.NewGuid();
        IpAddress = ipAddress;
        ControlType = controlType;
        Description = description ?? string.Empty;
        IsEnabled = true;
        CreatedAt = DateTime.UtcNow;
        LastUpdatedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        CreatedById = createdById;
        CidrRanges = new List<IpCidrRange>();
    }

    /// <summary>
    /// 更新IP访问控制记录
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
    /// 启用IP访问控制
    /// </summary>
    public void Enable()
    {
        IsEnabled = true;
        LastUpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用IP访问控制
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
    /// 检查IP访问控制是否有效（已启用且未过期）
    /// </summary>
    /// <returns>是否有效</returns>
    public bool IsValid()
    {
        return IsEnabled && !IsExpired();
    }

    /// <summary>
    /// 验证IP地址格式是否有效
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    private void ValidateIpAddress(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        // 简单验证IPv4格式
        if (!IsValidIpAddress(ipAddress))
            throw new ArgumentException("无效的IP地址格式", nameof(ipAddress));
    }

    /// <summary>
    /// 检查IP地址格式是否有效
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>是否有效</returns>
    private bool IsValidIpAddress(string ipAddress)
    {
        // 简化的IP验证，只验证基本格式
        // 实际应用中可能需要更复杂的验证，包括IPv6支持等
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
    /// 创建IP黑名单记录
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="reason">原因</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <returns>IP黑名单记录</returns>
    public static IpAccessControl CreateBlacklist(
        string ipAddress,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null)
    {
        return new IpAccessControl(
            ipAddress,
            IpAccessControlType.Blacklist,
            reason,
            expiresAt,
            createdById);
    }

    /// <summary>
    /// 创建IP白名单记录
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="reason">原因</param>
    /// <param name="expiresAt">过期时间（可选）</param>
    /// <param name="createdById">创建者ID（可选）</param>
    /// <returns>IP白名单记录</returns>
    public static IpAccessControl CreateWhitelist(
        string ipAddress,
        string reason = null,
        DateTime? expiresAt = null,
        Guid? createdById = null)
    {
        return new IpAccessControl(
            ipAddress,
            IpAccessControlType.Whitelist,
            reason,
            expiresAt,
            createdById);
    }
}