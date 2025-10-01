using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using GodApi.Domain.Services.Content;

namespace GodApi.Api.Models.Requests.FreeRoute;

/// <summary>
/// IP访问控制请求模型
/// </summary>
public class IpAccessControlRequestVo : BaseRequestVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// IP地址或CIDR范围
    /// </summary>
    [Required(ErrorMessage = "IP地址不能为空")]
    [StringLength(45, MinimumLength = 7, ErrorMessage = "IP地址长度必须在7-45个字符之间")]
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 列表类型（白名单/黑名单）
    /// </summary>
    [Required(ErrorMessage = "列表类型不能为空")]
    public IpAccessListType ListType { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    [StringLength(200, ErrorMessage = "描述长度不能超过200个字符")]
    public string? Description { get; set; }

    /// <summary>
    /// 自定义验证
    /// </summary>
    /// <returns>验证结果</returns>
    public override ValidationResult Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null) return baseResult;

        // 验证IP地址格式
        if (!IsValidIpOrCidr(IpAddress))
        {
            return new ValidationResult("IP地址格式不正确，请输入有效的IP地址或CIDR范围");
        }

        return null;
    }

    /// <summary>
    /// 验证IP地址或CIDR格式
    /// </summary>
    /// <param name="ipOrCidr">IP地址或CIDR</param>
    /// <returns>是否有效</returns>
    private static bool IsValidIpOrCidr(string ipOrCidr)
    {
        if (string.IsNullOrWhiteSpace(ipOrCidr))
            return false;

        // 检查是否为CIDR格式
        if (ipOrCidr.Contains('/'))
        {
            var parts = ipOrCidr.Split('/');
            if (parts.Length != 2)
                return false;

            // 验证IP部分
            if (!IPAddress.TryParse(parts[0], out var ip))
                return false;

            // 验证子网掩码
            if (!int.TryParse(parts[1], out var mask))
                return false;

            // IPv4的子网掩码范围是0-32，IPv6是0-128
            var maxMask = ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork ? 32 : 128;
            return mask >= 0 && mask <= maxMask;
        }
        else
        {
            // 单个IP地址
            return IPAddress.TryParse(ipOrCidr, out _);
        }
    }
}

/// <summary>
/// 移除IP访问控制请求模型
/// </summary>
public class RemoveIpAccessControlRequestVo : BaseRequestVo
{
    /// <summary>
    /// 路由ID
    /// </summary>
    [Required(ErrorMessage = "路由ID不能为空")]
    public Guid RouteId { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    [Required(ErrorMessage = "IP地址不能为空")]
    [StringLength(45, MinimumLength = 7, ErrorMessage = "IP地址长度必须在7-45个字符之间")]
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 列表类型（白名单/黑名单）
    /// </summary>
    [Required(ErrorMessage = "列表类型不能为空")]
    public IpAccessListType ListType { get; set; }
}