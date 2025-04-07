using System;
using System.Collections.Generic;

namespace GodApi.Application.Media.Dtos
{
    /// <summary>
    /// 批量删除结果DTO
    /// </summary>
    public class BatchDeleteResultDto
    {
        /// <summary>
        /// 成功删除的文件数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 删除失败的文件数量
        /// </summary>
        public int FailCount { get; set; }

        /// <summary>
        /// 请求删除的总文件数量
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 删除失败的文件ID列表
        /// </summary>
        public List<Guid> FailedIds { get; set; } = new List<Guid>();
    }
} 