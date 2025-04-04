using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories
{
    /// <summary>
    /// 角色仓储接口
    /// </summary>
    public interface IRoleRepository : IRepository<Role>
    {
        /// <summary>
        /// 根据角色名称获取角色
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色</returns>
        Task<Role> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取用户的所有角色
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色列表</returns>
        Task<List<Role>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有系统角色
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色列表</returns>
        Task<List<Role>> GetSystemRolesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 检查角色名称是否存在
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色名称是否存在</returns>
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}