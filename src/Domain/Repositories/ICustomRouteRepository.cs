using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 自定义路由仓储接口
/// </summary>
public interface ICustomRouteRepository : IRepository<CustomRoute>
{
    /// <summary>
    /// 添加自定义路由
    /// </summary>
    /// <param name="route">自定义路由实体</param>
    /// <returns>添加后的实体</returns>
    Task<CustomRoute> AddAsync(CustomRoute route);

    /// <summary>
    /// 更新自定义路由
    /// </summary>
    /// <param name="route">自定义路由实体</param>
    /// <returns>更新后的实体</returns>
    Task<CustomRoute> UpdateAsync(CustomRoute route);

    /// <summary>
    /// 获取自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <returns>自定义路由实体</returns>
    Task<CustomRoute> GetByIdAsync(Guid id);

    /// <summary>
    /// 获取用户的所有自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的所有自定义路由</returns>
    Task<IEnumerable<CustomRoute>> GetByUserIdAsync(Guid userId);
    
    /// <summary>
    /// 根据路径获取用户的自定义路由
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="path">路由路径</param>
    /// <returns>自定义路由实体</returns>
    Task<CustomRoute> GetByPathAsync(Guid userId, string path);
    
    /// <summary>
    /// 获取用户的路由数量
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>用户的路由数量</returns>
    Task<int> GetCountByUserIdAsync(Guid userId);
    
    /// <summary>
    /// 检查路径是否已存在
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="path">路由路径</param>
    /// <returns>路径是否已存在</returns>
    Task<bool> PathExistsAsync(Guid userId, string path);
    
    /// <summary>
    /// 获取所有活跃的自定义路由
    /// </summary>
    /// <returns>所有活跃的自定义路由</returns>
    Task<IEnumerable<CustomRoute>> GetAllActiveAsync();
    
    /// <summary>
    /// 删除自定义路由
    /// </summary>
    /// <param name="id">路由ID</param>
    /// <returns>操作是否成功</returns>
    Task<bool> DeleteAsync(Guid id);
} 