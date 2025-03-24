using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests;

/// <summary>
/// 获取内容列表请求VO
/// </summary>
public class GetContentListRequestVo
{
    /// <summary>
    /// 页码，从1开始
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "页码必须大于0")]
    public int PageIndex { get; set; } = 1;
    
    /// <summary>
    /// 每页大小
    /// </summary>
    [Range(1, 100, ErrorMessage = "每页大小必须在1-100之间")]
    public int PageSize { get; set; } = 10;
    
    /// <summary>
    /// 关键字搜索
    /// </summary>
    public string Keyword { get; set; }
    
    /// <summary>
    /// 标签IDs
    /// </summary>
    public List<Guid> TagIds { get; set; }
    
    /// <summary>
    /// 发布状态（0:全部, 1:已发布, 2:未发布）
    /// </summary>
    public int? PublishStatus { get; set; }
    
    /// <summary>
    /// 创建时间开始
    /// </summary>
    public DateTime? CreatedTimeStart { get; set; }
    
    /// <summary>
    /// 创建时间结束
    /// </summary>
    public DateTime? CreatedTimeEnd { get; set; }
} 