using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.Interfaces;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Content.Services;

/// <summary>
/// 自定义路由服务实现
/// </summary>
public class CustomRouteService : ICustomRouteService
{
    private readonly ICustomRouteRepository _routeRepository;
    private readonly ILogger<CustomRouteService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routeRepository">路由仓储</param>
    /// <param name="logger">日志记录器</param>
    public CustomRouteService(
        ICustomRouteRepository routeRepository,
        ILogger<CustomRouteService> logger)
    {
        _routeRepository = routeRepository;
        _logger = logger;
    }

    /// <summary>
    /// 创建自定义路由
    /// </summary>
    public async Task<CustomRouteDto> CreateRouteAsync(
        Guid userId,
        CreateCustomRouteDto createDto,
        CancellationToken cancellationToken = default)
    {
        // 检查路径是否已存在
        if (await _routeRepository.PathExistsAsync(createDto.Path, cancellationToken: cancellationToken))
        {
            throw new ArgumentException($"路径 '{createDto.Path}' 已存在");
        }

        // 创建路由实体
        var route = new CustomRoute(
            createDto.Name,
            createDto.Path,
            createDto.ResponseType,
            createDto.TargetType,
            userId,
            createDto.AccessControl,
            createDto.CategoryId,
            createDto.TargetUrl,
            createDto.Content,
            createDto.ResponseTemplate,
            createDto.IsRandom,
            createDto.CacheSeconds,
            createDto.AccessPassword,
            createDto.AccessLimit,
            createDto.IsActive);

        // 添加参数
        if (createDto.Parameters != null)
        {
            foreach (var param in createDto.Parameters)
            {
                route.AddParameter(
                    param.Name,
                    param.Type,
                    param.DefaultValue,
                    param.IsRequired,
                    param.ValidationRule,
                    param.Description,
                    param.SortOrder);
            }
        }

        // 添加过滤器和响应策略
        if (createDto.Filter != null)
        {
            route.SetFilter(
                createDto.Filter.FileTypeFilter,
                createDto.Filter.FileNameFilter,
                createDto.Filter.TagFilter,
                createDto.Filter.MinSize,
                createDto.Filter.MaxSize,
                createDto.Filter.MinCreatedAt,
                createDto.Filter.MaxCreatedAt,
                createDto.Filter.MaxResults,
                createDto.Filter.OrderBy,
                createDto.Filter.IsAscending);
        }

        if (createDto.ResponseStrategy != null)
        {
            route.SetResponseStrategy(
                createDto.ResponseStrategy.SelectionStrategy,
                createDto.ResponseStrategy.EnsureDistinct,
                createDto.ResponseStrategy.UseWeightedRandom,
                createDto.ResponseStrategy.WeightField,
                createDto.ResponseStrategy.RotationIntervalSeconds,
                createDto.ResponseStrategy.CacheDurationSeconds,
                createDto.ResponseStrategy.CacheKey,
                createDto.ResponseStrategy.SupportPagination,
                createDto.ResponseStrategy.DefaultPageSize,
                createDto.ResponseStrategy.UsePopularityBased,
                createDto.ResponseStrategy.PopularityField,
                createDto.ResponseStrategy.TimeSpecificRules,
                createDto.ResponseStrategy.UseSeasonalRules,
                createDto.ResponseStrategy.SeasonalRulesConfig,
                createDto.ResponseStrategy.SessionSticky,
                createDto.ResponseStrategy.UserSticky);
        }

        // 保存到数据库
        await _routeRepository.AddAsync(route, cancellationToken);

        _logger.LogInformation("创建自定义路由成功: {RouteId}", route.Id);

        return MapToDto(route);
    }

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    public async Task<CustomRouteDto> UpdateRouteAsync(
        Guid id,
        Guid userId,
        UpdateCustomRouteDto updateDto,
        CancellationToken cancellationToken = default)
    {
        // 获取路由
        var route = await _routeRepository.GetCompleteByIdAsync(id, cancellationToken);
        if (route == null)
        {
            throw new KeyNotFoundException($"找不到ID为 '{id}' 的路由");
        }

        // 检查权限
        if (route.UserId != userId)
        {
            throw new UnauthorizedAccessException("无权更新此路由");
        }

        // 检查路径是否已存在
        if (await _routeRepository.PathExistsAsync(updateDto.Path, id, cancellationToken))
        {
            throw new ArgumentException($"路径 '{updateDto.Path}' 已存在");
        }

        // 更新基本信息
        route.Update(
            updateDto.Name,
            updateDto.Path,
            updateDto.ResponseType,
            updateDto.TargetType,
            updateDto.AccessControl,
            updateDto.CategoryId,
            updateDto.TargetUrl,
            updateDto.Content,
            updateDto.ResponseTemplate,
            updateDto.IsRandom,
            updateDto.CacheSeconds,
            updateDto.AccessPassword,
            updateDto.AccessLimit,
            updateDto.IsActive);

        // 更新参数
        if (updateDto.Parameters != null)
        {
            route.ClearParameters();
            foreach (var param in updateDto.Parameters)
            {
                route.AddParameter(
                    param.Name,
                    param.Type,
                    param.DefaultValue,
                    param.IsRequired,
                    param.ValidationRule,
                    param.Description,
                    param.SortOrder);
            }
        }

        // 更新过滤器和响应策略
        if (updateDto.Filter != null)
        {
            route.SetFilter(
                updateDto.Filter.FileTypeFilter,
                updateDto.Filter.FileNameFilter,
                updateDto.Filter.TagFilter,
                updateDto.Filter.MinSize,
                updateDto.Filter.MaxSize,
                updateDto.Filter.MinCreatedAt,
                updateDto.Filter.MaxCreatedAt,
                updateDto.Filter.MaxResults,
                updateDto.Filter.OrderBy,
                updateDto.Filter.IsAscending);
        }

        if (updateDto.ResponseStrategy != null)
        {
            route.SetResponseStrategy(
                updateDto.ResponseStrategy.SelectionStrategy,
                updateDto.ResponseStrategy.EnsureDistinct,
                updateDto.ResponseStrategy.UseWeightedRandom,
                updateDto.ResponseStrategy.WeightField,
                updateDto.ResponseStrategy.RotationIntervalSeconds,
                updateDto.ResponseStrategy.CacheDurationSeconds,
                updateDto.ResponseStrategy.CacheKey,
                updateDto.ResponseStrategy.SupportPagination,
                updateDto.ResponseStrategy.DefaultPageSize,
                updateDto.ResponseStrategy.UsePopularityBased,
                updateDto.ResponseStrategy.PopularityField,
                updateDto.ResponseStrategy.TimeSpecificRules,
                updateDto.ResponseStrategy.UseSeasonalRules,
                updateDto.ResponseStrategy.SeasonalRulesConfig,
                updateDto.ResponseStrategy.SessionSticky,
                updateDto.ResponseStrategy.UserSticky);
        }

        // 保存更改
        _routeRepository.Update(route);

        _logger.LogInformation("更新自定义路由成功: {RouteId}", route.Id);

        return MapToDto(route);
    }

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    public async Task<bool> DeleteRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        // 获取路由
        var route = await _routeRepository.GetByIdAsync(id, cancellationToken);
        if (route == null)
        {
            throw new KeyNotFoundException($"找不到ID为 '{id}' 的路由");
        }

        // 检查权限
        if (route.UserId != userId)
        {
            throw new UnauthorizedAccessException("无权删除此路由");
        }

        // 删除路由
        _routeRepository.Remove(route);

        _logger.LogInformation("删除自定义路由成功: {RouteId}", route.Id);

        return true;
    }

    /// <summary>
    /// 获取自定义路由详情
    /// </summary>
    public async Task<CustomRouteDto> GetRouteByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var route = await _routeRepository.GetCompleteByIdAsync(id, cancellationToken);
        if (route == null)
        {
            throw new KeyNotFoundException($"找不到ID为 '{id}' 的路由");
        }

        return MapToDto(route);
    }

    /// <summary>
    /// 根据路径获取自定义路由
    /// </summary>
    public async Task<CustomRouteDto> GetRouteByPathAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        var route = await _routeRepository.GetByPathAsync(path, cancellationToken: cancellationToken);
        if (route == null)
        {
            throw new KeyNotFoundException($"找不到路径为 '{path}' 的路由");
        }

        return MapToDto(route);
    }

    /// <summary>
    /// 获取用户的自定义路由列表
    /// </summary>
    public async Task<List<CustomRouteDto>> GetUserRoutesAsync(
        Guid userId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var routes = await _routeRepository.GetByUserIdAsync(userId, includeInactive, cancellationToken);
        return routes.Select(MapToDto).ToList();
    }

    /// <summary>
    /// 获取分类下的自定义路由列表
    /// </summary>
    public async Task<List<CustomRouteDto>> GetCategoryRoutesAsync(
        Guid categoryId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var routes = await _routeRepository.GetByCategoryIdAsync(categoryId, includeInactive, cancellationToken);
        return routes.Select(MapToDto).ToList();
    }

    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    public async Task<bool> PathExistsAsync(
        string path,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _routeRepository.PathExistsAsync(path, excludeId, cancellationToken);
    }

    /// <summary>
    /// 搜索自定义路由
    /// </summary>
    public async Task<(List<CustomRouteDto> Routes, int TotalCount)> SearchRoutesAsync(
        string? searchTerm = null,
        Guid? userId = null,
        CustomRouteResponseType? responseType = null,
        CustomRouteTargetType? targetType = null,
        Guid? categoryId = null,
        bool includeInactive = false,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var skip = (page - 1) * pageSize;
        var routes = await _routeRepository.SearchAsync(
            searchTerm,
            userId,
            responseType,
            targetType,
            categoryId,
            includeInactive,
            skip,
            pageSize,
            cancellationToken);

        var totalCount = await _routeRepository.CountAsync(
            searchTerm,
            userId,
            responseType,
            targetType,
            categoryId,
            includeInactive,
            cancellationToken);

        return (routes.Select(MapToDto).ToList(), totalCount);
    }

    /// <summary>
    /// 更新路由访问计数
    /// </summary>
    public async Task<bool> IncrementAccessCountAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var route = await _routeRepository.GetByIdAsync(id, cancellationToken);
        if (route == null)
        {
            return false;
        }

        route.IncrementAccessCount();
        _routeRepository.Update(route);

        _logger.LogInformation("增加访问次数成功: {RouteId}", route.Id);
        return true;
    }

    /// <summary>
    /// 重置路由访问计数
    /// </summary>
    public async Task<bool> ResetAccessCountAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var route = await _routeRepository.GetByIdAsync(id, cancellationToken);
        if (route == null)
        {
            return false;
        }

        if (route.UserId != userId)
        {
            throw new UnauthorizedAccessException("无权重置此路由的访问计数");
        }

        route.ResetAccessCount();
        _routeRepository.Update(route);

        _logger.LogInformation("重置访问次数成功: {RouteId}", route.Id);
        return true;
    }

    /// <summary>
    /// 激活路由
    /// </summary>
    public async Task<bool> ActivateRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var route = await _routeRepository.GetByIdAsync(id, cancellationToken);
        if (route == null)
        {
            return false;
        }

        if (route.UserId != userId)
        {
            throw new UnauthorizedAccessException("无权激活此路由");
        }

        route.Update(
            route.Name,
            route.Path,
            route.ResponseType,
            route.TargetType,
            route.AccessControl,
            route.CategoryId,
            route.TargetUrl,
            route.Content,
            route.ResponseTemplate,
            route.IsRandom,
            route.CacheSeconds,
            route.AccessPassword,
            route.AccessLimit,
            true); // 设置为激活状态

        _routeRepository.Update(route);

        _logger.LogInformation("激活路由成功: {RouteId}", route.Id);
        return true;
    }

    /// <summary>
    /// 禁用路由
    /// </summary>
    public async Task<bool> DeactivateRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var route = await _routeRepository.GetByIdAsync(id, cancellationToken);
        if (route == null)
        {
            return false;
        }

        if (route.UserId != userId)
        {
            throw new UnauthorizedAccessException("无权禁用此路由");
        }

        route.Update(
            route.Name,
            route.Path,
            route.ResponseType,
            route.TargetType,
            route.AccessControl,
            route.CategoryId,
            route.TargetUrl,
            route.Content,
            route.ResponseTemplate,
            route.IsRandom,
            route.CacheSeconds,
            route.AccessPassword,
            route.AccessLimit,
            false); // 设置为停用状态

        _routeRepository.Update(route);

        _logger.LogInformation("停用路由成功: {RouteId}", route.Id);
        return true;
    }

    /// <summary>
    /// 将路由实体映射为DTO
    /// </summary>
    private CustomRouteDto MapToDto(CustomRoute route)
    {
        return new CustomRouteDto
        {
            Id = route.Id,
            Name = route.Name,
            Path = route.Path,
            ResponseType = route.ResponseType,
            TargetType = route.TargetType,
            CategoryId = route.CategoryId,
            CategoryName = route.Category?.Name,
            TargetUrl = route.TargetUrl,
            Content = route.Content,
            IsRandom = route.IsRandom,
            CacheSeconds = route.CacheSeconds,
            IsActive = route.IsActive,
            UserId = route.UserId,
            UserName = route.User?.Username,
            AccessControl = route.AccessControl,
            HasAccessPassword = route.AccessPassword != null,
            AccessLimit = route.AccessLimit,
            AccessCount = route.AccessCount,
            Parameters = route.Parameters?.Select(p => new CustomRouteParameterDto
            {
                Id = p.Id,
                RouteId = p.RouteId,
                Name = p.Name,
                Type = p.Type,
                DefaultValue = p.DefaultValue,
                IsRequired = p.IsRequired,
                ValidationRule = p.ValidationRule,
                Description = p.Description,
                SortOrder = p.SortOrder
            }).ToList(),
            Filter = route.Filter != null ? new CustomRouteFilterDto
            {
                Id = route.Filter.Id,
                RouteId = route.Filter.RouteId,
                FileTypeFilter = route.Filter.FileTypeFilter,
                FileNameFilter = route.Filter.FileNameFilter,
                TagFilter = route.Filter.TagFilter,
                MinSize = route.Filter.MinSize,
                MaxSize = route.Filter.MaxSize,
                MinCreatedAt = route.Filter.MinCreatedAt,
                MaxCreatedAt = route.Filter.MaxCreatedAt,
                MaxResults = route.Filter.MaxResults,
                OrderBy = route.Filter.OrderBy,
                IsAscending = route.Filter.IsAscending
            } : null,
            ResponseStrategy = route.ResponseStrategy != null ? new CustomRouteResponseStrategyDto
            {
                Id = route.ResponseStrategy.Id,
                RouteId = route.ResponseStrategy.RouteId,
                SelectionStrategy = route.ResponseStrategy.SelectionStrategy,
                EnsureDistinct = route.ResponseStrategy.EnsureDistinct,
                UseWeightedRandom = route.ResponseStrategy.UseWeightedRandom,
                WeightField = route.ResponseStrategy.WeightField,
                RotationIntervalSeconds = route.ResponseStrategy.RotationIntervalSeconds,
                CacheDurationSeconds = route.ResponseStrategy.CacheDurationSeconds,
                CacheKey = route.ResponseStrategy.CacheKey,
                SupportPagination = route.ResponseStrategy.SupportPagination,
                DefaultPageSize = route.ResponseStrategy.DefaultPageSize,
                UsePopularityBased = route.ResponseStrategy.UsePopularityBased,
                PopularityField = route.ResponseStrategy.PopularityField,
                TimeSpecificRules = route.ResponseStrategy.TimeSpecificRules,
                UseSeasonalRules = route.ResponseStrategy.UseSeasonalRules,
                SeasonalRulesConfig = route.ResponseStrategy.SeasonalRulesConfig,
                SessionSticky = route.ResponseStrategy.SessionSticky,
                UserSticky = route.ResponseStrategy.UserSticky
            } : null,
            CreatedAt = route.CreatedAt,
            UpdatedAt = route.UpdatedAt
        };
    }
}
