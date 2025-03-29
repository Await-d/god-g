using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Application.Routes.DTOs;
using GodApi.Application.Routes.Interfaces;
using GodApi.Domain.Events;
using GodApi.Domain.Repositories;
using GodApi.Domain.Models.Route;
using Microsoft.Extensions.Logging;

namespace GodApi.Application.Routes.Services;

/// <summary>
/// 路由模板服务实现
/// </summary>
public class RouteTemplateService : IRouteTemplateService
{
    private readonly IRouteTemplateRepository _routeTemplateRepository;
    private readonly ILogger<RouteTemplateService> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routeTemplateRepository">路由模板仓储</param>
    /// <param name="logger">日志器</param>
    public RouteTemplateService(
        IRouteTemplateRepository routeTemplateRepository,
        ILogger<RouteTemplateService> logger)
    {
        _routeTemplateRepository = routeTemplateRepository ?? throw new ArgumentNullException(nameof(routeTemplateRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<List<RouteTemplateDto>> GetAllTemplatesAsync()
    {
        try
        {
            var templates = await _routeTemplateRepository.GetAllAsync();
            return templates.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取所有路由模板时发生错误");
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<RouteTemplateDto> GetTemplateByNameAsync(string name)
    {
        try
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("模板名称不能为空", nameof(name));
            }

            var template = await _routeTemplateRepository.GetByNameAsync(name);
            return template != null ? MapToDto(template) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取路由模板时发生错误，模板名称: {TemplateName}", name);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<string> CreateTemplateAsync(
        string name,
        string description,
        string pathPattern,
        string targetType,
        string defaultResponseType,
        string defaultResponseTemplate,
        List<RouteParameterDto> parameters)
    {
        try
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("模板名称不能为空", nameof(name));
            }

            if (string.IsNullOrEmpty(pathPattern))
            {
                throw new ArgumentException("路径模式不能为空", nameof(pathPattern));
            }

            var existingTemplate = await _routeTemplateRepository.GetByNameAsync(name);
            if (existingTemplate != null)
            {
                throw new InvalidOperationException($"已存在名称为 {name} 的路由模板");
            }

            var template = new RouteTemplate(
                name,
                description,
                pathPattern,
                targetType,
                defaultResponseType,
                defaultResponseTemplate);

            if (parameters != null && parameters.Any())
            {
                foreach (var paramDto in parameters)
                {
                    template.AddParameter(
                        paramDto.Name,
                        paramDto.Description,
                        paramDto.IsRequired,
                        paramDto.DefaultValue,
                        paramDto.ValidationRule);
                }
            }

            await _routeTemplateRepository.AddAsync(template);
            _logger.LogInformation("创建了新的路由模板，名称: {TemplateName}", name);

            return name;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建路由模板时发生错误，模板名称: {TemplateName}", name);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateTemplateAsync(
        string name,
        string description,
        string pathPattern,
        string targetType,
        string defaultResponseType,
        string defaultResponseTemplate,
        List<RouteParameterDto> parameters)
    {
        try
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("模板名称不能为空", nameof(name));
            }

            if (string.IsNullOrEmpty(pathPattern))
            {
                throw new ArgumentException("路径模式不能为空", nameof(pathPattern));
            }

            var template = await _routeTemplateRepository.GetByNameAsync(name);
            if (template == null)
            {
                return false;
            }

            template.Update(
                name,
                description,
                pathPattern,
                targetType,
                defaultResponseType,
                defaultResponseTemplate,
                template.RequiresReview);

            // 清空现有参数并添加新参数
            template.ClearParameters();
            if (parameters != null && parameters.Any())
            {
                foreach (var paramDto in parameters)
                {
                    template.AddParameter(
                        paramDto.Name,
                        paramDto.Description,
                        paramDto.IsRequired,
                        paramDto.DefaultValue,
                        paramDto.ValidationRule);
                }
            }

            await _routeTemplateRepository.UpdateAsync(template);
            _logger.LogInformation("更新了路由模板，名称: {TemplateName}", name);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新路由模板时发生错误，模板名称: {TemplateName}", name);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteTemplateAsync(string name)
    {
        try
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("模板名称不能为空", nameof(name));
            }

            var template = await _routeTemplateRepository.GetByNameAsync(name);
            if (template == null)
            {
                return false;
            }

            await _routeTemplateRepository.DeleteAsync(template.Id);
            _logger.LogInformation("删除了路由模板，名称: {TemplateName}", name);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除路由模板时发生错误，模板名称: {TemplateName}", name);
            throw;
        }
    }

    /// <summary>
    /// 将路由模板实体映射为DTO
    /// </summary>
    /// <param name="template">路由模板实体</param>
    /// <returns>路由模板DTO</returns>
    private RouteTemplateDto MapToDto(RouteTemplate template)
    {
        if (template == null)
        {
            return null;
        }

        return new RouteTemplateDto
        {
            Id = template.Id,
            Name = template.Name,
            Description = template.Description,
            PathPattern = template.PathPattern,
            TargetType = template.TargetType,
            DefaultResponseType = template.DefaultResponseType,
            DefaultResponseTemplate = template.DefaultResponseTemplate,
            Parameters = template.Parameters?.Select(MapToParameterDto).ToList() ?? new List<RouteParameterDto>(),
            CreatedAt = template.CreatedAt,
            UpdatedAt = template.UpdatedAt
        };
    }

    /// <summary>
    /// 将路由参数实体映射为DTO
    /// </summary>
    /// <param name="parameter">路由参数实体</param>
    /// <returns>路由参数DTO</returns>
    private RouteParameterDto MapToParameterDto(RouteParameter parameter)
    {
        if (parameter == null)
        {
            return null;
        }

        return new RouteParameterDto
        {
            Id = parameter.Id,
            Name = parameter.Name,
            Description = parameter.Description,
            IsRequired = parameter.IsRequired,
            DefaultValue = parameter.DefaultValue,
            ValidationRule = parameter.ValidationRule
        };
    }
}