using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Media;

/// <summary>
/// 媒体分类更新请求
/// </summary>
public class MediaCategoryUpdateRequestVo
{
    /// <summary>
    /// 分类名称
    /// </summary>
    [Required(ErrorMessage = "分类名称不能为空")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "分类名称长度应在1-50个字符之间")]
    public string Name { get; set; }

    /// <summary>
    /// 分类描述
    /// </summary>
    [StringLength(500, ErrorMessage = "分类描述长度不能超过500个字符")]
    public string Description { get; set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; set; } = 0;
}