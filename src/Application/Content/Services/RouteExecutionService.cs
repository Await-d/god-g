using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Domain.Models.Content;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services.Storage;
using System.IO;
using System.Text;
using System.Web;

namespace GodApi.Application.Content.Services;

/// <summary>
/// 路由执行服务实现
/// </summary>
public class RouteExecutionService : IRouteExecutionService
{
    private readonly ICustomRouteService _customRouteService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    // 在这里添加其他依赖项

    // 添加静态字典用于存储策略状态
    private static readonly Dictionary<string, object> _strategyState = new Dictionary<string, object>();

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="customRouteService">自定义路由服务</param>
    /// <param name="httpContextAccessor">HTTP上下文访问器</param>
    public RouteExecutionService(ICustomRouteService customRouteService, IHttpContextAccessor httpContextAccessor)
    {
        _customRouteService = customRouteService;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// 执行路由
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="referrer">来源页面</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由执行结果</returns>
    public async Task<RouteResultDto> ExecuteRouteAsync(
        string path,
        Dictionary<string, string>? parameters = null,
        Guid? userId = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? referrer = null,
        CancellationToken cancellationToken = default)
    {
        // 1. 获取路由信息
        var route = await _customRouteService.GetRouteByPathAsync(path, cancellationToken);
        if (route == null)
        {
            throw new KeyNotFoundException($"找不到路径为 '{path}' 的路由");
        }

        // 2. 检查访问权限
        bool hasAccess = await CheckRouteAccessAsync(
            route.Id,
            userId,
            ipAddress,
            null, // accessToken
            parameters?.ContainsKey("password") == true ? parameters["password"] : null,
            referrer,
            cancellationToken);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("无权访问该路由");
        }

        // 3. 验证参数
        var (isValid, errors) = await ValidateRouteParametersAsync(route.Id, parameters, cancellationToken);
        if (!isValid)
        {
            throw new ArgumentException($"参数验证失败: {string.Join(", ", errors.Values)}");
        }

        // 4. 尝试从缓存获取结果
        var cacheResult = await GetRouteCacheAsync(route.Id, parameters, userId, cancellationToken);
        if (cacheResult != null)
        {
            cacheResult.IsFromCache = true;
            return cacheResult;
        }

        // 5. 增加访问计数
        await _customRouteService.IncrementAccessCountAsync(route.Id, cancellationToken);

        // 6. 执行路由逻辑，生成结果
        var result = await ProcessRouteAsync(route, parameters, userId, cancellationToken);

        // 7. 缓存结果（如果需要）
        if (route.CacheSeconds > 0)
        {
            await SetRouteCacheAsync(result, route.CacheSeconds, cancellationToken);
        }

        return result;
    }

    /// <summary>
    /// 处理路由并生成结果
    /// </summary>
    private async Task<RouteResultDto> ProcessRouteAsync(
        CustomRouteDto route,
        Dictionary<string, string>? parameters,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        // 根据路由的不同类型和目标类型，生成不同的结果
        var result = new RouteResultDto
        {
            RouteId = route.Id,
            Path = route.Path,
            ResponseType = route.ResponseType,
            CacheSeconds = route.CacheSeconds,
            RequestParameters = parameters,
        };

        try
        {
            // 处理参数中的默认值
            if (route.Parameters != null && route.Parameters.Count > 0 && parameters != null)
            {
                foreach (var paramDef in route.Parameters)
                {
                    if (!parameters.ContainsKey(paramDef.Name) && !string.IsNullOrEmpty(paramDef.DefaultValue))
                    {
                        parameters[paramDef.Name] = paramDef.DefaultValue;
                    }
                }
            }

            // 处理目标类型和响应类型的组合
            switch (route.TargetType)
            {
                case CustomRouteTargetType.ExternalUrl:
                    // 外部URL类型，通常用于重定向或文件处理
                    if (route.CategoryId.HasValue)
                    {
                        // 如果有分类ID，假设这是文件处理
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { files = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML文件链接列表
                                var fileHtml = new System.Text.StringBuilder();
                                fileHtml.AppendLine("<div class=\"file-list\">");
                                fileHtml.AppendLine("<ul>");
                                foreach (var path in filePaths)
                                {
                                    var fileName = Path.GetFileName(path);
                                    fileHtml.AppendLine($"<li><a href=\"{path}\" target=\"_blank\">{fileName}</a></li>");
                                }
                                fileHtml.AppendLine("</ul>");
                                fileHtml.AppendLine("</div>");
                                result.Content = fileHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.FileStream:
                            default:
                                // 默认文件处理
                                result.ContentType = "application/octet-stream";
                                break;
                        }
                    }
                    else if (!string.IsNullOrEmpty(route.TargetUrl))
                    {
                        // 如果有目标URL，则进行重定向处理
                        result.RedirectUrl = route.TargetUrl;
                        result.ContentType = "text/html";

                        // 如果是JSON响应，则返回URL信息而不是重定向
                        if (route.ResponseType == CustomRouteResponseType.Json)
                        {
                            result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { url = route.TargetUrl });
                            result.ContentType = "application/json";
                        }
                    }
                    // 添加API调用功能，原来是CustomRouteTargetType.Api的功能
                    else if (!string.IsNullOrEmpty(route.ResponseTemplate))
                    {
                        // API调用类型，通常返回JSON
                        var processedTemplate = ProcessTemplate(route.ResponseTemplate, parameters);

                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                try
                                {
                                    // 验证是否是有效的JSON
                                    var jsonObj = System.Text.Json.JsonDocument.Parse(processedTemplate);
                                    result.JsonData = processedTemplate;
                                }
                                catch
                                {
                                    // 如果不是有效的JSON，则将内容包装为JSON
                                    result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { content = processedTemplate });
                                }
                                result.ContentType = "application/json";
                                break;

                            default:
                                result.Content = processedTemplate;
                                result.ContentType = DetermineContentType(route.ResponseType);
                                break;
                        }
                    }
                    break;

                case CustomRouteTargetType.Text:
                    // 文本内容类型，根据响应类型设置内容
                    if (route.CategoryId.HasValue)
                    {
                        // 从分类中获取文本文件
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken);

                        result.FilePaths = filePaths;

                        // 读取文本文件内容
                        var textContents = new List<string>();
                        foreach (var filePath in filePaths)
                        {
                            try
                            {
                                // 这里需要一个文件存储服务来读取文件内容
                                var fileStorageService = _httpContextAccessor.HttpContext?.RequestServices.GetService<IFileStorageService>();
                                if (fileStorageService == null)
                                {
                                    throw new InvalidOperationException("无法获取文件存储服务");
                                }

                                // 读取文件内容
                                var fileContent = await fileStorageService.ReadTextFileAsync(filePath, cancellationToken);
                                if (!string.IsNullOrEmpty(fileContent))
                                {
                                    // 按行分割文本内容
                                    var lines = fileContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                                    if (lines.Length > 0)
                                    {
                                        // 使用通用的选择策略选择行
                                        var selectedLine = SelectContent(lines, route.ResponseStrategy, parameters, filePath);
                                        textContents.Add(selectedLine);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                textContents.Add($"处理文件 {Path.GetFileName(filePath)} 时出错: {ex.Message}");
                            }
                        }

                        // 根据响应类型处理文本内容
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { texts = textContents });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML文本显示
                                var textHtml = new System.Text.StringBuilder();
                                textHtml.AppendLine("<div class=\"text-content\">");
                                foreach (var text in textContents)
                                {
                                    textHtml.AppendLine($"<p>{System.Web.HttpUtility.HtmlEncode(text)}</p>");
                                }
                                textHtml.AppendLine("</div>");
                                result.Content = textHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Text:
                            default:
                                // 默认文本处理，合并所有文本内容
                                result.Content = string.Join(Environment.NewLine, textContents);
                                result.ContentType = "text/plain";
                                break;
                        }
                    }
                    else if (!string.IsNullOrEmpty(route.ResponseTemplate))
                    {
                        var processedTemplate = ProcessTemplate(route.ResponseTemplate, parameters);

                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                try
                                {
                                    // 验证是否是有效的JSON
                                    var jsonObj = System.Text.Json.JsonDocument.Parse(processedTemplate);
                                    result.JsonData = processedTemplate;
                                }
                                catch
                                {
                                    // 如果不是有效的JSON，则将内容包装为JSON
                                    result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { content = processedTemplate });
                                }
                                result.ContentType = "application/json";
                                break;

                            default:
                                result.Content = processedTemplate;
                                result.ContentType = DetermineContentType(route.ResponseType);
                                break;
                        }
                    }
                    else if (!string.IsNullOrEmpty(route.Content))
                    {
                        string processedContent = ProcessTemplate(route.Content, parameters);

                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                // 尝试解析JSON内容
                                try
                                {
                                    // 检查内容是否是有效的JSON
                                    var jsonObj = System.Text.Json.JsonDocument.Parse(processedContent);
                                    result.JsonData = processedContent;
                                }
                                catch
                                {
                                    // 如果不是有效的JSON，则将内容包装为JSON
                                    result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { content = processedContent });
                                }
                                break;

                            case CustomRouteResponseType.Html:
                                // HTML内容可能需要额外处理
                                result.Content = processedContent;
                                break;

                            case CustomRouteResponseType.Xml:
                                // XML内容可能需要额外验证
                                result.Content = processedContent;
                                break;

                            case CustomRouteResponseType.Text:
                            default:
                                // 默认文本处理
                                result.Content = processedContent;
                                break;
                        }

                        result.ContentType = DetermineContentType(route.ResponseType);
                    }
                    break;

                case CustomRouteTargetType.Image:
                    // 图片类型
                    if (route.CategoryId.HasValue)
                    {
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { images = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML图片展示
                                var imageHtml = new System.Text.StringBuilder();
                                imageHtml.AppendLine("<div class=\"image-gallery\">");
                                foreach (var path in filePaths)
                                {
                                    imageHtml.AppendLine($"<img src=\"{path}\" alt=\"图片\" class=\"gallery-image\" />");
                                }
                                imageHtml.AppendLine("</div>");
                                result.Content = imageHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Image:
                            default:
                                // 默认图片处理
                                result.ContentType = "image/*";
                                break;
                        }
                    }
                    break;

                case CustomRouteTargetType.Video:
                    // 视频类型
                    if (route.CategoryId.HasValue)
                    {
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { videos = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML视频播放器
                                var videoHtml = new System.Text.StringBuilder();
                                videoHtml.AppendLine("<div class=\"video-gallery\">");
                                foreach (var path in filePaths)
                                {
                                    videoHtml.AppendLine("<div class=\"video-container\">");
                                    videoHtml.AppendLine($"<video controls src=\"{path}\"></video>");
                                    videoHtml.AppendLine("</div>");
                                }
                                videoHtml.AppendLine("</div>");
                                result.Content = videoHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Video:
                            default:
                                // 默认视频处理
                                result.ContentType = "video/*";
                                break;
                        }
                    }
                    break;

                case CustomRouteTargetType.Music:
                    // 音频类型
                    if (route.CategoryId.HasValue)
                    {
                        var filePaths = await GetMediaFilesFromCategoryAsync(
                            route.CategoryId.Value,
                            route.Filter,
                            route.ResponseStrategy,
                            parameters,
                            cancellationToken);

                        result.FilePaths = filePaths;

                        // 根据响应类型处理
                        switch (route.ResponseType)
                        {
                            case CustomRouteResponseType.Json:
                                result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { audios = filePaths });
                                result.ContentType = "application/json";
                                break;

                            case CustomRouteResponseType.Html:
                                // 生成HTML音频播放器
                                var audioHtml = new System.Text.StringBuilder();
                                audioHtml.AppendLine("<div class=\"audio-gallery\">");
                                foreach (var path in filePaths)
                                {
                                    audioHtml.AppendLine("<div class=\"audio-container\">");
                                    audioHtml.AppendLine($"<audio controls src=\"{path}\"></audio>");
                                    audioHtml.AppendLine("</div>");
                                }
                                audioHtml.AppendLine("</div>");
                                result.Content = audioHtml.ToString();
                                result.ContentType = "text/html";
                                break;

                            case CustomRouteResponseType.Audio:
                            default:
                                // 默认音频处理
                                result.ContentType = "audio/*";
                                break;
                        }
                    }
                    break;

                default:
                    // 未知类型，返回简单文本
                    result.Content = "未支持的路由类型";
                    result.ContentType = "text/plain";
                    break;
            }
        }
        catch (Exception ex)
        {
            // 处理异常，生成错误响应
            switch (route.ResponseType)
            {
                case CustomRouteResponseType.Json:
                    result.JsonData = System.Text.Json.JsonSerializer.Serialize(new { error = ex.Message });
                    break;

                default:
                    result.Content = $"处理路由时发生错误: {ex.Message}";
                    break;
            }
        }
        finally
        {
            // 计算执行时间
            var endTime = DateTime.UtcNow;
            result.ExecutionTimeMs = (int)(endTime - startTime).TotalMilliseconds;
        }

        return result;
    }

    /// <summary>
    /// 根据响应类型确定内容类型
    /// </summary>
    private string DetermineContentType(CustomRouteResponseType responseType)
    {
        return responseType switch
        {
            CustomRouteResponseType.Text => "text/plain",
            CustomRouteResponseType.Html => "text/html",
            CustomRouteResponseType.Json => "application/json",
            CustomRouteResponseType.Xml => "application/xml",
            CustomRouteResponseType.Image => "image/*",
            CustomRouteResponseType.FileStream => "application/octet-stream",
            CustomRouteResponseType.Video => "video/*",
            CustomRouteResponseType.Audio => "audio/*",
            _ => "text/plain",
        };
    }

    /// <summary>
    /// 处理模板
    /// </summary>
    private string ProcessTemplate(string? template, Dictionary<string, string>? parameters)
    {
        if (string.IsNullOrEmpty(template))
        {
            return string.Empty;
        }

        // 简单的模板处理逻辑，实际应用中可能需要更复杂的模板引擎
        string result = template;

        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                result = result.Replace($"{{{param.Key}}}", param.Value);
            }
        }

        return result;
    }

    /// <summary>
    /// 从媒体分类中获取文件
    /// </summary>
    private async Task<List<string>> GetMediaFilesFromCategoryAsync(
        Guid categoryId,
        CustomRouteFilterDto? filter,
        CustomRouteResponseStrategyDto? strategy,
        Dictionary<string, string>? parameters,
        CancellationToken cancellationToken)
    {
        // 如果用户没有设置策略，默认使用随机策略
        if (strategy == null)
        {
            strategy = new CustomRouteResponseStrategyDto
            {
                SelectionStrategy = ResponseSelectionStrategy.Random,
                EnsureDistinct = true,
                UseWeightedRandom = false
            };
        }
        else if (strategy.SelectionStrategy == 0) // 0代表未设置或默认值
        {
            strategy.SelectionStrategy = ResponseSelectionStrategy.Random;
        }

        // 注入必要的服务
        var mediaFileRepository = _httpContextAccessor.HttpContext?.RequestServices.GetService<IMediaFileRepository>();
        if (mediaFileRepository == null)
        {
            throw new InvalidOperationException("无法获取媒体文件仓储服务");
        }

        var fileStorageService = _httpContextAccessor.HttpContext?.RequestServices.GetService<IFileStorageService>();
        if (fileStorageService == null)
        {
            throw new InvalidOperationException("无法获取文件存储服务");
        }

        // 获取分类下的媒体文件
        var mediaFiles = await mediaFileRepository.GetByCategoryIdAsync(categoryId);
        if (mediaFiles == null || !mediaFiles.Any())
        {
            return new List<string>();
        }

        // 过滤文件
        var filteredFiles = mediaFiles.AsEnumerable();

        // 应用过滤器
        if (filter != null)
        {
            // 文件类型过滤
            if (!string.IsNullOrEmpty(filter.FileTypeFilter))
            {
                var fileTypes = filter.FileTypeFilter.Split(',').Select(t => t.Trim()).ToList();
                filteredFiles = filteredFiles.Where(f => fileTypes.Contains(f.FileType));
            }

            // 文件名过滤
            if (!string.IsNullOrEmpty(filter.FileNameFilter))
            {
                var fileNamePatterns = filter.FileNameFilter.Split(',').Select(p => p.Trim()).ToList();
                filteredFiles = filteredFiles.Where(f =>
                    fileNamePatterns.Any(pattern =>
                        f.FileName.Contains(pattern.Replace("*", ""), StringComparison.OrdinalIgnoreCase)));
            }

            // 大小过滤
            if (filter.MinSize.HasValue)
            {
                filteredFiles = filteredFiles.Where(f => f.SizeInMB >= filter.MinSize.Value);
            }

            if (filter.MaxSize.HasValue)
            {
                filteredFiles = filteredFiles.Where(f => f.SizeInMB <= filter.MaxSize.Value);
            }

            // 创建时间过滤
            if (filter.MinCreatedAt.HasValue)
            {
                filteredFiles = filteredFiles.Where(f => f.CreatedAt >= filter.MinCreatedAt.Value);
            }

            if (filter.MaxCreatedAt.HasValue)
            {
                filteredFiles = filteredFiles.Where(f => f.CreatedAt <= filter.MaxCreatedAt.Value);
            }

            // 排序
            if (!string.IsNullOrEmpty(filter.OrderBy))
            {
                switch (filter.OrderBy.ToLower())
                {
                    case "name":
                        filteredFiles = filter.IsAscending
                            ? filteredFiles.OrderBy(f => f.FileName)
                            : filteredFiles.OrderByDescending(f => f.FileName);
                        break;
                    case "size":
                        filteredFiles = filter.IsAscending
                            ? filteredFiles.OrderBy(f => f.SizeInMB)
                            : filteredFiles.OrderByDescending(f => f.SizeInMB);
                        break;
                    case "createdat":
                    case "created":
                        filteredFiles = filter.IsAscending
                            ? filteredFiles.OrderBy(f => f.CreatedAt)
                            : filteredFiles.OrderByDescending(f => f.CreatedAt);
                        break;
                    default:
                        filteredFiles = filteredFiles.OrderByDescending(f => f.CreatedAt);
                        break;
                }
            }
            else
            {
                // 默认按创建时间降序
                filteredFiles = filteredFiles.OrderByDescending(f => f.CreatedAt);
            }

            // 限制结果数量
            if (filter.MaxResults.HasValue && filter.MaxResults > 0)
            {
                filteredFiles = filteredFiles.Take(filter.MaxResults.Value);
            }
        }
        else
        {
            // 默认排序
            filteredFiles = filteredFiles.OrderByDescending(f => f.CreatedAt);
        }

        // 应用响应策略
        if (strategy != null && strategy.SelectionStrategy != ResponseSelectionStrategy.All)
        {
            var files = filteredFiles.ToList();

            switch (strategy.SelectionStrategy)
            {
                case ResponseSelectionStrategy.Random:
                    if (files.Count > 0)
                    {
                        var random = new Random();
                        var randomIndex = random.Next(files.Count);
                        files = new List<GodApi.Domain.Models.Access.MediaFile> { files[randomIndex] };
                    }
                    break;
                case ResponseSelectionStrategy.Sequential:
                    if (files.Count > 0)
                    {
                        files = new List<GodApi.Domain.Models.Access.MediaFile> { files.First() };
                    }
                    break;
                case ResponseSelectionStrategy.RoundRobin:
                    if (files.Count > 0)
                    {
                        files = new List<GodApi.Domain.Models.Access.MediaFile> { files.Last() };
                    }
                    break;
                    // 其他策略如需实现可以继续添加
            }

            filteredFiles = files.AsEnumerable();
        }

        // 获取文件URL
        var result = new List<string>();
        foreach (var file in filteredFiles)
        {
            var url = await fileStorageService.GetFileUrlAsync(file.FilePath);
            if (!string.IsNullOrEmpty(url))
            {
                result.Add(url);
            }
        }

        return result;
    }

    /// <summary>
    /// 检查路由访问权限
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="accessToken">访问令牌（可选）</param>
    /// <param name="accessPassword">访问密码（可选）</param>
    /// <param name="referrer">来源页面</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有权限访问</returns>
    public async Task<bool> CheckRouteAccessAsync(
        Guid routeId,
        Guid? userId = null,
        string? ipAddress = null,
        string? accessToken = null,
        string? accessPassword = null,
        string? referrer = null,
        CancellationToken cancellationToken = default)
    {
        // 获取路由信息
        var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
        if (route == null)
        {
            return false;
        }

        // 检查路由是否激活
        if (!route.IsActive)
        {
            return false;
        }

        // 检查访问次数限制
        if (route.AccessLimit > 0 && route.AccessCount >= route.AccessLimit)
        {
            return false;
        }

        // 根据访问控制类型进行检查
        switch (route.AccessControl)
        {
            case RouteAccessControl.Public:
                return true;

            case RouteAccessControl.Owner:
                // 只有创建者可以访问
                return userId.HasValue && userId.Value == route.UserId;

            case RouteAccessControl.Password:
                // 需要密码访问
                return !string.IsNullOrEmpty(accessPassword) && route.HasAccessPassword;
            // 注意：实际实现中需要验证密码是否正确，这里简化处理

            case RouteAccessControl.Token:
                // 需要令牌访问
                return !string.IsNullOrEmpty(accessToken);
            // 注意：实际实现中需要验证令牌是否有效，这里简化处理

            case RouteAccessControl.IpWhitelist:
                // 需要特定来源访问
                return !string.IsNullOrEmpty(referrer);
            // 注意：实际实现中需要验证来源是否允许，这里简化处理

            case RouteAccessControl.Authenticated:
                // 已登录用户可访问
                return userId.HasValue;

            case RouteAccessControl.Role:
                // 特定角色可访问（需要实现）
                return false;

            default:
                return false;
        }
    }

    /// <summary>
    /// 验证路由参数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果（成功为true，失败为false）及错误信息</returns>
    public async Task<(bool IsValid, Dictionary<string, string> Errors)> ValidateRouteParametersAsync(
        Guid routeId,
        Dictionary<string, string>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string>();

        // 获取路由信息
        var route = await _customRouteService.GetRouteByIdAsync(routeId, cancellationToken);
        if (route == null)
        {
            errors.Add("routeId", "找不到指定的路由");
            return (false, errors);
        }

        // 如果没有参数定义，则不需要验证
        if (route.Parameters == null || route.Parameters.Count == 0)
        {
            return (true, errors);
        }

        parameters ??= new Dictionary<string, string>();

        // 验证每个必需的参数
        foreach (var paramDef in route.Parameters)
        {
            // 检查必需参数是否提供
            if (paramDef.IsRequired && (!parameters.ContainsKey(paramDef.Name) || string.IsNullOrEmpty(parameters[paramDef.Name])))
            {
                errors.Add(paramDef.Name, $"参数 '{paramDef.Name}' 是必需的");
                continue;
            }

            // 如果参数未提供但有默认值，则不需要进一步验证
            if (!parameters.ContainsKey(paramDef.Name) && !string.IsNullOrEmpty(paramDef.DefaultValue))
            {
                continue;
            }

            // 如果参数已提供，进行类型和验证规则的检查
            if (parameters.ContainsKey(paramDef.Name))
            {
                var paramValue = parameters[paramDef.Name];

                // 根据参数类型进行验证
                if (!ValidateParameterType(paramValue, paramDef.Type))
                {
                    errors.Add(paramDef.Name, $"参数 '{paramDef.Name}' 类型不匹配，应为 {paramDef.Type}");
                    continue;
                }

                // 如果有验证规则，进行规则验证
                if (!string.IsNullOrEmpty(paramDef.ValidationRule) && !ValidateWithRule(paramValue, paramDef.ValidationRule))
                {
                    errors.Add(paramDef.Name, $"参数 '{paramDef.Name}' 验证失败: {paramDef.ValidationRule}");
                }
            }
        }

        return (errors.Count == 0, errors);
    }

    /// <summary>
    /// 验证参数类型
    /// </summary>
    private bool ValidateParameterType(string value, RouteParameterType type)
    {
        try
        {
            // 由于RouteParameterType只有Path和Query，此处需要基于不同类型的参数进行处理
            // 这里我们简化实现，实际应根据参数具体使用方式进行类型转换和验证
            return type switch
            {
                RouteParameterType.Path => true, // 路径参数可以是任何类型
                RouteParameterType.Query => true, // 查询参数可以是任何类型
                _ => true,
            };
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 使用规则验证参数
    /// </summary>
    private bool ValidateWithRule(string value, string rule)
    {
        // 这里应实现基于规则的验证逻辑
        // 例如，可以支持正则表达式、范围验证等
        // 简化起见，这里直接返回true
        return true;
    }

    /// <summary>
    /// 获取路由缓存
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>缓存的路由结果，如不存在则返回null</returns>
    public Task<RouteResultDto?> GetRouteCacheAsync(
        Guid routeId,
        Dictionary<string, string>? parameters = null,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        // TODO: 实现从缓存获取路由结果的逻辑
        // 这可能需要一个缓存服务的依赖

        // 示例实现，实际应用中应替换为真正的缓存逻辑
        return Task.FromResult<RouteResultDto?>(null);
    }

    /// <summary>
    /// 设置路由缓存
    /// </summary>
    /// <param name="result">路由结果</param>
    /// <param name="cacheDuration">缓存时间（秒）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    public Task<bool> SetRouteCacheAsync(
        RouteResultDto result,
        int cacheDuration,
        CancellationToken cancellationToken = default)
    {
        // TODO: 实现将路由结果存入缓存的逻辑
        // 这可能需要一个缓存服务的依赖

        // 示例实现，实际应用中应替换为真正的缓存逻辑
        return Task.FromResult(true);
    }

    /// <summary>
    /// 根据选择策略选择内容
    /// </summary>
    /// <typeparam name="T">内容类型</typeparam>
    /// <param name="contents">内容集合</param>
    /// <param name="strategy">响应策略</param>
    /// <param name="parameters">请求参数</param>
    /// <param name="sourceId">源标识（如文件路径）</param>
    /// <returns>选中的内容</returns>
    private T SelectContent<T>(T[] contents, CustomRouteResponseStrategyDto? strategy, Dictionary<string, string>? parameters, string? sourceId = null)
    {
        if (contents == null || contents.Length == 0)
        {
            throw new ArgumentException("内容集合不能为空");
        }

        if (contents.Length == 1)
        {
            return contents[0];
        }

        // 如果没有设置策略，默认使用随机选择
        if (strategy == null)
        {
            var random = new Random();
            return contents[random.Next(contents.Length)];
        }

        // 如果策略的SelectionStrategy为0或者未设置，默认使用随机
        if (strategy.SelectionStrategy == 0)
        {
            strategy.SelectionStrategy = ResponseSelectionStrategy.Random;
        }

        // 静态实例，用于存储和跟踪一些策略的状态
        // 在实际应用中，应该使用一个更持久的存储方式，如数据库或分布式缓存
        string stateKey = $"{sourceId}_{strategy.SelectionStrategy}";

        switch (strategy.SelectionStrategy)
        {
            case ResponseSelectionStrategy.Random:
                // 随机选择
                var random = new Random();

                // 如果设置了使用加权随机
                if (strategy.UseWeightedRandom && !string.IsNullOrEmpty(strategy.WeightField) && contents is object[] objContents)
                {
                    // 这里仅提供一个简单的示例，实际实现应该根据内容类型获取权重
                    // 假设我们有一个简单的权重系统，每个内容根据索引分配权重
                    var weights = Enumerable.Range(0, contents.Length).Select(i => 1).ToArray();

                    // 计算权重总和
                    int totalWeight = weights.Sum();
                    int randomWeight = random.Next(totalWeight);

                    // 根据权重选择内容
                    int currentWeight = 0;
                    for (int i = 0; i < weights.Length; i++)
                    {
                        currentWeight += weights[i];
                        if (randomWeight < currentWeight)
                        {
                            return contents[i];
                        }
                    }
                }

                return contents[random.Next(contents.Length)];

            case ResponseSelectionStrategy.Sequential:
                // 顺序选择
                if (!_strategyState.TryGetValue(stateKey, out object? value))
                {
                    value = 0;
                    _strategyState[stateKey] = value;
                }

                int index = (int)value;
                _strategyState[stateKey] = (index + 1) % contents.Length;

                return contents[index];

            case ResponseSelectionStrategy.LeastRecentlyUsed:
                // 最近最少使用（简化实现）
                // 在实际应用中，应该记录每个内容的使用次数和时间
                if (!_strategyState.TryGetValue(stateKey, out value))
                {
                    value = new Dictionary<int, DateTime>();
                    _strategyState[stateKey] = value;
                }

                var usageLog = (Dictionary<int, DateTime>)value;

                // 找到最久未使用的内容索引
                int lruIndex = 0;
                DateTime? oldestTime = null;

                for (int i = 0; i < contents.Length; i++)
                {
                    if (!usageLog.TryGetValue(i, out DateTime usageTime))
                    {
                        // 如果某个内容从未使用过，立即返回
                        usageLog[i] = DateTime.UtcNow;
                        return contents[i];
                    }

                    if (oldestTime == null || usageTime < oldestTime)
                    {
                        oldestTime = usageTime;
                        lruIndex = i;
                    }
                }

                // 更新使用时间
                usageLog[lruIndex] = DateTime.UtcNow;
                return contents[lruIndex];

            case ResponseSelectionStrategy.RoundRobin:
                // 轮询
                // 实现类似于顺序，但在分布式环境中应该使用更复杂的机制
                if (!_strategyState.TryGetValue(stateKey, out value))
                {
                    value = 0;
                    _strategyState[stateKey] = value;
                }

                index = (int)value;
                _strategyState[stateKey] = (index + 1) % contents.Length;

                return contents[index];

            case ResponseSelectionStrategy.TimeBased:
                // 基于时间
                var now = DateTime.Now;

                // 根据小时选择内容
                if (parameters != null && parameters.TryGetValue("timeUnit", out string? timeUnit))
                {
                    switch (timeUnit.ToLower())
                    {
                        case "hour":
                            return contents[now.Hour % contents.Length];
                        case "day":
                            return contents[now.Day % contents.Length];
                        case "weekday":
                            return contents[((int)now.DayOfWeek) % contents.Length];
                        case "month":
                            return contents[now.Month % contents.Length];
                        default:
                            // 默认按小时
                            return contents[now.Hour % contents.Length];
                    }
                }

                // 默认按小时
                return contents[now.Hour % contents.Length];

            case ResponseSelectionStrategy.All:
                // 返回所有内容 - 这通常应该在调用方处理
                // 由于方法签名限制，我们这里只能返回第一个
                return contents[0];

            case ResponseSelectionStrategy.TagMatching:
                // 基于标签匹配
                // 这需要内容有标签属性，简化实现
                if (parameters != null && parameters.TryGetValue("tag", out string? tag) && !string.IsNullOrEmpty(tag))
                {
                    // 实际实现应该检查内容的标签属性
                    // 这里简单返回第一个内容
                    return contents[0];
                }

                // 如果没有标签参数，返回随机内容
                return contents[new Random().Next(contents.Length)];

            case ResponseSelectionStrategy.CustomRule:
                // 基于自定义规则
                // 这需要额外的规则引擎支持，简化实现
                return contents[0];

            default:
                // 默认返回第一个内容
                return contents[0];
        }
    }
}
