using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Content.DTOs;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.Interfaces;

/// <summary>
/// 自定义路由服务接口
/// </summary>
public interface ICustomRouteService
{
    /// <summary>
    /// 创建自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="createDto">创建路由请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的路由</returns>
    Task<CustomRouteDto> CreateRouteAsync(
        Guid userId,
        CreateCustomRouteDto createDto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="updateDto">更新路由请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的路由</returns>
    Task<CustomRouteDto> UpdateRouteAsync(
        Guid id,
        Guid userId,
        UpdateCustomRouteDto updateDto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeleteRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取自定义路由详情
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由详情</returns>
    Task<CustomRouteDto> GetRouteByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据路径获取自定义路由
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由详情</returns>
    Task<CustomRouteDto> GetRouteByPathAsync(
        string path,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户的自定义路由列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    Task<List<CustomRouteDto>> GetUserRoutesAsync(
        Guid userId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取分类下的自定义路由列表
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    Task<List<CustomRouteDto>> GetCategoryRoutesAsync(
        Guid categoryId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="excludeId">排除的路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    Task<bool> PathExistsAsync(
        string path,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 搜索自定义路由
    /// </summary>
    /// <param name="searchTerm">搜索词</param>
    /// <param name="userId">用户ID</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    Task<(List<CustomRouteDto> Routes, int TotalCount)> SearchRoutesAsync(
        string? searchTerm = null,
        Guid? userId = null,
        CustomRouteResponseType? responseType = null,
        CustomRouteTargetType? targetType = null,
        Guid? categoryId = null,
        bool includeInactive = false,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新路由访问计数
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> IncrementAccessCountAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 重置路由访问计数
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> ResetAccessCountAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 激活路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> ActivateRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 禁用路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeactivateRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken = default);
}