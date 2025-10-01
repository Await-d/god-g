using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 用户仓储接口
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>
    /// 根据用户名获取用户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户</returns>
    Task<User> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 根据邮箱获取用户
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户</returns>
    Task<User> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 检查用户名是否存在
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户名是否存在</returns>
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 检查邮箱是否存在
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>邮箱是否存在</returns>
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    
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
    /// 获取用户总数
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户总数</returns>
    Task<int> GetTotalUsersAsync(CancellationToken cancellationToken = default);
} 