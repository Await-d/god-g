using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Application.Auth.Dtos;
using GodApi.Application.Responses;

namespace GodApi.Application.Auth
{
    /// <summary>
    /// 用户应用服务接口
    /// </summary>
    public interface IUserApplicationService
    {
        /// <summary>
        /// 获取所有用户
        /// </summary>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="search">搜索关键词</param>
        /// <param name="role">角色筛选</param>
        /// <param name="status">状态筛选</param>
        /// <param name="vipPlan">VIP计划筛选</param>
        /// <param name="sortField">排序字段</param>
        /// <param name="sortOrder">排序方向</param>
        /// <returns>用户列表分页结果</returns>
        Task<PagedResult<UserDto>> GetUsersAsync(int pageIndex, int pageSize, string search = null,
            string role = null, string status = null, int? vipPlan = null,
            string sortField = null, string sortOrder = null);

        /// <summary>
        /// 获取用户详情
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>用户详情</returns>
        Task<UserDto> GetUserAsync(Guid id);

        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="createUserDto">创建用户请求数据</param>
        /// <returns>创建的用户ID</returns>
        Task<Guid> CreateUserAsync(CreateUserDto createUserDto);

        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="updateUserDto">更新用户请求数据</param>
        /// <returns>操作是否成功</returns>
        Task<bool> UpdateUserAsync(Guid id, UpdateUserDto updateUserDto);

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>操作是否成功</returns>
        Task<bool> DeleteUserAsync(Guid id);

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>临时密码</returns>
        Task<ResetPasswordResponseDto> ResetPasswordAsync(Guid id);

        /// <summary>
        /// 更新用户状态
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="status">状态</param>
        /// <returns>操作是否成功</returns>
        Task<bool> UpdateUserStatusAsync(Guid id, string status);
    }
}