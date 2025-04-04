using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories
{
    /// <summary>
    /// 角色仓储实现
    /// </summary>
    public class RoleRepository : Repository<Role>, IRoleRepository
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContext">数据库上下文</param>
        public RoleRepository(GodApiDbContext dbContext) : base(dbContext)
        {
        }

        /// <summary>
        /// 根据角色名称获取角色
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色</returns>
        public async Task<Role> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
        }

        /// <summary>
        /// 获取用户的所有角色
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色列表</returns>
        public async Task<List<Role>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            // 通过用户与角色的多对多关系查询用户的所有角色
            return await _dbContext.Users
                .Where(u => u.Id == userId)
                .SelectMany(u => u.Roles)
                .Include(r => r.Permissions)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// 获取所有系统角色
        /// </summary>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色列表</returns>
        public async Task<List<Role>> GetSystemRolesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(r => r.Permissions)
                .Where(r => r.IsSystem)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// 检查角色名称是否存在
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>角色名称是否存在</returns>
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(r => r.Name == name, cancellationToken);
        }
    }
}