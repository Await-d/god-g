using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Application.Routes.DTOs;

namespace GodApi.Application.Routes.Interfaces;

/// <summary>
/// 路由模板服务接口
/// </summary>
public interface IRouteTemplateService
{
    /// <summary>
    /// 获取所有路由模板
    /// </summary>
    /// <returns>路由模板列表</returns>
    Task<List<RouteTemplateDto>> GetAllTemplatesAsync();

    /// <summary>
    /// 根据名称获取路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <returns>路由模板</returns>
    Task<RouteTemplateDto> GetTemplateByNameAsync(string name);

    /// <summary>
    /// 创建路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="description">模板描述</param>
    /// <param name="pathPattern">路径模式</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="defaultResponseType">默认响应类型</param>
    /// <param name="defaultResponseTemplate">默认响应模板</param>
    /// <param name="parameters">参数列表</param>
    /// <returns>创建的模板名称</returns>
    Task<string> CreateTemplateAsync(
        string name,
        string description,
        string pathPattern,
        string targetType,
        string defaultResponseType,
        string defaultResponseTemplate,
        List<RouteParameterDto> parameters);

    /// <summary>
    /// 更新路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="description">模板描述</param>
    /// <param name="pathPattern">路径模式</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="defaultResponseType">默认响应类型</param>
    /// <param name="defaultResponseTemplate">默认响应模板</param>
    /// <param name="parameters">参数列表</param>
    /// <returns>更新是否成功</returns>
    Task<bool> UpdateTemplateAsync(
        string name,
        string description,
        string pathPattern,
        string targetType,
        string defaultResponseType,
        string defaultResponseTemplate,
        List<RouteParameterDto> parameters);

    /// <summary>
    /// 删除路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <returns>删除是否成功</returns>
    Task<bool> DeleteTemplateAsync(string name);
}