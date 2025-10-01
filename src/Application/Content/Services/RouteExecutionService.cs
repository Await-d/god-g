// // ******************************************************************
// //       /\ /|       @file       RouteExecutionService.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 21:22
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-10 19:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Domain.Models.Content;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Linq;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Storage;
using GodApi.Domain.Services.Cache;
using System.IO;
using System.Text;
using System.Web;
using GodApi.Domain.Services.Security;
using GodApi.Domain.Services.Access;

namespace GodApi.Application.Content.Services;

/// <summary>
/// 路由执行服务实现
/// </summary>
public class RouteExecutionService : IRouteExecutionService
{
    // 添加静态字典用于存储策略状态
    private static readonly Dictionary<string, object> _strategyState = new();
    private readonly ICustomRouteService _customRouteService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<RouteExecutionService> _logger;
    private readonly IRouteTokenService _tokenService;
    private readonly IIpAccessControlService _ipAccessControlService;
    private readonly IAuthService _authService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="httpContextAccessor">HTTP上下文访问器</param>
    /// <param name="logger">日志服务</param>
    /// <param name="tokenService">令牌验证服务</param>
    /// <param name="ipAccessControlService">IP访问控制服务</param>
    /// <param name="authService">认证服务</param>
    public RouteExecutionService(
        ICustomRouteService customRouteService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<RouteExecutionService> logger,
        IRouteTokenService tokenService,
        IIpAccessControlService ipAccessControlService,
        IAuthService authService)
    {
        _customRouteService = customRouteService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _tokenService = tokenService;
        _ipAccessControlService = ipAccessControlService;
        _authService = authService;
    }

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
    public async Task<RouteResultDto> ExecuteRouteAsync(
        string path,
        Dictionary<string, string>? parameters = null,
        Guid? userId = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? referrer = null,
        CancellationToken cancellationToken = default)
    {
        // 1. 获取路由信息
        var route = await _customRouteService.GetRouteByPathAsync(path, cancellationToken);
        if (route == null) throw new KeyNotFoundException($"找不到路径为 '{path}' 的路由");

        // 2. 检查访问权限
        var hasAccess = await CheckRouteAccessAsync(
            route.Id,
            userId,
            ipAddress,
            null, // accessToken
            parameters?.ContainsKey("password") == true ? parameters["password"] : null,
            referrer,
            cancellationToken);

        if (!hasAccess) throw new UnauthorizedAccessException("无权访问该路由");

        // 3. 验证参数
        var (isValid, errors) = await ValidateRouteParametersAsync(route.Id, parameters, cancellationToken);
        if (!isValid) throw new ArgumentException($"参数验证失败: {string.Join(", ", errors.Values)}");

        // 4. 尝试从缓存获取结果
        var cacheResult = await GetRouteCacheAsync(route.Id, parameters, userId, cancellationToken);
        if (cacheResult != null)
        {
            cacheResult.IsFromCache = true;
            return cacheResult;
        }

        // 5. 增加访问计数
        await _customRouteService.IncrementAccessCountAsync(route.Id, cancellationToken);

        // 6. 执行路由逻辑，生成结果
        var result = await ProcessRouteAsync(route, parameters, userId, cancellationToken);

        // 7. 缓存结果（如果需要）
        if (route.CacheSeconds > 0) await SetRouteCacheAsync(result, route.CacheSeconds, cancellationToken);

        return result;
    }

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
    public async Task<bool> CheckRouteAccessAsync(
        Guid routeId,
        Guid? userId = null,
        string? ipAddress = null,
        string? accessToken = null,
        string? accessPassword = null,
        string? referrer = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 获取路由信息
            var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
            if (route == null)
            {
                _logger.LogWarning("访问检查失败：找不到路由 {RouteId}", routeId);
                return false;
            }

            // 检查路由是否激活
            if (!route.IsActive)
            {
                _logger.LogWarning("访问检查失败：路由未激活 {RouteId}", routeId);
                return false;
            }

            // 检查访问次数限制
            if (route.AccessLimit > 0 && route.AccessCount >= route.AccessLimit)
            {
                _logger.LogWarning("访问检查失败：已达到访问次数限制 {RouteId}, 当前访问次数: {AccessCount}, 限制: {AccessLimit}",
                    routeId, route.AccessCount, route.AccessLimit);
                return false;
            }

            // 根据访问控制类型进行检查
            switch (route.AccessControl)
            {
                case RouteAccessControl.Public:
                    return true;

                case RouteAccessControl.Owner:
                    // 只有创建者可以访问
                    var isOwner = userId.HasValue && userId.Value == route.UserId;
                    if (!isOwner)
                        _logger.LogWarning("访问检查失败：非所有者访问 {RouteId}, 用户: {UserId}, 所有者: {OwnerId}",
                            routeId, userId, route.UserId);
                    return isOwner;

                case RouteAccessControl.Password:
                    // 需要密码访问
                    if (string.IsNullOrEmpty(accessPassword))
                    {
                        _logger.LogWarning("访问检查失败：未提供密码 {RouteId}", routeId);
                        return false;
                    }

                    if (!route.HasAccessPassword)
                    {
                        _logger.LogWarning("访问检查失败：路由未设置密码 {RouteId}", routeId);
                        return false;
                    }

                    // 实现密码验证逻辑
                    try
                    {
                        var isPasswordValid = route.VerifyAccessPassword(accessPassword);
                        if (!isPasswordValid)
                        {
                            _logger.LogWarning("访问检查失败：密码错误 {RouteId}", routeId);
                            
                            // 记录安全事件 - 密码错误尝试
                            var securityEvent = new
                            {
                                EventType = "PasswordVerificationFailed",
                                RouteId = routeId,
                                Timestamp = DateTime.UtcNow,
                                IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
                                UserAgent = _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString()
                            };
                            _logger.LogWarning("安全事件：密码验证失败 {@SecurityEvent}", securityEvent);
                            return false;
                        }

                        _logger.LogInformation("密码验证成功 {RouteId}", routeId);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "密码验证过程中发生错误 {RouteId}", routeId);
                        return false;
                    }

                case RouteAccessControl.Token:
                    // 需要令牌访问
                    if (string.IsNullOrEmpty(accessToken))
                    {
                        _logger.LogWarning("访问检查失败：未提供令牌 {RouteId}", routeId);
                        return false;
                    }

                    // 实现令牌验证逻辑
                    try
                    {
                        var tokenValidationResult = await _tokenService.ValidateTokenAsync(accessToken, routeId, cancellationToken);
                        if (!tokenValidationResult.IsValid)
                        {
                            _logger.LogWarning("访问检查失败：令牌验证失败 {RouteId} 原因:{Reason}", 
                                routeId, tokenValidationResult.FailureReason);
                            
                            // 记录安全事件 - 令牌验证失败
                            var securityEvent = new
                            {
                                EventType = "TokenValidationFailed",
                                RouteId = routeId,
                                FailureReason = tokenValidationResult.FailureReason,
                                Timestamp = DateTime.UtcNow,
                                IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
                                UserAgent = _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString()
                            };
                            _logger.LogWarning("安全事件：令牌验证失败 {@SecurityEvent}", securityEvent);
                            return false;
                        }

                        // 验证成功，记录访问信息
                        _logger.LogInformation("令牌验证成功 {RouteId} 令牌ID:{TokenId} 用户:{UserId}", 
                            routeId, tokenValidationResult.TokenId, tokenValidationResult.UserId);

                        // 可选：将用户信息添加到当前上下文中供后续使用
                        if (tokenValidationResult.UserId.HasValue && _httpContextAccessor.HttpContext != null)
                        {
                            _httpContextAccessor.HttpContext.Items["TokenUserId"] = tokenValidationResult.UserId.Value;
                            _httpContextAccessor.HttpContext.Items["TokenId"] = tokenValidationResult.TokenId;
                            _httpContextAccessor.HttpContext.Items["TokenPermissions"] = tokenValidationResult.Permissions;
                        }

                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "令牌验证过程中发生错误 {RouteId}", routeId);
                        return false;
                    }

                case RouteAccessControl.IpWhitelist:
                    // 需要特定IP访问
                    if (string.IsNullOrEmpty(ipAddress))
                    {
                        _logger.LogWarning("访问检查失败：未提供IP地址 {RouteId}", routeId);
                        return false;
                    }

                    // 实现IP白名单验证逻辑
                    try
                    {
                        var ipValidationResult = await _ipAccessControlService.ValidateRouteIpAsync(ipAddress, routeId, cancellationToken);
                        if (!ipValidationResult.IsAllowed)
                        {
                            _logger.LogWarning("访问检查失败：IP地址不在白名单中 {RouteId} IP:{IpAddress} 原因:{Reason}", 
                                routeId, ipAddress, ipValidationResult.FailureReason);
                            
                            // 记录安全事件 - IP访问被拒绝
                            var securityEvent = new
                            {
                                EventType = "IpAccessDenied",
                                RouteId = routeId,
                                IpAddress = ipAddress,
                                NormalizedIp = ipValidationResult.NormalizedIp,
                                FailureReason = ipValidationResult.FailureReason,
                                Timestamp = DateTime.UtcNow,
                                UserAgent = _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString(),
                                Referrer = referrer
                            };
                            _logger.LogWarning("安全事件：IP访问被拒绝 {@SecurityEvent}", securityEvent);
                            return false;
                        }

                        // IP验证成功
                        _logger.LogInformation("IP白名单验证成功 {RouteId} IP:{IpAddress} 匹配规则:{MatchedRule} 类型:{IpType}", 
                            routeId, ipAddress, ipValidationResult.MatchedRule, ipValidationResult.IpType);

                        // 将IP信息添加到当前上下文中供后续使用
                        if (_httpContextAccessor.HttpContext != null)
                        {
                            _httpContextAccessor.HttpContext.Items["ValidatedIp"] = ipValidationResult.NormalizedIp;
                            _httpContextAccessor.HttpContext.Items["IpType"] = ipValidationResult.IpType;
                            _httpContextAccessor.HttpContext.Items["IpWhitelistRule"] = ipValidationResult.MatchedRule;
                        }

                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "IP白名单验证过程中发生错误 {RouteId} IP:{IpAddress}", routeId, ipAddress);
                        return false;
                    }

                case RouteAccessControl.Authenticated:
                    // 已登录用户可访问
                    var isAuthenticated = userId.HasValue;
                    if (!isAuthenticated) _logger.LogWarning("访问检查失败：用户未登录 {RouteId}", routeId);
                    return isAuthenticated;

                case RouteAccessControl.Role:
                    // 特定角色可访问
                    if (!userId.HasValue)
                    {
                        _logger.LogWarning("访问检查失败：用户未登录（角色检查） {RouteId}", routeId);
                        return false;
                    }

                    // 实现角色权限验证逻辑
                    try
                    {
                        // 检查路由是否配置了所需角色
                        if (string.IsNullOrEmpty(route.RequiredRole))
                        {
                            _logger.LogWarning("访问检查失败：路由未配置所需角色 {RouteId}", routeId);
                            return false;
                        }

                        // 获取用户信息
                        var user = await _authService.GetUserByIdAsync(userId.Value, cancellationToken);
                        if (user == null)
                        {
                            _logger.LogWarning("访问检查失败：无法找到用户 {RouteId} 用户ID:{UserId}", routeId, userId.Value);
                            return false;
                        }

                        // 检查用户是否具有所需角色
                        var hasRequiredRole = _authService.HasPermission(user, route.RequiredRole);
                        if (!hasRequiredRole)
                        {
                            _logger.LogWarning("访问检查失败：用户缺少所需角色 {RouteId} 用户ID:{UserId} 所需角色:{RequiredRole}", 
                                routeId, userId.Value, route.RequiredRole);
                            
                            // 记录安全事件 - 角色权限不足
                            var securityEvent = new
                            {
                                EventType = "InsufficientRolePermission",
                                RouteId = routeId,
                                UserId = userId.Value,
                                Username = user.Username,
                                RequiredRole = route.RequiredRole,
                                UserRoles = user.Roles?.Select(r => r.Name) ?? new List<string>(),
                                Timestamp = DateTime.UtcNow,
                                IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
                                UserAgent = _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString()
                            };
                            _logger.LogWarning("安全事件：角色权限不足 {@SecurityEvent}", securityEvent);
                            return false;
                        }

                        // 角色验证成功
                        _logger.LogInformation("角色权限验证成功 {RouteId} 用户ID:{UserId} 用户名:{Username} 角色:{RequiredRole}", 
                            routeId, userId.Value, user.Username, route.RequiredRole);

                        // 将角色信息添加到当前上下文中供后续使用
                        if (_httpContextAccessor.HttpContext != null)
                        {
                            _httpContextAccessor.HttpContext.Items["AuthorizedUser"] = user;
                            _httpContextAccessor.HttpContext.Items["AuthorizedRole"] = route.RequiredRole;
                            _httpContextAccessor.HttpContext.Items["UserRoles"] = user.Roles?.Select(r => r.Name).ToList() ?? new List<string>();
                        }

                        return true;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "角色权限验证过程中发生错误 {RouteId} 用户ID:{UserId}", routeId, userId.Value);
                        return false;
                    }

                default:
                    _logger.LogWarning("访问检查失败：未知的访问控制类型 {RouteId}, {AccessControl}",
                        routeId, route.AccessControl);
                    return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查路由访问权限时发生错误: {RouteId}", routeId);
            return false;
        }
    }

    /// <summary>
    /// 验证路由参数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果（成功为true，失败为false）及错误信息</returns>
    public async Task<(bool IsValid, Dictionary<string, string> Errors)> ValidateRouteParametersAsync(
        Guid routeId,
        Dictionary<string, string>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string>();

        // 获取路由信息
        var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
        if (route == null)
        {
            errors.Add("routeId", "找不到指定的路由");
            return (false, errors);
        }

        // 如果没有参数定义，则不需要验证
        if (route.Parameters == null || route.Parameters.Count == 0) return (true, errors);

        parameters ??= new Dictionary<string, string>();

        // 验证每个必需的参数
        foreach (var paramDef in route.Parameters)
        {
            // 检查必需参数是否提供
            if (paramDef.IsRequired && (!parameters.ContainsKey(paramDef.Name) || string.IsNullOrEmpty(parameters[paramDef.Name])))
            {
                errors.Add(paramDef.Name, $"参数 '{paramDef.Name}' 是必需的");
                continue;
            }

            // 如果参数未提供但有默认值，则不需要进一步验证
            if (!parameters.ContainsKey(paramDef.Name) && !string.IsNullOrEmpty(paramDef.DefaultValue)) continue;

            // 如果参数已提供，进行类型和验证规则的检查
            if (parameters.ContainsKey(paramDef.Name))
            {
                var paramValue = parameters[paramDef.Name];

                // 根据参数类型进行验证
                if (!ValidateParameterType(paramValue, paramDef.Type))
                {
                    errors.Add(paramDef.Name, $"参数 '{paramDef.Name}' 类型不匹配，应为 {paramDef.Type}");
                    continue;
                }

                // 如果有验证规则，进行规则验证
                if (!string.IsNullOrEmpty(paramDef.ValidationRule) && !ValidateWithRule(paramValue, paramDef.ValidationRule))
                    errors.Add(paramDef.Name, $"参数 '{paramDef.Name}' 验证失败: {paramDef.ValidationRule}");
            }
        }

        return (errors.Count == 0, errors);
    }

    /// <summary>
    /// 获取路由缓存
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>缓存的路由结果，如不存在则返回null</returns>
    public async Task<RouteResultDto?> GetRouteCacheAsync(
            Guid routeId,
            Dictionary<string, string>? parameters = null,
            Guid? userId = null,
            CancellationToken cancellationToken = default)
        // TODO: 实现分布式缓存支持
        // 当前实现使用内存缓存，在多实例环境中可能导致缓存不一致
        // 考虑使用Redis或其他分布式缓存解决方案
    {
        try
        {
            // 获取缓存服务
            var cacheService = _httpContextAccessor.HttpContext?.RequestServices.GetService<ICacheService>();
            if (cacheService == null) return null;

            // 生成缓存键
            var cacheKey = GenerateCacheKey(routeId, parameters, userId);

            // 尝试从缓存获取
            var cachedData = await cacheService.GetAsync<RouteResultDto>(cacheKey, cancellationToken);
            if (cachedData != null)
            {
                cachedData.IsFromCache = true;
                return cachedData;
            }

            return null;
        }
        catch (Exception ex)
        {
            // 记录错误，但不影响主流程
            _logger?.LogError(ex, "从缓存获取路由结果时出错: {RouteId}", routeId);
            return null;
        }
    }

    /// <summary>
    /// 设置路由缓存
    /// </summary>
    /// <param name="result">路由结果</param>
    /// <param name="cacheDuration">缓存时间（秒）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    public async Task<bool> SetRouteCacheAsync(
            RouteResultDto result,
            int cacheDuration,
            CancellationToken cancellationToken = default)
        // TODO: 实现缓存优化策略
        // 1. 考虑添加缓存压缩以减少内存占用
        // 2. 实现缓存淘汰策略，防止内存溢出
        // 3. 添加缓存统计信息，用于监控和优化
    {
        if (result == null || cacheDuration <= 0) return false;

        try
        {
            // 获取缓存服务
            var cacheService = _httpContextAccessor.HttpContext?.RequestServices.GetService<ICacheService>();
            if (cacheService == null) return false;

            // 生成缓存键
            var cacheKey = GenerateCacheKey(result.RouteId, result.RequestParameters, null);

            // 设置缓存过期时间
            var expirationTime = TimeSpan.FromSeconds(cacheDuration);

            // 保存到缓存
            await cacheService.SetAsync(cacheKey, result, expirationTime, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            // 记录错误，但不影响主流程
            _logger?.LogError(ex, "设置路由结果缓存时出错: {RouteId}", result.RouteId);
            return false;
        }
    }

    /// <summary>
    /// 处理路由并生成结果
    /// </summary>
    private async Task<RouteResultDto> ProcessRouteAsync(
        CustomRouteDto route,
        Dictionary<string, string>? parameters,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        // 根据路由的不同类型和目标类型，生成不同的结果
        var result = new RouteResultDto
        {
            RouteId = route.Id,
            Path = route.Path,
            ResponseType = route.ResponseType,
            CacheSeconds = route.CacheSeconds,
            RequestParameters = parameters
        };

        try
        {
            // 处理参数中的默认值
            if (route.Parameters is { Count: > 0 } && parameters != null)
                foreach (var paramDef in route.Parameters.Where(paramDef => !parameters.ContainsKey(paramDef.Name) && !string.IsNullOrEmpty(paramDef.DefaultValue)))
                    parameters[paramDef.Name] = paramDef.DefaultValue;

            // 处理目标类型和响应类型的组合
            switch (route.TargetType)
            {
                case CustomRouteTargetType.ExternalUrl:
                    // 外部URL类型，通常用于重定向或文件处理
                    if (route.CategoryId.HasValue)
                    {
                        // 如果有分类ID，假设这是文件处理
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken,
                            route.TargetType);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { files = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML文件链接列表
                                var fileHtml = new StringBuilder();
                                fileHtml.AppendLine("<div class=\"file-list\">");
                                fileHtml.AppendLine("<ul>");
                                foreach (var path in filePaths)
                                {
                                    var fileName = Path.GetFileName(path);
                                    fileHtml.AppendLine($"<li><a href=\"{path}\" target=\"_blank\">{fileName}</a></li>");
                                }

                                fileHtml.AppendLine("</ul>");
                                fileHtml.AppendLine("</div>");
                                result.Content = fileHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.FileStream:
                            default:
                                // 默认文件处理
                                result.ContentType = "application/octet-stream";
                                break;
                        }
                    }
                    else if (!string.IsNullOrEmpty(route.TargetUrl))
                    {
                        // 如果有目标URL，则进行重定向处理
                        result.RedirectUrl = route.TargetUrl;
                        result.ContentType = "text/html";

                        // 如果是JSON响应，则返回URL信息而不是重定向
                        if (route.ResponseType == CustomRouteResponseType.Json)
                        {
                            result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { url = route.TargetUrl });
                            result.ContentType = "application/json";
                        }
                    }
                    // 添加API调用功能，原来是CustomRouteTargetType.Api的功能
                    else if (!string.IsNullOrEmpty(route.ResponseTemplate))
                    {
                        // API调用类型，通常返回JSON
                        var processedTemplate = ProcessTemplate(route.ResponseTemplate, parameters);

                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                try
                                {
                                    // 验证是否是有效的JSON
                                    var jsonObj = System.Text.Json.JsonDocument.Parse(processedTemplate);
                                    result.JsonData = processedTemplate;
                                }
                                catch
                                {
                                    // 如果不是有效的JSON，则将内容包装为JSON
                                    result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { content = processedTemplate });
                                }

                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Text:
                                // 处理文本类型响应，如果内容为空则提供提示
                                result.Content = string.IsNullOrEmpty(processedTemplate) ? "暂无可用内容" : processedTemplate;
                                result.ContentType = "text/plain; charset=utf-8";
                                break;

                            default:
                                result.Content = processedTemplate;
                                result.ContentType = DetermineContentType(route.ResponseType);
                                break;
                        }
                    }

                    break;

                case CustomRouteTargetType.Text:
                    // 文本内容类型，根据响应类型设置内容
                    if (route.CategoryId.HasValue)
                    {
                        // 从分类中获取文本文件
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken,
                            route.TargetType);

                        result.FilePaths = filePaths;

                        // 读取文本文件内容
                        var textContents = new List<string>();
                        foreach (var filePath in filePaths)
                            try
                            {
                                // 这里需要一个文件存储服务来读取文件内容
                                var fileStorageService = _httpContextAccessor.HttpContext?.RequestServices.GetService<IFileStorageService>();
                                if (fileStorageService == null) throw new InvalidOperationException("无法获取文件存储服务");

                                // 读取文件内容
                                var fileContent = await fileStorageService.ReadTextFileAsync(filePath, cancellationToken);
                                if (!string.IsNullOrEmpty(fileContent))
                                {
                                    // 按行分割文本内容
                                    var lines = fileContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                                    if (lines.Length > 0)
                                    {
                                        // 使用通用的选择策略选择行
                                        var selectedLine = SelectContent(lines, route.ResponseStrategy, parameters, filePath);
                                        textContents.Add(selectedLine);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                textContents.Add($"处理文件 {Path.GetFileName(filePath)} 时出错: {ex.Message}");
                            }

                        // 根据响应类型处理文本内容
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { texts = textContents });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML文本显示
                                var textHtml = new StringBuilder();
                                textHtml.AppendLine("<div class=\"text-content\">");
                                foreach (var text in textContents) textHtml.AppendLine($"<p>{HttpUtility.HtmlEncode(text)}</p>");
                                textHtml.AppendLine("</div>");
                                result.Content = textHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Text:
                            default:
                                // 默认文本处理，合并所有文本内容
                                if (textContents.Count > 0)
                                    result.Content = string.Join(Environment.NewLine, textContents);
                                else
                                    result.Content = "暂无可用内容";
                                result.ContentType = "text/plain; charset=utf-8";
                                break;
                        }
                    }
                    else if (!string.IsNullOrEmpty(route.ResponseTemplate))
                    {
                        var processedTemplate = ProcessTemplate(route.ResponseTemplate, parameters);

                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                try
                                {
                                    // 验证是否是有效的JSON
                                    var jsonObj = System.Text.Json.JsonDocument.Parse(processedTemplate);
                                    result.JsonData = processedTemplate;
                                }
                                catch
                                {
                                    // 如果不是有效的JSON，则将内容包装为JSON
                                    result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { content = processedTemplate });
                                }

                                result.ContentType = "application/json";
                                break;

                            default:
                                result.Content = processedTemplate;
                                result.ContentType = DetermineContentType(route.ResponseType);
                                break;
                        }
                    }

                    break;

                case CustomRouteTargetType.Image:
                    // 图片类型
                    if (route.CategoryId.HasValue)
                    {
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken,
                            route.TargetType);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { images = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML图片展示
                                var imageHtml = new StringBuilder();
                                imageHtml.AppendLine("<div class=\"image-gallery\">");
                                foreach (var path in filePaths) imageHtml.AppendLine($"<img src=\"{path}\" alt=\"图片\" class=\"gallery-image\" />");
                                imageHtml.AppendLine("</div>");
                                result.Content = imageHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Image:
                            default:
                                // 默认图片处理
                                result.ContentType = "image/*";
                                break;
                        }
                    }

                    break;

                case CustomRouteTargetType.Video:
                    // 视频类型
                    if (route.CategoryId.HasValue)
                    {
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken,
                            route.TargetType);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { videos = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML视频播放器
                                var videoHtml = new StringBuilder();
                                videoHtml.AppendLine("<div class=\"video-gallery\">");
                                foreach (var path in filePaths)
                                {
                                    videoHtml.AppendLine("<div class=\"video-container\">");
                                    videoHtml.AppendLine($"<video controls src=\"{path}\"></video>");
                                    videoHtml.AppendLine("</div>");
                                }

                                videoHtml.AppendLine("</div>");
                                result.Content = videoHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Video:
                            default:
                                // 默认视频处理
                                result.ContentType = "video/*";
                                break;
                        }
                    }

                    break;

                case CustomRouteTargetType.Music:
                    // 音频类型
                    if (route.CategoryId.HasValue)
                    {
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken,
                            route.TargetType);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { audios = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML音频播放器
                                var audioHtml = new StringBuilder();
                                audioHtml.AppendLine("<div class=\"audio-gallery\">");
                                foreach (var path in filePaths)
                                {
                                    audioHtml.AppendLine("<div class=\"audio-container\">");
                                    audioHtml.AppendLine($"<audio controls src=\"{path}\"></audio>");
                                    audioHtml.AppendLine("</div>");
                                }

                                audioHtml.AppendLine("</div>");
                                result.Content = audioHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Audio:
                            default:
                                // 默认音频处理
                                result.ContentType = "audio/*";
                                break;
                        }
                    }

                    break;

                default:
                    // 未知类型，返回简单文本
                    result.Content = "未支持的路由类型";
                    result.ContentType = "text/plain";
                    break;
            }
        }
        catch (Exception ex)
        {
            // 处理异常，生成错误响应
            switch (route.ResponseType)
            {
                case CustomRouteResponseType.Json:
                    result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { error = ex.Message });
                    break;

                default:
                    result.Content = $"处理路由时发生错误: {ex.Message}";
                    break;
            }
        }
        finally
        {
            // 计算执行时间
            var endTime = DateTime.UtcNow;
            result.ExecutionTimeMs = (int)(endTime - startTime).TotalMilliseconds;
        }

        return result;
    }

    /// <summary>
    /// 根据响应类型确定内容类型
    /// </summary>
    private string DetermineContentType(CustomRouteResponseType responseType)
    {
        return responseType switch
        {
            CustomRouteResponseType.Text       => "text/plain; charset=utf-8",
            CustomRouteResponseType.Html       => "text/html; charset=utf-8",
            CustomRouteResponseType.Json       => "application/json; charset=utf-8",
            CustomRouteResponseType.Xml        => "application/xml; charset=utf-8",
            CustomRouteResponseType.Image      => "image/*",
            CustomRouteResponseType.FileStream => "application/octet-stream",
            CustomRouteResponseType.Video      => "video/*",
            CustomRouteResponseType.Audio      => "audio/*",
            _                                  => "text/plain; charset=utf-8"
        };
    }

    /// <summary>
    /// 处理模板
    /// </summary>
    private string ProcessTemplate(string? template, Dictionary<string, string>? parameters)
    {
        if (string.IsNullOrEmpty(template)) return string.Empty;

        // 简单的模板处理逻辑，实际应用中可能需要更复杂的模板引擎
        var result = template;

        if (parameters != null)
            foreach (var param in parameters)
                result = result.Replace($"{{{param.Key}}}", param.Value);

        return result;
    }

    /// <summary>
    /// 从媒体分类中获取文件
    /// </summary>
    private async Task<List<string>> GetMediaFilesFromCategoryAsync(
        Guid categoryId,
        CustomRouteFilterDto? filter,
        CustomRouteResponseStrategyDto? strategy,
        Dictionary<string, string>? parameters,
        CancellationToken cancellationToken,
        CustomRouteTargetType? targetType = null)
    {
        // 如果用户没有设置策略，默认使用随机策略
        if (strategy == null)
            strategy = new CustomRouteResponseStrategyDto
            {
                SelectionStrategy = ResponseSelectionStrategy.Random,
                EnsureDistinct = true,
                UseWeightedRandom = false
            };
        else if (strategy.SelectionStrategy == 0) // 0代表未设置或默认值
            strategy.SelectionStrategy = ResponseSelectionStrategy.Random;

        // 注入必要的服务
        var mediaFileRepository = _httpContextAccessor.HttpContext?.RequestServices.GetService<IMediaFileRepository>();
        if (mediaFileRepository == null) throw new InvalidOperationException("无法获取媒体文件仓储服务");

        var fileStorageService = _httpContextAccessor.HttpContext?.RequestServices.GetService<IFileStorageService>();
        if (fileStorageService == null) throw new InvalidOperationException("无法获取文件存储服务");

        // 获取分类下的媒体文件
        var mediaFiles = await mediaFileRepository.GetByCategoryIdAsync(categoryId);
        if (mediaFiles == null || !mediaFiles.Any()) return new List<string>();

        // 过滤文件
        var filteredFiles = mediaFiles.AsEnumerable();

        // 根据目标类型进行筛选
        if (targetType.HasValue)
            switch (targetType.Value)
            {
                case CustomRouteTargetType.Image:
                    // 筛选图片文件
                    filteredFiles = filteredFiles.Where(f =>
                        f.FileType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ||
                        new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg" }
                            .Any(ext => f.FileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)));
                    break;

                case CustomRouteTargetType.Music:
                    // 筛选音乐文件
                    filteredFiles = filteredFiles.Where(f =>
                        f.FileType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase) ||
                        new[] { ".mp3", ".wav", ".ogg", ".flac", ".aac", ".m4a" }
                            .Any(ext => f.FileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)));
                    break;

                case CustomRouteTargetType.Video:
                    // 筛选视频文件
                    filteredFiles = filteredFiles.Where(f =>
                        f.FileType.StartsWith("video/", StringComparison.OrdinalIgnoreCase) ||
                        new[] { ".mp4", ".webm", ".mov", ".avi", ".mkv", ".flv" }
                            .Any(ext => f.FileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)));
                    break;

                case CustomRouteTargetType.Text:
                    // 筛选文本文件
                    filteredFiles = filteredFiles.Where(f =>
                        f.FileType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) ||
                        new[] { ".txt", ".md", ".csv", ".json", ".xml", ".html", ".htm", ".log" }
                            .Any(ext => f.FileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)));
                    break;
            }

        // 应用过滤器
        if (filter != null)
        {
            // 文件类型过滤
            if (!string.IsNullOrEmpty(filter.FileTypeFilter))
            {
                var fileTypes = filter.FileTypeFilter.Split(',').Select(t => t.Trim()).ToList();
                filteredFiles = filteredFiles.Where(f => fileTypes.Contains(f.FileType));
            }

            // 文件名过滤
            if (!string.IsNullOrEmpty(filter.FileNameFilter))
            {
                var fileNamePatterns = filter.FileNameFilter.Split(',').Select(p => p.Trim()).ToList();
                filteredFiles = filteredFiles.Where(f =>
                    fileNamePatterns.Any(pattern =>
                        f.FileName.Contains(pattern.Replace("*", ""), StringComparison.OrdinalIgnoreCase)));
            }

            // 大小过滤
            if (filter.MinSize.HasValue) filteredFiles = filteredFiles.Where(f => f.SizeInMB >= filter.MinSize.Value);

            if (filter.MaxSize.HasValue) filteredFiles = filteredFiles.Where(f => f.SizeInMB <= filter.MaxSize.Value);

            // 创建时间过滤
            if (filter.MinCreatedAt.HasValue) filteredFiles = filteredFiles.Where(f => f.CreatedAt >= filter.MinCreatedAt.Value);

            if (filter.MaxCreatedAt.HasValue) filteredFiles = filteredFiles.Where(f => f.CreatedAt <= filter.MaxCreatedAt.Value);

            // 排序
            if (!string.IsNullOrEmpty(filter.OrderBy))
                switch (filter.OrderBy.ToLower())
                {
                    case "name":
                        filteredFiles = filter.IsAscending
                            ? filteredFiles.OrderBy(f => f.FileName)
                            : filteredFiles.OrderByDescending(f => f.FileName);
                        break;
                    case "size":
                        filteredFiles = filter.IsAscending
                            ? filteredFiles.OrderBy(f => f.SizeInMB)
                            : filteredFiles.OrderByDescending(f => f.SizeInMB);
                        break;
                    case "createdat":
                    case "created":
                        filteredFiles = filter.IsAscending
                            ? filteredFiles.OrderBy(f => f.CreatedAt)
                            : filteredFiles.OrderByDescending(f => f.CreatedAt);
                        break;
                    default:
                        filteredFiles = filteredFiles.OrderByDescending(f => f.CreatedAt);
                        break;
                }
            else
                // 默认按创建时间降序
                filteredFiles = filteredFiles.OrderByDescending(f => f.CreatedAt);

            // 限制结果数量
            if (filter.MaxResults.HasValue && filter.MaxResults > 0) filteredFiles = filteredFiles.Take(filter.MaxResults.Value);
        }
        else
        {
            // 默认排序
            filteredFiles = filteredFiles.OrderByDescending(f => f.CreatedAt);
        }

        // 应用响应策略
        if (strategy != null && strategy.SelectionStrategy != ResponseSelectionStrategy.All)
        {
            var files = filteredFiles.ToList();

            switch (strategy.SelectionStrategy)
            {
                case ResponseSelectionStrategy.Random:
                    if (files.Count > 0)
                    {
                        var random = new Random();
                        var randomIndex = random.Next(files.Count);
                        files = new List<Domain.Models.Access.MediaFile> { files[randomIndex] };
                    }

                    break;
                case ResponseSelectionStrategy.Sequential:
                    if (files.Count > 0) files = new List<Domain.Models.Access.MediaFile> { files.First() };
                    break;
                case ResponseSelectionStrategy.RoundRobin:
                    if (files.Count > 0) files = new List<Domain.Models.Access.MediaFile> { files.Last() };
                    break;
                // 其他策略如需实现可以继续添加
            }

            filteredFiles = files.AsEnumerable();
        }

        // 获取文件URL
        var result = new List<string>();
        foreach (var file in filteredFiles)
        {
            var url = await fileStorageService.GetFileUrlAsync(file.FilePath);
            if (!string.IsNullOrEmpty(url)) result.Add(url);
        }

        return result;
    }

    /// <summary>
    /// 验证参数类型
    /// </summary>
    private bool ValidateParameterType(string value, RouteParameterType type)
    {
        try
        {
            // 由于RouteParameterType只有Path和Query，此处需要基于不同类型的参数进行处理
            // 这里我们简化实现，实际应根据参数具体使用方式进行类型转换和验证
            return type switch
            {
                RouteParameterType.Path  => true, // 路径参数可以是任何类型
                RouteParameterType.Query => true, // 查询参数可以是任何类型
                _                        => true
            };
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 使用规则验证参数
    /// </summary>
    private bool ValidateWithRule(string value, string rule)
        // TODO: 增强验证规则系统
        // 1. 支持更多验证类型（如JSON Schema、自定义验证器）
        // 2. 添加复合规则支持（多个规则组合）
        // 3. 考虑将验证规则迁移到单独的验证服务中
    {
        if (string.IsNullOrEmpty(rule)) return true;

        // 支持几种验证规则格式

        // 1. 正则表达式验证: regex:表达式
        if (rule.StartsWith("regex:", StringComparison.OrdinalIgnoreCase))
        {
            var pattern = rule.Substring(6).Trim();
            try
            {
                return System.Text.RegularExpressions.Regex.IsMatch(value, pattern);
            }
            catch
            {
                return false;
            }
        }

        // 2. 数值范围验证: range:最小值-最大值
        if (rule.StartsWith("range:", StringComparison.OrdinalIgnoreCase))
        {
            var range = rule.Substring(6).Trim();
            var parts = range.Split('-');
            if (parts.Length == 2)
                if (decimal.TryParse(value, out var numValue) &&
                    decimal.TryParse(parts[0], out var min) &&
                    decimal.TryParse(parts[1], out var max))
                    return numValue >= min && numValue <= max;

            return false;
        }

        // 3. 长度验证: length:最小长度-最大长度
        if (rule.StartsWith("length:", StringComparison.OrdinalIgnoreCase))
        {
            var range = rule.Substring(7).Trim();
            var parts = range.Split('-');
            if (parts.Length == 2)
                if (int.TryParse(parts[0], out var min) &&
                    int.TryParse(parts[1], out var max))
                    return value.Length >= min && value.Length <= max;

            return false;
        }

        // 4. 枚举值验证: enum:值1,值2,值3
        if (rule.StartsWith("enum:", StringComparison.OrdinalIgnoreCase))
        {
            var values = rule.Substring(5).Split(',')
                .Select(v => v.Trim())
                .ToList();
            return values.Contains(value, StringComparer.OrdinalIgnoreCase);
        }

        // 5. 布尔值验证: bool
        if (rule.Equals("bool", StringComparison.OrdinalIgnoreCase))
            return bool.TryParse(value, out _) ||
                   value.Equals("0") ||
                   value.Equals("1") ||
                   value.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("no", StringComparison.OrdinalIgnoreCase);

        // 6. 日期验证: date
        if (rule.Equals("date", StringComparison.OrdinalIgnoreCase)) return DateTime.TryParse(value, out _);

        // 7. 电子邮件验证: email
        if (rule.Equals("email", StringComparison.OrdinalIgnoreCase))
        {
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            try
            {
                return System.Text.RegularExpressions.Regex.IsMatch(value, pattern);
            }
            catch
            {
                return false;
            }
        }

        // 8. URL验证: url
        if (rule.Equals("url", StringComparison.OrdinalIgnoreCase))
            return Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

        // 未知的验证规则，返回失败
        return false;
    }

    /// <summary>
    /// 生成缓存键
    /// </summary>
    private string GenerateCacheKey(Guid routeId, Dictionary<string, string>? parameters, Guid? userId)
    {
        // 基础缓存键
        var keyBuilder = new StringBuilder($"route:{routeId}");

        // 添加用户ID（如果有）
        if (userId.HasValue) keyBuilder.Append($":user:{userId.Value}");

        // 添加参数（如果有）
        if (parameters != null && parameters.Count > 0)
        {
            // 对参数进行排序以确保相同参数集合生成相同的键
            var orderedParams = parameters
                .OrderBy(p => p.Key)
                .Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value ?? string.Empty)}");

            keyBuilder.Append($":params:{string.Join("&", orderedParams)}");
        }

        return keyBuilder.ToString();
    }

    /// <summary>
    /// 根据选择策略选择内容
    /// </summary>
    /// <typeparam name="T">内容类型</typeparam>
    /// <param name="contents">内容集合</param>
    /// <param name="strategy">响应策略</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="sourceId">源标识（如文件路径）</param>
    /// <returns>选中的内容</returns>
    private T SelectContent<T>(T[] contents, CustomRouteResponseStrategyDto? strategy, Dictionary<string, string>? parameters, string? sourceId = null)
    {
        if (contents == null || contents.Length == 0) throw new ArgumentException("内容集合不能为空");

        if (contents.Length == 1) return contents[0];

        // 如果没有设置策略，默认使用随机选择
        if (strategy == null)
        {
            var random = new Random();
            return contents[random.Next(contents.Length)];
        }

        // 如果策略的SelectionStrategy为0或者未设置，默认使用随机
        if (strategy.SelectionStrategy == 0) strategy.SelectionStrategy = ResponseSelectionStrategy.Random;

        // 静态实例，用于存储和跟踪一些策略的状态
        // 在实际应用中，应该使用一个更持久的存储方式，如数据库或分布式缓存
        var stateKey = $"{sourceId}_{strategy.SelectionStrategy}";

        switch (strategy.SelectionStrategy)
        {
            case ResponseSelectionStrategy.Random:
                // 随机选择
                var random = new Random();

                // 如果设置了使用加权随机
                if (strategy.UseWeightedRandom && !string.IsNullOrEmpty(strategy.WeightField) && contents is object[] objContents)
                {
                    // 这里仅提供一个简单的示例，实际实现应该根据内容类型获取权重
                    // 假设我们有一个简单的权重系统，每个内容根据索引分配权重
                    var weights = Enumerable.Range(0, contents.Length).Select(i => 1).ToArray();

                    // 计算权重总和
                    var totalWeight = weights.Sum();
                    var randomWeight = random.Next(totalWeight);

                    // 根据权重选择内容
                    var currentWeight = 0;
                    for (var i = 0; i < weights.Length; i++)
                    {
                        currentWeight += weights[i];
                        if (randomWeight < currentWeight) return contents[i];
                    }
                }

                return contents[random.Next(contents.Length)];

            case ResponseSelectionStrategy.Sequential:
                // 顺序选择
                if (!_strategyState.TryGetValue(stateKey, out var value))
                {
                    value = 0;
                    _strategyState[stateKey] = value;
                }

                var index = (int)value;
                _strategyState[stateKey] = (index + 1) % contents.Length;

                return contents[index];

            case ResponseSelectionStrategy.LeastRecentlyUsed:
                // 最近最少使用（简化实现）
                // 在实际应用中，应该记录每个内容的使用次数和时间
                if (!_strategyState.TryGetValue(stateKey, out value))
                {
                    value = new Dictionary<int, DateTime>();
                    _strategyState[stateKey] = value;
                }

                var usageLog = (Dictionary<int, DateTime>)value;

                // 找到最久未使用的内容索引
                var lruIndex = 0;
                DateTime? oldestTime = null;

                for (var i = 0; i < contents.Length; i++)
                {
                    if (!usageLog.TryGetValue(i, out var usageTime))
                    {
                        // 如果某个内容从未使用过，立即返回
                        usageLog[i] = DateTime.UtcNow;
                        return contents[i];
                    }

                    if (oldestTime == null || usageTime < oldestTime)
                    {
                        oldestTime = usageTime;
                        lruIndex = i;
                    }
                }

                // 更新使用时间
                usageLog[lruIndex] = DateTime.UtcNow;
                return contents[lruIndex];

            case ResponseSelectionStrategy.RoundRobin:
                // 轮询
                // 实现类似于顺序，但在分布式环境中应该使用更复杂的机制
                if (!_strategyState.TryGetValue(stateKey, out value))
                {
                    value = 0;
                    _strategyState[stateKey] = value;
                }

                index = (int)value;
                _strategyState[stateKey] = (index + 1) % contents.Length;

                return contents[index];

            case ResponseSelectionStrategy.TimeBased:
                // 基于时间
                var now = DateTime.Now;

                // 根据小时选择内容
                if (parameters != null && parameters.TryGetValue("timeUnit", out var timeUnit))
                    switch (timeUnit.ToLower())
                    {
                        case "hour":
                            return contents[now.Hour % contents.Length];
                        case "day":
                            return contents[now.Day % contents.Length];
                        case "weekday":
                            return contents[(int)now.DayOfWeek % contents.Length];
                        case "month":
                            return contents[now.Month % contents.Length];
                        default:
                            // 默认按小时
                            return contents[now.Hour % contents.Length];
                    }

                // 默认按小时
                return contents[now.Hour % contents.Length];

            case ResponseSelectionStrategy.All:
                // 返回所有内容 - 这通常应该在调用方处理
                // 由于方法签名限制，我们这里只能返回第一个
                return contents[0];

            case ResponseSelectionStrategy.TagMatching:
                // 基于标签匹配
                // 这需要内容有标签属性，简化实现
                if (parameters != null && parameters.TryGetValue("tag", out var tag) && !string.IsNullOrEmpty(tag))
                    // 实际实现应该检查内容的标签属性
                    // 这里简单返回第一个内容
                    return contents[0];

                // 如果没有标签参数，返回随机内容
                return contents[new Random().Next(contents.Length)];

            case ResponseSelectionStrategy.CustomRule:
                // 基于自定义规则
                // 这需要额外的规则引擎支持，简化实现
                return contents[0];

            default:
                // 默认返回第一个内容
                return contents[0];
        }
    }
}