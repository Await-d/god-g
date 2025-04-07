using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using Microsoft.AspNetCore.Http;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// 媒体文件服务接口
    /// </summary>
    public interface IMediaFileService : IDomainService
    {
        /// <summary>
        /// 获取用户的媒体文件列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="fileType">文件类型</param>
        /// <param name="keyword">关键字</param>
        /// <param name="onlyActive">是否只返回启用的文件</param>
        /// <returns>分页的媒体文件列表</returns>
        Task<(List<MediaFile> Items, int TotalCount)> GetMediaFilesAsync(
            Guid userId, 
            int pageIndex, 
            int pageSize, 
            string fileType = null, 
            string keyword = null, 
            bool? onlyActive = null);

        /// <summary>
        /// 获取单个媒体文件
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>媒体文件</returns>
        Task<MediaFile> GetMediaFileAsync(Guid id, Guid userId);

        /// <summary>
        /// 按文件类型获取媒体文件
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="fileType">文件类型</param>
        /// <returns>媒体文件列表</returns>
        Task<IEnumerable<MediaFile>> GetMediaFilesByTypeAsync(Guid userId, string fileType);

        /// <summary>
        /// 上传媒体文件
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="file">文件</param>
        /// <param name="fileName">文件名</param>
        /// <param name="description">文件描述</param>
        /// <param name="categoryId">分类ID</param>
        /// <returns>保存的媒体文件</returns>
        Task<MediaFile> UploadMediaFileAsync(
            Guid userId, 
            IFormFile file, 
            string fileName, 
            string description = null,
            Guid? categoryId = null);

        /// <summary>
        /// 批量上传媒体文件
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="files">文件列表</param>
        /// <param name="fileNames">文件名列表（可选）</param>
        /// <param name="descriptions">描述列表（可选）</param>
        /// <param name="categoryId">分类ID（可选）</param>
        /// <returns>上传结果，包含成功上传的文件列表和重复文件的信息</returns>
        Task<(List<MediaFile> UploadedFiles, int SuccessCount, int DuplicateCount, int FailCount)> UploadMultipleMediaFilesAsync(
            Guid userId,
            List<IFormFile> files,
            List<string> fileNames = null,
            List<string> descriptions = null,
            Guid? categoryId = null);

        /// <summary>
        /// 更新媒体文件信息
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="fileName">文件名</param>
        /// <param name="description">文件描述</param>
        /// <param name="isActive">是否启用</param>
        /// <returns>更新后的媒体文件</returns>
        Task<MediaFile> UpdateMediaFileAsync(
            Guid id, 
            Guid userId, 
            string fileName, 
            string description = null, 
            bool? isActive = null);

        /// <summary>
        /// 删除媒体文件
        /// </summary>
        /// <param name="id">媒体文件ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>是否成功</returns>
        Task<bool> DeleteMediaFileAsync(Guid id, Guid userId);

        /// <summary>
        /// 获取用户的存储使用情况
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>已用空间和总空间</returns>
        Task<(long UsedMB, long TotalMB)> GetStorageUsageAsync(Guid userId);

        /// <summary>
        /// 上传文件分片
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="file">分片文件</param>
        /// <param name="fileName">文件名</param>
        /// <param name="chunkIndex">分片索引</param>
        /// <param name="totalChunks">总分片数</param>
        /// <param name="tempId">临时ID</param>
        /// <returns>分片上传结果</returns>
        Task<(int ChunkIndex, string FileName, string TempId, bool Success)> UploadChunkAsync(
            Guid userId,
            IFormFile file,
            string fileName,
            int chunkIndex,
            int totalChunks,
            string tempId);

        /// <summary>
        /// 合并文件分片
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="fileName">文件名</param>
        /// <param name="fileSize">文件大小</param>
        /// <param name="mimeType">文件类型</param>
        /// <param name="totalChunks">总分片数</param>
        /// <param name="tempId">临时ID</param>
        /// <param name="description">文件描述</param>
        /// <param name="categoryId">分类ID</param>
        /// <returns>合并后的媒体文件</returns>
        Task<MediaFile> MergeChunksAsync(
            Guid userId,
            string fileName,
            long fileSize,
            string mimeType,
            int totalChunks,
            string tempId,
            string description = null,
            Guid? categoryId = null);
    }
} 