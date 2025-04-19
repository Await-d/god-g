using System.Collections.Generic;

namespace GodApi.Application.Responses
{
    /// <summary>
    /// 分页响应
    /// </summary>
    /// <typeparam name="T">条目类型</typeparam>
    public class PaginatedResponse<T>
    {
        /// <summary>
        /// 数据条目
        /// </summary>
        public IEnumerable<T> Items { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages { get; set; }
    }
}