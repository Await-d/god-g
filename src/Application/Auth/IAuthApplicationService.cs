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
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>JWT令牌</returns>
    Task<string> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
    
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
} 