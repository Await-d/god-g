namespace GodApi.Application.Media.Dtos
{
    /// <summary>
    /// 存储使用情况数据传输对象
    /// </summary>
    public class StorageUsageDto
    {
        /// <summary>
        /// 已使用空间(MB)
        /// </summary>
        public long UsedMB { get; set; }

        /// <summary>
        /// 总空间(MB)
        /// </summary>
        public long TotalMB { get; set; }
    }
} 