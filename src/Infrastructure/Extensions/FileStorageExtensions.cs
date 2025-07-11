using GodApi.Domain.Services.Storage;
using GodApi.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Linq;

namespace GodApi.Infrastructure.Extensions;

/// <summary>
/// 文件存储服务扩展
/// </summary>
public static class FileStorageExtensions
{
    /// <summary>
    /// 添加文件存储服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configuration">配置</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddFileStorage(this IServiceCollection services, IConfiguration configuration)
    {
        // 配置文件存储选项
        services.Configure<FileStorageOptions>(options => 
        {
            var section = configuration.GetSection("FileStorage");
            foreach (var child in section.GetChildren())
            {
                if (child.Key == "AllowedFileTypes")
                {
                    var allowedTypes = child.GetChildren().Select(c => c.Value).ToArray();
                    options.AllowedFileTypes = allowedTypes;
                }
                else if (child.Key == "FileSizeLimit")
                {
                    if (long.TryParse(child.Value, out var sizeLimit))
                    {
                        options.FileSizeLimit = sizeLimit;
                    }
                }
                else if (child.Key == "StorageType")
                {
                    options.StorageType = child.Value;
                }
                else if (child.Key == "LocalRootPath")
                {
                    options.LocalRootPath = child.Value;
                }
                else if (child.Key == "UseRelativePath")
                {
                    if (bool.TryParse(child.Value, out var useRelative))
                    {
                        options.UseRelativePath = useRelative;
                    }
                }
                else if (child.Key == "BaseUrl")
                {
                    options.BaseUrl = child.Value;
                }
            }
        });
        
        // 注册本地文件存储服务
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        
        // 将来可以添加其他存储服务的实现，如Azure、AWS等
        
        return services;
    }
} 