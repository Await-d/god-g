using GodApi.Api.Models.Requests.Auth;
using GodApi.Api.Models.Responses;
using GodApi.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GodApi.Api.Controllers;

/// <summary>
/// 认证控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthApplicationService _authService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="authService">认证应用服务</param>
    public AuthController(IAuthApplicationService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="request">登录请求</param>
    /// <returns>登录结果</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResult<LoginResponseVo>> Login([FromBody] LoginRequestVo request)
    {
        var token = await _authService.LoginAsync(request.Username, request.Password);
        
        var response = new LoginResponseVo
        {
            Token = token,
            Username = request.Username
        };
        
        return ApiResult<LoginResponseVo>.CreateSuccess(response);
    }

    /// <summary>
    /// 用户注册
    /// </summary>
    /// <param name="request">注册请求</param>
    /// <returns>注册结果</returns>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ApiResult<RegisterResponseVo>> Register([FromBody] RegisterRequestVo request)
    {
        var userId = await _authService.RegisterAsync(request.Username, request.Email, request.Password);
        
        var response = new RegisterResponseVo
        {
            UserId = userId,
            Username = request.Username
        };
        
        return ApiResult<RegisterResponseVo>.CreateSuccess(response);
    }

    /// <summary>
    /// 验证令牌
    /// </summary>
    /// <param name="request">验证请求</param>
    /// <returns>验证结果</returns>
    [HttpPost("validate")]
    [AllowAnonymous]
    public ApiResult<bool> ValidateToken([FromBody] ValidateTokenRequestVo request)
    {
        var isValid = _authService.ValidateToken(request.Token);
        return ApiResult<bool>.CreateSuccess(isValid);
    }

    /// <summary>
    /// 获取当前用户信息
    /// </summary>
    /// <returns>用户信息</returns>
    [HttpGet("me")]
    [Authorize]
    public ApiResult<UserInfoVo> GetCurrentUser()
    {
        var userInfo = new UserInfoVo
        {
            Username = User.Identity.Name,
            Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
            Roles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList()
        };
        
        return ApiResult<UserInfoVo>.CreateSuccess(userInfo);
    }
} 