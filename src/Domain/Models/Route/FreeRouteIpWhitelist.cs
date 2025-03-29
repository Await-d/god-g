using System;

namespace GodApi.Domain.Models.Route;

/// <summary>
/// 免费路由IP白名单
/// </summary>
public class FreeRouteIpWhitelist
{
    /// <summary>
    /// 唯一标识符
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 关联的免费路由信息ID
    /// </summary>
    public Guid FreeRouteInfoId { get; private set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; private set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private FreeRouteIpWhitelist()
    {
    }

    /// <summary>
    /// 创建新的IP白名单记录
    /// </summary>
    /// <param name="freeRouteInfoId">免费路由信息ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="description">描述</param>
    public FreeRouteIpWhitelist(
        Guid freeRouteInfoId,
        string ipAddress,
        string description = null)
    {
        if (freeRouteInfoId == Guid.Empty)
        {
            throw new ArgumentException("免费路由信息ID不能为空", nameof(freeRouteInfoId));
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));
        }

        // 这里可以添加IP地址格式验证

        Id = Guid.NewGuid();
        FreeRouteInfoId = freeRouteInfoId;
        IpAddress = ipAddress;
        Description = description ?? "";
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新描述
    /// </summary>
    /// <param name="description">描述</param>
    public void UpdateDescription(string description)
    {
        Description = description ?? "";
    }
}