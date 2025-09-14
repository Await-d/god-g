using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Api.Models.Requests.VipConfig;
using GodApi.Api.Models.Responses.VipConfig;
using GodApi.Application.Analytics.Services;
using GodApi.Application.Responses;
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
    private readonly VipBenefitConfigurationService _configurationService;
    private readonly VipAnalyticsService _analyticsService;
    private readonly IMapper _mapper;
    private readonly ILogger<VipController> _logger;
    
    /// <summary>
    /// 初始化VIP控制器
    /// </summary>
    /// <param name="vipService">VIP服务</param>
    /// <param name="configurationService">VIP权益配置服务</param>
    /// <param name="analyticsService">VIP分析服务</param>
    /// <param name="mapper">对象映射器</param>
    /// <param name="logger">日志器</param>
    public VipController(
        IVipService vipService,
        VipBenefitConfigurationService configurationService,
        VipAnalyticsService analyticsService,
        IMapper mapper,
        ILogger<VipController> logger)
    {
        _vipService = vipService ?? throw new ArgumentNullException(nameof(vipService));
        _configurationService = configurationService ?? throw new ArgumentNullException(nameof(configurationService));
        _analyticsService = analyticsService ?? throw new ArgumentNullException(nameof(analyticsService));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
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
    /// 获取VIP权益配置列表
    /// </summary>
    [HttpGet("benefits")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<List<BenefitConfigurationResponseVo>>>> GetBenefitConfigurations()
    {
        try
        {
            var configurations = await _configurationService.GetAllBenefitConfigurationsAsync();
            var responseData = _mapper.Map<List<BenefitConfigurationResponseVo>>(configurations);
            return Ok(ApiResult<List<BenefitConfigurationResponseVo>>.CreateSuccess(responseData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益配置列表失败");
            return BadRequest(ApiResult<List<BenefitConfigurationResponseVo>>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 创建VIP权益配置
    /// </summary>
    [HttpPost("benefits")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<BenefitConfigurationResponseVo>>> CreateBenefitConfiguration([FromBody] CreateBenefitConfigurationRequestVo request)
    {
        try
        {
            var configuration = await _configurationService.CreateBenefitConfigurationAsync(
                request.PlanId,
                request.BenefitType,
                request.Name,
                request.Description,
                request.BenefitValue,
                request.Unit,
                request.Priority,
                request.ValidFrom,
                request.ValidTo,
                request.ConfigurationJson,
                request.Tags);

            var responseData = _mapper.Map<BenefitConfigurationResponseVo>(configuration);
            return CreatedAtAction(nameof(GetBenefitConfiguration), new { id = responseData.Id }, 
                ApiResult<BenefitConfigurationResponseVo>.CreateSuccess(responseData, "权益配置创建成功"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建VIP权益配置失败");
            return BadRequest(ApiResult<BenefitConfigurationResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 获取指定的VIP权益配置
    /// </summary>
    [HttpGet("benefits/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<BenefitConfigurationResponseVo>>> GetBenefitConfiguration(Guid id)
    {
        try
        {
            var configurations = await _configurationService.GetAllBenefitConfigurationsAsync();
            var configuration = configurations.FirstOrDefault(c => c.Id == id);
            
            if (configuration == null)
                return NotFound(ApiResult<BenefitConfigurationResponseVo>.CreateFail($"未找到ID为 {id} 的权益配置", 404));

            var responseData = _mapper.Map<BenefitConfigurationResponseVo>(configuration);
            return Ok(ApiResult<BenefitConfigurationResponseVo>.CreateSuccess(responseData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益配置失败，ID: {Id}", id);
            return BadRequest(ApiResult<BenefitConfigurationResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 更新VIP权益配置
    /// </summary>
    [HttpPut("benefits/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<BenefitConfigurationResponseVo>>> UpdateBenefitConfiguration(Guid id, [FromBody] UpdateBenefitConfigurationRequestVo request)
    {
        try
        {
            var configuration = await _configurationService.UpdateBenefitConfigurationAsync(
                id,
                request.Name,
                request.Description,
                request.BenefitValue,
                request.Unit,
                request.Priority,
                request.ValidFrom,
                request.ValidTo,
                request.ConfigurationJson,
                request.Tags);

            var responseData = _mapper.Map<BenefitConfigurationResponseVo>(configuration);
            return Ok(ApiResult<BenefitConfigurationResponseVo>.CreateSuccess(responseData, "权益配置更新成功"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新VIP权益配置失败，ID: {Id}", id);
            return BadRequest(ApiResult<BenefitConfigurationResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 删除VIP权益配置
    /// </summary>
    [HttpDelete("benefits/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<bool>>> DeleteBenefitConfiguration(Guid id)
    {
        try
        {
            var result = await _configurationService.DeleteBenefitConfigurationAsync(id);
            if (!result)
                return NotFound(ApiResult<bool>.CreateFail($"未找到ID为 {id} 的权益配置", 404));

            return Ok(ApiResult<bool>.CreateSuccess(true, "权益配置删除成功"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除VIP权益配置失败，ID: {Id}", id);
            return BadRequest(ApiResult<bool>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 获取VIP分析数据
    /// </summary>
    [HttpGet("analytics")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<VipAnalyticsResponseVo>>> GetVipAnalytics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        try
        {
            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;
            
            var analytics = await _analyticsService.GetVipBenefitAnalyticsAsync(start, end);
            var responseData = _mapper.Map<VipAnalyticsResponseVo>(analytics);
            
            return Ok(ApiResult<VipAnalyticsResponseVo>.CreateSuccess(responseData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP分析数据失败");
            return BadRequest(ApiResult<VipAnalyticsResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 批量创建VIP权益配置
    /// </summary>
    [HttpPost("benefits/batch")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<List<BenefitConfigurationResponseVo>>>> BatchCreateBenefitConfigurations([FromBody] BatchCreateBenefitRequestVo request)
    {
        try
        {
            var configurations = request.Configurations.Select(c => (
                c.PlanId, 
                c.BenefitType, 
                c.Name, 
                c.Description, 
                c.BenefitValue
            )).ToList();

            var results = await _configurationService.BatchCreateBenefitConfigurationsAsync(configurations);
            var responseData = _mapper.Map<List<BenefitConfigurationResponseVo>>(results);
            
            return Ok(ApiResult<List<BenefitConfigurationResponseVo>>.CreateSuccess(responseData, $"成功创建 {responseData.Count} 个权益配置"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量创建VIP权益配置失败");
            return BadRequest(ApiResult<List<BenefitConfigurationResponseVo>>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 获取VIP权益模板列表
    /// </summary>
    [HttpGet("templates")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<List<BenefitTemplateResponseVo>>>> GetBenefitTemplates()
    {
        try
        {
            var templates = await _configurationService.GetBenefitTemplatesAsync();
            var responseData = _mapper.Map<List<BenefitTemplateResponseVo>>(templates);
            
            return Ok(ApiResult<List<BenefitTemplateResponseVo>>.CreateSuccess(responseData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益模板列表失败");
            return BadRequest(ApiResult<List<BenefitTemplateResponseVo>>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 创建VIP权益模板
    /// </summary>
    [HttpPost("templates")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<BenefitTemplateResponseVo>>> CreateBenefitTemplate([FromBody] CreateBenefitTemplateRequestVo request)
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            var template = await _configurationService.CreateBenefitTemplateAsync(
                request.Name,
                request.Description,
                request.Category,
                request.ConfigurationJson,
                currentUserId);

            var responseData = _mapper.Map<BenefitTemplateResponseVo>(template);
            return CreatedAtAction(nameof(GetBenefitTemplate), new { id = template.Id }, 
                ApiResult<BenefitTemplateResponseVo>.CreateSuccess(responseData, "权益模板创建成功"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建VIP权益模板失败");
            return BadRequest(ApiResult<BenefitTemplateResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 获取指定的VIP权益模板
    /// </summary>
    [HttpGet("templates/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<BenefitTemplateResponseVo>>> GetBenefitTemplate(Guid id)
    {
        try
        {
            var templates = await _configurationService.GetBenefitTemplatesAsync();
            var template = templates.FirstOrDefault(t => t.Id == id);
            
            if (template == null)
                return NotFound(ApiResult<BenefitTemplateResponseVo>.CreateFail($"未找到ID为 {id} 的权益模板", 404));

            var responseData = _mapper.Map<BenefitTemplateResponseVo>(template);
            return Ok(ApiResult<BenefitTemplateResponseVo>.CreateSuccess(responseData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益模板失败，ID: {Id}", id);
            return BadRequest(ApiResult<BenefitTemplateResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 从模板创建VIP权益配置
    /// </summary>
    [HttpPost("benefits/from-template")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<List<BenefitConfigurationResponseVo>>>> CreateFromTemplate([FromBody] CreateFromTemplateRequestVo request)
    {
        try
        {
            var configurations = await _configurationService.CreateFromTemplateAsync(request.TemplateId, request.PlanId);
            var responseData = _mapper.Map<List<BenefitConfigurationResponseVo>>(configurations);

            return Ok(ApiResult<List<BenefitConfigurationResponseVo>>.CreateSuccess(responseData, "从模板创建权益配置成功"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "从模板创建VIP权益配置失败");
            return BadRequest(ApiResult<List<BenefitConfigurationResponseVo>>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 创建VIP权益配置（使用新的请求模型）
    /// </summary>
    [HttpPost("benefit-config")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<VipBenefitConfigResponseVo>>> CreateVipBenefitConfig([FromBody] VipBenefitConfigRequestVo request)
    {
        try
        {
            // 验证请求
            var validationResult = request.Validate();
            if (validationResult != null)
            {
                return BadRequest(ApiResult<VipBenefitConfigResponseVo>.CreateFail(validationResult.ErrorMessage));
            }

            var configuration = await _configurationService.CreateBenefitConfigurationAsync(
                request.PlanId,
                request.BenefitType,
                request.Name,
                request.Description,
                request.BenefitValue,
                request.Unit,
                request.Priority,
                request.ValidFrom,
                request.ValidTo,
                request.ConfigurationJson,
                request.Tags);

            var responseData = _mapper.Map<VipBenefitConfigResponseVo>(configuration);

            // 设置额外的响应属性
            responseData.IsValidNow = configuration.IsValidAt();
            responseData.BenefitTypeName = request.BenefitType.ToString();
            responseData.StatusDescription = GetStatusDescription(configuration);
            responseData.RemainingValidDays = GetRemainingValidDays(configuration.ValidTo);

            return CreatedAtAction(nameof(GetVipBenefitConfig), new { id = responseData.Id },
                ApiResult<VipBenefitConfigResponseVo>.CreateSuccess(responseData, "VIP权益配置创建成功"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建VIP权益配置失败");
            return BadRequest(ApiResult<VipBenefitConfigResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 获取VIP权益配置详情（使用新的响应模型）
    /// </summary>
    [HttpGet("benefit-config/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<VipBenefitConfigResponseVo>>> GetVipBenefitConfig(Guid id)
    {
        try
        {
            var configurations = await _configurationService.GetAllBenefitConfigurationsAsync();
            var configuration = configurations.FirstOrDefault(c => c.Id == id);

            if (configuration == null)
                return NotFound(ApiResult<VipBenefitConfigResponseVo>.CreateFail($"未找到ID为 {id} 的VIP权益配置", 404));

            var responseData = _mapper.Map<VipBenefitConfigResponseVo>(configuration);

            // 设置额外的响应属性
            responseData.IsValidNow = configuration.IsValidAt();
            responseData.BenefitTypeName = configuration.BenefitType.ToString();
            responseData.StatusDescription = GetStatusDescription(configuration);
            responseData.RemainingValidDays = GetRemainingValidDays(configuration.ValidTo);

            return Ok(ApiResult<VipBenefitConfigResponseVo>.CreateSuccess(responseData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益配置失败，ID: {Id}", id);
            return BadRequest(ApiResult<VipBenefitConfigResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 更新VIP权益配置（使用新的请求模型）
    /// </summary>
    [HttpPut("benefit-config/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<VipBenefitConfigResponseVo>>> UpdateVipBenefitConfig(Guid id, [FromBody] VipBenefitConfigRequestVo request)
    {
        try
        {
            // 验证请求
            var validationResult = request.Validate();
            if (validationResult != null)
            {
                return BadRequest(ApiResult<VipBenefitConfigResponseVo>.CreateFail(validationResult.ErrorMessage));
            }

            var configuration = await _configurationService.UpdateBenefitConfigurationAsync(
                id,
                request.Name,
                request.Description,
                request.BenefitValue,
                request.Unit,
                request.Priority,
                request.ValidFrom,
                request.ValidTo,
                request.ConfigurationJson,
                request.Tags);

            var responseData = _mapper.Map<VipBenefitConfigResponseVo>(configuration);

            // 设置额外的响应属性
            responseData.IsValidNow = configuration.IsValidAt();
            responseData.BenefitTypeName = configuration.BenefitType.ToString();
            responseData.StatusDescription = GetStatusDescription(configuration);
            responseData.RemainingValidDays = GetRemainingValidDays(configuration.ValidTo);

            return Ok(ApiResult<VipBenefitConfigResponseVo>.CreateSuccess(responseData, "VIP权益配置更新成功"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新VIP权益配置失败，ID: {Id}", id);
            return BadRequest(ApiResult<VipBenefitConfigResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 获取VIP权益配置列表（带分页和统计）
    /// </summary>
    [HttpGet("benefit-configs")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<VipBenefitConfigListResponseVo>>> GetVipBenefitConfigs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isActive = null,
        [FromQuery] VipBenefitType? benefitType = null,
        [FromQuery] Guid? planId = null)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var allConfigurations = await _configurationService.GetAllBenefitConfigurationsAsync();

            // 应用筛选
            var filteredConfigurations = allConfigurations.AsQueryable();

            if (isActive.HasValue)
                filteredConfigurations = filteredConfigurations.Where(c => c.IsActive == isActive.Value);

            if (benefitType.HasValue)
                filteredConfigurations = filteredConfigurations.Where(c => c.BenefitType == benefitType.Value);

            if (planId.HasValue)
                filteredConfigurations = filteredConfigurations.Where(c => c.PlanId == planId.Value);

            var filteredList = filteredConfigurations.ToList();
            var totalCount = filteredList.Count;
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            // 分页
            var pagedConfigurations = filteredList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var responseData = new VipBenefitConfigListResponseVo
            {
                TotalCount = totalCount,
                Configurations = pagedConfigurations.Select(c => {
                    var vo = _mapper.Map<VipBenefitConfigResponseVo>(c);
                    vo.IsValidNow = c.IsValidAt();
                    vo.BenefitTypeName = c.BenefitType.ToString();
                    vo.StatusDescription = GetStatusDescription(c);
                    vo.RemainingValidDays = GetRemainingValidDays(c.ValidTo);
                    return vo;
                }).ToList(),
                Pagination = new PaginationInfo
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    HasNextPage = page < totalPages,
                    HasPreviousPage = page > 1
                },
                Statistics = GetVipBenefitConfigStatistics(allConfigurations)
            };

            return Ok(ApiResult<VipBenefitConfigListResponseVo>.CreateSuccess(responseData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益配置列表失败");
            return BadRequest(ApiResult<VipBenefitConfigListResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 批量创建VIP权益配置
    /// </summary>
    [HttpPost("benefit-configs/batch")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<BatchVipBenefitConfigResponseVo>>> BatchCreateVipBenefitConfigs([FromBody] BatchVipBenefitConfigRequestVo request)
    {
        try
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // 验证请求
            var validationResult = request.Validate();
            if (validationResult != null)
            {
                return BadRequest(ApiResult<BatchVipBenefitConfigResponseVo>.CreateFail(validationResult.ErrorMessage));
            }

            var response = new BatchVipBenefitConfigResponseVo();

            for (int i = 0; i < request.Configurations.Count; i++)
            {
                var config = request.Configurations[i];
                try
                {
                    var configuration = await _configurationService.CreateBenefitConfigurationAsync(
                        config.PlanId,
                        config.BenefitType,
                        config.Name,
                        config.Description,
                        config.BenefitValue,
                        config.Unit,
                        config.Priority,
                        config.ValidFrom,
                        config.ValidTo,
                        config.ConfigurationJson,
                        config.Tags);

                    var responseVo = _mapper.Map<VipBenefitConfigResponseVo>(configuration);
                    responseVo.IsValidNow = configuration.IsValidAt();
                    responseVo.BenefitTypeName = configuration.BenefitType.ToString();
                    responseVo.StatusDescription = GetStatusDescription(configuration);
                    responseVo.RemainingValidDays = GetRemainingValidDays(configuration.ValidTo);

                    response.SuccessfulConfigurations.Add(responseVo);
                    response.SuccessCount++;
                }
                catch (Exception ex)
                {
                    response.Errors.Add(new BatchOperationError
                    {
                        Index = i,
                        BenefitName = config.Name,
                        ErrorMessage = ex.Message,
                        ErrorType = ex.GetType().Name
                    });
                    response.FailedCount++;
                }
            }

            stopwatch.Stop();
            response.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;
            response.Summary = $"成功: {response.SuccessCount}, 失败: {response.FailedCount}, 跳过: {response.SkippedCount}";

            return Ok(ApiResult<BatchVipBenefitConfigResponseVo>.CreateSuccess(response, "批量创建VIP权益配置完成"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量创建VIP权益配置失败");
            return BadRequest(ApiResult<BatchVipBenefitConfigResponseVo>.CreateFail(ex.Message));
        }
    }

    /// <summary>
    /// 启用/禁用VIP权益配置
    /// </summary>
    [HttpPatch("benefit-config/{id}/toggle-status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<VipBenefitConfigResponseVo>>> ToggleVipBenefitConfigStatus(Guid id, [FromBody] bool isActive)
    {
        try
        {
            // 获取现有配置
            var configurations = await _configurationService.GetAllBenefitConfigurationsAsync();
            var configuration = configurations.FirstOrDefault(c => c.Id == id);

            if (configuration == null)
                return NotFound(ApiResult<VipBenefitConfigResponseVo>.CreateFail($"未找到ID为 {id} 的VIP权益配置", 404));

            // 更新状态（这里假设服务有相应的方法，如果没有需要添加）
            if (isActive)
                configuration.Enable();
            else
                configuration.Disable();

            var responseData = _mapper.Map<VipBenefitConfigResponseVo>(configuration);
            responseData.IsValidNow = configuration.IsValidAt();
            responseData.BenefitTypeName = configuration.BenefitType.ToString();
            responseData.StatusDescription = GetStatusDescription(configuration);
            responseData.RemainingValidDays = GetRemainingValidDays(configuration.ValidTo);

            var statusText = isActive ? "启用" : "禁用";
            return Ok(ApiResult<VipBenefitConfigResponseVo>.CreateSuccess(responseData, $"VIP权益配置已{statusText}"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "切换VIP权益配置状态失败，ID: {Id}", id);
            return BadRequest(ApiResult<VipBenefitConfigResponseVo>.CreateFail(ex.Message));
        }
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

    /// <summary>
    /// 获取权益配置状态描述
    /// </summary>
    /// <param name="configuration">权益配置</param>
    /// <returns>状态描述</returns>
    private string GetStatusDescription(VipBenefit configuration)
    {
        if (!configuration.IsActive)
            return "已禁用";

        if (!configuration.IsValidAt())
        {
            if (configuration.ValidFrom.HasValue && DateTime.UtcNow < configuration.ValidFrom.Value)
                return "未生效";
            if (configuration.ValidTo.HasValue && DateTime.UtcNow > configuration.ValidTo.Value)
                return "已过期";
        }

        return "正常";
    }

    /// <summary>
    /// 获取剩余有效天数
    /// </summary>
    /// <param name="validTo">有效期结束时间</param>
    /// <returns>剩余天数</returns>
    private int? GetRemainingValidDays(DateTime? validTo)
    {
        if (!validTo.HasValue)
            return null;

        var remaining = validTo.Value.Date.Subtract(DateTime.UtcNow.Date).Days;
        return remaining >= 0 ? remaining : 0;
    }

    /// <summary>
    /// 获取VIP权益配置统计信息
    /// </summary>
    /// <param name="configurations">配置列表</param>
    /// <returns>统计信息</returns>
    private VipBenefitConfigStatistics GetVipBenefitConfigStatistics(IEnumerable<VipBenefit> configurations)
    {
        var configList = configurations.ToList();
        var now = DateTime.UtcNow;

        return new VipBenefitConfigStatistics
        {
            TotalConfigurations = configList.Count,
            ActiveConfigurations = configList.Count(c => c.IsActive),
            InactiveConfigurations = configList.Count(c => !c.IsActive),
            TemplateConfigurations = configList.Count(c => c.IsTemplate),
            ConfigurationsByType = configList.GroupBy(c => c.BenefitType.ToString())
                                           .ToDictionary(g => g.Key, g => g.Count()),
            ConfigurationsByPlan = configList.GroupBy(c => c.PlanId)
                                           .ToDictionary(g => g.Key, g => g.Count()),
            ExpiringConfigurations = configList.Count(c =>
                c.ValidTo.HasValue &&
                c.ValidTo.Value.Date.Subtract(now.Date).Days <= 7 &&
                c.ValidTo.Value >= now),
            ExpiredConfigurations = configList.Count(c =>
                c.ValidTo.HasValue && c.ValidTo.Value < now)
        };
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