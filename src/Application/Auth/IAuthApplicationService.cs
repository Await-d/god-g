using Application.Auth.Dtos;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Application.Auth;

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
    /// <param name="ipAddress">客户端IP地址</param>
    /// <returns>登录结果</returns>
    Task<LoginResultDto> LoginAsync(string username, string password, bool rememberMe, string captchaCode, string captchaId, string ipAddress = null);

    /// <summary>
    /// 用户注册
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="email">邮箱</param>
    /// <param name="password">密码</param>
    /// <param name="ipAddress">客户端IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户ID</returns>
    Task<string> RegisterAsync(string username, string email, string password, string? ipAddress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证邮箱
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="token">验证令牌</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<bool> VerifyEmailAsync(string userId, string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// 重新发送验证邮件
    /// </summary>
    /// <param name="email">邮箱地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>发送结果</returns>
    Task<bool> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证JWT令牌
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

    /// <summary>
    /// 忘记密码
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="captchaCode">验证码</param>
    /// <param name="captchaId">验证码ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>发送结果</returns>
    Task<bool> ForgotPasswordAsync(string email, string captchaCode, string captchaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 重置密码
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="token">重置令牌</param>
    /// <param name="newPassword">新密码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>重置结果</returns>
    Task<bool> ResetPasswordAsync(string userId, string token, string newPassword, CancellationToken cancellationToken = default);

    /// <summary>
    /// 修改密码
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="oldPassword">旧密码</param>
    /// <param name="newPassword">新密码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>修改结果</returns>
    Task<bool> ChangePasswordAsync(string userId, string oldPassword, string newPassword, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取第三方登录URL
    /// </summary>
    /// <param name="provider">第三方提供商(如:google,facebook,wechat,github等)</param>
    /// <param name="redirectUrl">登录成功后重定向URL</param>
    /// <param name="state">状态参数，用于防止CSRF攻击</param>
    /// <returns>授权URL</returns>
    Task<string> GetOAuthUrlAsync(string provider, string redirectUrl, string state = null);

    /// <summary>
    /// 第三方登录回调处理
    /// </summary>
    /// <param name="provider">第三方提供商</param>
    /// <param name="code">授权码</param>
    /// <param name="state">状态参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>登录结果</returns>
    Task<LoginResultDto> OAuthCallbackAsync(string provider, string code, string state, CancellationToken cancellationToken = default);

    /// <summary>
    /// 绑定第三方账号
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="provider">第三方提供商</param>
    /// <param name="code">授权码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>绑定结果</returns>
    Task<bool> BindOAuthAccountAsync(string userId, string provider, string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// 解绑第三方账号
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="provider">第三方提供商</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解绑结果</returns>
    Task<bool> UnbindOAuthAccountAsync(string userId, string provider, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取已绑定的第三方账号列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>第三方账号列表</returns>
    Task<List<OAuthAccountDto>> GetOAuthAccountsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户个人资料
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户个人资料</returns>
    Task<UserProfileDto> GetUserProfileAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新用户个人资料
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    /// <param name="email">邮箱</param>
    /// <param name="avatar">头像URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的用户个人资料</returns>
    Task<UserProfileDto> UpdateUserProfileAsync(string userId, string username, string email, string avatar = null, CancellationToken cancellationToken = default);
}