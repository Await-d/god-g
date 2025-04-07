using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GodApi.Infrastructure.Utils
{
    /// <summary>
    /// 文件工具类
    /// </summary>
    public static class FileUtils
    {
        /// <summary>
        /// 计算文件的MD5哈希值
        /// </summary>
        /// <param name="stream">文件流</param>
        /// <returns>MD5哈希值（十六进制字符串）</returns>
        public static async Task<string> CalculateMD5Async(Stream stream)
        {
            // 确保流可读取
            if (!stream.CanRead)
            {
                throw new ArgumentException("流不可读", nameof(stream));
            }
            
            // 保存当前位置
            var originalPosition = stream.Position;
            
            try
            {
                // 重置流位置到开始
                stream.Position = 0;
                
                // 计算MD5值
                using (var md5 = MD5.Create())
                {
                    var hash = await md5.ComputeHashAsync(stream);
                    var hashString = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    return hashString;
                }
            }
            finally
            {
                // 恢复流位置
                stream.Position = originalPosition;
            }
        }
        
        /// <summary>
        /// 计算文件的SHA256哈希值
        /// </summary>
        /// <param name="stream">文件流</param>
        /// <returns>SHA256哈希值（十六进制字符串）</returns>
        public static async Task<string> CalculateSHA256Async(Stream stream)
        {
            // 确保流可读取
            if (!stream.CanRead)
            {
                throw new ArgumentException("流不可读", nameof(stream));
            }
            
            // 保存当前位置
            var originalPosition = stream.Position;
            
            try
            {
                // 重置流位置到开始
                stream.Position = 0;
                
                // 计算SHA256值
                using (var sha256 = SHA256.Create())
                {
                    var hash = await sha256.ComputeHashAsync(stream);
                    var hashString = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    return hashString;
                }
            }
            finally
            {
                // 恢复流位置
                stream.Position = originalPosition;
            }
        }
        
        /// <summary>
        /// 计算IFormFile的MD5哈希值
        /// </summary>
        /// <param name="file">表单文件</param>
        /// <returns>MD5哈希值（十六进制字符串）</returns>
        public static async Task<string> CalculateMD5Async(IFormFile file)
        {
            using (var stream = file.OpenReadStream())
            {
                return await CalculateMD5Async(stream);
            }
        }
        
        /// <summary>
        /// 计算IFormFile的SHA256哈希值
        /// </summary>
        /// <param name="file">表单文件</param>
        /// <returns>SHA256哈希值（十六进制字符串）</returns>
        public static async Task<string> CalculateSHA256Async(IFormFile file)
        {
            using (var stream = file.OpenReadStream())
            {
                return await CalculateSHA256Async(stream);
            }
        }
        
        /// <summary>
        /// 根据文件大小选择合适的哈希算法
        /// 对于小文件使用SHA256，大文件使用MD5以提高性能
        /// </summary>
        /// <param name="file">表单文件</param>
        /// <param name="sizeThresholdMB">大小阈值（MB），默认50MB</param>
        /// <returns>哈希值（十六进制字符串）</returns>
        public static async Task<string> CalculateChecksumAsync(IFormFile file, int sizeThresholdMB = 50)
        {
            long sizeThreshold = sizeThresholdMB * 1024 * 1024; // 转换为字节
            
            if (file.Length <= sizeThreshold)
            {
                return await CalculateSHA256Async(file);
            }
            else
            {
                return await CalculateMD5Async(file);
            }
        }
    }
} 