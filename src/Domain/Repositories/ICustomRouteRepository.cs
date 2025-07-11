using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Content;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 自定义路由仓储接口
/// </summary>
public interface ICustomRouteRepository : IRepository<CustomRoute>
{
    /// <summary>
    /// 根据路径获取自定义路由
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由对象</returns>
    Task<CustomRoute> GetByPathAsync(string path, bool includeInactive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户的所有自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    Task<List<CustomRoute>> GetByUserIdAsync(Guid userId, bool includeInactive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取分类下的所有自定义路由
    /// </summary>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    Task<List<CustomRoute>> GetByCategoryIdAsync(Guid categoryId, bool includeInactive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定类型的所有自定义路由
    /// </summary>
    /// <param name="responseType">响应类型</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    Task<List<CustomRoute>> GetByResponseTypeAsync(CustomRouteResponseType responseType, bool includeInactive = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取完整的自定义路由（包含所有关联）
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>完整路由对象</returns>
    Task<CustomRoute> GetCompleteByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="excludeId">排除的路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    Task<bool> PathExistsAsync(string path, Guid? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 搜索自定义路由
    /// </summary>
    /// <param name="searchTerm">搜索词</param>
    /// <param name="userId">用户ID</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="skip">跳过数量</param>
    /// <param name="take">获取数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由列表</returns>
    Task<List<CustomRoute>> SearchAsync(
        string searchTerm = null,
        Guid? userId = null,
        CustomRouteResponseType? responseType = null,
        CustomRouteTargetType? targetType = null,
        Guid? categoryId = null,
        bool includeInactive = false,
        int skip = 0,
        int take = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 统计自定义路由数量
    /// </summary>
    /// <param name="searchTerm">搜索词</param>
    /// <param name="userId">用户ID</param>
    /// <param name="responseType">响应类型</param>
    /// <param name="targetType">目标类型</param>
    /// <param name="categoryId">分类ID</param>
    /// <param name="includeInactive">是否包含未激活的路由</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由数量</returns>
    Task<int> CountAsync(
        string searchTerm = null,
        Guid? userId = null,
        CustomRouteResponseType? responseType = null,
        CustomRouteTargetType? targetType = null,
        Guid? categoryId = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);
}