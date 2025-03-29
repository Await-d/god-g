using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Route;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 路由模板仓储接口
/// </summary>
public interface IRouteTemplateRepository : IRepository<RouteTemplate>
{
    /// <summary>
    /// 根据名称获取路由模板
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由模板</returns>
    Task<RouteTemplate> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有路由模板
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由模板列表</returns>
    Task<IEnumerable<RouteTemplate>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加路由模板
    /// </summary>
    /// <param name="template">路由模板</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的路由模板</returns>
    Task<RouteTemplate> AddAsync(RouteTemplate template, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新路由模板
    /// </summary>
    /// <param name="template">路由模板</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的路由模板</returns>
    Task<RouteTemplate> UpdateAsync(RouteTemplate template, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除路由模板
    /// </summary>
    /// <param name="id">模板ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查模板名称是否存在
    /// </summary>
    /// <param name="name">模板名称</param>
    /// <param name="excludeId">排除的模板ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}