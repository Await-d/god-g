namespace GodApi.Application.Media.Dtos
{
    /// <summary>
    /// 分片上传结果数据传输对象
    /// </summary>
    public class ChunkUploadDto
    {
        /// <summary>
        /// 分片索引
        /// </summary>
        public int ChunkIndex { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 临时ID
        /// </summary>
        public string TempId { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
    }
} 