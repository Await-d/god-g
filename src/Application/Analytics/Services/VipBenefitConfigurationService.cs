using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GodApi.Application.Analytics.DTOs;
using GodApi.Application.Common;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Access;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Application.Analytics.Services;

/// <summary>
/// VIP权益配置管理应用服务
/// </summary>
public class VipBenefitConfigurationService : IApplicationService
{
    private readonly IRepository<VipBenefit> _benefitRepository;
    private readonly IRepository<VipBenefitTemplate> _templateRepository;
    private readonly IVipSubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<VipBenefitConfigurationService> _logger;

    public VipBenefitConfigurationService(
        IRepository<VipBenefit> benefitRepository,
        IRepository<VipBenefitTemplate> templateRepository,
        IVipSubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<VipBenefitConfigurationService> logger)
    {
        _benefitRepository = benefitRepository ?? throw new ArgumentNullException(nameof(benefitRepository));
        _templateRepository = templateRepository ?? throw new ArgumentNullException(nameof(templateRepository));
        _subscriptionRepository = subscriptionRepository ?? throw new ArgumentNullException(nameof(subscriptionRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 获取所有VIP权益配置
    /// </summary>
    public async Task<List<VipBenefit>> GetAllBenefitConfigurationsAsync()
    {
        try
        {
            var benefits = await _benefitRepository.GetAllAsync();
            return benefits.Where(b => b.IsActive).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益配置失败");
            throw;
        }
    }

    /// <summary>
    /// 根据计划ID获取权益配置
    /// </summary>
    public async Task<List<VipBenefit>> GetBenefitsByPlanIdAsync(Guid planId)
    {
        try
        {
            var benefits = await _benefitRepository.FindAsync(b => b.PlanId == planId && b.IsActive);
            return benefits.OrderBy(b => b.Priority).ThenBy(b => b.SortOrder).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取计划权益配置失败，计划ID: {PlanId}", planId);
            throw;
        }
    }

    /// <summary>
    /// 创建权益配置
    /// </summary>
    public async Task<VipBenefit> CreateBenefitConfigurationAsync(
        Guid planId,
        VipBenefitType benefitType,
        string name,
        string description,
        int benefitValue,
        string unit = null,
        int priority = 0,
        DateTime? validFrom = null,
        DateTime? validTo = null,
        string configurationJson = null,
        string tags = null)
    {
        try
        {
            var benefit = new VipBenefit(
                planId,
                benefitType,
                name,
                description,
                benefitValue,
                unit,
                0, // sortOrder
                null, // iconUrl
                null, // templateId
                priority,
                validFrom,
                validTo,
                configurationJson,
                tags);

            await _benefitRepository.AddAsync(benefit);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("创建VIP权益配置成功，ID: {BenefitId}", benefit.Id);
            return benefit;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建VIP权益配置失败");
            throw;
        }
    }

    /// <summary>
    /// 更新权益配置
    /// </summary>
    public async Task<VipBenefit> UpdateBenefitConfigurationAsync(
        Guid benefitId,
        string name,
        string description,
        int benefitValue,
        string unit = null,
        int priority = 0,
        DateTime? validFrom = null,
        DateTime? validTo = null,
        string configurationJson = null,
        string tags = null)
    {
        try
        {
            var benefit = await _benefitRepository.GetByIdAsync(benefitId);
            if (benefit == null)
                throw new InvalidOperationException($"未找到权益配置，ID: {benefitId}");

            benefit.Update(name, description, benefitValue, unit);
            benefit.SetPriority(priority);
            benefit.SetValidityPeriod(validFrom, validTo);
            benefit.UpdateConfiguration(configurationJson);
            benefit.SetTags(tags);

            await _benefitRepository.UpdateAsync(benefit);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("更新VIP权益配置成功，ID: {BenefitId}", benefitId);
            return benefit;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新VIP权益配置失败，ID: {BenefitId}", benefitId);
            throw;
        }
    }

    /// <summary>
    /// 删除权益配置
    /// </summary>
    public async Task<bool> DeleteBenefitConfigurationAsync(Guid benefitId)
    {
        try
        {
            var benefit = await _benefitRepository.GetByIdAsync(benefitId);
            if (benefit == null)
                return false;

            benefit.Disable();
            await _benefitRepository.UpdateAsync(benefit);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("删除VIP权益配置成功，ID: {BenefitId}", benefitId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除VIP权益配置失败，ID: {BenefitId}", benefitId);
            throw;
        }
    }

    /// <summary>
    /// 批量创建权益配置
    /// </summary>
    public async Task<List<VipBenefit>> BatchCreateBenefitConfigurationsAsync(List<(Guid PlanId, VipBenefitType Type, string Name, string Description, int Value)> configurations)
    {
        try
        {
            var benefits = new List<VipBenefit>();
            
            foreach (var config in configurations)
            {
                var benefit = new VipBenefit(
                    config.PlanId,
                    config.Type,
                    config.Name,
                    config.Description,
                    config.Value);
                
                benefits.Add(benefit);
            }

            foreach (var benefit in benefits)
            {
                await _benefitRepository.AddAsync(benefit);
            }
            
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("批量创建VIP权益配置成功，数量: {Count}", benefits.Count);
            return benefits;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量创建VIP权益配置失败");
            throw;
        }
    }

    /// <summary>
    /// 从模板创建权益配置
    /// </summary>
    public async Task<List<VipBenefit>> CreateFromTemplateAsync(Guid templateId, Guid planId)
    {
        try
        {
            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null)
                throw new InvalidOperationException($"未找到权益模板，ID: {templateId}");

            // 这里简化处理，实际应该解析JSON配置
            var benefit = new VipBenefit(
                planId,
                VipBenefitType.CustomRouteQuota, // 默认类型
                template.Name,
                template.Description,
                100, // 默认值
                templateId: templateId);

            await _benefitRepository.AddAsync(benefit);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("从模板创建VIP权益配置成功，模板ID: {TemplateId}, 计划ID: {PlanId}", templateId, planId);
            return new List<VipBenefit> { benefit };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "从模板创建VIP权益配置失败，模板ID: {TemplateId}", templateId);
            throw;
        }
    }

    /// <summary>
    /// 获取权益模板列表
    /// </summary>
    public async Task<List<VipBenefitTemplate>> GetBenefitTemplatesAsync()
    {
        try
        {
            var templates = await _templateRepository.FindAsync(t => t.IsActive);
            return templates.OrderBy(t => t.SortOrder).ThenBy(t => t.Name).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取权益模板列表失败");
            throw;
        }
    }

    /// <summary>
    /// 创建权益模板
    /// </summary>
    public async Task<VipBenefitTemplate> CreateBenefitTemplateAsync(
        string name,
        string description,
        string category,
        string configurationJson,
        Guid? createdBy = null)
    {
        try
        {
            var template = new VipBenefitTemplate(name, description, category, configurationJson, createdBy);

            await _templateRepository.AddAsync(template);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("创建权益模板成功，ID: {TemplateId}", template.Id);
            return template;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建权益模板失败");
            throw;
        }
    }

    /// <summary>
    /// 获取VIP权益配置列表（分页）
    /// </summary>
    /// <param name="pageIndex">页索引</param>
    /// <param name="pageSize">页大小</param>
    /// <param name="planId">计划ID过滤</param>
    /// <param name="benefitType">权益类型过滤</param>
    /// <param name="isActive">是否启用过滤</param>
    /// <param name="searchTerm">搜索关键词</param>
    /// <returns>分页结果</returns>
    public async Task<GodApi.Application.Responses.PagedResult<VipBenefit>> GetBenefitConfigurationsPagedAsync(
        int pageIndex = 1,
        int pageSize = 20,
        Guid? planId = null,
        VipBenefitType? benefitType = null,
        bool? isActive = null,
        string searchTerm = null)
    {
        try
        {
            var query = _benefitRepository.Query();

            // 应用过滤条件
            if (planId.HasValue)
                query = query.Where(b => b.PlanId == planId.Value);

            if (benefitType.HasValue)
                query = query.Where(b => b.BenefitType == benefitType.Value);

            if (isActive.HasValue)
                query = query.Where(b => b.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(b =>
                    b.Name.Contains(searchTerm) ||
                    b.Description.Contains(searchTerm) ||
                    b.Tags.Contains(searchTerm));
            }

            // 排序
            query = query.OrderByDescending(b => b.CreatedAt)
                        .ThenBy(b => b.SortOrder);

            var totalCount = await query.CountAsync();

            var benefits = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return GodApi.Application.Responses.PagedResult<VipBenefit>.Create(benefits, totalCount, pageIndex, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取VIP权益配置列表失败");
            throw;
        }
    }

    /// <summary>
    /// 获取权益配置详情
    /// </summary>
    /// <param name="benefitId">权益ID</param>
    /// <returns>权益详情</returns>
    public async Task<VipBenefit> GetBenefitConfigurationByIdAsync(Guid benefitId)
    {
        try
        {
            var benefit = await _benefitRepository.GetByIdAsync(benefitId);
            if (benefit == null)
            {
                _logger.LogWarning("权益配置不存在，ID: {BenefitId}", benefitId);
            }
            return benefit;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取权益配置详情失败，ID: {BenefitId}", benefitId);
            throw;
        }
    }

    /// <summary>
    /// 批量更新权益状态
    /// </summary>
    /// <param name="benefitIds">权益ID列表</param>
    /// <param name="isActive">启用状态</param>
    /// <returns>成功更新的数量</returns>
    public async Task<int> BatchUpdateBenefitStatusAsync(List<Guid> benefitIds, bool isActive)
    {
        var transactionId = await _unitOfWork.BeginTransactionAsync();
        try
        {
            var benefits = await _benefitRepository.Query()
                .Where(b => benefitIds.Contains(b.Id))
                .ToListAsync();

            int updatedCount = 0;
            foreach (var benefit in benefits)
            {
                if (isActive)
                    benefit.Enable();
                else
                    benefit.Disable();

                await _benefitRepository.UpdateAsync(benefit);
                updatedCount++;
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync(transactionId);

            _logger.LogInformation("批量更新VIP权益状态完成，更新数量: {Count}", updatedCount);
            return updatedCount;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(transactionId);
            _logger.LogError(ex, "批量更新VIP权益状态失败");
            throw;
        }
    }

    /// <summary>
    /// 复制权益配置
    /// </summary>
    /// <param name="sourceId">源权益ID</param>
    /// <param name="targetPlanId">目标计划ID</param>
    /// <param name="newName">新名称</param>
    /// <returns>新权益ID</returns>
    public async Task<Guid> CloneBenefitConfigurationAsync(Guid sourceId, Guid targetPlanId, string newName = null)
    {
        var transactionId = await _unitOfWork.BeginTransactionAsync();
        try
        {
            var sourceBenefit = await _benefitRepository.GetByIdAsync(sourceId);
            if (sourceBenefit == null)
                throw new ArgumentException($"源权益配置不存在，ID: {sourceId}");

            var clonedBenefit = sourceBenefit.Clone(targetPlanId, true);

            if (!string.IsNullOrWhiteSpace(newName))
            {
                clonedBenefit.Update(newName, clonedBenefit.Description, clonedBenefit.BenefitValue,
                    clonedBenefit.Unit, clonedBenefit.IconUrl);
            }

            await _benefitRepository.AddAsync(clonedBenefit);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync(transactionId);

            _logger.LogInformation("成功复制权益配置，源ID: {SourceId}, 新ID: {NewId}", sourceId, clonedBenefit.Id);
            return clonedBenefit.Id;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(transactionId);
            _logger.LogError(ex, "复制权益配置失败，源ID: {SourceId}", sourceId);
            throw;
        }
    }

    /// <summary>
    /// 批量删除权益配置
    /// </summary>
    /// <param name="benefitIds">权益ID列表</param>
    /// <returns>删除成功的数量</returns>
    public async Task<int> BatchDeleteBenefitConfigurationsAsync(List<Guid> benefitIds)
    {
        var transactionId = await _unitOfWork.BeginTransactionAsync();
        try
        {
            var benefits = await _benefitRepository.Query()
                .Where(b => benefitIds.Contains(b.Id))
                .ToListAsync();

            int deletedCount = 0;
            foreach (var benefit in benefits)
            {
                benefit.Disable(); // 软删除，通过禁用实现
                await _benefitRepository.UpdateAsync(benefit);
                deletedCount++;
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync(transactionId);

            _logger.LogInformation("批量删除VIP权益配置完成，删除数量: {Count}", deletedCount);
            return deletedCount;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(transactionId);
            _logger.LogError(ex, "批量删除VIP权益配置失败");
            throw;
        }
    }

    /// <summary>
    /// 获取权益配置统计信息
    /// </summary>
    /// <returns>统计信息</returns>
    public async Task<VipBenefitConfigStatisticsDto> GetBenefitConfigurationStatisticsAsync()
    {
        try
        {
            var totalCount = await _benefitRepository.Query().CountAsync();
            var activeCount = await _benefitRepository.Query().Where(b => b.IsActive).CountAsync();
            var inactiveCount = totalCount - activeCount;

            var benefitTypeStats = await _benefitRepository.Query()
                .Where(b => b.IsActive)
                .GroupBy(b => b.BenefitType)
                .Select(g => new BenefitTypeStatDto
                {
                    BenefitType = g.Key,
                    Count = g.Count(),
                    AverageBenefitValue = g.Average(b => b.BenefitValue)
                })
                .ToListAsync();

            return new VipBenefitConfigStatisticsDto
            {
                TotalCount = totalCount,
                ActiveCount = activeCount,
                InactiveCount = inactiveCount,
                BenefitTypeStatistics = benefitTypeStats,
                LastUpdated = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取权益配置统计信息失败");
            throw;
        }
    }

    /// <summary>
    /// 验证权益配置
    /// </summary>
    /// <param name="benefit">权益配置</param>
    /// <returns>验证结果</returns>
    public async Task<bool> ValidateBenefitConfigurationAsync(VipBenefit benefit)
    {
        try
        {
            // 基础验证
            var validationResult = benefit.Validate();
            if (validationResult.HasErrors)
            {
                _logger.LogWarning("权益配置基础验证失败，ID: {BenefitId}, 错误: {Errors}",
                    benefit.Id, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                return false;
            }

            // 业务逻辑验证
            if (benefit.ValidFrom.HasValue && benefit.ValidTo.HasValue && benefit.ValidFrom > benefit.ValidTo)
            {
                _logger.LogWarning("权益配置时间范围无效，ID: {BenefitId}", benefit.Id);
                return false;
            }

            // 检查重复配置（同一计划下同类型权益）
            var existingBenefit = await _benefitRepository.Query()
                .Where(b => b.PlanId == benefit.PlanId &&
                           b.BenefitType == benefit.BenefitType &&
                           b.Id != benefit.Id &&
                           b.IsActive)
                .FirstOrDefaultAsync();

            if (existingBenefit != null)
            {
                _logger.LogWarning("权益配置冲突，计划ID: {PlanId}, 权益类型: {BenefitType}",
                    benefit.PlanId, benefit.BenefitType);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证权益配置时发生错误，ID: {BenefitId}", benefit.Id);
            return false;
        }
    }
}

/// <summary>
/// VIP权益配置统计DTO
/// </summary>
public class VipBenefitConfigStatisticsDto
{
    public int TotalCount { get; set; }
    public int ActiveCount { get; set; }
    public int InactiveCount { get; set; }
    public List<BenefitTypeStatDto> BenefitTypeStatistics { get; set; } = new List<BenefitTypeStatDto>();
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// 权益类型统计DTO
/// </summary>
public class BenefitTypeStatDto
{
    public VipBenefitType BenefitType { get; set; }
    public int Count { get; set; }
    public double AverageBenefitValue { get; set; }
}