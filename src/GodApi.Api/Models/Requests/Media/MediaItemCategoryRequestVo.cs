using System;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Media;

/// <summary>
/// 媒体项与分类关联请求
/// </summary>
public class MediaItemCategoryRequestVo
{
    /// <summary>
    /// 媒体项ID
    /// </summary>
    [Required(ErrorMessage = "媒体项ID不能为空")]
    public Guid MediaItemId { get; set; }

    /// <summary>
    /// 分类ID
    /// </summary>
    [Required(ErrorMessage = "分类ID不能为空")]
    public Guid CategoryId { get; set; }

    /// <summary>
    /// 排序序号
    /// </summary>
    public int SortOrder { get; set; } = 0;
}