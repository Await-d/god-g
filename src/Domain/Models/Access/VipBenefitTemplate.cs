using System;
using System.Collections.Generic;
using System.Linq;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Access;

/// <summary>
/// VIP权益模板实体
/// 用于快速创建和部署VIP权益配置
/// </summary>
public class VipBenefitTemplate : ValidationEntity
{
    /// <summary>
    /// 模板名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 模板描述
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// 模板类别
    /// </summary>
    public string Category { get; private set; }

    /// <summary>
    /// 是否为默认模板
    /// </summary>
    public bool IsDefault { get; private set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 版本号
    /// </summary>
    public string Version { get; private set; }

    /// <summary>
    /// 模板标签
    /// </summary>
    public string Tags { get; private set; }

    /// <summary>
    /// 模板配置JSON
    /// </summary>
    public string ConfigurationJson { get; private set; }

    /// <summary>
    /// 排序顺序
    /// </summary>
    public int SortOrder { get; private set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public Guid? CreatedBy { get; private set; }

    /// <summary>
    /// 更新人ID
    /// </summary>
    public Guid? UpdatedBy { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// EF构造函数
    /// </summary>
    protected VipBenefitTemplate()
    {
    }

    /// <summary>
    /// 创建VIP权益模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="description">模板描述</param>
    /// <param name="category">模板类别</param>
    /// <param name="configurationJson">配置JSON</param>
    /// <param name="createdBy">创建人ID</param>
    /// <param name="version">版本号</param>
    /// <param name="tags">标签</param>
    /// <param name="sortOrder">排序顺序</param>
    public VipBenefitTemplate(
        string name,
        string description,
        string category,
        string configurationJson,
        Guid? createdBy = null,
        string version = "1.0.0",
        string tags = null,
        int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("模板名称不能为空", nameof(name));

        if (string.IsNullOrWhiteSpace(configurationJson))
            throw new ArgumentException("配置JSON不能为空", nameof(configurationJson));

        Name = name.Trim();
        Description = description?.Trim();
        Category = category?.Trim() ?? "默认";
        ConfigurationJson = configurationJson.Trim();
        CreatedBy = createdBy;
        Version = version?.Trim() ?? "1.0.0";
        Tags = tags?.Trim();
        SortOrder = sortOrder;
        IsActive = true;
        IsDefault = false;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新模板信息
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="description">模板描述</param>
    /// <param name="category">模板类别</param>
    /// <param name="updatedBy">更新人ID</param>
    public void Update(string name, string description, string category, Guid? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("模板名称不能为空", nameof(name));

        Name = name.Trim();
        Description = description?.Trim();
        Category = category?.Trim() ?? "默认";
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新配置JSON
    /// </summary>
    /// <param name="configurationJson">配置JSON</param>
    /// <param name="updatedBy">更新人ID</param>
    public void UpdateConfiguration(string configurationJson, Guid? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(configurationJson))
            throw new ArgumentException("配置JSON不能为空", nameof(configurationJson));

        ConfigurationJson = configurationJson.Trim();
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新版本号
    /// </summary>
    /// <param name="version">版本号</param>
    /// <param name="updatedBy">更新人ID</param>
    public void UpdateVersion(string version, Guid? updatedBy = null)
    {
        Version = version?.Trim() ?? "1.0.0";
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置为默认模板
    /// </summary>
    /// <param name="updatedBy">更新人ID</param>
    public void SetAsDefault(Guid? updatedBy = null)
    {
        IsDefault = true;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 取消默认模板
    /// </summary>
    /// <param name="updatedBy">更新人ID</param>
    public void RemoveDefault(Guid? updatedBy = null)
    {
        IsDefault = false;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 启用模板
    /// </summary>
    /// <param name="updatedBy">更新人ID</param>
    public void Enable(Guid? updatedBy = null)
    {
        IsActive = true;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用模板
    /// </summary>
    /// <param name="updatedBy">更新人ID</param>
    public void Disable(Guid? updatedBy = null)
    {
        IsActive = false;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置标签
    /// </summary>
    /// <param name="tags">标签</param>
    /// <param name="updatedBy">更新人ID</param>
    public void SetTags(string tags, Guid? updatedBy = null)
    {
        Tags = tags?.Trim();
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置排序顺序
    /// </summary>
    /// <param name="sortOrder">排序顺序</param>
    /// <param name="updatedBy">更新人ID</param>
    public void SetSortOrder(int sortOrder, Guid? updatedBy = null)
    {
        SortOrder = sortOrder;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 复制模板
    /// </summary>
    /// <param name="newName">新模板名称</param>
    /// <param name="createdBy">创建人ID</param>
    /// <returns>新的模板实例</returns>
    public VipBenefitTemplate Clone(string newName, Guid? createdBy = null)
    {
        return new VipBenefitTemplate(
            newName,
            Description,
            Category,
            ConfigurationJson,
            createdBy,
            Version,
            Tags,
            SortOrder);
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();

        if (string.IsNullOrWhiteSpace(Name))
            result.AddError(nameof(Name), "模板名称不能为空");

        if (Name?.Length > 100)
            result.AddError(nameof(Name), "模板名称不能超过100个字符");

        if (Description?.Length > 500)
            result.AddError(nameof(Description), "模板描述不能超过500个字符");

        if (Category?.Length > 50)
            result.AddError(nameof(Category), "模板类别不能超过50个字符");

        if (string.IsNullOrWhiteSpace(ConfigurationJson))
            result.AddError(nameof(ConfigurationJson), "配置JSON不能为空");

        if (ConfigurationJson?.Length > 5000)
            result.AddError(nameof(ConfigurationJson), "配置JSON不能超过5000个字符");

        if (Version?.Length > 20)
            result.AddError(nameof(Version), "版本号不能超过20个字符");

        if (Tags?.Length > 200)
            result.AddError(nameof(Tags), "标签不能超过200个字符");

        if (SortOrder < 0)
            result.AddError(nameof(SortOrder), "排序顺序不能为负数");

        // 验证JSON格式
        if (!string.IsNullOrWhiteSpace(ConfigurationJson))
        {
            try
            {
                System.Text.Json.JsonDocument.Parse(ConfigurationJson);
            }
            catch
            {
                result.AddError(nameof(ConfigurationJson), "配置JSON格式无效");
            }
        }

        return result;
    }
}