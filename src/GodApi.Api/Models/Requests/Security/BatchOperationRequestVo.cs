using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Security;

/// <summary>
/// 批量删除请求VO
/// </summary>
public class BatchDeleteRequestVo : BaseRequestVo
{
    /// <summary>
    /// ID列表
    /// </summary>
    [Required(ErrorMessage = "ID列表不能为空")]
    [MinLength(1, ErrorMessage = "至少需要一个ID")]
    public List<Guid> Ids { get; set; } = new();

    /// <summary>
    /// 扩展验证逻辑
    /// </summary>
    public override ValidationResult? Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 验证ID唯一性
        if (Ids.Distinct().Count() != Ids.Count)
        {
            return new ValidationResult("ID列表中不能有重复项");
        }

        // 限制批量操作数量
        if (Ids.Count > 100)
        {
            return new ValidationResult("批量操作数量不能超过100");
        }

        return null;
    }
}

/// <summary>
/// 批量启用/禁用请求VO
/// </summary>
public class BatchToggleRequestVo : BaseRequestVo
{
    /// <summary>
    /// ID列表
    /// </summary>
    [Required(ErrorMessage = "ID列表不能为空")]
    [MinLength(1, ErrorMessage = "至少需要一个ID")]
    public List<Guid> Ids { get; set; } = new();

    /// <summary>
    /// 启用状态
    /// </summary>
    [Required(ErrorMessage = "启用状态不能为空")]
    public bool Enabled { get; set; }

    /// <summary>
    /// 扩展验证逻辑
    /// </summary>
    public override ValidationResult? Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 验证ID唯一性
        if (Ids.Distinct().Count() != Ids.Count)
        {
            return new ValidationResult("ID列表中不能有重复项");
        }

        // 限制批量操作数量
        if (Ids.Count > 100)
        {
            return new ValidationResult("批量操作数量不能超过100");
        }

        return null;
    }
}

/// <summary>
/// 批量创建IP访问控制请求VO
/// </summary>
public class BatchCreateIpAccessControlRequestVo : BaseRequestVo
{
    /// <summary>
    /// IP访问控制创建请求列表
    /// </summary>
    [Required(ErrorMessage = "创建请求列表不能为空")]
    [MinLength(1, ErrorMessage = "至少需要一个创建请求")]
    public List<CreateIpAccessControlRequestVo> Items { get; set; } = new();

    /// <summary>
    /// 扩展验证逻辑
    /// </summary>
    public override ValidationResult? Validate()
    {
        var baseResult = base.Validate();
        if (baseResult != null)
            return baseResult;

        // 限制批量创建数量
        if (Items.Count > 50)
        {
            return new ValidationResult("批量创建数量不能超过50");
        }

        // 验证每个创建请求
        for (int i = 0; i < Items.Count; i++)
        {
            var itemResult = Items[i].Validate();
            if (itemResult != null)
            {
                return new ValidationResult($"第{i + 1}项验证失败: {itemResult.ErrorMessage}");
            }
        }

        return null;
    }
}