using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Routes.DTOs;
using GodApi.Application.Common;

namespace GodApi.Application.Routes.Interfaces;

/// <summary>
/// 自定义路由应用服务接口
/// </summary>
public interface ICustomRouteService : IApplicationService
{
    /// <summary>
    /// 创建自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="name">路由名称</param>
    /// <param name="path">路由路径</param>
    /// <param name="target">目标URL或处理程序</param>
    /// <param name="description">路由描述</param>
    /// <param name="parameters">路由参数列表</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="responseTemplate">响应模板</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的路由ID</returns>
    Task<Guid> CreateCustomRouteAsync(
        Guid userId,
        string name,
        string path,
        string target,
        string description,
        List<RouteParameterDto> parameters,
        string responseType,
        string responseTemplate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="name">路由名称</param>
    /// <param name="path">路由路径</param>
    /// <param name="target">目标URL或处理程序</param>
    /// <param name="description">路由描述</param>
    /// <param name="parameters">路由参数列表</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="responseTemplate">响应模板</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新是否成功</returns>
    Task<bool> UpdateCustomRouteAsync(
        Guid id,
        Guid userId,
        string name,
        string path,
        string target,
        string description,
        List<RouteParameterDto> parameters,
        string responseType,
        string responseTemplate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取自定义路由详情
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>自定义路由详情</returns>
    Task<CustomRouteDto> GetCustomRouteByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户的所有自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>自定义路由列表</returns>
    Task<List<CustomRouteDto>> GetCustomRoutesByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 激活自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> ActivateCustomRouteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 禁用自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeactivateCustomRouteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeleteCustomRouteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取路由模板列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由模板列表</returns>
    Task<List<RouteTemplateDto>> GetRouteTemplatesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证自定义路由参数
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="parameters">参数字典</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<RouteValidationResultDto> ValidateRouteParametersAsync(
        Guid routeId,
        Dictionary<string, string> parameters,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 创建路由审核请求
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="note">审核说明</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>审核请求ID</returns>
    Task<Guid> CreateRouteReviewRequestAsync(
        Guid routeId,
        Guid userId,
        string note,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取待审核的路由列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>待审核的路由列表</returns>
    Task<List<RouteReviewDto>> GetPendingRouteReviewsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 批准路由审核
    /// </summary>
    /// <param name="reviewId">审核ID</param>
    /// <param name="reviewerId">审核员ID</param>
    /// <param name="comment">审核意见</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> ApproveRouteReviewAsync(
        Guid reviewId,
        Guid reviewerId,
        string comment,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 拒绝路由审核
    /// </summary>
    /// <param name="reviewId">审核ID</param>
    /// <param name="reviewerId">审核员ID</param>
    /// <param name="comment">审核意见（必填）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> RejectRouteReviewAsync(
        Guid reviewId,
        Guid reviewerId,
        string comment,
        CancellationToken cancellationToken = default);
}