using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Services.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers;

/// <summary>
/// 频率限制管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class RateLimitController : ControllerBase
{
    private readonly IRateLimitService _rateLimitService;
    private readonly ILogger<RateLimitController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="rateLimitService">频率限制服务</param>
    /// <param name="logger">日志记录器</param>
    public RateLimitController(
        IRateLimitService rateLimitService,
        ILogger<RateLimitController> logger)
    {
        _rateLimitService = rateLimitService ?? throw new ArgumentNullException(nameof(rateLimitService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 获取所有频率限制规则
    /// </summary>
    /// <param name="includeDisabled">是否包含已禁用的规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>频率限制规则列表</returns>
    [HttpGet("rules")]
    public async Task<ActionResult<ApiResult<List<RateLimitRule>>>> GetAllRulesAsync(
        [FromQuery] bool includeDisabled = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var rules = await _rateLimitService.GetAllRulesAsync(includeDisabled, cancellationToken);
            return ApiResult<List<RateLimitRule>>.CreateSuccess(rules);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all rate limit rules");
            return ApiResult<List<RateLimitRule>>.CreateFail("获取频率限制规则失败");
        }
    }

    /// <summary>
    /// 根据ID获取频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>频率限制规则</returns>
    [HttpGet("rules/{ruleId:guid}")]
    public async Task<ActionResult<ApiResult<RateLimitRule>>> GetRuleAsync(
        [FromRoute] Guid ruleId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var rule = await _rateLimitService.GetRuleAsync(ruleId, cancellationToken);
            if (rule == null)
            {
                return ApiResult<RateLimitRule>.CreateFail("频率限制规则不存在");
            }

            return ApiResult<RateLimitRule>.CreateSuccess(rule);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting rate limit rule {RuleId}", ruleId);
            return ApiResult<RateLimitRule>.CreateFail("获取频率限制规则失败");
        }
    }

    /// <summary>
    /// 创建频率限制规则
    /// </summary>
    /// <param name="request">创建请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的频率限制规则</returns>
    [HttpPost("rules")]
    public async Task<ActionResult<ApiResult<RateLimitRule>>> CreateRuleAsync(
        [FromBody] CreateRateLimitRuleRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var rule = await _rateLimitService.CreateRuleAsync(
                request.Name,
                request.PathPattern,
                request.TimeWindow,
                request.TimeWindowUnit,
                request.MaxRequests,
                request.PolicyType,
                request.Priority,
                request.ApiTokenId,
                request.IpAddress,
                request.HttpMethod,
                request.Description,
                cancellationToken);

            _logger.LogInformation("Created rate limit rule: {RuleName} by user {UserId}", 
                rule.Name, User.Identity?.Name);

            return ApiResult<RateLimitRule>.CreateSuccess(rule);
        }
        catch (ArgumentException ex)
        {
            return ApiResult<RateLimitRule>.CreateFail(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating rate limit rule");
            return ApiResult<RateLimitRule>.CreateFail("创建频率限制规则失败");
        }
    }

    /// <summary>
    /// 更新频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="request">更新请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的频率限制规则</returns>
    [HttpPut("rules/{ruleId:guid}")]
    public async Task<ActionResult<ApiResult<RateLimitRule>>> UpdateRuleAsync(
        [FromRoute] Guid ruleId,
        [FromBody] UpdateRateLimitRuleRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var rule = await _rateLimitService.UpdateRuleAsync(
                ruleId,
                request.Name,
                request.PathPattern,
                request.TimeWindow,
                request.TimeWindowUnit,
                request.MaxRequests,
                request.PolicyType,
                request.Priority,
                request.ApiTokenId,
                request.IpAddress,
                request.HttpMethod,
                request.Description,
                cancellationToken);

            _logger.LogInformation("Updated rate limit rule: {RuleId} by user {UserId}", 
                ruleId, User.Identity?.Name);

            return ApiResult<RateLimitRule>.CreateSuccess(rule);
        }
        catch (ArgumentException ex)
        {
            return ApiResult<RateLimitRule>.CreateFail(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating rate limit rule {RuleId}", ruleId);
            return ApiResult<RateLimitRule>.CreateFail("更新频率限制规则失败");
        }
    }

    /// <summary>
    /// 删除频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    [HttpDelete("rules/{ruleId:guid}")]
    public async Task<ActionResult<ApiResult<bool>>> DeleteRuleAsync(
        [FromRoute] Guid ruleId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var success = await _rateLimitService.DeleteRuleAsync(ruleId, cancellationToken);
            
            _logger.LogInformation("Deleted rate limit rule: {RuleId} by user {UserId}", 
                ruleId, User.Identity?.Name);

            return ApiResult<bool>.CreateSuccess(success);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting rate limit rule {RuleId}", ruleId);
            return ApiResult<bool>.CreateFail("删除频率限制规则失败");
        }
    }

    /// <summary>
    /// 启用频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    [HttpPost("rules/{ruleId:guid}/enable")]
    public async Task<ActionResult<ApiResult<bool>>> EnableRuleAsync(
        [FromRoute] Guid ruleId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var success = await _rateLimitService.EnableRuleAsync(ruleId, cancellationToken);
            
            _logger.LogInformation("Enabled rate limit rule: {RuleId} by user {UserId}", 
                ruleId, User.Identity?.Name);

            return ApiResult<bool>.CreateSuccess(success);
        }
        catch (ArgumentException ex)
        {
            return ApiResult<bool>.CreateFail(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enabling rate limit rule {RuleId}", ruleId);
            return ApiResult<bool>.CreateFail("启用频率限制规则失败");
        }
    }

    /// <summary>
    /// 禁用频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    [HttpPost("rules/{ruleId:guid}/disable")]
    public async Task<ActionResult<ApiResult<bool>>> DisableRuleAsync(
        [FromRoute] Guid ruleId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var success = await _rateLimitService.DisableRuleAsync(ruleId, cancellationToken);
            
            _logger.LogInformation("Disabled rate limit rule: {RuleId} by user {UserId}", 
                ruleId, User.Identity?.Name);

            return ApiResult<bool>.CreateSuccess(success);
        }
        catch (ArgumentException ex)
        {
            return ApiResult<bool>.CreateFail(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disabling rate limit rule {RuleId}", ruleId);
            return ApiResult<bool>.CreateFail("禁用频率限制规则失败");
        }
    }

    /// <summary>
    /// 获取客户端请求计数信息
    /// </summary>
    /// <param name="request">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户端请求计数信息</returns>
    [HttpPost("client-count")]
    public async Task<ActionResult<ApiResult<ClientRequestCountResponse>>> GetClientRequestCountAsync(
        [FromBody] ClientRequestCountRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var (currentCount, limitCount, resetTime) = await _rateLimitService.GetClientRequestCountAsync(
                request.Path,
                request.Method,
                request.IpAddress,
                request.ApiTokenId,
                cancellationToken);

            var response = new ClientRequestCountResponse
            {
                CurrentCount = currentCount,
                LimitCount = limitCount,
                ResetTime = resetTime,
                IpAddress = request.IpAddress,
                Path = request.Path,
                Method = request.Method
            };

            return ApiResult<ClientRequestCountResponse>.CreateSuccess(response);
        }
        catch (ArgumentException ex)
        {
            return ApiResult<ClientRequestCountResponse>.CreateFail(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting client request count");
            return ApiResult<ClientRequestCountResponse>.CreateFail("获取客户端请求计数失败");
        }
    }

    /// <summary>
    /// 重置客户端计数器
    /// </summary>
    /// <param name="request">重置请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    [HttpPost("reset-counters")]
    public async Task<ActionResult<ApiResult<bool>>> ResetClientCountersAsync(
        [FromBody] ResetClientCountersRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var success = await _rateLimitService.ResetClientCountersAsync(
                request.IpAddress,
                request.ApiTokenId,
                cancellationToken);

            _logger.LogInformation("Reset rate limit counters for IP: {IpAddress}, TokenId: {TokenId} by user {UserId}", 
                request.IpAddress, request.ApiTokenId, User.Identity?.Name);

            return ApiResult<bool>.CreateSuccess(success);
        }
        catch (ArgumentException ex)
        {
            return ApiResult<bool>.CreateFail(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting client counters");
            return ApiResult<bool>.CreateFail("重置客户端计数器失败");
        }
    }

    /// <summary>
    /// 获取频率限制违规记录
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="ipAddress">IP地址筛选</param>
    /// <param name="apiTokenId">API令牌ID筛选</param>
    /// <param name="pathPattern">路径模式筛选</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>违规记录列表</returns>
    [HttpGet("violations")]
    public async Task<ActionResult<ApiResult<List<RateLimitViolation>>>> GetViolationsAsync(
        [FromQuery] DateTime startTime,
        [FromQuery] DateTime endTime,
        [FromQuery] string? ipAddress = null,
        [FromQuery] Guid? apiTokenId = null,
        [FromQuery] string? pathPattern = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var violations = await _rateLimitService.GetViolationsAsync(
                startTime, endTime, ipAddress, apiTokenId, pathPattern, cancellationToken);

            return ApiResult<List<RateLimitViolation>>.CreateSuccess(violations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting rate limit violations");
            return ApiResult<List<RateLimitViolation>>.CreateFail("获取频率限制违规记录失败");
        }
    }

    /// <summary>
    /// 测试请求是否会被频率限制
    /// </summary>
    /// <param name="request">测试请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>测试结果</returns>
    [HttpPost("test")]
    public async Task<ActionResult<ApiResult<RateLimitTestResponse>>> TestRateLimitAsync(
        [FromBody] RateLimitTestRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var shouldLimit = await _rateLimitService.ShouldRateLimitRequestAsync(
                request.Path,
                request.Method,
                request.IpAddress,
                request.ApiTokenId,
                request.UserAgent,
                cancellationToken);

            var applicableRules = await _rateLimitService.GetApplicableRulesAsync(
                request.Path,
                request.Method,
                request.IpAddress,
                request.ApiTokenId,
                cancellationToken);

            var response = new RateLimitTestResponse
            {
                ShouldLimit = shouldLimit,
                ApplicableRulesCount = applicableRules.Count,
                ApplicableRules = applicableRules,
                TestRequest = request
            };

            return ApiResult<RateLimitTestResponse>.CreateSuccess(response);
        }
        catch (ArgumentException ex)
        {
            return ApiResult<RateLimitTestResponse>.CreateFail(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing rate limit");
            return ApiResult<RateLimitTestResponse>.CreateFail("测试频率限制失败");
        }
    }
}

#region 请求和响应模型

/// <summary>
/// 创建频率限制规则请求
/// </summary>
public class CreateRateLimitRuleRequest
{
    /// <summary>
    /// 规则名称
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 路径模式
    /// </summary>
    [Required]
    public string PathPattern { get; set; } = string.Empty;

    /// <summary>
    /// 时间窗口值
    /// </summary>
    [Range(1, int.MaxValue)]
    public int TimeWindow { get; set; }

    /// <summary>
    /// 时间窗口单位
    /// </summary>
    public TimeWindowUnit TimeWindowUnit { get; set; }

    /// <summary>
    /// 最大请求数量
    /// </summary>
    [Range(1, int.MaxValue)]
    public int MaxRequests { get; set; }

    /// <summary>
    /// 限制策略类型
    /// </summary>
    public RateLimitPolicyType PolicyType { get; set; } = RateLimitPolicyType.FixedWindow;

    /// <summary>
    /// 优先级
    /// </summary>
    public int Priority { get; set; } = 100;

    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string? HttpMethod { get; set; }

    /// <summary>
    /// 规则描述
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// 更新频率限制规则请求
/// </summary>
public class UpdateRateLimitRuleRequest : CreateRateLimitRuleRequest
{
}

/// <summary>
/// 客户端请求计数请求
/// </summary>
public class ClientRequestCountRequest
{
    /// <summary>
    /// 请求路径
    /// </summary>
    [Required]
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法
    /// </summary>
    [Required]
    public string Method { get; set; } = string.Empty;

    /// <summary>
    /// IP地址
    /// </summary>
    [Required]
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; set; }
}

/// <summary>
/// 客户端请求计数响应
/// </summary>
public class ClientRequestCountResponse
{
    /// <summary>
    /// 当前计数
    /// </summary>
    public int CurrentCount { get; set; }

    /// <summary>
    /// 限制计数
    /// </summary>
    public int LimitCount { get; set; }

    /// <summary>
    /// 重置时间
    /// </summary>
    public TimeSpan ResetTime { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 请求路径
    /// </summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法
    /// </summary>
    public string Method { get; set; } = string.Empty;
}

/// <summary>
/// 重置客户端计数器请求
/// </summary>
public class ResetClientCountersRequest
{
    /// <summary>
    /// IP地址
    /// </summary>
    [Required]
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; set; }
}

/// <summary>
/// 频率限制测试请求
/// </summary>
public class RateLimitTestRequest
{
    /// <summary>
    /// 请求路径
    /// </summary>
    [Required]
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// HTTP方法
    /// </summary>
    [Required]
    public string Method { get; set; } = string.Empty;

    /// <summary>
    /// IP地址
    /// </summary>
    [Required]
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// API令牌ID
    /// </summary>
    public Guid? ApiTokenId { get; set; }

    /// <summary>
    /// 用户代理
    /// </summary>
    public string? UserAgent { get; set; }
}

/// <summary>
/// 频率限制测试响应
/// </summary>
public class RateLimitTestResponse
{
    /// <summary>
    /// 是否应该限制
    /// </summary>
    public bool ShouldLimit { get; set; }

    /// <summary>
    /// 适用规则数量
    /// </summary>
    public int ApplicableRulesCount { get; set; }

    /// <summary>
    /// 适用规则列表
    /// </summary>
    public List<RateLimitRule> ApplicableRules { get; set; } = new();

    /// <summary>
    /// 测试请求
    /// </summary>
    public RateLimitTestRequest TestRequest { get; set; } = new();
}

#endregion