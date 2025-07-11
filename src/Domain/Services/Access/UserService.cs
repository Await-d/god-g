using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Exceptions;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services;
using Microsoft.Extensions.Logging;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// 用户服务实现
    /// </summary>
    public class UserService : DomainServiceBase, IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserService> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userRepository">用户仓储</param>
        /// <param name="authService">认证服务</param>
        /// <param name="unitOfWork">工作单元</param>
        /// <param name="domainEventService">领域事件服务</param>
        /// <param name="logger">日志记录器</param>
        public UserService(
            IUserRepository userRepository,
            IAuthService authService,
            IUnitOfWork unitOfWork,
            IDomainEventService domainEventService,
            ILogger<UserService> logger)
            : base(domainEventService)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户</returns>
        public async Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("查询用户信息: UserId={UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", id);
                return null;
            }

            _logger.LogInformation("已查询到用户信息: UserId={UserId}", id);

            return user;
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="status">用户状态（可选）</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户列表</returns>
        public async Task<List<User>> GetUsersAsync(UserStatus? status = null, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("获取用户列表: Status={Status}, PageIndex={PageIndex}, PageSize={PageSize}",
                status, pageIndex, pageSize);

            return await _userRepository.GetUsersAsync(status, pageIndex, pageSize, cancellationToken);
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="username">用户名</param>
        /// <param name="email">电子邮件</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>更新后的用户</returns>
        public async Task<User> UpdateUserAsync(Guid id, string username, string email, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("更新用户信息: UserId={UserId}, Username={Username}, Email={Email}", id, username, email);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", id);
                throw new InvalidOperationException($"找不到ID为{id}的用户");
            }

            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("用户状态不是活跃状态，无法更新信息: UserId={UserId}, Status={Status}", id, user.Status);
                throw new InvalidOperationException("用户状态不是活跃状态，无法更新信息");
            }

            user.Update(username, email);

            // 使用Repository接口的Update方法
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("已成功更新用户信息: UserId={UserId}", id);

            return user;
        }

        /// <summary>
        /// 更新用户密码
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="currentPassword">当前密码</param>
        /// <param name="newPassword">新密码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否更新成功</returns>
        public async Task<bool> UpdatePasswordAsync(Guid id, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("更新用户密码: UserId={UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", id);
                return false;
            }

            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("用户状态不是活跃状态，无法更新密码: UserId={UserId}, Status={Status}", id, user.Status);
                return false;
            }

            // 验证当前密码
            if (!_authService.VerifyPassword(currentPassword, user.PasswordHash))
            {
                _logger.LogWarning("当前密码验证失败: UserId={UserId}", id);
                return false;
            }

            // 生成新密码的哈希
            var newPasswordHash = _authService.HashPassword(newPassword);

            // 更新密码
            user.UpdatePassword(newPasswordHash);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("已成功更新用户密码: UserId={UserId}", id);

            return true;
        }

        /// <summary>
        /// 禁用用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="reason">禁用原因</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否禁用成功</returns>
        public async Task<bool> DisableUserAsync(Guid id, string reason, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("禁用用户: UserId={UserId}, Reason={Reason}", id, reason);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", id);
                return false;
            }

            if (user.Status == UserStatus.Disabled)
            {
                _logger.LogInformation("用户已经是禁用状态: UserId={UserId}", id);
                return true;
            }

            if (user.Status == UserStatus.Deleted)
            {
                _logger.LogWarning("用户已被删除，无法禁用: UserId={UserId}", id);
                return false;
            }

            try
            {
                user.Disable(reason);

                _userRepository.Update(user);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("已成功禁用用户: UserId={UserId}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "禁用用户失败: UserId={UserId}", id);
                return false;
            }
        }

        /// <summary>
        /// 启用用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否启用成功</returns>
        public async Task<bool> EnableUserAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("启用用户: UserId={UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", id);
                return false;
            }

            if (user.Status == UserStatus.Active)
            {
                _logger.LogInformation("用户已经是活跃状态: UserId={UserId}", id);
                return true;
            }

            if (user.Status == UserStatus.Deleted)
            {
                _logger.LogWarning("用户已被删除，无法启用: UserId={UserId}", id);
                return false;
            }

            try
            {
                user.Enable();

                _userRepository.Update(user);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("已成功启用用户: UserId={UserId}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "启用用户失败: UserId={UserId}", id);
                return false;
            }
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否删除成功</returns>
        public async Task<bool> DeleteUserAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("删除用户: UserId={UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", id);
                return false;
            }

            if (user.Status == UserStatus.Deleted)
            {
                _logger.LogInformation("用户已经是删除状态: UserId={UserId}", id);
                return true;
            }

            try
            {
                user.Delete();

                _userRepository.Update(user);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("已成功删除用户: UserId={UserId}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除用户失败: UserId={UserId}", id);
                return false;
            }
        }

        /// <summary>
        /// 添加用户角色
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleName">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否添加成功</returns>
        public async Task<bool> AddRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("添加用户角色: UserId={UserId}, RoleName={RoleName}", userId, roleName);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", userId);
                return false;
            }

            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("用户状态不是活跃状态，无法添加角色: UserId={UserId}, Status={Status}", userId, user.Status);
                return false;
            }

            // 此处需要获取角色，这里简化处理，实际应用需要从角色仓储中获取
            var role = new Role(roleName, $"{roleName}角色");

            user.AddRole(role);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("已成功添加用户角色: UserId={UserId}, RoleName={RoleName}", userId, roleName);

            return true;
        }

        /// <summary>
        /// 移除用户角色
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="roleName">角色名称</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否移除成功</returns>
        public async Task<bool> RemoveRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("移除用户角色: UserId={UserId}, RoleName={RoleName}", userId, roleName);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", userId);
                return false;
            }

            user.RemoveRole(roleName);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("已成功移除用户角色: UserId={UserId}, RoleName={RoleName}", userId, roleName);

            return true;
        }

        /// <summary>
        /// 验证用户邮箱
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="token">验证令牌</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>是否验证成功</returns>
        public async Task<bool> VerifyEmailAsync(Guid userId, string token, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("验证用户邮箱: UserId={UserId}", userId);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("找不到用户: UserId={UserId}", userId);
                return false;
            }

            if (user.Status != UserStatus.Active)
            {
                _logger.LogWarning("用户状态不是活跃状态，无法验证邮箱: UserId={UserId}, Status={Status}", userId, user.Status);
                return false;
            }

            if (user.IsEmailVerified)
            {
                _logger.LogInformation("用户邮箱已经验证: UserId={UserId}", userId);
                return true;
            }

            // 此处应验证令牌，这里简化处理，实际应用需要验证令牌有效性
            user.VerifyEmail();

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("已成功验证用户邮箱: UserId={UserId}", userId);

            return true;
        }
    }
}
