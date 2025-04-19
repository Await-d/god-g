using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Routes;

/// <summary>
/// 路由列表查询请求
/// </summary>
public class RouteListRequestVo
{
    /// <summary>
    /// 当前页码
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "页码必须大于0")]
    public int Page { get; set; } = 1;

    /// <summary>
    /// 每页大小
    /// </summary>
    [Range(1, 100, ErrorMessage = "每页大小必须在1-100之间")]
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// 名称搜索
    /// </summary>
    public string? Name { get; set; }
    
    /// <summary>
    /// 是否包含已禁用的路由
    /// </summary>
    public bool IncludeInactive { get; set; } = true;
}