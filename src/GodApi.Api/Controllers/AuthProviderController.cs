using System;
using System.Threading.Tasks;
using GodApi.Api.Models.Responses;
using GodApi.Application.Auth;
using GodApi.Application.Auth.Dtos;
using GodApi.Application.Auth.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers
{
    /// <summary>
    /// 第三方认证提供程序控制器
    /// </summary>
    [ApiController]
    [Route("api/auth-providers")]
    [Authorize(Roles = "admin")]
    public class AuthProviderController : ControllerBase
    {
        private readonly IAuthProviderApplicationService _authProviderService;
        private readonly ILogger<AuthProviderController> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="authProviderService">认证提供程序服务</param>
        /// <param name="logger">日志记录器</param>
        public AuthProviderController(
            IAuthProviderApplicationService authProviderService,
            ILogger<AuthProviderController> logger)
        {
            _authProviderService = authProviderService;
            _logger = logger;
        }

        /// <summary>
        /// 获取所有认证提供程序
        /// </summary>
        /// <returns>认证提供程序列表</returns>
        [HttpGet]
        public async Task<IActionResult> GetAuthProviders()
        {
            try
            {
                var providers = await _authProviderService.GetAuthProvidersAsync();
                return Ok(ApiResult<AuthProviderListDto>.CreateSuccess(providers));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取认证提供程序列表失败");
                return StatusCode(500, ApiResult.CreateFail("获取认证提供程序列表失败", 500));
            }
        }

        /// <summary>
        /// 获取启用的认证提供程序
        /// </summary>
        /// <returns>启用的认证提供程序列表</returns>
        [HttpGet("enabled")]
        [AllowAnonymous]
        public async Task<IActionResult> GetEnabledAuthProviders()
        {
            try
            {
                var providers = await _authProviderService.GetEnabledAuthProvidersAsync();
                return Ok(ApiResult<AuthProviderListDto>.CreateSuccess(providers));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取启用的认证提供程序列表失败");
                return StatusCode(500, ApiResult.CreateFail("获取启用的认证提供程序列表失败", 500));
            }
        }

        /// <summary>
        /// 获取认证提供程序详情
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>认证提供程序详情</returns>
        [HttpGet("{type}")]
        public async Task<IActionResult> GetAuthProvider(string type)
        {
            try
            {
                var provider = await _authProviderService.GetAuthProviderAsync(type);
                if (provider == null)
                {
                    return NotFound(ApiResult.CreateFail($"找不到类型为 {type} 的认证提供程序", 404));
                }

                return Ok(ApiResult<AuthProviderDto>.CreateSuccess(provider));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取认证提供程序详情失败: {ProviderType}", type);
                return StatusCode(500, ApiResult.CreateFail("获取认证提供程序详情失败", 500));
            }
        }

        /// <summary>
        /// 创建认证提供程序
        /// </summary>
        /// <param name="dto">创建认证提供程序请求</param>
        /// <returns>创建的认证提供程序</returns>
        [HttpPost]
        public async Task<IActionResult> CreateAuthProvider([FromBody] CreateAuthProviderDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResult.CreateFail("请求数据无效", 400, ModelState));
                }

                var provider = await _authProviderService.CreateAuthProviderAsync(dto);
                return Created($"api/auth-providers/{provider.Type}", ApiResult<AuthProviderDto>.CreateSuccess(provider));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "创建认证提供程序失败");
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建认证提供程序失败");
                return StatusCode(500, ApiResult.CreateFail("创建认证提供程序失败", 500));
            }
        }

        /// <summary>
        /// 更新认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <param name="dto">更新认证提供程序请求</param>
        /// <returns>更新的认证提供程序</returns>
        [HttpPut("{type}")]
        public async Task<IActionResult> UpdateAuthProvider(string type, [FromBody] UpdateAuthProviderDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResult.CreateFail("请求数据无效", 400, ModelState));
                }

                var provider = await _authProviderService.UpdateAuthProviderAsync(type, dto);
                if (provider == null)
                {
                    return NotFound(ApiResult.CreateFail($"找不到类型为 {type} 的认证提供程序", 404));
                }

                return Ok(ApiResult<AuthProviderDto>.CreateSuccess(provider));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "更新认证提供程序失败: {ProviderType}", type);
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新认证提供程序失败: {ProviderType}", type);
                return StatusCode(500, ApiResult.CreateFail("更新认证提供程序失败", 500));
            }
        }

        /// <summary>
        /// 启用认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>操作结果</returns>
        [HttpPut("{type}/enable")]
        public async Task<IActionResult> EnableAuthProvider(string type)
        {
            try
            {
                var result = await _authProviderService.EnableAuthProviderAsync(type);
                if (!result)
                {
                    return NotFound(ApiResult.CreateFail($"找不到类型为 {type} 的认证提供程序", 404));
                }

                return Ok(ApiResult.CreateSuccess($"已成功启用 {type} 认证提供程序"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "启用认证提供程序失败: {ProviderType}", type);
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "启用认证提供程序失败: {ProviderType}", type);
                return StatusCode(500, ApiResult.CreateFail("启用认证提供程序失败", 500));
            }
        }

        /// <summary>
        /// 禁用认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>操作结果</returns>
        [HttpPut("{type}/disable")]
        public async Task<IActionResult> DisableAuthProvider(string type)
        {
            try
            {
                var result = await _authProviderService.DisableAuthProviderAsync(type);
                if (!result)
                {
                    return NotFound(ApiResult.CreateFail($"找不到类型为 {type} 的认证提供程序", 404));
                }

                return Ok(ApiResult.CreateSuccess($"已成功禁用 {type} 认证提供程序"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "禁用认证提供程序失败: {ProviderType}", type);
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "禁用认证提供程序失败: {ProviderType}", type);
                return StatusCode(500, ApiResult.CreateFail("禁用认证提供程序失败", 500));
            }
        }

        /// <summary>
        /// 删除认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>操作结果</returns>
        [HttpDelete("{type}")]
        public async Task<IActionResult> DeleteAuthProvider(string type)
        {
            try
            {
                var result = await _authProviderService.DeleteAuthProviderAsync(type);
                if (!result)
                {
                    return NotFound(ApiResult.CreateFail($"找不到类型为 {type} 的认证提供程序", 404));
                }

                return Ok(ApiResult.CreateSuccess($"已成功删除 {type} 认证提供程序"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "删除认证提供程序失败: {ProviderType}", type);
                return BadRequest(ApiResult.CreateFail(ex.Message, 400));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除认证提供程序失败: {ProviderType}", type);
                return StatusCode(500, ApiResult.CreateFail("删除认证提供程序失败", 500));
            }
        }
    }
}