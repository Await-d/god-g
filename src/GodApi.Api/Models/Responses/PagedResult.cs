namespace GodApi.Api.Models.Responses;

/// <summary>
/// 分页结果
/// </summary>
/// <typeparam name="T">数据类型</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// 当前页码
    /// </summary>
    public int PageIndex { get; set; }
    
    /// <summary>
    /// 每页大小
    /// </summary>
    public int PageSize { get; set; }
    
    /// <summary>
    /// 总记录数
    /// </summary>
    public int TotalCount { get; set; }
    
    /// <summary>
    /// 总页数
    /// </summary>
    public int TotalPages { get; set; }
    
    /// <summary>
    /// 是否有上一页
    /// </summary>
    public bool HasPreviousPage { get; set; }
    
    /// <summary>
    /// 是否有下一页
    /// </summary>
    public bool HasNextPage { get; set; }
    
    /// <summary>
    /// 数据列表
    /// </summary>
    public List<T> Items { get; set; }
    
    /// <summary>
    /// 创建分页结果
    /// </summary>
    /// <param name="items">数据列表</param>
    /// <param name="totalCount">总记录数</param>
    /// <param name="pageIndex">当前页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <returns>分页结果</returns>
    public static PagedResult<T> Create(List<T> items, int totalCount, int pageIndex, int pageSize)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        
        return new PagedResult<T>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            HasPreviousPage = pageIndex > 1,
            HasNextPage = pageIndex < totalPages,
            Items = items
        };
    }
} 