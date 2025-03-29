using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GodApi.Application.Content.DTOs;

namespace GodApi.Api.Models.Requests.Content
{
    /// <summary>
    /// 随机内容请求视图模型
    /// </summary>
    public class RandomContentRequestVo
    {
        /// <summary>
        /// 内容过滤条件
        /// </summary>
        public ContentFilterVo Filter { get; set; }

        /// <summary>
        /// 要排除的内容ID列表
        /// </summary>
        public List<Guid> ExcludedIds { get; set; } = new List<Guid>();
    }

    /// <summary>
    /// 内容过滤条件视图模型
    /// </summary>
    public class ContentFilterVo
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
        public List<string> IncludeAnyTags { get; set; } = new List<string>();

        /// <summary>
        /// 必须包含所有指定标签的内容
        /// </summary>
        public List<string> IncludeAllTags { get; set; } = new List<string>();

        /// <summary>
        /// 排除包含任一指定标签的内容
        /// </summary>
        public List<string> ExcludeAnyTags { get; set; } = new List<string>();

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

        /// <summary>
        /// 转换为应用层DTO
        /// </summary>
        /// <returns>内容过滤条件DTO</returns>
        public ContentFilterDto ToDto()
        {
            return new ContentFilterDto
            {
                PublishedOnly = PublishedOnly,
                AuthorId = AuthorId,
                IncludeAnyTags = IncludeAnyTags,
                IncludeAllTags = IncludeAllTags,
                ExcludeAnyTags = ExcludeAnyTags,
                MinCreateDate = MinCreateDate,
                MaxCreateDate = MaxCreateDate,
                Keyword = Keyword,
                MinContentLength = MinContentLength,
                MaxContentLength = MaxContentLength
            };
        }
    }

    /// <summary>
    /// 加权随机内容请求视图模型
    /// </summary>
    public class WeightedRandomContentRequestVo : RandomContentRequestVo
    {
        /// <summary>
        /// 权重策略
        /// </summary>
        [Required(ErrorMessage = "权重策略不能为空")]
        public ContentWeightStrategyDto WeightStrategy { get; set; }
    }

    /// <summary>
    /// 多个随机内容请求视图模型
    /// </summary>
    public class MultipleRandomContentRequestVo : RandomContentRequestVo
    {
        /// <summary>
        /// 获取数量
        /// </summary>
        [Required(ErrorMessage = "获取数量不能为空")]
        [Range(1, 100, ErrorMessage = "获取数量必须在1-100之间")]
        public int Count { get; set; } = 10;

        /// <summary>
        /// 确保结果唯一
        /// </summary>
        public bool EnsureDistinct { get; set; } = true;
    }

    /// <summary>
    /// 多个加权随机内容请求视图模型
    /// </summary>
    public class MultipleWeightedRandomContentRequestVo : MultipleRandomContentRequestVo
    {
        /// <summary>
        /// 权重策略
        /// </summary>
        [Required(ErrorMessage = "权重策略不能为空")]
        public ContentWeightStrategyDto WeightStrategy { get; set; }
    }
}