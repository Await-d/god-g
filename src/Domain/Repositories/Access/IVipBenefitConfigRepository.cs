using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories.Access;

/// <summary>
/// VIP权益配置仓储接口
/// </summary>
public interface IVipBenefitConfigRepository : IRepository<VipBenefitTemplate>
{
    /// <summary>
    /// 根据名称获取模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <returns>VIP权益模板</returns>
    Task<VipBenefitTemplate> GetByNameAsync(string name);

    /// <summary>
    /// 根据类别获取模板列表
    /// </summary>
    /// <param name="category">模板类别</param>
    /// <returns>VIP权益模板列表</returns>
    Task<List<VipBenefitTemplate>> GetByCategoryAsync(string category);

    /// <summary>
    /// 获取所有活跃的模板
    /// </summary>
    /// <returns>活跃的VIP权益模板列表</returns>
    Task<List<VipBenefitTemplate>> GetActiveTemplatesAsync();

    /// <summary>
    /// 获取默认模板
    /// </summary>
    /// <returns>默认VIP权益模板</returns>
    Task<VipBenefitTemplate> GetDefaultTemplateAsync();

    /// <summary>
    /// 获取指定类别的默认模板
    /// </summary>
    /// <param name="category">模板类别</param>
    /// <returns>指定类别的默认VIP权益模板</returns>
    Task<VipBenefitTemplate> GetDefaultTemplateByCategoryAsync(string category);

    /// <summary>
    /// 按排序顺序获取模板列表
    /// </summary>
    /// <param name="isActive">是否只获取活跃模板，null表示获取所有</param>
    /// <returns>按排序顺序排列的VIP权益模板列表</returns>
    Task<List<VipBenefitTemplate>> GetTemplatesByOrderAsync(bool? isActive = null);

    /// <summary>
    /// 根据标签搜索模板
    /// </summary>
    /// <param name="tags">标签，多个标签用逗号分隔</param>
    /// <returns>匹配标签的VIP权益模板列表</returns>
    Task<List<VipBenefitTemplate>> SearchByTagsAsync(string tags);

    /// <summary>
    /// 获取指定版本的模板
    /// </summary>
    /// <param name="version">版本号</param>
    /// <returns>指定版本的VIP权益模板列表</returns>
    Task<List<VipBenefitTemplate>> GetByVersionAsync(string version);

    /// <summary>
    /// 获取模板的所有版本
    /// </summary>
    /// <param name="baseName">基础名称（不包含版本后缀）</param>
    /// <returns>模板的所有版本列表</returns>
    Task<List<VipBenefitTemplate>> GetAllVersionsAsync(string baseName);

    /// <summary>
    /// 检查模板名称是否存在
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="excludeId">排除的模板ID（用于编辑时检查）</param>
    /// <returns>是否存在</returns>
    Task<bool> IsNameExistsAsync(string name, Guid? excludeId = null);

    /// <summary>
    /// 获取分页模板列表
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">页大小</param>
    /// <param name="category">类别过滤</param>
    /// <param name="isActive">活跃状态过滤</param>
    /// <param name="keyword">关键词搜索</param>
    /// <returns>分页的VIP权益模板列表</returns>
    Task<(List<VipBenefitTemplate> Templates, int TotalCount)> GetPagedAsync(
        int page, 
        int size, 
        string category = null, 
        bool? isActive = null, 
        string keyword = null);

    /// <summary>
    /// 批量更新模板状态
    /// </summary>
    /// <param name="templateIds">模板ID列表</param>
    /// <param name="isActive">新的活跃状态</param>
    /// <param name="updatedBy">更新人ID</param>
    /// <returns>更新成功的数量</returns>
    Task<int> BatchUpdateStatusAsync(List<Guid> templateIds, bool isActive, Guid? updatedBy = null);

    /// <summary>
    /// 设置默认模板（会取消其他默认模板）
    /// </summary>
    /// <param name="templateId">模板ID</param>
    /// <param name="category">类别，如果指定则只在该类别中设置默认</param>
    /// <param name="updatedBy">更新人ID</param>
    /// <returns>是否设置成功</returns>
    Task<bool> SetDefaultTemplateAsync(Guid templateId, string category = null, Guid? updatedBy = null);

    /// <summary>
    /// 复制模板
    /// </summary>
    /// <param name="sourceTemplateId">源模板ID</param>
    /// <param name="newName">新模板名称</param>
    /// <param name="createdBy">创建人ID</param>
    /// <returns>复制后的模板</returns>
    Task<VipBenefitTemplate> CloneTemplateAsync(Guid sourceTemplateId, string newName, Guid? createdBy = null);

    /// <summary>
    /// 删除模板及其相关数据
    /// </summary>
    /// <param name="templateId">模板ID</param>
    /// <returns>是否删除成功</returns>
    Task<bool> DeleteTemplateAsync(Guid templateId);

    /// <summary>
    /// 获取模板统计信息
    /// </summary>
    /// <returns>统计信息</returns>
    Task<(int TotalCount, int ActiveCount, int CategoryCount)> GetStatisticsAsync();
}