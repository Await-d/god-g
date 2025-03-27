using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Services;
using GodApi.Domain.Services.Access;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers;

/// <summary>
/// VIP管理控制器
/// </summary>
[ApiController]
[Route("api/vip")]
[Authorize]
public class VipController : ControllerBase
{
    private readonly IVipService _vipService;
    private readonly ILogger<VipController> _logger;
    
    /// <summary>
    /// 初始化VIP控制器
    /// </summary>
    /// <param name="vipService">VIP服务</param>
    /// <param name="logger">日志器</param>
    public VipController(IVipService vipService, ILogger<VipController> logger)
    {
        _vipService = vipService ?? throw new ArgumentNullException(nameof(vipService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    /// <summary>
    /// 获取当前用户的VIP订阅信息
    /// </summary>
    /// <returns>VIP订阅信息</returns>
    [HttpGet("subscription")]
    public async Task<ActionResult<VipSubscription>> GetCurrentUserSubscription()
    {
        var userId = GetCurrentUserId();
        var subscription = await _vipService.GetUserSubscriptionAsync(userId);
        
        if (subscription == null)
        {
            return NotFound(new { message = "您当前没有有效的VIP订阅" });
        }
        
        return Ok(subscription);
    }
    
    /// <summary>
    /// 创建VIP订阅
    /// </summary>
    /// <param name="request">订阅请求</param>
    /// <returns>创建的订阅</returns>
    [HttpPost("subscription")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VipSubscription>> CreateSubscription([FromBody] CreateSubscriptionRequest request)
    {
        try
        {
            var subscription = await _vipService.CreateSubscriptionAsync(
                request.UserId, 
                request.PlanType, 
                request.Months, 
                request.AutoRenew);
            
            return CreatedAtAction(nameof(GetSubscription), new { id = subscription.Id }, subscription);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// 获取指定的VIP订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <returns>VIP订阅</returns>
    [HttpGet("subscription/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VipSubscription>> GetSubscription(Guid id)
    {
        var subscription = await _vipService.GetByIdAsync(id);
        
        if (subscription == null)
        {
            return NotFound(new { message = $"找不到ID为 {id} 的VIP订阅" });
        }
        
        return Ok(subscription);
    }
    
    /// <summary>
    /// 延长VIP订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <param name="request">延长请求</param>
    /// <returns>更新后的订阅</returns>
    [HttpPut("subscription/{id}/extend")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VipSubscription>> ExtendSubscription(Guid id, [FromBody] ExtendSubscriptionRequest request)
    {
        try
        {
            var subscription = await _vipService.ExtendSubscriptionAsync(id, request.Months);
            return Ok(subscription);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// 更改订阅计划
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <param name="request">计划变更请求</param>
    /// <returns>更新后的订阅</returns>
    [HttpPut("subscription/{id}/plan")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VipSubscription>> ChangePlan(Guid id, [FromBody] ChangePlanRequest request)
    {
        try
        {
            var subscription = await _vipService.ChangePlanAsync(id, request.NewPlanType);
            return Ok(subscription);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <param name="request">取消请求</param>
    /// <returns>操作结果</returns>
    [HttpDelete("subscription/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CancelSubscription(Guid id, [FromBody] CancelSubscriptionRequest request)
    {
        try
        {
            await _vipService.CancelSubscriptionAsync(id, request.Reason);
            return Ok(new { message = "订阅已成功取消" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// 设置自动续费状态
    /// </summary>
    /// <param name="id">订阅ID</param>
    /// <param name="request">自动续费请求</param>
    /// <returns>更新后的订阅</returns>
    [HttpPut("subscription/{id}/autorenew")]
    public async Task<ActionResult<VipSubscription>> SetAutoRenew(Guid id, [FromBody] SetAutoRenewRequest request)
    {
        try
        {
            // 验证当前用户是否有权操作此订阅
            var subscription = await _vipService.GetByIdAsync(id);
            if (subscription == null)
            {
                return NotFound(new { message = $"找不到ID为 {id} 的VIP订阅" });
            }
            
            var currentUserId = GetCurrentUserId();
            if (subscription.UserId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }
            
            var updated = await _vipService.SetAutoRenewAsync(id, request.AutoRenew);
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// 检查当前用户是否为VIP
    /// </summary>
    /// <returns>VIP状态</returns>
    [HttpGet("status")]
    public async Task<ActionResult<VipStatusResponse>> CheckVipStatus()
    {
        var userId = GetCurrentUserId();
        var isVip = await _vipService.IsUserVipAsync(userId);
        
        var subscription = isVip ? await _vipService.GetUserSubscriptionAsync(userId) : null;
        
        return Ok(new VipStatusResponse
        {
            IsVip = isVip,
            PlanType = subscription?.PlanType,
            ExpirationDate = subscription?.EndDate,
            CustomRouteLimit = subscription != null ? subscription.CustomRouteLimit : 0,
            MediaStorageLimit = subscription != null ? subscription.MediaStorageLimit : 0
        });
    }
    
    /// <summary>
    /// 获取用户的配额信息
    /// </summary>
    /// <returns>用户配额信息</returns>
    [HttpGet("quota")]
    public async Task<ActionResult<UserQuotaResponse>> GetUserQuota()
    {
        var userId = GetCurrentUserId();
        
        var customRouteQuota = await _vipService.GetUserCustomRouteQuotaAsync(userId);
        var mediaStorageQuota = await _vipService.GetUserMediaStorageQuotaAsync(userId);
        
        return Ok(new UserQuotaResponse
        {
            CustomRouteQuota = customRouteQuota,
            MediaStorageQuota = mediaStorageQuota
        });
    }
    
    /// <summary>
    /// 获取当前用户ID
    /// </summary>
    /// <returns>用户ID</returns>
    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("userId");
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            throw new InvalidOperationException("无法确定当前用户ID");
        }
        
        return userId;
    }
}

/// <summary>
/// 创建订阅请求
/// </summary>
public class CreateSubscriptionRequest
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// 订阅计划类型
    /// </summary>
    public VipPlanType PlanType { get; set; }
    
    /// <summary>
    /// 订阅月数
    /// </summary>
    public int Months { get; set; }
    
    /// <summary>
    /// 是否自动续费
    /// </summary>
    public bool AutoRenew { get; set; }
}

/// <summary>
/// 延长订阅请求
/// </summary>
public class ExtendSubscriptionRequest
{
    /// <summary>
    /// 延长月数
    /// </summary>
    public int Months { get; set; }
}

/// <summary>
/// 更改计划请求
/// </summary>
public class ChangePlanRequest
{
    /// <summary>
    /// 新的订阅计划类型
    /// </summary>
    public VipPlanType NewPlanType { get; set; }
}

/// <summary>
/// 取消订阅请求
/// </summary>
public class CancelSubscriptionRequest
{
    /// <summary>
    /// 取消原因
    /// </summary>
    public string Reason { get; set; }
}

/// <summary>
/// 设置自动续费请求
/// </summary>
public class SetAutoRenewRequest
{
    /// <summary>
    /// 是否自动续费
    /// </summary>
    public bool AutoRenew { get; set; }
}

/// <summary>
/// VIP状态响应
/// </summary>
public class VipStatusResponse
{
    /// <summary>
    /// 是否为VIP
    /// </summary>
    public bool IsVip { get; set; }
    
    /// <summary>
    /// 订阅计划类型
    /// </summary>
    public VipPlanType? PlanType { get; set; }
    
    /// <summary>
    /// 到期日期
    /// </summary>
    public DateTime? ExpirationDate { get; set; }
    
    /// <summary>
    /// 自定义路由限制
    /// </summary>
    public int CustomRouteLimit { get; set; }
    
    /// <summary>
    /// 媒体存储限制（MB）
    /// </summary>
    public long MediaStorageLimit { get; set; }
}

/// <summary>
/// 用户配额响应
/// </summary>
public class UserQuotaResponse
{
    /// <summary>
    /// 自定义路由配额
    /// </summary>
    public int CustomRouteQuota { get; set; }
    
    /// <summary>
    /// 媒体存储配额（MB）
    /// </summary>
    public long MediaStorageQuota { get; set; }
} 