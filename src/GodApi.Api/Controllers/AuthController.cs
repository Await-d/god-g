using GodApi.Api.Models.Requests.Auth;
using Application.Auth;
using Application.Auth.Dtos;
using GodApi.Api.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GodApi.Api.Controllers
{
    /// <summary>
    /// 认证控制器
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthApplicationService _authService;
        private readonly ILogger<AuthController> _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="authService">认证服务</param>
        /// <param name="logger">日志记录器</param>
        public AuthController(
            IAuthApplicationService authService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求</param>
        /// <returns>登录结果</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ApiResult<LoginResultDto>> Login([FromBody] LoginRequestVo request)
        {
            _logger.LogInformation("用户尝试登录: {Username}", request.Username);

            var result = await _authService.LoginAsync(
                request.Username,
                request.Password,
                request.RememberMe,
                request.CaptchaCode,
                request.CaptchaId);

            return ApiResult<LoginResultDto>.CreateSuccess(result, "登录成功");
        }

        /// <summary>
        /// 用户注销
        /// </summary>
        /// <returns>注销结果</returns>
        [HttpPost("logout")]
        [Authorize]
        public async Task<ApiResult> Logout()
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation("用户注销: {UserId}", userId);

            await _authService.LogoutAsync(userId);

            return ApiResult.CreateSuccess("注销成功");
        }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        /// <param name="refreshToken">刷新令牌</param>
        /// <returns>新的访问令牌</returns>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ApiResult<TokenDto>> RefreshToken([FromBody] string refreshToken)
        {
            var result = await _authService.RefreshTokenAsync(refreshToken);
            return ApiResult<TokenDto>.CreateSuccess(result, "令牌刷新成功");
        }

        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <returns>验证码图片和ID</returns>
        [HttpGet("captcha")]
        [AllowAnonymous]
        public ApiResult<CaptchaDto> GetCaptcha()
        {
            var captcha = _authService.GenerateCaptcha();
            return ApiResult<CaptchaDto>.CreateSuccess(captcha);
        }
    }
}