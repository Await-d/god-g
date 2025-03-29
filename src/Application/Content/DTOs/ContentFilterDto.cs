using System;
using System.Collections.Generic;

namespace GodApi.Application.Content.DTOs
{
    /// <summary>
    /// 内容过滤条件DTO
    /// </summary>
    public class ContentFilterDto
    {
        /// <summary>
        /// 是否只包含已发布内容
        /// </summary>
        public bool PublishedOnly { get; set; } = true;

        /// <summary>
        /// 作者ID
        /// </summary>
        public Guid? AuthorId { get; set; }

        /// <summary>
        /// 包含任一标签的内容
        /// </summary>
        public IEnumerable<string> IncludeAnyTags { get; set; } = new List<string>();

        /// <summary>
        /// 必须包含所有指定标签的内容
        /// </summary>
        public IEnumerable<string> IncludeAllTags { get; set; } = new List<string>();

        /// <summary>
        /// 排除包含任一指定标签的内容
        /// </summary>
        public IEnumerable<string> ExcludeAnyTags { get; set; } = new List<string>();

        /// <summary>
        /// 最小创建日期（包含）
        /// </summary>
        public DateTime? MinCreateDate { get; set; }

        /// <summary>
        /// 最大创建日期（包含）
        /// </summary>
        public DateTime? MaxCreateDate { get; set; }

        /// <summary>
        /// 标题或内容中包含的关键词
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 最小内容长度（包含）
        /// </summary>
        public int? MinContentLength { get; set; }

        /// <summary>
        /// 最大内容长度（包含）
        /// </summary>
        public int? MaxContentLength { get; set; }
    }
}