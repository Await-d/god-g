using System;
using System.Collections.Generic;

namespace GodApi.Domain.Models.Route;

/// <summary>
/// 免费路由信息模型
/// </summary>
public class FreeRouteInfo
{
    private List<FreeRouteIpWhitelist> _ipWhitelists;

    /// <summary>
    /// 唯一标识符
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// 关联的路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 是否为免费路由
    /// </summary>
    public bool IsFreeRoute { get; private set; }

    /// <summary>
    /// 免费路由配额ID
    /// </summary>
    public Guid? QuotaId { get; private set; }

    /// <summary>
    /// 免费路由配额
    /// </summary>
    public FreeRouteQuota Quota { get; private set; }

    /// <summary>
    /// IP白名单列表
    /// </summary>
    public IReadOnlyCollection<FreeRouteIpWhitelist> IpWhitelists => _ipWhitelists?.AsReadOnly();

    /// <summary>
    /// 备注
    /// </summary>
    public string Remarks { get; private set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新日期
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private FreeRouteInfo()
    {
        _ipWhitelists = new List<FreeRouteIpWhitelist>();
    }

    /// <summary>
    /// 创建新的免费路由信息
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="isFreeRoute">是否为免费路由</param>
    /// <param name="quota">免费路由配额</param>
    /// <param name="remarks">备注</param>
    public FreeRouteInfo(
        Guid routeId,
        bool isFreeRoute = false,
        FreeRouteQuota quota = null,
        string remarks = "")
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        Id = Guid.NewGuid();
        RouteId = routeId;
        IsFreeRoute = isFreeRoute;
        Quota = quota;
        QuotaId = quota?.Id;
        Remarks = remarks ?? "";
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        _ipWhitelists = new List<FreeRouteIpWhitelist>();
    }

    /// <summary>
    /// 设置为免费路由
    /// </summary>
    /// <param name="quota">免费路由配额</param>
    /// <param name="remarks">备注</param>
    public void SetAsFreeRoute(FreeRouteQuota quota, string remarks = null)
    {
        if (quota == null)
        {
            throw new ArgumentNullException(nameof(quota), "免费路由配额不能为空");
        }

        IsFreeRoute = true;
        Quota = quota;
        QuotaId = quota.Id;

        if (remarks != null)
        {
            Remarks = remarks;
        }

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 取消免费路由
    /// </summary>
    public void CancelFreeRoute()
    {
        IsFreeRoute = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新备注
    /// </summary>
    /// <param name="remarks">备注</param>
    public void UpdateRemarks(string remarks)
    {
        Remarks = remarks ?? "";
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 添加IP白名单
    /// </summary>
    /// <param name="ip">IP地址</param>
    /// <param name="description">描述</param>
    public void AddIpWhitelist(string ip, string description = null)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ip));
        }

        // 检查IP是否已存在
        if (_ipWhitelists.Exists(w => w.IpAddress == ip))
        {
            throw new InvalidOperationException($"IP地址 {ip} 已在白名单中");
        }

        var whitelist = new FreeRouteIpWhitelist(Id, ip, description);
        _ipWhitelists.Add(whitelist);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 移除IP白名单
    /// </summary>
    /// <param name="ip">IP地址</param>
    public void RemoveIpWhitelist(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            throw new ArgumentException("IP地址不能为空", nameof(ip));
        }

        var whitelist = _ipWhitelists.Find(w => w.IpAddress == ip);
        if (whitelist != null)
        {
            _ipWhitelists.Remove(whitelist);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 清空IP白名单
    /// </summary>
    public void ClearIpWhitelist()
    {
        _ipWhitelists.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 检查IP是否在白名单中
    /// </summary>
    /// <param name="ip">IP地址</param>
    /// <returns>是否在白名单中</returns>
    public bool IsIpInWhitelist(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            return false;
        }

        return _ipWhitelists.Exists(w => w.IpAddress == ip);
    }
}