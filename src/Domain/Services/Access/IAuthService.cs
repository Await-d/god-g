using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Services.Access;

/// <summary>
/// 认证服务接口
/// </summary>
public interface IAuthService : IDomainService
{
    /// <summary>
    /// 验证用户凭据
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="password">密码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证是否成功</returns>
    Task<User> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成密码哈希
    /// </summary>
    /// <param name="password">密码</param>
    /// <returns>密码哈希</returns>
    string HashPassword(string password);

    /// <summary>
    /// 验证密码
    /// </summary>
    /// <param name="password">密码</param>
    /// <param name="passwordHash">密码哈希</param>
    /// <returns>验证是否成功</returns>
    bool VerifyPassword(string password, string passwordHash);

    /// <summary>
    /// 创建用户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="email">邮箱</param>
    /// <param name="password">密码</param>
    /// <param name="roles">角色列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的用户</returns>
    Task<User> CreateUserAsync(string username, string email, string password, IEnumerable<string> roles = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据用户名获取用户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户</returns>
    Task<User> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>
    /// 用户是否拥有权限
    /// </summary>
    /// <param name="user">用户</param>
    /// <param name="permission">权限</param>
    /// <returns>是否拥有权限</returns>
    bool HasPermission(User user, string permission);

    /// <summary>
    /// 根据用户ID获取用户
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户</returns>
    Task<User> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
}