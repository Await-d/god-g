using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace GodApi.Api.Utils
{
    /// <summary>
    /// 文件工具类
    /// </summary>
    public static class FileUtils
    {
        /// <summary>
        /// 计算文件校验和（使用MD5）
        /// </summary>
        /// <param name="fileData">文件字节数组</param>
        /// <returns>MD5校验和</returns>
        public static string CalculateChecksum(byte[] fileData)
        {
            if (fileData == null || fileData.Length == 0)
            {
                return string.Empty;
            }

            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(fileData);
                var builder = new StringBuilder();

                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }

        /// <summary>
        /// 根据文件扩展名获取文件类型
        /// </summary>
        /// <param name="extension">文件扩展名</param>
        /// <returns>文件类型</returns>
        public static string GetFileTypeByExtension(string extension)
        {
            if (string.IsNullOrEmpty(extension))
            {
                return "application/octet-stream";
            }

            // 去掉前面的点
            if (extension.StartsWith("."))
            {
                extension = extension.Substring(1);
            }

            // 转为小写
            extension = extension.ToLowerInvariant();

            // 常见文件类型映射
            switch (extension)
            {
                // 图片
                case "jpg":
                case "jpeg":
                    return "image/jpeg";
                case "png":
                    return "image/png";
                case "gif":
                    return "image/gif";
                case "webp":
                    return "image/webp";
                case "svg":
                    return "image/svg+xml";
                case "bmp":
                    return "image/bmp";

                // 文档
                case "pdf":
                    return "application/pdf";
                case "doc":
                    return "application/msword";
                case "docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case "xls":
                    return "application/vnd.ms-excel";
                case "xlsx":
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case "ppt":
                    return "application/vnd.ms-powerpoint";
                case "pptx":
                    return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                case "txt":
                    return "text/plain";

                // 音频
                case "mp3":
                    return "audio/mpeg";
                case "wav":
                    return "audio/wav";
                case "ogg":
                    return "audio/ogg";
                case "m4a":
                    return "audio/mp4";

                // 视频
                case "mp4":
                    return "video/mp4";
                case "avi":
                    return "video/x-msvideo";
                case "mov":
                    return "video/quicktime";
                case "wmv":
                    return "video/x-ms-wmv";
                case "flv":
                    return "video/x-flv";

                // 压缩文件
                case "zip":
                    return "application/zip";
                case "rar":
                    return "application/x-rar-compressed";
                case "7z":
                    return "application/x-7z-compressed";
                case "tar":
                    return "application/x-tar";
                case "gz":
                    return "application/gzip";

                default:
                    return "application/octet-stream";
            }
        }
    }
}