// // ******************************************************************
// //       /\ /|       @file       IRouteService.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-19 21:04
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-19 11:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Content.DTOs;
using GodApi.Application.Content.VOs;
using GodApi.Application.Responses;
using GodApi.Domain.Models.Content;

namespace GodApi.Application.Content.Interfaces;

/// <summary>
/// 路由服务接口，处理与路由相关的业务逻辑
/// </summary>
public interface IRouteService
{
    /// <summary>
    /// 切换路由激活状态
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="isActive">是否激活</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的路由</returns>
    Task<CustomRouteDto> ToggleRouteActiveAsync(
        Guid id,
        Guid userId,
        bool isActive,
        CancellationToken cancellationToken);

    /// <summary>
    /// 获取路由列表
    /// </summary>
    /// <param name="name">路由名称(可选)</param>
    /// <param name="userId">用户ID(可选)</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="includeInactive">是否包含禁用的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表及总数</returns>
    Task<(List<CustomRouteDto> Routes, int TotalCount)> GetRouteListAsync(
        string name,
        Guid? userId,
        int page,
        int pageSize,
        bool includeInactive,
        CancellationToken cancellationToken);

    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="excludeId">排除的路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路径是否存在</returns>
    Task<bool> CheckPathExistsAsync(
        string path,
        Guid? excludeId,
        CancellationToken cancellationToken);

    /// <summary>
    /// 执行路由
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="parameters">参数集合</param>
    /// <param name="userId">用户ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="referrer">引用来源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由执行结果</returns>
    Task<RouteResultDto> ExecuteRouteAsync(
        string path,
        Dictionary<string, string> parameters,
        Guid? userId,
        string ipAddress,
        string userAgent,
        string referrer,
        CancellationToken cancellationToken);

    /// <summary>
    /// 通过ID获取路由详情
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由详情</returns>
    Task<CustomRouteDto> GetRouteByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    /// <summary>
    /// 检查路由访问权限
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="token">访问令牌</param>
    /// <param name="password">访问密码</param>
    /// <param name="referrer">引用来源</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有访问权限</returns>
    Task<bool> CheckRouteAccessAsync(
        Guid id,
        Guid? userId,
        string ipAddress,
        string token,
        string password,
        string referrer,
        CancellationToken cancellationToken);

    /// <summary>
    /// 创建自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="createDto">创建路由DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的路由</returns>
    Task<CustomRouteDto> CreateRouteAsync(
        Guid userId,
        CreateCustomRouteDto createDto,
        CancellationToken cancellationToken);

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否删除成功</returns>
    Task<bool> DeleteRouteAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="updateDto">更新路由DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的路由</returns>
    Task<CustomRouteDto> UpdateRouteAsync(
        Guid id,
        Guid userId,
        UpdateCustomRouteDto updateDto,
        CancellationToken cancellationToken);

    /// <summary>
    /// 将DTO映射为响应模型
    /// </summary>
    /// <param name="dto">路由结果DTO</param>
    /// <returns>响应模型</returns>
    RouteExecuteResponseVo MapRouteResultToResponseObject(RouteResultDto dto);
}