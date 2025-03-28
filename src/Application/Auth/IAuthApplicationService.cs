using System.Threading;
using System.Threading.Tasks;
using Application.Auth.Dtos;

namespace Application.Auth;

/// <summary>
/// 认证应用服务接口
/// </summary>
public interface IAuthApplicationService
{
    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="password">密码</param>
    /// <param name="rememberMe">记住登录状态</param>
    /// <param name="captchaCode">验证码</param>
    /// <param name="captchaId">验证码ID</param>
    /// <returns>登录结果</returns>
    Task<LoginResultDto> LoginAsync(string username, string password, bool rememberMe, string captchaCode, string captchaId);

    /// <summary>
    /// 用户注册
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="email">邮箱</param>
    /// <param name="password">密码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户ID</returns>
    Task<string> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证令牌
    /// </summary>
    /// <param name="token">JWT令牌</param>
    /// <returns>是否有效</returns>
    bool ValidateToken(string token);

    /// <summary>
    /// 用户注销
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <returns>任务</returns>
    Task LogoutAsync(string userId);

    /// <summary>
    /// 刷新令牌
    /// </summary>
    /// <param name="refreshToken">刷新令牌</param>
    /// <returns>新的访问令牌</returns>
    Task<TokenDto> RefreshTokenAsync(string refreshToken);

    /// <summary>
    /// 生成验证码
    /// </summary>
    /// <returns>验证码信息</returns>
    CaptchaDto GenerateCaptcha();
}