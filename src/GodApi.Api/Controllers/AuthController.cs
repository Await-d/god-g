using GodApi.Api.Models.Requests.Auth;
using GodApi.Api.Models.Responses;
using Application.Auth;
using Application.Auth.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using GodApi.Application.Auth;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Responses;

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
            // 获取客户端IP地址
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            _logger.LogInformation("用户尝试登录: {Username}, IP: {IpAddress}", request.Username, ipAddress);

            var result = await _authService.LoginAsync(
                request.Username,
                request.Password,
                request.RememberMe,
                request.CaptchaCode,
                request.CaptchaId,
                ipAddress);  // 传递IP地址参数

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

        /// <summary>
        /// 验证用户邮箱
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="token">验证令牌</param>
        /// <returns>验证结果</returns>
        [HttpGet("verify-email")]
        [AllowAnonymous]
        public async Task<ApiResult<bool>> VerifyEmail([FromQuery] string userId, [FromQuery] string token)
        {
            _logger.LogInformation("验证用户邮箱: {UserId}", userId);

            var result = await _authService.VerifyEmailAsync(userId, token);

            if (result)
            {
                return ApiResult<bool>.CreateSuccess(true, "邮箱验证成功");
            }

            return ApiResult<bool>.CreateFail("邮箱验证失败", 400);
        }

        /// <summary>
        /// 重新发送验证邮件
        /// </summary>
        /// <param name="email">邮箱地址</param>
        /// <returns>发送结果</returns>
        [HttpPost("resend-verification")]
        [AllowAnonymous]
        public async Task<ApiResult<bool>> ResendVerificationEmail([FromBody] string email)
        {
            _logger.LogInformation("重新发送验证邮件: {Email}", email);

            var result = await _authService.ResendVerificationEmailAsync(email);

            if (result)
            {
                return ApiResult<bool>.CreateSuccess(true, "验证邮件已发送");
            }

            return ApiResult<bool>.CreateFail("发送验证邮件失败", 400);
        }

        /// <summary>
        /// 忘记密码
        /// </summary>
        /// <param name="request">忘记密码请求</param>
        /// <returns>处理结果</returns>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<ApiResult<bool>> ForgotPassword([FromBody] ForgotPasswordRequestVo request)
        {
            _logger.LogInformation("用户请求重置密码: {Email}", request.Email);

            var result = await _authService.ForgotPasswordAsync(
                request.Email,
                request.CaptchaCode,
                request.CaptchaId);

            if (result)
            {
                return ApiResult<bool>.CreateSuccess(true, "重置密码邮件已发送");
            }

            return ApiResult<bool>.CreateFail("发送重置密码邮件失败", 400);
        }

        /// <summary>
        /// 重置密码
        /// </summary>
        /// <param name="request">重置密码请求</param>
        /// <returns>重置结果</returns>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<ApiResult<bool>> ResetPassword([FromBody] ResetPasswordRequestVo request)
        {
            _logger.LogInformation("用户重置密码: {UserId}", request.UserId);

            var result = await _authService.ResetPasswordAsync(
                request.UserId,
                request.Token,
                request.NewPassword);

            if (result)
            {
                return ApiResult<bool>.CreateSuccess(true, "密码重置成功");
            }

            return ApiResult<bool>.CreateFail("密码重置失败", 400);
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="request">修改密码请求</param>
        /// <returns>修改结果</returns>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<ApiResult<bool>> ChangePassword([FromBody] ChangePasswordRequestVo request)
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation("用户修改密码: {UserId}", userId);

            var result = await _authService.ChangePasswordAsync(
                userId,
                request.OldPassword,
                request.NewPassword);

            if (result)
            {
                return ApiResult<bool>.CreateSuccess(true, "密码修改成功");
            }

            return ApiResult<bool>.CreateFail("密码修改失败", 400);
        }

        /// <summary>
        /// 获取第三方登录URL
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns>第三方登录URL</returns>
        [HttpPost("oauth/url")]
        [AllowAnonymous]
        public async Task<ApiResult<string>> GetOAuthUrl([FromBody] OAuthLoginRequestVo request)
        {
            _logger.LogInformation("获取第三方登录URL: {Provider}", request.Provider);

            var url = await _authService.GetOAuthUrlAsync(
                request.Provider,
                request.RedirectUrl,
                request.State);

            return ApiResult<string>.CreateSuccess(url, "获取成功");
        }

        /// <summary>
        /// 第三方登录回调 (GET方式)
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="code">授权码</param>
        /// <param name="state">状态参数</param>
        /// <returns>登录结果</returns>
        [HttpGet("oauth/callback")]
        [AllowAnonymous]
        public async Task<ApiResult<LoginResultDto>> OAuthCallbackGet(
            [FromQuery] string provider,
            [FromQuery] string code,
            [FromQuery] string state)
        {
            _logger.LogInformation("处理第三方登录GET回调: {Provider}", provider);

            var result = await _authService.OAuthCallbackAsync(
                provider,
                code,
                state);

            return ApiResult<LoginResultDto>.CreateSuccess(result, "第三方登录成功");
        }

        /// <summary>
        /// 第三方登录回调 (POST方式)
        /// </summary>
        /// <param name="request">回调请求</param>
        /// <returns>登录结果</returns>
        [HttpPost("oauth/callback")]
        [AllowAnonymous]
        public async Task<ApiResult<LoginResultDto>> OAuthCallback([FromBody] OAuthCallbackRequestVo request)
        {
            _logger.LogInformation("处理第三方登录POST回调: {Provider}", request.Provider);

            var result = await _authService.OAuthCallbackAsync(
                request.Provider,
                request.Code,
                request.State);

            return ApiResult<LoginResultDto>.CreateSuccess(result, "第三方登录成功");
        }

        /// <summary>
        /// 绑定第三方账号
        /// </summary>
        /// <param name="request">绑定请求</param>
        /// <returns>绑定结果</returns>
        [HttpPost("oauth/bind")]
        [Authorize]
        public async Task<ApiResult<bool>> BindOAuthAccount([FromBody] BindOAuthAccountRequestVo request)
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation("用户绑定第三方账号: {UserId}, {Provider}", userId, request.Provider);

            var result = await _authService.BindOAuthAccountAsync(
                userId,
                request.Provider,
                request.Code);

            if (result)
            {
                return ApiResult<bool>.CreateSuccess(true, "绑定成功");
            }

            return ApiResult<bool>.CreateFail("绑定失败", 400);
        }

        /// <summary>
        /// 解绑第三方账号
        /// </summary>
        /// <param name="request">解绑请求</param>
        /// <returns>解绑结果</returns>
        [HttpPost("oauth/unbind")]
        [Authorize]
        public async Task<ApiResult<bool>> UnbindOAuthAccount([FromBody] UnbindOAuthAccountRequestVo request)
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation("用户解绑第三方账号: {UserId}, {Provider}", userId, request.Provider);

            var result = await _authService.UnbindOAuthAccountAsync(
                userId,
                request.Provider);

            if (result)
            {
                return ApiResult<bool>.CreateSuccess(true, "解绑成功");
            }

            return ApiResult<bool>.CreateFail("解绑失败", 400);
        }

        /// <summary>
        /// 获取已绑定的第三方账号列表
        /// </summary>
        /// <returns>第三方账号列表</returns>
        [HttpGet("oauth/accounts")]
        [Authorize]
        public async Task<ApiResult<List<OAuthAccountDto>>> GetOAuthAccounts()
        {
            var userId = User.FindFirst("sub")?.Value;
            _logger.LogInformation("获取用户绑定的第三方账号列表: {UserId}", userId);

            var accounts = await _authService.GetOAuthAccountsAsync(userId);

            return ApiResult<List<OAuthAccountDto>>.CreateSuccess(accounts, "获取成功");
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request">注册请求</param>
        /// <returns>注册结果</returns>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ApiResult<string>> Register([FromBody] RegisterRequestVo request)
        {
            // 获取客户端IP地址
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            _logger.LogInformation("用户尝试注册: {Username}, {Email}, IP: {IpAddress}", request.Username, request.Email, ipAddress);

            var userId = await _authService.RegisterAsync(
                request.Username,
                request.Email,
                request.Password,
                ipAddress);  // 传递IP地址参数

            return ApiResult<string>.CreateSuccess(userId, "注册成功，请查收邮件激活账号");
        }

        /// <summary>
        /// 验证令牌
        /// </summary>
        /// <param name="request">包含令牌的请求</param>
        /// <returns>验证结果</returns>
        [HttpPost("validate-token")]
        [AllowAnonymous]
        public ApiResult<bool> ValidateToken([FromBody] ValidateTokenRequestVo request)
        {
            _logger.LogInformation("验证令牌");

            if (string.IsNullOrEmpty(request.Token))
            {
                return ApiResult<bool>.CreateFail("令牌不能为空", 400);
            }

            var isValid = _authService.ValidateToken(request.Token);

            if (isValid)
            {
                return ApiResult<bool>.CreateSuccess(true, "令牌有效");
            }

            return ApiResult<bool>.CreateFail("令牌无效", 401);
        }

        /// <summary>
        /// 获取当前用户个人资料
        /// </summary>
        /// <returns>用户个人资料</returns>
        [HttpGet("profile")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResult<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserProfile(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userProfile = await _authService.GetUserProfileAsync(userId, cancellationToken);

            return Ok(ApiResult<UserProfileDto>.CreateSuccess(userProfile));
        }

        /// <summary>
        /// 更新当前用户个人资料
        /// </summary>
        /// <param name="request">更新资料请求</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>更新后的用户个人资料</returns>
        [HttpPut("profile")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResult<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateProfileRequestVo request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResult.CreateFail("请求数据无效"));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userProfile = await _authService.UpdateUserProfileAsync(
                userId,
                request.Username,
                request.Email,
                request.Avatar,
                cancellationToken);

            return Ok(ApiResult<UserProfileDto>.CreateSuccess(userProfile));
        }
    }
}