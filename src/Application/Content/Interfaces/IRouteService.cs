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

    #region 免费路由管理功能

    /// <summary>
    /// 配置路由为免费路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">操作用户ID</param>
    /// <param name="createDto">免费路由配额配置</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配置后的免费路由配额</returns>
    Task<FreeRouteQuotaDto> ConfigureFreeRouteAsync(
        Guid routeId,
        Guid userId,
        CreateFreeRouteQuotaDto createDto,
        CancellationToken cancellationToken);

    /// <summary>
    /// 更新免费路由配额设置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">操作用户ID</param>
    /// <param name="updateDto">更新配额DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的配额配置</returns>
    Task<FreeRouteQuotaDto> UpdateFreeRouteQuotaAsync(
        Guid routeId,
        Guid userId,
        UpdateFreeRouteQuotaDto updateDto,
        CancellationToken cancellationToken);

    /// <summary>
    /// 移除免费路由配置
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">操作用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否移除成功</returns>
    Task<bool> RemoveFreeRouteConfigurationAsync(
        Guid routeId,
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    /// 获取免费路由配置信息
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>免费路由配额配置</returns>
    Task<FreeRouteQuotaDto?> GetFreeRouteConfigurationAsync(
        Guid routeId,
        CancellationToken cancellationToken);

    /// <summary>
    /// 检查免费路由访问配额
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">访问IP地址</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配额检查结果</returns>
    Task<QuotaCheckResultDto> CheckFreeRouteQuotaAsync(
        Guid routeId,
        string ipAddress,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 记录免费路由使用情况
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="ipAddress">访问IP地址</param>
    /// <param name="requestMethod">请求方法</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="responseStatus">响应状态码</param>
    /// <param name="responseTime">响应时间（毫秒）</param>
    /// <param name="userAgent">用户代理</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RecordFreeRouteUsageAsync(
        Guid routeId,
        string ipAddress,
        string requestMethod,
        string requestPath,
        int responseStatus,
        long responseTime,
        string? userAgent = null,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取免费路由使用统计
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用统计信息</returns>
    Task<RouteUsageStatisticsDto> GetFreeRouteUsageStatisticsAsync(
        Guid routeId,
        CancellationToken cancellationToken);

    /// <summary>
    /// 获取所有免费路由列表
    /// </summary>
    /// <param name="isActive">是否仅查询激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>免费路由列表</returns>
    Task<IEnumerable<FreeRouteQuotaDto>> GetAllFreeRoutesAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取免费路由使用历史记录
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用记录分页结果</returns>
    Task<PagedResultDto<FreeRouteUsageDto>> GetFreeRouteUsageHistoryAsync(
        FreeRouteUsageQueryDto queryDto,
        CancellationToken cancellationToken);

    #endregion
}