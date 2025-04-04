using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace GodApi.Domain.Services.Access;

/// <summary>
/// 认证服务实现
/// </summary>
public class AuthService : DomainServiceBase, IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="unitOfWork">工作单元</param>
    /// <param name="domainEventService">领域事件服务</param>
    public AuthService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IDomainEventService domainEventService)
        : base(domainEventService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// 验证用户凭据
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="password">密码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证是否成功</returns>
    public async Task<User> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(username, cancellationToken);
        if (user == null)
        {
            return null;
        }

        if (user.Status != UserStatus.Active)
        {
            return null;
        }

        if (!VerifyPassword(password, user.PasswordHash))
        {
            return null;
        }

        // 记录登录
        user.RecordLogin();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user;
    }

    /// <summary>
    /// 生成密码哈希
    /// </summary>
    /// <param name="password">密码</param>
    /// <returns>密码哈希</returns>
    public string HashPassword(string password)
    {
        // 生成随机盐值
        byte[] salt = new byte[128 / 8];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        // 派生密钥
        string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 256 / 8));

        // 格式：算法=PBKDF2 + 迭代次数 + 盐值 + 哈希密码
        return $"PBKDF2:10000:{Convert.ToBase64String(salt)}:{hashed}";
    }

    /// <summary>
    /// 验证密码
    /// </summary>
    /// <param name="password">密码</param>
    /// <param name="passwordHash">密码哈希</param>
    /// <returns>验证是否成功</returns>
    public bool VerifyPassword(string password, string passwordHash)
    {
        // 分解哈希字符串
        var parts = passwordHash.Split(':');
        if (parts.Length != 4 || parts[0] != "PBKDF2")
        {
            return false; // 无效的哈希格式
        }

        // 提取参数
        var iterationCount = int.Parse(parts[1]);
        var saltBytes = Convert.FromBase64String(parts[2]);
        var originalHashedBytes = Convert.FromBase64String(parts[3]);

        // 计算哈希
        var hashBytes = KeyDerivation.Pbkdf2(
            password: password,
            salt: saltBytes,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: iterationCount,
            numBytesRequested: 256 / 8);

        // 比较哈希
        return Convert.ToBase64String(hashBytes) == parts[3];
    }

    /// <summary>
    /// 创建用户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="email">邮箱</param>
    /// <param name="password">密码</param>
    /// <param name="roles">角色列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的用户</returns>
    public async Task<User> CreateUserAsync(string username, string email, string password, IEnumerable<string> roles = null, CancellationToken cancellationToken = default)
    {
        // 检查用户名是否已存在
        var existingUserByName = await _userRepository.GetByUsernameAsync(username, cancellationToken);
        if (existingUserByName != null)
        {
            throw new InvalidOperationException($"用户名'{username}'已被注册");
        }

        // 检查邮箱是否已存在
        var existingUserByEmail = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (existingUserByEmail != null)
        {
            throw new InvalidOperationException($"邮箱'{email}'已被注册");
        }

        // 生成密码哈希
        string passwordHash = HashPassword(password);

        // 创建用户
        var user = new User(username, email, passwordHash);

        try
        {
            // 检查是否为第一个用户，如果是则设置为管理员
            var userCount = await _userRepository.CountAsync(u => true, cancellationToken);
            if (userCount == 0)
            {
                // 第一个用户设为管理员
                var adminRole = new Role("admin", "系统管理员", true);
                user.AddRole(adminRole);
            }
            else
            {
                // 分配角色（如果有）
                if (roles != null && roles.Any())
                {
                    foreach (var roleName in roles)
                    {
                        var role = new Role(roleName, $"{roleName}角色");
                        user.AddRole(role);
                    }
                }
                else
                {
                    // 默认分配普通用户角色
                    var userRole = new Role("user", "普通用户");
                    user.AddRole(userRole);
                }
            }

            // 保存用户
            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user;
        }
        catch (Exception ex)
        {
            // 捕获具体的数据库异常并转换为更有意义的错误信息
            if (ex.InnerException != null)
            {
                // 检查是否是唯一约束异常
                if (ex.InnerException.Message.Contains("UNIQUE constraint failed") ||
                    ex.InnerException.Message.Contains("duplicate key") ||
                    ex.InnerException.Message.Contains("Violation of UNIQUE KEY constraint"))
                {
                    if (ex.InnerException.Message.Contains("Username"))
                    {
                        throw new InvalidOperationException($"用户名'{username}'已被注册", ex);
                    }
                    if (ex.InnerException.Message.Contains("Email"))
                    {
                        throw new InvalidOperationException($"邮箱'{email}'已被注册", ex);
                    }
                }
            }

            // 如果不是可识别的具体错误，则抛出更一般的异常，但保留原始异常信息
            throw new InvalidOperationException("创建用户时发生错误，请稍后再试", ex);
        }
    }

    /// <summary>
    /// 根据用户名获取用户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户</returns>
    public Task<User> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return _userRepository.GetByUsernameAsync(username, cancellationToken);
    }

    /// <summary>
    /// 根据用户ID获取用户
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户</returns>
    public async Task<User> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByIdAsync(userId, cancellationToken);
    }

    /// <summary>
    /// 用户是否拥有权限
    /// </summary>
    /// <param name="user">用户</param>
    /// <param name="permission">权限</param>
    /// <returns>是否拥有权限</returns>
    public bool HasPermission(User user, string permission)
    {
        if (user == null || string.IsNullOrEmpty(permission))
        {
            return false;
        }

        return user.Roles.Any(role => role.HasPermission(permission));
    }
}