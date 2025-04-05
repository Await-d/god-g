using System;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses;
using GodApi.Application.Auth;
using GodApi.Application.Auth.Dtos;
using GodApi.Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers
{
    /// <summary>
    /// 用户管理控制器
    /// </summary>
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = "admin,operator")]
    public class UserController : ControllerBase
    {
        private readonly IUserApplicationService _userService;
        private readonly ILogger<UserController> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserController(
            IUserApplicationService userService,
            ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// 获取用户列表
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
        [HttpGet]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = null,
            [FromQuery] string role = null,
            [FromQuery] string status = null,
            [FromQuery] int? vipPlan = null,
            [FromQuery] string sortField = null,
            [FromQuery] string sortOrder = null)
        {
            try
            {
                var result = await _userService.GetUsersAsync(
                    pageIndex, pageSize, search, role, status, vipPlan, sortField, sortOrder);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户列表失败");
                return StatusCode(500, ApiResult.CreateFail("获取用户列表失败", 500));
            }
        }

        /// <summary>
        /// 获取用户详情
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>用户详情</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            try
            {
                var user = await _userService.GetUserAsync(id);
                if (user == null)
                {
                    return NotFound(ApiResult.CreateFail("用户不存在", 404));
                }

                return Ok(ApiResult<UserDto>.CreateSuccess(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户详情失败");
                return StatusCode(500, ApiResult.CreateFail("获取用户详情失败", 500));
            }
        }

        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="createUserDto">创建用户请求数据</param>
        /// <returns>创建的用户ID</returns>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResult.CreateFail("请求数据无效", 400, ModelState));
                }

                var userId = await _userService.CreateUserAsync(createUserDto);
                return Ok(ApiResult<object>.CreateSuccess(new { id = userId }));
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "创建用户失败");
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建用户失败");
                return StatusCode(500, ApiResult.CreateFail("创建用户失败", 500));
            }
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="updateUserDto">更新用户请求数据</param>
        /// <returns>操作结果</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResult.CreateFail("请求数据无效", 400, ModelState));
                }

                var result = await _userService.UpdateUserAsync(id, updateUserDto);
                if (!result)
                {
                    return NotFound(ApiResult.CreateFail("用户不存在", 404));
                }

                return Ok(ApiResult.CreateSuccess("用户更新成功"));
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "更新用户失败");
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新用户失败");
                return StatusCode(500, ApiResult.CreateFail("更新用户失败", 500));
            }
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(id);
                if (!result)
                {
                    return NotFound(ApiResult.CreateFail("用户不存在", 404));
                }

                return Ok(ApiResult.CreateSuccess("用户删除成功"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除用户失败");
                return StatusCode(500, ApiResult.CreateFail("删除用户失败", 500));
            }
        }

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>临时密码</returns>
        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(Guid id)
        {
            try
            {
                var result = await _userService.ResetPasswordAsync(id);
                return Ok(ApiResult<ResetPasswordResponseDto>.CreateSuccess(result));
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "重置用户密码失败");
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重置用户密码失败");
                return StatusCode(500, ApiResult.CreateFail("重置用户密码失败", 500));
            }
        }

        /// <summary>
        /// 更新用户状态
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="status">状态</param>
        /// <returns>操作结果</returns>
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateUserStatus(Guid id, [FromBody] UpdateStatusDto status)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResult.CreateFail("请求数据无效", 400, ModelState));
                }

                var result = await _userService.UpdateUserStatusAsync(id, status.Status);
                if (!result)
                {
                    return NotFound(ApiResult.CreateFail("用户不存在", 404));
                }

                return Ok(ApiResult.CreateSuccess("用户状态更新成功"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "更新用户状态失败");
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新用户状态失败");
                return StatusCode(500, ApiResult.CreateFail("更新用户状态失败", 500));
            }
        }
    }

    /// <summary>
    /// 更新状态请求数据
    /// </summary>
    public class UpdateStatusDto
    {
        /// <summary>
        /// 状态
        /// </summary>
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "状态不能为空")]
        public string Status { get; set; }
    }
}