using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace GodApi.Api.Extensions;

/// <summary>
/// HttpContext扩展方法
/// </summary>
public static class HttpContextExtensions
{
    /// <summary>
    /// 获取客户端IP地址
    /// </summary>
    /// <param name="httpContext">HTTP上下文</param>
    /// <returns>客户端IP地址</returns>
    public static string GetClientIpAddress(this HttpContext httpContext)
    {
        // 尝试从信任的代理头中获取真实IP
        var trustedHeaders = new[]
        {
            "CF-Connecting-IP",
            "X-Forwarded-For",
            "X-Real-IP"
        };

        foreach (var header in trustedHeaders)
        {
            if (httpContext.Request.Headers.ContainsKey(header))
            {
                var headerValue = httpContext.Request.Headers[header].FirstOrDefault();
                if (!string.IsNullOrEmpty(headerValue))
                {
                    // X-Forwarded-For可能包含多个IP，取第一个
                    var ip = headerValue.Split(',')[0].Trim();
                    if (!string.IsNullOrEmpty(ip) && ip != "unknown")
                    {
                        return ip;
                    }
                }
            }
        }

        // 如果没有找到代理头，使用连接的远程IP
        return httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}

