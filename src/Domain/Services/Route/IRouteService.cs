using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Route;

/// <summary>
/// 路由领域服务接口
/// </summary>
public interface IRouteService : IDomainService
{
    /// <summary>
    /// 注册路由端点
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="handlerName">处理程序名称</param>
    /// <param name="metadata">元数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由ID</returns>
    Task<Guid> RegisterRouteAsync(string path, string method, string handlerName, IDictionary<string, object> metadata, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 查找路由
    /// </summary>
    /// <param name="path">路由路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路由信息</returns>
    Task<object> FindRouteAsync(string path, string method, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 更新路由元数据
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="metadata">元数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task UpdateRouteMetadataAsync(Guid routeId, IDictionary<string, object> metadata, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 删除路由
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task DeleteRouteAsync(Guid routeId, CancellationToken cancellationToken = default);
} 