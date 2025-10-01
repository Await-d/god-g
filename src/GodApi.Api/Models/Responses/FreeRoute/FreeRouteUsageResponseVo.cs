using System;

namespace GodApi.Api.Models.Responses.FreeRoute;

/// <summary>
/// 免费路由使用记录响应模型
/// </summary>
public class FreeRouteUsageResponseVo
{
    /// <summary>
    /// 使用记录ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 请求方法
    /// </summary>
    public string RequestMethod { get; set; } = string.Empty;

    /// <summary>
    /// 请求路径
    /// </summary>
    public string RequestPath { get; set; } = string.Empty;

    /// <summary>
    /// 响应状态码
    /// </summary>
    public int ResponseStatus { get; set; }

    /// <summary>
    /// 响应时间（毫秒）
    /// </summary>
    public long ResponseTime { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// 用户ID（如果认证）
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// 访问时间
    /// </summary>
    public DateTime AccessedAt { get; set; }
}

/// <summary>
/// 免费路由使用记录分页响应模型
/// </summary>
public class FreeRouteUsagePagedResponseVo
{
    /// <summary>
    /// 使用记录列表
    /// </summary>
    public List<FreeRouteUsageResponseVo> Items { get; set; } = new();

    /// <summary>
    /// 总数量
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 页号
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// 每页大小
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 总页数
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// 是否有下一页
    /// </summary>
    public bool HasNextPage { get; set; }

    /// <summary>
    /// 是否有上一页
    /// </summary>
    public bool HasPreviousPage { get; set; }
}