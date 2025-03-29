using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Routes.DTOs;
using GodApi.Application.Routes.Interfaces;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services;

namespace GodApi.Application.Routes.Services;

/// <summary>
/// 自定义路由应用服务实现
/// </summary>
public class CustomRouteService : ICustomRouteService
{
    private readonly ICustomRouteRepository _customRouteRepository;
    private readonly IRouteTemplateRepository _routeTemplateRepository;
    private readonly IRouteReviewRepository _routeReviewRepository;
    private readonly IResourceQuotaService _resourceQuotaService;

    /// <summary>
    /// 构造函数
    /// </summary>
    public CustomRouteService(
        ICustomRouteRepository customRouteRepository,
        IRouteTemplateRepository routeTemplateRepository,
        IRouteReviewRepository routeReviewRepository,
        IResourceQuotaService resourceQuotaService)
    {
        _customRouteRepository = customRouteRepository ?? throw new ArgumentNullException(nameof(customRouteRepository));
        _routeTemplateRepository = routeTemplateRepository ?? throw new ArgumentNullException(nameof(routeTemplateRepository));
        _routeReviewRepository = routeReviewRepository ?? throw new ArgumentNullException(nameof(routeReviewRepository));
        _resourceQuotaService = resourceQuotaService ?? throw new ArgumentNullException(nameof(resourceQuotaService));
    }

    /// <summary>
    /// 创建自定义路由
    /// </summary>
    public async Task<Guid> CreateCustomRouteAsync(
        Guid userId,
        string name,
        string path,
        string target,
        string description,
        List<RouteParameterDto> parameters,
        string responseType,
        string responseTemplate,
        CancellationToken cancellationToken = default)
    {
        // 检查路径是否已存在
        var pathExists = await _customRouteRepository.PathExistsAsync(userId, path);
        if (pathExists)
        {
            throw new InvalidOperationException($"路径 {path} 已存在");
        }

        // 检查用户配额
        var hasQuota = await _resourceQuotaService.HasSufficientCustomRouteQuotaAsync(userId, cancellationToken);
        if (!hasQuota)
        {
            throw new InvalidOperationException("自定义路由配额不足");
        }

        // 创建自定义路由
        var customRoute = new CustomRoute(
            userId,
            name,
            path,
            target,
            description,
            responseType,
            responseTemplate,
            true // 默认需要审核
        );

        // 添加参数
        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                customRoute.AddParameter(
                    param.Name,
                    param.Description,
                    param.IsRequired,
                    param.DefaultValue,
                    param.ValidationRule
                );
            }
        }

        // 保存路由
        await _customRouteRepository.AddAsync(customRoute);

        // 消耗配额
        await _resourceQuotaService.ConsumeCustomRouteQuotaAsync(userId, cancellationToken);

        return customRoute.Id;
    }

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    public async Task<bool> UpdateCustomRouteAsync(
        Guid id,
        Guid userId,
        string name,
        string path,
        string target,
        string description,
        List<RouteParameterDto> parameters,
        string responseType,
        string responseTemplate,
        CancellationToken cancellationToken = default)
    {
        // 获取路由
        var route = await _customRouteRepository.GetByIdAsync(id);
        if (route == null)
        {
            throw new InvalidOperationException($"路由 {id} 不存在");
        }

        // 检查所有权
        if (route.UserId != userId)
        {
            throw new InvalidOperationException("无权操作此路由");
        }

        // 检查路径是否已存在（如果路径有变化）
        if (path != route.Path)
        {
            var pathExists = await _customRouteRepository.PathExistsAsync(userId, path);
            if (pathExists)
            {
                throw new InvalidOperationException($"路径 {path} 已存在");
            }
        }

        // 更新路由
        route.Update(
            name,
            path,
            target,
            description,
            responseType,
            responseTemplate,
            true // 默认需要审核
        );

        // 清除并重新添加参数
        route.ClearParameters();
        if (parameters != null)
        {
            foreach (var param in parameters)
            {
                route.AddParameter(
                    param.Name,
                    param.Description,
                    param.IsRequired,
                    param.DefaultValue,
                    param.ValidationRule
                );
            }
        }

        // 保存路由
        _customRouteRepository.Update(route);

        return true;
    }

    /// <summary>
    /// 获取自定义路由详情
    /// </summary>
    public async Task<CustomRouteDto> GetCustomRouteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var route = await _customRouteRepository.GetByIdAsync(id);
        if (route == null)
        {
            return null;
        }

        return MapToDto(route);
    }

    /// <summary>
    /// 获取用户的所有自定义路由
    /// </summary>
    public async Task<List<CustomRouteDto>> GetCustomRoutesByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var routes = await _customRouteRepository.GetByUserIdAsync(userId);
        return routes?.Select(MapToDto).ToList() ?? new List<CustomRouteDto>();
    }

    /// <summary>
    /// 激活自定义路由
    /// </summary>
    public async Task<bool> ActivateCustomRouteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var route = await _customRouteRepository.GetByIdAsync(id);
        if (route == null)
        {
            throw new InvalidOperationException($"路由 {id} 不存在");
        }

        if (route.UserId != userId)
        {
            throw new InvalidOperationException("无权操作此路由");
        }

        // 检查是否已审核通过
        if (!route.IsApproved)
        {
            throw new InvalidOperationException("路由尚未审核通过，无法激活");
        }

        route.Activate();
        _customRouteRepository.Update(route);

        return true;
    }

    /// <summary>
    /// 禁用自定义路由
    /// </summary>
    public async Task<bool> DeactivateCustomRouteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var route = await _customRouteRepository.GetByIdAsync(id);
        if (route == null)
        {
            throw new InvalidOperationException($"路由 {id} 不存在");
        }

        if (route.UserId != userId)
        {
            throw new InvalidOperationException("无权操作此路由");
        }

        route.Deactivate();
        _customRouteRepository.Update(route);

        return true;
    }

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    public async Task<bool> DeleteCustomRouteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var route = await _customRouteRepository.GetByIdAsync(id);
        if (route == null)
        {
            throw new InvalidOperationException($"路由 {id} 不存在");
        }

        if (route.UserId != userId)
        {
            throw new InvalidOperationException("无权操作此路由");
        }

        // 删除路由
        _customRouteRepository.Remove(route);

        // 释放配额
        await _resourceQuotaService.ReleaseCustomRouteQuotaAsync(userId, cancellationToken);

        return true;
    }

    /// <summary>
    /// 获取路由模板列表
    /// </summary>
    public async Task<List<RouteTemplateDto>> GetRouteTemplatesAsync(CancellationToken cancellationToken = default)
    {
        var templates = await _routeTemplateRepository.GetAllAsync();
        return templates?.Select(MapToDto).ToList() ?? new List<RouteTemplateDto>();
    }

    /// <summary>
    /// 验证自定义路由参数
    /// </summary>
    public async Task<RouteValidationResultDto> ValidateRouteParametersAsync(
        Guid routeId,
        Dictionary<string, string> parameters,
        CancellationToken cancellationToken = default)
    {
        var route = await _customRouteRepository.GetByIdAsync(routeId);
        if (route == null)
        {
            throw new InvalidOperationException($"路由 {routeId} 不存在");
        }

        var errors = route.ValidateRequestParameters(parameters);

        if (errors.Count > 0)
        {
            return RouteValidationResultDto.Fail(errors);
        }

        return RouteValidationResultDto.Success();
    }

    /// <summary>
    /// 创建路由审核请求
    /// </summary>
    public async Task<Guid> CreateRouteReviewRequestAsync(
        Guid routeId,
        Guid userId,
        string note,
        CancellationToken cancellationToken = default)
    {
        var route = await _customRouteRepository.GetByIdAsync(routeId);
        if (route == null)
        {
            throw new InvalidOperationException($"路由 {routeId} 不存在");
        }

        if (route.UserId != userId)
        {
            throw new InvalidOperationException("无权操作此路由");
        }

        // 创建审核请求
        var review = new RouteReview(routeId, userId, note);

        // 保存审核请求
        await _routeReviewRepository.AddAsync(review);

        return review.Id;
    }

    /// <summary>
    /// 获取待审核的路由列表
    /// </summary>
    public async Task<List<RouteReviewDto>> GetPendingRouteReviewsAsync(CancellationToken cancellationToken = default)
    {
        var pendingReviews = await _routeReviewRepository.GetPendingReviewsAsync(cancellationToken);
        var result = new List<RouteReviewDto>();

        foreach (var review in pendingReviews)
        {
            var route = await _customRouteRepository.GetByIdAsync(review.RouteId);
            var dto = MapToReviewDto(review);

            if (route != null)
            {
                dto.RouteName = route.Name;
                // 注意：这里可以添加获取用户名的逻辑，但需要用户仓储
                // dto.UserName = await _userRepository.GetUserNameAsync(review.UserId);
            }

            result.Add(dto);
        }

        return result;
    }

    /// <summary>
    /// 批准路由审核
    /// </summary>
    public async Task<bool> ApproveRouteReviewAsync(
        Guid reviewId,
        Guid reviewerId,
        string comment,
        CancellationToken cancellationToken = default)
    {
        var review = await _routeReviewRepository.GetByIdAsync(reviewId);
        if (review == null)
        {
            throw new InvalidOperationException($"审核请求 {reviewId} 不存在");
        }

        // 检查权限，这里可以添加审核员权限检查的逻辑
        // 例如：await _userPermissionService.CanReviewRouteAsync(reviewerId)

        try
        {
            // 更新审核状态
            review.Approve(reviewerId, comment);

            // 更新路由的审核状态
            var route = await _customRouteRepository.GetByIdAsync(review.RouteId);
            if (route != null)
            {
                route.UpdateReviewStatus(RouteReviewStatus.Approved);
                _customRouteRepository.Update(route);
            }

            // 保存审核结果
            _routeReviewRepository.Update(review);

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"批准审核请求失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 拒绝路由审核
    /// </summary>
    public async Task<bool> RejectRouteReviewAsync(
        Guid reviewId,
        Guid reviewerId,
        string comment,
        CancellationToken cancellationToken = default)
    {
        var review = await _routeReviewRepository.GetByIdAsync(reviewId);
        if (review == null)
        {
            throw new InvalidOperationException($"审核请求 {reviewId} 不存在");
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new ArgumentException("拒绝审核必须提供审核意见", nameof(comment));
        }

        // 检查权限，这里可以添加审核员权限检查的逻辑
        // 例如：await _userPermissionService.CanReviewRouteAsync(reviewerId)

        try
        {
            // 更新审核状态
            review.Reject(reviewerId, comment);

            // 更新路由的审核状态
            var route = await _customRouteRepository.GetByIdAsync(review.RouteId);
            if (route != null)
            {
                route.UpdateReviewStatus(RouteReviewStatus.Rejected);
                _customRouteRepository.Update(route);
            }

            // 保存审核结果
            _routeReviewRepository.Update(review);

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"拒绝审核请求失败: {ex.Message}", ex);
        }
    }

    // 私有辅助方法

    /// <summary>
    /// 将实体映射为DTO
    /// </summary>
    private CustomRouteDto MapToDto(CustomRoute route)
    {
        if (route == null) return null;

        return new CustomRouteDto
        {
            Id = route.Id,
            UserId = route.UserId,
            Name = route.Name,
            Path = route.Path,
            Target = route.Target,
            Description = route.Description,
            IsActive = route.IsActive,
            Parameters = route.Parameters?.Select(p => new RouteParameterDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                IsRequired = p.IsRequired,
                DefaultValue = p.DefaultValue,
                ValidationRule = p.ValidationRule
            }).ToList() ?? new List<RouteParameterDto>(),
            ResponseType = route.ResponseType,
            ResponseTemplate = route.ResponseTemplate,
            CreatedAt = route.CreatedAt,
            UpdatedAt = route.UpdatedAt,
            IsApproved = route.IsApproved,
            ReviewStatus = route.ReviewStatus.ToString()
        };
    }

    /// <summary>
    /// 将实体映射为DTO
    /// </summary>
    private RouteTemplateDto MapToDto(RouteTemplate template)
    {
        if (template == null) return null;

        return new RouteTemplateDto
        {
            Id = template.Id,
            Name = template.Name,
            Description = template.Description,
            PathPattern = template.PathPattern,
            TargetType = template.TargetType,
            DefaultResponseType = template.DefaultResponseType,
            DefaultResponseTemplate = template.DefaultResponseTemplate,
            Parameters = template.Parameters?.Select(p => new RouteParameterDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                IsRequired = p.IsRequired,
                DefaultValue = p.DefaultValue,
                ValidationRule = p.ValidationRule
            }).ToList() ?? new List<RouteParameterDto>(),
            RequiresReview = template.RequiresReview,
            CreatedAt = template.CreatedAt
        };
    }

    /// <summary>
    /// 将审核实体映射为DTO
    /// </summary>
    private RouteReviewDto MapToReviewDto(RouteReview review)
    {
        if (review == null) return null;

        return new RouteReviewDto
        {
            Id = review.Id,
            RouteId = review.RouteId,
            UserId = review.UserId,
            ReviewerId = review.ReviewerId,
            Status = review.Status,
            RequestNote = review.RequestNote,
            ReviewComment = review.ReviewComment,
            RequestedAt = review.RequestedAt,
            ReviewedAt = review.ReviewedAt
        };
    }
}