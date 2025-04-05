using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Application.Auth.Dtos;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.Extensions.Logging;
using GodApi.Application.Responses;
using GodApi.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Application.Auth
{
    /// <summary>
    /// 用户应用服务实现
    /// </summary>
    public class UserApplicationService : IUserApplicationService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly ILogger<UserApplicationService> _logger;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserApplicationService(
            IRepository<User> userRepository,
            IRepository<Role> roleRepository,
            ILogger<UserApplicationService> logger,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _logger = logger;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// 获取所有用户
        /// </summary>
        public async Task<PagedResult<UserDto>> GetUsersAsync(int pageIndex, int pageSize, string search = null,
            string role = null, string status = null, int? vipPlan = null,
            string sortField = null, string sortOrder = null)
        {
            try
            {
                var query = _userRepository.Query()
                    .Include(u => u.Roles)
                    .Where(u => u.Status != UserStatus.Deleted);

                // 应用搜索条件
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(u =>
                        u.Username.Contains(search) ||
                        u.Email.Contains(search));
                }

                // 角色筛选
                if (!string.IsNullOrWhiteSpace(role))
                {
                    query = query.Where(u => u.Roles.Any(r => r.Name == role));
                }

                // 状态筛选
                if (!string.IsNullOrWhiteSpace(status))
                {
                    UserStatus userStatus = status switch
                    {
                        "active" => UserStatus.Active,
                        "inactive" => UserStatus.Disabled,
                        _ => UserStatus.Active
                    };
                    query = query.Where(u => u.Status == userStatus);
                }

                // VIP计划筛选
                if (vipPlan.HasValue)
                {
                    query = query.Where(u => (int)u.VipLevel == vipPlan.Value);
                }

                // 应用排序
                query = ApplySorting(query, sortField, sortOrder);

                // 获取总记录数
                int totalCount = await query.CountAsync();

                // 分页
                var users = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // 转换为DTO
                var userDtos = users.Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Avatar = u.AvatarUrl,
                    Role = u.Roles.FirstOrDefault()?.Name ?? "user",
                    VipPlan = (VipPlanType)u.VipLevel,
                    Status = u.Status.ToString().ToLower(),
                    LastLogin = u.LastLoginAt,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                }).ToList();

                return PagedResult<UserDto>.Create(userDtos, totalCount, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户列表失败");
                throw;
            }
        }

        /// <summary>
        /// 获取用户详情
        /// </summary>
        public async Task<UserDto> GetUserAsync(Guid id)
        {
            var user = await _userRepository.Query()
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(u => u.Id == id && u.Status != UserStatus.Deleted);

            if (user == null)
            {
                return null;
            }

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Avatar = user.AvatarUrl,
                Role = user.Roles.FirstOrDefault()?.Name ?? "user",
                VipPlan = (VipPlanType)user.VipLevel,
                Status = user.Status.ToString().ToLower(),
                LastLogin = user.LastLoginAt,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        /// <summary>
        /// 创建用户
        /// </summary>
        public async Task<Guid> CreateUserAsync(CreateUserDto createUserDto)
        {
            try
            {
                // 检查用户名和邮箱是否已存在
                var existingUser = await _userRepository.Query()
                    .AnyAsync(u => u.Username == createUserDto.Username || u.Email == createUserDto.Email);

                if (existingUser)
                {
                    throw new ApplicationException("用户名或邮箱已存在");
                }

                // 获取角色
                var role = await _roleRepository.FirstOrDefaultAsync(r => r.Name == createUserDto.Role);
                if (role == null)
                {
                    throw new ApplicationException($"角色 '{createUserDto.Role}' 不存在");
                }

                // 创建用户
                var passwordHash = _passwordHasher.HashPassword(createUserDto.Password);
                var user = new User(
                    createUserDto.Username,
                    createUserDto.Email,
                    passwordHash,
                    new[] { role }
                );

                // 设置VIP等级
                user.UpdateVipLevel((int)createUserDto.VipPlan);

                // 设置状态
                if (createUserDto.Status == "inactive")
                {
                    user.Disable("账号创建默认为未激活状态");
                }

                await _userRepository.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return user.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建用户失败");
                throw;
            }
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        public async Task<bool> UpdateUserAsync(Guid id, UpdateUserDto updateUserDto)
        {
            try
            {
                var user = await _userRepository.Query()
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.Id == id && u.Status != UserStatus.Deleted);

                if (user == null)
                {
                    return false;
                }

                // 更新基本信息
                if (!string.IsNullOrWhiteSpace(updateUserDto.Username) ||
                    !string.IsNullOrWhiteSpace(updateUserDto.Email))
                {
                    user.Update(
                        updateUserDto.Username ?? user.Username,
                        updateUserDto.Email ?? user.Email
                    );
                }

                // 更新密码
                if (!string.IsNullOrWhiteSpace(updateUserDto.Password))
                {
                    var passwordHash = _passwordHasher.HashPassword(updateUserDto.Password);
                    user.UpdatePassword(passwordHash);
                }

                // 更新角色
                if (!string.IsNullOrWhiteSpace(updateUserDto.Role))
                {
                    var newRole = await _roleRepository.FirstOrDefaultAsync(r => r.Name == updateUserDto.Role);
                    if (newRole == null)
                    {
                        throw new ApplicationException($"角色 '{updateUserDto.Role}' 不存在");
                    }

                    // 移除当前角色
                    var currentRole = user.Roles.FirstOrDefault();
                    if (currentRole != null)
                    {
                        user.RemoveRole(currentRole.Name);
                    }

                    // 添加新角色
                    user.AddRole(newRole);
                }

                // 更新VIP等级
                if (updateUserDto.VipPlan.HasValue)
                {
                    user.UpdateVipLevel((int)updateUserDto.VipPlan.Value);
                }

                // 更新状态
                if (!string.IsNullOrWhiteSpace(updateUserDto.Status))
                {
                    switch (updateUserDto.Status)
                    {
                        case "active":
                            user.Enable();
                            break;
                        case "inactive":
                            user.Disable("管理员禁用");
                            break;
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新用户失败");
                throw;
            }
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        public async Task<bool> DeleteUserAsync(Guid id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return false;
                }

                user.Delete();
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除用户失败");
                throw;
            }
        }

        /// <summary>
        /// 重置用户密码
        /// </summary>
        public async Task<ResetPasswordResponseDto> ResetPasswordAsync(Guid id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    throw new ApplicationException("用户不存在");
                }

                // 生成随机密码
                string password = GenerateRandomPassword();
                string passwordHash = _passwordHasher.HashPassword(password);

                // 更新密码
                user.UpdatePassword(passwordHash);
                await _unitOfWork.SaveChangesAsync();

                return new ResetPasswordResponseDto { Password = password };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重置用户密码失败");
                throw;
            }
        }

        /// <summary>
        /// 更新用户状态
        /// </summary>
        public async Task<bool> UpdateUserStatusAsync(Guid id, string status)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return false;
                }

                switch (status)
                {
                    case "active":
                        user.Enable();
                        break;
                    case "inactive":
                        user.Disable("管理员禁用");
                        break;
                    default:
                        throw new ArgumentException("无效的状态值", nameof(status));
                }

                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新用户状态失败");
                throw;
            }
        }

        #region 私有方法

        /// <summary>
        /// 应用排序
        /// </summary>
        private IQueryable<User> ApplySorting(IQueryable<User> query, string sortField, string sortOrder)
        {
            if (string.IsNullOrWhiteSpace(sortField))
            {
                // 默认按创建时间降序
                return query.OrderByDescending(u => u.CreatedAt);
            }

            bool isAscending = sortOrder?.ToLower() == "asc";

            return sortField.ToLower() switch
            {
                "username" => isAscending
                    ? query.OrderBy(u => u.Username)
                    : query.OrderByDescending(u => u.Username),
                "email" => isAscending
                    ? query.OrderBy(u => u.Email)
                    : query.OrderByDescending(u => u.Email),
                "role" => isAscending
                    ? query.OrderBy(u => u.Roles.FirstOrDefault().Name)
                    : query.OrderByDescending(u => u.Roles.FirstOrDefault().Name),
                "vipplan" => isAscending
                    ? query.OrderBy(u => u.VipLevel)
                    : query.OrderByDescending(u => u.VipLevel),
                "status" => isAscending
                    ? query.OrderBy(u => u.Status)
                    : query.OrderByDescending(u => u.Status),
                "lastlogin" => isAscending
                    ? query.OrderBy(u => u.LastLoginAt)
                    : query.OrderByDescending(u => u.LastLoginAt),
                "createdat" => isAscending
                    ? query.OrderBy(u => u.CreatedAt)
                    : query.OrderByDescending(u => u.CreatedAt),
                _ => query.OrderByDescending(u => u.CreatedAt)
            };
        }

        /// <summary>
        /// 生成随机密码
        /// </summary>
        private string GenerateRandomPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        #endregion
    }
}