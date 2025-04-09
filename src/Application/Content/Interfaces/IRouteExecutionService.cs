using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Content.DTOs;

namespace GodApi.Application.Content.Interfaces;

/// <summary>
/// 路由执行服务接口
/// </summary>
public interface IRouteExecutionService
{
    /// <summary>
    /// 执行路由
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="referrer">来源页面</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由执行结果</returns>
    Task<RouteResultDto> ExecuteRouteAsync(
        string path,
        Dictionary<string, string>? parameters = null,
        Guid? userId = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? referrer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查路由访问权限
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="accessToken">访问令牌（可选）</param>
    /// <param name="accessPassword">访问密码（可选）</param>
    /// <param name="referrer">来源页面</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有权限访问</returns>
    Task<bool> CheckRouteAccessAsync(
        Guid routeId,
        Guid? userId = null,
        string? ipAddress = null,
        string? accessToken = null,
        string? accessPassword = null,
        string? referrer = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证路由参数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果（成功为true，失败为false）及错误信息</returns>
    Task<(bool IsValid, Dictionary<string, string> Errors)> ValidateRouteParametersAsync(
        Guid routeId,
        Dictionary<string, string>? parameters = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由缓存
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>缓存的路由结果，如不存在则返回null</returns>
    Task<RouteResultDto?> GetRouteCacheAsync(
        Guid routeId,
        Dictionary<string, string>? parameters = null,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 设置路由缓存
    /// </summary>
    /// <param name="result">路由结果</param>
    /// <param name="cacheDuration">缓存时间（秒）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> SetRouteCacheAsync(
        RouteResultDto result,
        int cacheDuration,
        CancellationToken cancellationToken = default);
}