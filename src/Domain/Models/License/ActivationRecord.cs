using System;

namespace GodApi.Domain.Models.License;

/// <summary>
/// 激活记录值对象
/// 记录单次激活操作的详细信息，包括用户、设备、时间等
/// </summary>
public class ActivationRecord
{
    /// <summary>
    /// 记录ID
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// 关联的激活码ID
    /// </summary>
    public Guid ActivationCodeId { get; }

    /// <summary>
    /// 激活用户ID
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string DeviceFingerprint { get; }

    /// <summary>
    /// 激活时的IP地址
    /// </summary>
    public string IpAddress { get; }

    /// <summary>
    /// 用户代理信息
    /// </summary>
    public string UserAgent { get; }

    /// <summary>
    /// 激活时间
    /// </summary>
    public DateTime ActivatedAt { get; }

    /// <summary>
    /// 记录过期时间（用于临时激活）
    /// </summary>
    public DateTime? ExpiresAt { get; }

    /// <summary>
    /// 记录是否有效
    /// </summary>
    public bool IsValid { get; private set; }

    /// <summary>
    /// 验证错误信息
    /// </summary>
    public string ValidationErrors { get; private set; }

    /// <summary>
    /// 地理位置信息（可选）
    /// </summary>
    public string GeoLocation { get; }

    /// <summary>
    /// 操作系统信息
    /// </summary>
    public string OperatingSystem { get; }

    /// <summary>
    /// 浏览器信息
    /// </summary>
    public string BrowserInfo { get; }

    /// <summary>
    /// 最后验证时间
    /// </summary>
    public DateTime LastValidatedAt { get; private set; }

    /// <summary>
    /// 创建激活记录
    /// </summary>
    /// <param name="activationCodeId">激活码ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="deviceFingerprint">设备指纹</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="expiresAt">过期时间</param>
    /// <param name="geoLocation">地理位置</param>
    /// <param name="operatingSystem">操作系统</param>
    /// <param name="browserInfo">浏览器信息</param>
    public ActivationRecord(
        Guid activationCodeId,
        Guid userId,
        string deviceFingerprint,
        string ipAddress,
        string userAgent = null,
        DateTime? expiresAt = null,
        string geoLocation = null,
        string operatingSystem = null,
        string browserInfo = null)
    {
        if (activationCodeId == Guid.Empty)
            throw new ArgumentException("激活码ID不能为空", nameof(activationCodeId));
        if (userId == Guid.Empty)
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        if (string.IsNullOrWhiteSpace(deviceFingerprint))
            throw new ArgumentException("设备指纹不能为空", nameof(deviceFingerprint));
        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("IP地址不能为空", nameof(ipAddress));

        Id = Guid.NewGuid();
        ActivationCodeId = activationCodeId;
        UserId = userId;
        DeviceFingerprint = deviceFingerprint.Trim();
        IpAddress = ipAddress.Trim();
        UserAgent = userAgent?.Trim();
        ActivatedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        GeoLocation = geoLocation?.Trim();
        OperatingSystem = operatingSystem?.Trim();
        BrowserInfo = browserInfo?.Trim();
        IsValid = true;
        LastValidatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// EF构造函数
    /// </summary>
    protected ActivationRecord()
    {
    }

    /// <summary>
    /// 检查记录在指定时间是否有效
    /// </summary>
    /// <param name="checkTime">检查时间</param>
    /// <returns>是否有效</returns>
    public bool IsValidAt(DateTime? checkTime = null)
    {
        var time = checkTime ?? DateTime.UtcNow;

        if (!IsValid)
            return false;

        if (ExpiresAt.HasValue && time > ExpiresAt.Value)
            return false;

        return true;
    }

    /// <summary>
    /// 标记记录为无效
    /// </summary>
    /// <param name="reason">无效原因</param>
    public void Invalidate(string reason)
    {
        IsValid = false;
        ValidationErrors = reason?.Trim();
    }

    /// <summary>
    /// 更新最后验证时间
    /// </summary>
    public void UpdateLastValidated()
    {
        LastValidatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 检查设备指纹是否匹配
    /// </summary>
    /// <param name="deviceFingerprint">待检查的设备指纹</param>
    /// <returns>是否匹配</returns>
    public bool MatchesDevice(string deviceFingerprint)
    {
        if (string.IsNullOrWhiteSpace(deviceFingerprint))
            return false;

        return string.Equals(DeviceFingerprint, deviceFingerprint.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 检查IP地址是否匹配
    /// </summary>
    /// <param name="ipAddress">待检查的IP地址</param>
    /// <returns>是否匹配</returns>
    public bool MatchesIpAddress(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            return false;

        return string.Equals(IpAddress, ipAddress.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 获取激活记录摘要信息
    /// </summary>
    /// <returns>摘要信息</returns>
    public string GetSummary()
    {
        var status = IsValid ? "有效" : "无效";
        var expiry = ExpiresAt.HasValue ? $", 过期时间: {ExpiresAt.Value:yyyy-MM-dd HH:mm}" : "";
        return $"用户: {UserId}, 设备: {DeviceFingerprint[..Math.Min(8, DeviceFingerprint.Length)]}..., " +
               $"IP: {IpAddress}, 激活时间: {ActivatedAt:yyyy-MM-dd HH:mm}, 状态: {status}{expiry}";
    }

    /// <summary>
    /// 检查是否为可疑激活
    /// </summary>
    /// <returns>是否可疑</returns>
    public bool IsSuspicious()
    {
        // 检查激活时间是否异常（例如深夜时间）
        var hour = ActivatedAt.Hour;
        if (hour < 2 || hour > 23)
            return true;

        // 检查用户代理是否为空或异常
        if (string.IsNullOrWhiteSpace(UserAgent) || UserAgent.Length < 10)
            return true;

        // 检查设备指纹长度是否异常
        if (DeviceFingerprint.Length < 16)
            return true;

        return false;
    }

    /// <summary>
    /// 获取设备类型
    /// </summary>
    /// <returns>设备类型</returns>
    public string GetDeviceType()
    {
        if (string.IsNullOrWhiteSpace(UserAgent))
            return "Unknown";

        var userAgent = UserAgent.ToLower();

        if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            return "Mobile";

        if (userAgent.Contains("tablet") || userAgent.Contains("ipad"))
            return "Tablet";

        if (userAgent.Contains("windows") || userAgent.Contains("macintosh") || userAgent.Contains("linux"))
            return "Desktop";

        return "Unknown";
    }

    /// <summary>
    /// 获取浏览器类型
    /// </summary>
    /// <returns>浏览器类型</returns>
    public string GetBrowserType()
    {
        if (string.IsNullOrWhiteSpace(UserAgent))
            return "Unknown";

        var userAgent = UserAgent.ToLower();

        if (userAgent.Contains("chrome"))
            return "Chrome";
        if (userAgent.Contains("firefox"))
            return "Firefox";
        if (userAgent.Contains("safari"))
            return "Safari";
        if (userAgent.Contains("edge"))
            return "Edge";
        if (userAgent.Contains("opera"))
            return "Opera";

        return "Unknown";
    }

    /// <summary>
    /// 值对象相等性比较
    /// </summary>
    public override bool Equals(object obj)
    {
        if (obj is not ActivationRecord other)
            return false;

        return Id == other.Id;
    }

    /// <summary>
    /// 获取哈希码
    /// </summary>
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    /// <summary>
    /// 字符串表示
    /// </summary>
    public override string ToString()
    {
        return GetSummary();
    }
}