using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Logging;
using GodApi.Application.Responses;
using GodApi.Application.Security.DTOs;
using GodApi.Application.Security.Interfaces;
using GodApi.Domain.Models.Security;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Services.Security;
using GodApi.Domain.Services.Analytics;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data;

namespace GodApi.Application.Security.Services;

/// <summary>
/// 安全应用服务实现 - 统一管理系统安全功能
/// </summary>
public class SecurityApplicationService : ISecurityApplicationService
{
    private readonly IIpAccessControlService _ipAccessControlService;
    private readonly IRateLimitService _rateLimitService;
    private readonly IRepository<IpAccessControl> _ipAccessControlRepository;
    private readonly IRepository<IpCidrRange> _ipCidrRangeRepository;
    private readonly IRepository<RateLimitRule> _rateLimitRuleRepository;
    private readonly IRepository<RateLimitViolation> _rateLimitViolationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<SecurityApplicationService> _logger;

    /// <summary>
    /// 初始化安全应用服务
    /// </summary>
    public SecurityApplicationService(
        IIpAccessControlService ipAccessControlService,
        IRateLimitService rateLimitService,
        IRepository<IpAccessControl> ipAccessControlRepository,
        IRepository<IpCidrRange> ipCidrRangeRepository,
        IRepository<RateLimitRule> rateLimitRuleRepository,
        IRepository<RateLimitViolation> rateLimitViolationRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<SecurityApplicationService> logger)
    {
        _ipAccessControlService = ipAccessControlService;
        _rateLimitService = rateLimitService;
        _ipAccessControlRepository = ipAccessControlRepository;
        _ipCidrRangeRepository = ipCidrRangeRepository;
        _rateLimitRuleRepository = rateLimitRuleRepository;
        _rateLimitViolationRepository = rateLimitViolationRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    #region IP访问控制管理

    /// <inheritdoc/>
    public async Task<IpAccessControlDto> CreateIpAccessControlAsync(
        CreateIpAccessControlDto dto, 
        Guid? createdById = null, 
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating IP access control for {IpAddress} with control type {ControlType}", 
            dto.IpAddress, dto.ControlType);

        try
        {
            var controlType = (IpAccessControlType)dto.ControlType;
            var ipAccessControl = controlType == IpAccessControlType.Whitelist
                ? await _ipAccessControlService.AddToWhitelistAsync(dto.IpAddress, dto.Description, dto.ExpiresAt, createdById, cancellationToken)
                : await _ipAccessControlService.AddToBlacklistAsync(dto.IpAddress, dto.Description, dto.ExpiresAt, createdById, cancellationToken);

            if (!dto.IsEnabled)
            {
                ipAccessControl = await _ipAccessControlService.DisableIpAccessControlAsync(ipAccessControl.Id, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<IpAccessControlDto>(ipAccessControl);
            _logger.LogInformation("Successfully created IP access control {Id} for {IpAddress}", result.Id, dto.IpAddress);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create IP access control for {IpAddress}", dto.IpAddress);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<IpAccessControlDto> UpdateIpAccessControlAsync(
        Guid id, 
        UpdateIpAccessControlDto dto, 
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating IP access control {Id}", id);

        try
        {
            var existingControl = await _ipAccessControlService.GetIpAccessControlAsync(id, cancellationToken);
            if (existingControl == null)
            {
                throw new InvalidOperationException($"IP access control with ID {id} not found.");
            }

            // 映射更新字段
            _mapper.Map(dto, existingControl);

            var updatedControl = await _ipAccessControlService.UpdateIpAccessControlAsync(
                id, existingControl.Description, existingControl.ExpiresAt, cancellationToken);

            // 处理启用/禁用状态
            if (dto.IsEnabled.HasValue)
            {
                updatedControl = dto.IsEnabled.Value
                    ? await _ipAccessControlService.EnableIpAccessControlAsync(id, cancellationToken)
                    : await _ipAccessControlService.DisableIpAccessControlAsync(id, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<IpAccessControlDto>(updatedControl);
            _logger.LogInformation("Successfully updated IP access control {Id}", id);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update IP access control {Id}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteIpAccessControlAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting IP access control {Id}", id);

        try
        {
            var result = await _ipAccessControlService.DeleteIpAccessControlAsync(id, cancellationToken);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Successfully deleted IP access control {Id}", id);
            }
            else
            {
                _logger.LogWarning("IP access control {Id} not found for deletion", id);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete IP access control {Id}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<IpAccessControlDto> GetIpAccessControlAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var control = await _ipAccessControlService.GetIpAccessControlAsync(id, cancellationToken);
        return control != null ? _mapper.Map<IpAccessControlDto>(control) : null;
    }

    /// <inheritdoc/>
    public async Task<PagedResult<IpAccessControlDto>> GetIpAccessControlsAsync(
        int? controlType = null, 
        bool? isEnabled = null, 
        int pageIndex = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        var query = await _ipAccessControlRepository.GetQueryableAsync();

        if (controlType.HasValue)
        {
            query = query.Where(x => (int)x.ControlType == controlType.Value);
        }

        if (isEnabled.HasValue)
        {
            query = query.Where(x => x.IsEnabled == isEnabled.Value);
        }

        var totalCount = query.Count();
        var items = query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<IpAccessControlDto>>(items);

        return new PagedResult<IpAccessControlDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    /// <inheritdoc/>
    public async Task<IpAccessCheckResultDto> CheckIpAccessAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        try
        {
            var isWhitelisted = await _ipAccessControlService.IsIpWhitelistedAsync(ipAddress, cancellationToken);
            var isBlacklisted = await _ipAccessControlService.IsIpBlacklistedAsync(ipAddress, cancellationToken);

            var result = new IpAccessCheckResultDto
            {
                IsAllowed = !isBlacklisted && (isWhitelisted || !isBlacklisted),
                CheckedAt = DateTime.UtcNow
            };

            if (isBlacklisted)
            {
                var blacklistRule = await _ipAccessControlService.GetByIpAddressAsync(ipAddress, IpAccessControlType.Blacklist, cancellationToken);
                result.MatchedRule = _mapper.Map<IpAccessControlDto>(blacklistRule);
                result.DenialReason = "IP地址在黑名单中";
            }
            else if (isWhitelisted)
            {
                var whitelistRule = await _ipAccessControlService.GetByIpAddressAsync(ipAddress, IpAccessControlType.Whitelist, cancellationToken);
                result.MatchedRule = _mapper.Map<IpAccessControlDto>(whitelistRule);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check IP access for {IpAddress}", ipAddress);
            throw;
        }
    }

    #endregion

    #region CIDR范围管理

    /// <inheritdoc/>
    public async Task<IpCidrRangeDto> CreateIpCidrRangeAsync(CreateIpCidrRangeDto dto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating IP CIDR range {CidrNotation} for access control {IpAccessControlId}", 
            dto.CidrNotation, dto.IpAccessControlId);

        try
        {
            var accessControl = await _ipAccessControlService.GetIpAccessControlAsync(dto.IpAccessControlId, cancellationToken);
            if (accessControl == null)
            {
                throw new InvalidOperationException($"IP access control with ID {dto.IpAccessControlId} not found.");
            }

            var controlType = accessControl.ControlType;
            var cidrRange = controlType == IpAccessControlType.Whitelist
                ? await _ipAccessControlService.AddCidrToWhitelistAsync(dto.CidrNotation, dto.Description, null, null, cancellationToken)
                : await _ipAccessControlService.AddCidrToBlacklistAsync(dto.CidrNotation, dto.Description, null, null, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<IpCidrRangeDto>(cidrRange);
            _logger.LogInformation("Successfully created IP CIDR range {Id}", result.Id);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create IP CIDR range {CidrNotation}", dto.CidrNotation);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<IpCidrRangeDto> UpdateIpCidrRangeAsync(Guid id, UpdateIpCidrRangeDto dto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating IP CIDR range {Id}", id);

        try
        {
            var existingRange = await _ipAccessControlService.GetIpCidrRangeAsync(id, cancellationToken);
            if (existingRange == null)
            {
                throw new InvalidOperationException($"IP CIDR range with ID {id} not found.");
            }

            var updatedRange = await _ipAccessControlService.UpdateIpCidrRangeAsync(
                id, dto.Description, null, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<IpCidrRangeDto>(updatedRange);
            _logger.LogInformation("Successfully updated IP CIDR range {Id}", id);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update IP CIDR range {Id}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteIpCidrRangeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting IP CIDR range {Id}", id);

        try
        {
            var result = await _ipAccessControlService.DeleteIpCidrRangeAsync(id, cancellationToken);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Successfully deleted IP CIDR range {Id}", id);
            }
            else
            {
                _logger.LogWarning("IP CIDR range {Id} not found for deletion", id);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete IP CIDR range {Id}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<List<IpCidrRangeDto>> GetIpCidrRangesByAccessControlAsync(Guid ipAccessControlId, CancellationToken cancellationToken = default)
    {
        var query = await _ipCidrRangeRepository.GetQueryableAsync();
        var ranges = query.Where(x => x.IpAccessControlId == ipAccessControlId).ToList();
        return _mapper.Map<List<IpCidrRangeDto>>(ranges);
    }

    #endregion

    #region 频率限制规则管理

    /// <inheritdoc/>
    public async Task<RateLimitRuleDto> CreateRateLimitRuleAsync(CreateRateLimitRuleDto dto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating rate limit rule {Name} for pattern {PathPattern}", dto.Name, dto.PathPattern);

        try
        {
            var rule = await _rateLimitService.CreateRuleAsync(
                dto.Name,
                dto.PathPattern,
                dto.TimeWindow,
                (TimeWindowUnit)dto.TimeWindowUnit,
                dto.MaxRequests,
                (RateLimitPolicyType)dto.PolicyType,
                dto.Priority,
                dto.ApiTokenId,
                dto.IpAddress,
                dto.HttpMethod,
                dto.Description,
                cancellationToken);

            if (!dto.IsEnabled)
            {
                await _rateLimitService.DisableRuleAsync(rule.Id, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<RateLimitRuleDto>(rule);
            _logger.LogInformation("Successfully created rate limit rule {Id}", result.Id);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create rate limit rule {Name}", dto.Name);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<RateLimitRuleDto> UpdateRateLimitRuleAsync(Guid id, UpdateRateLimitRuleDto dto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating rate limit rule {Id}", id);

        try
        {
            var existingRule = await _rateLimitService.GetRuleAsync(id, cancellationToken);
            if (existingRule == null)
            {
                throw new InvalidOperationException($"Rate limit rule with ID {id} not found.");
            }

            // 映射更新字段，保留原有值如果DTO中没有提供
            var updatedRule = await _rateLimitService.UpdateRuleAsync(
                id,
                dto.Name ?? existingRule.Name,
                dto.PathPattern ?? existingRule.PathPattern,
                dto.TimeWindow ?? existingRule.TimeWindow,
                dto.TimeWindowUnit.HasValue ? (TimeWindowUnit)dto.TimeWindowUnit.Value : existingRule.TimeWindowUnit,
                dto.MaxRequests ?? existingRule.MaxRequests,
                dto.PolicyType.HasValue ? (RateLimitPolicyType)dto.PolicyType.Value : existingRule.PolicyType,
                dto.Priority ?? existingRule.Priority,
                dto.ApiTokenId ?? existingRule.ApiTokenId,
                dto.IpAddress ?? existingRule.IpAddress,
                dto.HttpMethod ?? existingRule.HttpMethod,
                dto.Description ?? existingRule.Description,
                cancellationToken);

            // 处理启用/禁用状态
            if (dto.IsEnabled.HasValue && dto.IsEnabled.Value != existingRule.IsEnabled)
            {
                if (dto.IsEnabled.Value)
                {
                    await _rateLimitService.EnableRuleAsync(id, cancellationToken);
                }
                else
                {
                    await _rateLimitService.DisableRuleAsync(id, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<RateLimitRuleDto>(updatedRule);
            _logger.LogInformation("Successfully updated rate limit rule {Id}", id);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update rate limit rule {Id}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteRateLimitRuleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting rate limit rule {Id}", id);

        try
        {
            var result = await _rateLimitService.DeleteRuleAsync(id, cancellationToken);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Successfully deleted rate limit rule {Id}", id);
            }
            else
            {
                _logger.LogWarning("Rate limit rule {Id} not found for deletion", id);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete rate limit rule {Id}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<RateLimitRuleDto> GetRateLimitRuleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var rule = await _rateLimitService.GetRuleAsync(id, cancellationToken);
        return rule != null ? _mapper.Map<RateLimitRuleDto>(rule) : null;
    }

    /// <inheritdoc/>
    public async Task<PagedResult<RateLimitRuleDto>> GetRateLimitRulesAsync(
        bool? isEnabled = null, 
        string pathPattern = null, 
        int pageIndex = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        var query = await _rateLimitRuleRepository.GetQueryableAsync();

        if (isEnabled.HasValue)
        {
            query = query.Where(x => x.IsEnabled == isEnabled.Value);
        }

        if (!string.IsNullOrEmpty(pathPattern))
        {
            query = query.Where(x => x.PathPattern.Contains(pathPattern));
        }

        var totalCount = query.Count();
        var items = query
            .OrderBy(x => x.Priority)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<RateLimitRuleDto>>(items);

        return new PagedResult<RateLimitRuleDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    /// <inheritdoc/>
    public async Task<List<RateLimitRuleDto>> GetMatchingRateLimitRulesAsync(
        string path, 
        string method, 
        string ipAddress = null, 
        Guid? apiTokenId = null, 
        CancellationToken cancellationToken = default)
    {
        var rules = await _rateLimitService.GetApplicableRulesAsync(path, method, ipAddress, apiTokenId, cancellationToken);
        return _mapper.Map<List<RateLimitRuleDto>>(rules);
    }

    /// <inheritdoc/>
    public async Task<bool> ToggleRateLimitRuleAsync(Guid id, bool enabled, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Toggling rate limit rule {Id} to {Enabled}", id, enabled);

        try
        {
            var result = enabled
                ? await _rateLimitService.EnableRuleAsync(id, cancellationToken)
                : await _rateLimitService.DisableRuleAsync(id, cancellationToken);

            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Successfully toggled rate limit rule {Id} to {Enabled}", id, enabled);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to toggle rate limit rule {Id}", id);
            throw;
        }
    }

    #endregion

    #region 频率限制违规记录管理

    /// <inheritdoc/>
    public async Task<RateLimitViolationDto> LogRateLimitViolationAsync(CreateRateLimitViolationDto dto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Logging rate limit violation for IP {IpAddress} on path {Path}", dto.IpAddress, dto.Path);

        try
        {
            var violation = _mapper.Map<RateLimitViolation>(dto);
            await _rateLimitViolationRepository.AddAsync(violation);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<RateLimitViolationDto>(violation);
            _logger.LogInformation("Successfully logged rate limit violation {Id}", result.Id);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log rate limit violation for IP {IpAddress}", dto.IpAddress);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<PagedResult<RateLimitViolationDto>> GetRateLimitViolationsAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        string ipAddress = null, 
        Guid? ruleId = null, 
        int pageIndex = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        var query = await _rateLimitViolationRepository.GetQueryableAsync();

        if (startDate.HasValue)
        {
            query = query.Where(x => x.ViolationTime >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(x => x.ViolationTime <= endDate.Value);
        }

        if (!string.IsNullOrEmpty(ipAddress))
        {
            query = query.Where(x => x.IpAddress == ipAddress);
        }

        if (ruleId.HasValue)
        {
            query = query.Where(x => x.RateLimitRuleId == ruleId.Value);
        }

        var totalCount = query.Count();
        var items = query
            .OrderByDescending(x => x.ViolationTime)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<RateLimitViolationDto>>(items);

        return new PagedResult<RateLimitViolationDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    /// <inheritdoc/>
    public async Task<IpBlockStatusDto> GetIpBlockStatusAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        var query = await _rateLimitViolationRepository.GetQueryableAsync();
        var now = DateTime.UtcNow;

        // 获取当前被封禁的违规记录
        var activeBlocks = query
            .Where(x => x.IpAddress == ipAddress && x.IsBlocked() && (!x.UnblockedAt.HasValue || x.UnblockedAt > now))
            .OrderByDescending(x => x.ViolationTime)
            .FirstOrDefault();

        // 获取24小时内的违规次数
        var yesterday = now.AddHours(-24);
        var violationCount24h = query
            .Where(x => x.IpAddress == ipAddress && x.ViolationTime >= yesterday)
            .Count();

        var result = new IpBlockStatusDto
        {
            IpAddress = ipAddress,
            IsBlocked = activeBlocks != null,
            UnblockedAt = activeBlocks?.UnblockedAt,
            BlockReason = activeBlocks != null ? "频率限制违规" : null,
            LatestViolation = activeBlocks != null ? _mapper.Map<RateLimitViolationDto>(activeBlocks) : null,
            ViolationCount24h = violationCount24h,
            CheckedAt = now
        };

        return result;
    }

    /// <inheritdoc/>
    public async Task<bool> UnblockIpAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Unblocking IP {IpAddress}", ipAddress);

        try
        {
            var query = await _rateLimitViolationRepository.GetQueryableAsync();
            var now = DateTime.UtcNow;

            var blockedViolations = query
                .Where(x => x.IpAddress == ipAddress && x.IsBlocked() && (!x.UnblockedAt.HasValue || x.UnblockedAt > now))
                .ToList();

            foreach (var violation in blockedViolations)
            {
                violation.SetUnblockedAt(now);
                await _rateLimitViolationRepository.UpdateAsync(violation);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Successfully unblocked IP {IpAddress}, affected {Count} violations", 
                ipAddress, blockedViolations.Count);

            return blockedViolations.Count > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unblock IP {IpAddress}", ipAddress);
            throw;
        }
    }

    #endregion

    #region 安全统计和报告

    /// <inheritdoc/>
    public async Task<SecurityOverviewDto> GetSecurityOverviewAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        CancellationToken cancellationToken = default)
    {
        var actualStartDate = startDate ?? DateTime.UtcNow.AddDays(-30);
        var actualEndDate = endDate ?? DateTime.UtcNow;

        // 获取IP访问控制统计
        var ipControlQuery = await _ipAccessControlRepository.GetQueryableAsync();
        var totalIpAccessRules = ipControlQuery.Count();
        var enabledIpAccessRules = ipControlQuery.Count(x => x.IsEnabled);
        var whitelistRules = ipControlQuery.Count(x => x.ControlType == IpAccessControlType.Whitelist);
        var blacklistRules = ipControlQuery.Count(x => x.ControlType == IpAccessControlType.Blacklist);

        // 获取频率限制统计
        var rateLimitQuery = await _rateLimitRuleRepository.GetQueryableAsync();
        var totalRateLimitRules = rateLimitQuery.Count();
        var enabledRateLimitRules = rateLimitQuery.Count(x => x.IsEnabled);

        // 获取违规统计
        var violationQuery = await _rateLimitViolationRepository.GetQueryableAsync();
        var totalViolations = violationQuery
            .Count(x => x.ViolationTime >= actualStartDate && x.ViolationTime <= actualEndDate);

        var now = DateTime.UtcNow;
        var today = now.Date;
        var yesterday = today.AddDays(-1);

        var todayViolations = violationQuery.Count(x => x.ViolationTime >= today && x.ViolationTime < today.AddDays(1));
        var yesterdayViolations = violationQuery.Count(x => x.ViolationTime >= yesterday && x.ViolationTime < today);

        var blockedIpCount = violationQuery
            .Where(x => x.IsBlocked() && (!x.UnblockedAt.HasValue || x.UnblockedAt > now))
            .Select(x => x.IpAddress)
            .Distinct()
            .Count();

        return new SecurityOverviewDto
        {
            StartDate = actualStartDate,
            EndDate = actualEndDate,
            TotalIpAccessRules = totalIpAccessRules,
            EnabledIpAccessRules = enabledIpAccessRules,
            WhitelistRules = whitelistRules,
            BlacklistRules = blacklistRules,
            TotalRateLimitRules = totalRateLimitRules,
            EnabledRateLimitRules = enabledRateLimitRules,
            TotalViolations = totalViolations,
            BlockedIpCount = blockedIpCount,
            TodayViolations = todayViolations,
            YesterdayViolations = yesterdayViolations,
            GeneratedAt = DateTime.UtcNow
        };
    }

    /// <inheritdoc/>
    public async Task<RateLimitStatisticsDto> GetRateLimitStatisticsAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        CancellationToken cancellationToken = default)
    {
        var actualStartDate = startDate ?? DateTime.UtcNow.AddDays(-30);
        var actualEndDate = endDate ?? DateTime.UtcNow;

        var violationQuery = await _rateLimitViolationRepository.GetQueryableAsync();
        var violations = violationQuery
            .Where(x => x.ViolationTime >= actualStartDate && x.ViolationTime <= actualEndDate)
            .ToList();

        // 按日统计
        var dailyStats = violations
            .GroupBy(x => x.ViolationTime.Date)
            .Select(g => new DailyRateLimitStatDto
            {
                Date = g.Key,
                ViolationCount = g.Count(),
                BlockCount = g.Count(x => x.IsBlocked()),
                UniqueIpCount = g.Select(x => x.IpAddress).Distinct().Count()
            })
            .OrderBy(x => x.Date)
            .ToList();

        // 按规则统计
        var ruleStats = violations
            .GroupBy(x => x.RateLimitRuleId)
            .Select(g => new RuleViolationStatDto
            {
                RuleId = g.Key,
                RuleName = g.First().Rule?.Name ?? "Unknown",
                PathPattern = g.First().Rule?.PathPattern ?? "Unknown",
                ViolationCount = g.Count(),
                AffectedIpCount = g.Select(x => x.IpAddress).Distinct().Count(),
                LastViolationTime = g.Max(x => x.ViolationTime)
            })
            .OrderByDescending(x => x.ViolationCount)
            .ToList();

        return new RateLimitStatisticsDto
        {
            StartDate = actualStartDate,
            EndDate = actualEndDate,
            TotalTriggers = violations.Count,
            DailyStats = dailyStats,
            RuleStats = ruleStats
        };
    }

    /// <inheritdoc/>
    public async Task<IpAccessStatisticsDto> GetIpAccessStatisticsAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        CancellationToken cancellationToken = default)
    {
        var actualStartDate = startDate ?? DateTime.UtcNow.AddDays(-30);
        var actualEndDate = endDate ?? DateTime.UtcNow;

        // 这里应该从访问日志中获取统计数据
        // 由于当前没有访问日志表，返回基本统计
        var controlQuery = await _ipAccessControlRepository.GetQueryableAsync();
        var whitelistHits = 0; // 这里应该从访问日志中计算
        var blacklistHits = 0; // 这里应该从访问日志中计算

        return new IpAccessStatisticsDto
        {
            StartDate = actualStartDate,
            EndDate = actualEndDate,
            TotalAccessAttempts = whitelistHits + blacklistHits,
            DeniedAccessCount = blacklistHits,
            WhitelistHits = whitelistHits,
            BlacklistHits = blacklistHits,
            DailyStats = new List<DailyIpAccessStatDto>()
        };
    }

    /// <inheritdoc/>
    public async Task<List<IpViolationStatsDto>> GetTopViolationIpsAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        int topCount = 10, 
        CancellationToken cancellationToken = default)
    {
        var actualStartDate = startDate ?? DateTime.UtcNow.AddDays(-30);
        var actualEndDate = endDate ?? DateTime.UtcNow;

        var violationQuery = await _rateLimitViolationRepository.GetQueryableAsync();
        var now = DateTime.UtcNow;

        var topIps = violationQuery
            .Where(x => x.ViolationTime >= actualStartDate && x.ViolationTime <= actualEndDate)
            .GroupBy(x => x.IpAddress)
            .Select(g => new IpViolationStatsDto
            {
                IpAddress = g.Key,
                ViolationCount = g.Count(),
                LastViolationTime = g.Max(x => x.ViolationTime),
                AffectedRuleCount = g.Select(x => x.RateLimitRuleId).Distinct().Count(),
                IsCurrentlyBlocked = g.Any(x => x.IsBlocked() && (!x.UnblockedAt.HasValue || x.UnblockedAt > now)),
                UnblockedAt = g.Where(x => x.IsBlocked()).Max(x => x.UnblockedAt)
            })
            .OrderByDescending(x => x.ViolationCount)
            .Take(topCount)
            .ToList();

        return topIps;
    }

    #endregion

    #region 安全配置管理

    /// <inheritdoc/>
    public async Task<SecurityConfigDto> GetSecurityConfigAsync(CancellationToken cancellationToken = default)
    {
        // 这里应该从配置存储中获取配置
        // 暂时返回默认配置
        return new SecurityConfigDto
        {
            EnableIpAccessControl = true,
            EnableRateLimit = true,
            DefaultRateLimitWindow = 1,
            DefaultRateLimitMaxRequests = 100,
            AutoBlockThreshold = 5,
            AutoBlockDuration = 60,
            EnableAccessLogging = true,
            LogRetentionDays = 30,
            WhitelistMode = false,
            TrustedProxyIps = string.Empty,
            EnableGeoLocationCheck = false,
            AllowedCountries = string.Empty,
            BlockedCountries = string.Empty,
            EnableUserAgentCheck = false,
            BlockedUserAgentPatterns = string.Empty,
            MaxConcurrentConnections = 10,
            EnableBruteForceProtection = true,
            BruteForceWindow = 10,
            BruteForceThreshold = 5,
            BruteForceBlockDuration = 30,
            LastUpdatedAt = DateTime.UtcNow
        };
    }

    /// <inheritdoc/>
    public async Task<SecurityConfigDto> UpdateSecurityConfigAsync(UpdateSecurityConfigDto dto, CancellationToken cancellationToken = default)
    {
        // 这里应该更新配置存储
        // 暂时返回更新后的配置
        var config = await GetSecurityConfigAsync(cancellationToken);
        
        if (dto.EnableIpAccessControl.HasValue)
            config.EnableIpAccessControl = dto.EnableIpAccessControl.Value;
        if (dto.EnableRateLimit.HasValue)
            config.EnableRateLimit = dto.EnableRateLimit.Value;
        if (dto.DefaultRateLimitWindow.HasValue)
            config.DefaultRateLimitWindow = dto.DefaultRateLimitWindow.Value;
        if (dto.DefaultRateLimitMaxRequests.HasValue)
            config.DefaultRateLimitMaxRequests = dto.DefaultRateLimitMaxRequests.Value;
        if (dto.AutoBlockThreshold.HasValue)
            config.AutoBlockThreshold = dto.AutoBlockThreshold.Value;
        if (dto.AutoBlockDuration.HasValue)
            config.AutoBlockDuration = dto.AutoBlockDuration.Value;
        if (dto.EnableAccessLogging.HasValue)
            config.EnableAccessLogging = dto.EnableAccessLogging.Value;
        if (dto.LogRetentionDays.HasValue)
            config.LogRetentionDays = dto.LogRetentionDays.Value;
        if (dto.WhitelistMode.HasValue)
            config.WhitelistMode = dto.WhitelistMode.Value;
        if (dto.TrustedProxyIps != null)
            config.TrustedProxyIps = dto.TrustedProxyIps;

        config.LastUpdatedAt = DateTime.UtcNow;

        return config;
    }

    /// <inheritdoc/>
    public async Task<SecurityConfigDto> ResetSecurityConfigAsync(CancellationToken cancellationToken = default)
    {
        // 重置为默认配置
        return new SecurityConfigDto
        {
            LastUpdatedAt = DateTime.UtcNow
        };
    }

    #endregion

    #region 批量操作

    /// <inheritdoc/>
    public async Task<BatchOperationResultDto<IpAccessControlDto>> BatchCreateIpAccessControlsAsync(
        List<CreateIpAccessControlDto> dtos, 
        Guid? createdById = null, 
        CancellationToken cancellationToken = default)
    {
        var result = new BatchOperationResultDto<IpAccessControlDto>
        {
            TotalCount = dtos.Count,
            SuccessCount = 0,
            FailureCount = 0
        };

        var startTime = DateTime.UtcNow;

        for (int i = 0; i < dtos.Count; i++)
        {
            try
            {
                var created = await CreateIpAccessControlAsync(dtos[i], createdById, cancellationToken);
                result.SuccessResults.Add(created);
                result.SuccessCount++;
            }
            catch (Exception ex)
            {
                result.Errors.Add(new BatchOperationError
                {
                    Index = i,
                    ItemIdentifier = dtos[i].IpAddress,
                    ErrorCode = "CREATE_FAILED",
                    ErrorMessage = ex.Message,
                    ErrorDetails = ex.ToString()
                });
                result.FailureCount++;
            }
        }

        result.DurationMs = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
        return result;
    }

    /// <inheritdoc/>
    public async Task<BatchOperationResultDto<Guid>> BatchDeleteIpAccessControlsAsync(
        List<Guid> ids, 
        CancellationToken cancellationToken = default)
    {
        var result = new BatchOperationResultDto<Guid>
        {
            TotalCount = ids.Count,
            SuccessCount = 0,
            FailureCount = 0
        };

        var startTime = DateTime.UtcNow;

        for (int i = 0; i < ids.Count; i++)
        {
            try
            {
                var deleted = await DeleteIpAccessControlAsync(ids[i], cancellationToken);
                if (deleted)
                {
                    result.SuccessResults.Add(ids[i]);
                    result.SuccessCount++;
                }
                else
                {
                    result.Errors.Add(new BatchOperationError
                    {
                        Index = i,
                        ItemIdentifier = ids[i].ToString(),
                        ErrorCode = "NOT_FOUND",
                        ErrorMessage = "IP access control not found"
                    });
                    result.FailureCount++;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add(new BatchOperationError
                {
                    Index = i,
                    ItemIdentifier = ids[i].ToString(),
                    ErrorCode = "DELETE_FAILED",
                    ErrorMessage = ex.Message,
                    ErrorDetails = ex.ToString()
                });
                result.FailureCount++;
            }
        }

        result.DurationMs = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
        return result;
    }

    /// <inheritdoc/>
    public async Task<BatchOperationResultDto<Guid>> BatchToggleRateLimitRulesAsync(
        List<Guid> ids, 
        bool enabled, 
        CancellationToken cancellationToken = default)
    {
        var result = new BatchOperationResultDto<Guid>
        {
            TotalCount = ids.Count,
            SuccessCount = 0,
            FailureCount = 0
        };

        var startTime = DateTime.UtcNow;

        for (int i = 0; i < ids.Count; i++)
        {
            try
            {
                var toggled = await ToggleRateLimitRuleAsync(ids[i], enabled, cancellationToken);
                if (toggled)
                {
                    result.SuccessResults.Add(ids[i]);
                    result.SuccessCount++;
                }
                else
                {
                    result.Errors.Add(new BatchOperationError
                    {
                        Index = i,
                        ItemIdentifier = ids[i].ToString(),
                        ErrorCode = "NOT_FOUND",
                        ErrorMessage = "Rate limit rule not found"
                    });
                    result.FailureCount++;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add(new BatchOperationError
                {
                    Index = i,
                    ItemIdentifier = ids[i].ToString(),
                    ErrorCode = "TOGGLE_FAILED",
                    ErrorMessage = ex.Message,
                    ErrorDetails = ex.ToString()
                });
                result.FailureCount++;
            }
        }

        result.DurationMs = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
        return result;
    }

    #endregion
}