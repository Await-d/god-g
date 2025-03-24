using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Content;

/// <summary>
/// 媒体项请求VO
/// </summary>
public class MediaItemRequestVo
{
    /// <summary>
    /// 媒体名称
    /// </summary>
    [Required(ErrorMessage = "媒体名称不能为空")]
    [StringLength(100, ErrorMessage = "媒体名称长度不能超过100个字符")]
    public string Name { get; set; }
    
    /// <summary>
    /// 媒体URL
    /// </summary>
    [Required(ErrorMessage = "媒体URL不能为空")]
    [StringLength(500, ErrorMessage = "媒体URL长度不能超过500个字符")]
    public string Url { get; set; }
    
    /// <summary>
    /// 媒体类型（0:图片, 1:视频, 2:音频, 3:文档）
    /// </summary>
    [Required(ErrorMessage = "媒体类型不能为空")]
    [Range(0, 3, ErrorMessage = "媒体类型不正确")]
    public int MediaType { get; set; }
    
    /// <summary>
    /// 缩略图URL
    /// </summary>
    public string ThumbnailUrl { get; set; }
    
    /// <summary>
    /// 媒体大小（字节）
    /// </summary>
    public long Size { get; set; }
    
    /// <summary>
    /// 排序
    /// </summary>
    public int SortOrder { get; set; } = 0;
    
    /// <summary>
    /// 扩展信息（JSON格式）
    /// </summary>
    public string ExtensionData { get; set; }
} 