using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories.Access;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// VIP权益配置仓储实现
/// </summary>
public class VipBenefitConfigRepository : Repository<VipBenefitTemplate>, IVipBenefitConfigRepository
{
    /// <summary>
    /// 初始化VIP权益配置仓储
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public VipBenefitConfigRepository(GodApiDbContext dbContext) : base(dbContext)
    {
    }

    /// <summary>
    /// 根据名称获取模板
    /// </summary>
    public async Task<VipBenefitTemplate> GetByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        return await _dbSet.FirstOrDefaultAsync(t => t.Name == name);
    }

    /// <summary>
    /// 根据类别获取模板列表
    /// </summary>
    public async Task<List<VipBenefitTemplate>> GetByCategoryAsync(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return new List<VipBenefitTemplate>();

        return await _dbSet
            .Where(t => t.Category == category)
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取所有活跃的模板
    /// </summary>
    public async Task<List<VipBenefitTemplate>> GetActiveTemplatesAsync()
    {
        return await _dbSet
            .Where(t => t.IsActive)
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取默认模板
    /// </summary>
    public async Task<VipBenefitTemplate> GetDefaultTemplateAsync()
    {
        return await _dbSet
            .Where(t => t.IsDefault && t.IsActive)
            .OrderBy(t => t.SortOrder)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 获取指定类别的默认模板
    /// </summary>
    public async Task<VipBenefitTemplate> GetDefaultTemplateByCategoryAsync(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return await GetDefaultTemplateAsync();

        return await _dbSet
            .Where(t => t.Category == category && t.IsDefault && t.IsActive)
            .OrderBy(t => t.SortOrder)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// 按排序顺序获取模板列表
    /// </summary>
    public async Task<List<VipBenefitTemplate>> GetTemplatesByOrderAsync(bool? isActive = null)
    {
        var query = _dbSet.AsQueryable();

        if (isActive.HasValue)
            query = query.Where(t => t.IsActive == isActive.Value);

        return await query
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 根据标签搜索模板
    /// </summary>
    public async Task<List<VipBenefitTemplate>> SearchByTagsAsync(string tags)
    {
        if (string.IsNullOrWhiteSpace(tags))
            return new List<VipBenefitTemplate>();

        var tagList = tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrEmpty(t))
            .ToList();

        if (!tagList.Any())
            return new List<VipBenefitTemplate>();

        var query = _dbSet.AsQueryable();

        // 匹配任一标签
        foreach (var tag in tagList)
        {
            query = query.Where(t => t.Tags != null && t.Tags.Contains(tag));
        }

        return await query
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取指定版本的模板
    /// </summary>
    public async Task<List<VipBenefitTemplate>> GetByVersionAsync(string version)
    {
        if (string.IsNullOrWhiteSpace(version))
            return new List<VipBenefitTemplate>();

        return await _dbSet
            .Where(t => t.Version == version)
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// 获取模板的所有版本
    /// </summary>
    public async Task<List<VipBenefitTemplate>> GetAllVersionsAsync(string baseName)
    {
        if (string.IsNullOrWhiteSpace(baseName))
            return new List<VipBenefitTemplate>();

        return await _dbSet
            .Where(t => t.Name.StartsWith(baseName))
            .OrderByDescending(t => t.Version)
            .ThenBy(t => t.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 检查模板名称是否存在
    /// </summary>
    public async Task<bool> IsNameExistsAsync(string name, Guid? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var query = _dbSet.Where(t => t.Name == name);

        if (excludeId.HasValue)
            query = query.Where(t => t.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    /// <summary>
    /// 获取分页模板列表
    /// </summary>
    public async Task<(List<VipBenefitTemplate> Templates, int TotalCount)> GetPagedAsync(
        int page, 
        int size, 
        string category = null, 
        bool? isActive = null, 
        string keyword = null)
    {
        var query = _dbSet.AsQueryable();

        // 类别过滤
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(t => t.Category == category);

        // 活跃状态过滤
        if (isActive.HasValue)
            query = query.Where(t => t.IsActive == isActive.Value);

        // 关键词搜索
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(t => 
                t.Name.Contains(keyword) || 
                t.Description.Contains(keyword) ||
                t.Tags.Contains(keyword));
        }

        var totalCount = await query.CountAsync();

        var templates = await query
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return (templates, totalCount);
    }

    /// <summary>
    /// 批量更新模板状态
    /// </summary>
    public async Task<int> BatchUpdateStatusAsync(List<Guid> templateIds, bool isActive, Guid? updatedBy = null)
    {
        if (!templateIds?.Any() == true)
            return 0;

        var templates = await _dbSet
            .Where(t => templateIds.Contains(t.Id))
            .ToListAsync();

        if (!templates.Any())
            return 0;

        var updateCount = 0;
        var now = DateTime.UtcNow;

        foreach (var template in templates)
        {
            if (template.IsActive != isActive)
            {
                if (isActive)
                    template.Enable(updatedBy);
                else
                    template.Disable(updatedBy);
                
                updateCount++;
            }
        }

        return updateCount;
    }

    /// <summary>
    /// 设置默认模板（会取消其他默认模板）
    /// </summary>
    public async Task<bool> SetDefaultTemplateAsync(Guid templateId, string category = null, Guid? updatedBy = null)
    {
        var template = await _dbSet.FirstOrDefaultAsync(t => t.Id == templateId);
        if (template == null || !template.IsActive)
            return false;

        // 开启事务
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            // 取消同类别的其他默认模板
            var query = _dbSet.Where(t => t.IsDefault);
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(t => t.Category == category);
            else if (!string.IsNullOrWhiteSpace(template.Category))
                query = query.Where(t => t.Category == template.Category);

            var currentDefaults = await query.ToListAsync();
            foreach (var currentDefault in currentDefaults)
            {
                currentDefault.RemoveDefault(updatedBy);
            }

            // 设置新的默认模板
            template.SetAsDefault(updatedBy);

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
            
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    /// <summary>
    /// 复制模板
    /// </summary>
    public async Task<VipBenefitTemplate> CloneTemplateAsync(Guid sourceTemplateId, string newName, Guid? createdBy = null)
    {
        var sourceTemplate = await _dbSet.FirstOrDefaultAsync(t => t.Id == sourceTemplateId);
        if (sourceTemplate == null)
            return null;

        // 检查新名称是否已存在
        if (await IsNameExistsAsync(newName))
            throw new InvalidOperationException($"模板名称 '{newName}' 已存在");

        var clonedTemplate = sourceTemplate.Clone(newName, createdBy);
        
        await _dbSet.AddAsync(clonedTemplate);
        
        return clonedTemplate;
    }

    /// <summary>
    /// 删除模板及其相关数据
    /// </summary>
    public async Task<bool> DeleteTemplateAsync(Guid templateId)
    {
        var template = await _dbSet.FirstOrDefaultAsync(t => t.Id == templateId);
        if (template == null)
            return false;

        // 如果是默认模板，不允许删除
        if (template.IsDefault)
            throw new InvalidOperationException("不能删除默认模板");

        // 检查是否有依赖关系 (这里可以根据实际业务逻辑扩展)

        _dbSet.Remove(template);
        return true;
    }

    /// <summary>
    /// 获取模板统计信息
    /// </summary>
    public async Task<(int TotalCount, int ActiveCount, int CategoryCount)> GetStatisticsAsync()
    {
        var totalCount = await _dbSet.CountAsync();
        var activeCount = await _dbSet.CountAsync(t => t.IsActive);
        var categoryCount = await _dbSet
            .Select(t => t.Category)
            .Distinct()
            .CountAsync();

        return (totalCount, activeCount, categoryCount);
    }
}