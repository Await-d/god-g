using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// 用户服务接口
    /// </summary>
    public interface IUserService : IDomainService
    {
        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户</returns>
        Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="status">用户状态（可选）</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户列表</returns>
        Task<List<User>> GetUsersAsync(UserStatus? status = null, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="username">用户名</param>
        /// <param name="email">邮箱</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>更新后的用户</returns>
        Task<User> UpdateUserAsync(Guid id, string username, string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新用户密码
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="currentPassword">当前密码</param>
        /// <param name="newPassword">新密码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否更新成功</returns>
        Task<bool> UpdatePasswordAsync(Guid id, string currentPassword, string newPassword, CancellationToken cancellationToken = default);

        /// <summary>
        /// 禁用用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="reason">禁用原因</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否禁用成功</returns>
        Task<bool> DisableUserAsync(Guid id, string reason, CancellationToken cancellationToken = default);

        /// <summary>
        /// 启用用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否启用成功</returns>
        Task<bool> EnableUserAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否删除成功</returns>
        Task<bool> DeleteUserAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 添加用户角色
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleName">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否添加成功</returns>
        Task<bool> AddRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default);

        /// <summary>
        /// 移除用户角色
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleName">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否移除成功</returns>
        Task<bool> RemoveRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default);

        /// <summary>
        /// 验证用户邮箱
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="token">验证令牌</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否验证成功</returns>
        Task<bool> VerifyEmailAsync(Guid userId, string token, CancellationToken cancellationToken = default);
    }
}
