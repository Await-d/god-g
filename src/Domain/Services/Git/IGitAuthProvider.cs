using System;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Git
{
    /// <summary>
    /// Git认证提供商接口
    /// </summary>
    /// <remarks>
    /// 定义Git认证提供商的通用契约，支持多种认证方式包括PAT、SSH密钥和GitHub App认证
    /// </remarks>
    public interface IGitAuthProvider : IDomainService
    {
        /// <summary>
        /// 认证类型
        /// </summary>
        GitAuthType AuthType { get; }

        /// <summary>
        /// 验证凭据有效性
        /// </summary>
        /// <param name="credentialData">凭据数据（加密后的）</param>
        /// <param name="repositoryUrl">仓库URL</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>验证结果</returns>
        Task<GitAuthResult> ValidateCredentialsAsync(string credentialData, string repositoryUrl, CancellationToken cancellationToken = default);

        /// <summary>
        /// 执行Git认证
        /// </summary>
        /// <param name="credentialData">凭据数据（加密后的）</param>
        /// <param name="repositoryUrl">仓库URL</param>
        /// <param name="operation">Git操作类型</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>认证结果</returns>
        Task<GitAuthResult> AuthenticateAsync(string credentialData, string repositoryUrl, GitOperation operation, CancellationToken cancellationToken = default);

        /// <summary>
        /// 刷新认证令牌（适用于过期令牌）
        /// </summary>
        /// <param name="credentialData">现有凭据数据</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>刷新后的凭据数据</returns>
        Task<string> RefreshTokenAsync(string credentialData, CancellationToken cancellationToken = default);

        /// <summary>
        /// 测试仓库访问权限
        /// </summary>
        /// <param name="credentialData">凭据数据</param>
        /// <param name="repositoryUrl">仓库URL</param>
        /// <param name="requiredPermissions">所需权限</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>权限测试结果</returns>
        Task<GitPermissionResult> TestRepositoryAccessAsync(string credentialData, string repositoryUrl, GitPermission requiredPermissions, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Git认证类型枚举
    /// </summary>
    public enum GitAuthType
    {
        /// <summary>
        /// Personal Access Token (PAT)
        /// </summary>
        PersonalAccessToken = 1,

        /// <summary>
        /// SSH Key
        /// </summary>
        SshKey = 2,

        /// <summary>
        /// GitHub App
        /// </summary>
        GitHubApp = 3
    }

    /// <summary>
    /// Git操作类型枚举
    /// </summary>
    public enum GitOperation
    {
        /// <summary>
        /// 克隆操作
        /// </summary>
        Clone = 1,

        /// <summary>
        /// 拉取操作
        /// </summary>
        Pull = 2,

        /// <summary>
        /// 推送操作
        /// </summary>
        Push = 3,

        /// <summary>
        /// 获取操作
        /// </summary>
        Fetch = 4,

        /// <summary>
        /// 读取操作（通用）
        /// </summary>
        Read = 5,

        /// <summary>
        /// 写入操作（通用）
        /// </summary>
        Write = 6
    }

    /// <summary>
    /// Git权限枚举（可组合）
    /// </summary>
    [Flags]
    public enum GitPermission
    {
        /// <summary>
        /// 无权限
        /// </summary>
        None = 0,

        /// <summary>
        /// 读取权限
        /// </summary>
        Read = 1,

        /// <summary>
        /// 写入权限
        /// </summary>
        Write = 2,

        /// <summary>
        /// 管理员权限
        /// </summary>
        Admin = 4,

        /// <summary>
        /// 完全访问权限
        /// </summary>
        FullAccess = Read | Write | Admin
    }

    /// <summary>
    /// Git认证结果
    /// </summary>
    public class GitAuthResult
    {
        /// <summary>
        /// 认证是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 错误消息（如果认证失败）
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 认证上下文（用于后续Git操作）
        /// </summary>
        public GitAuthContext AuthContext { get; set; }

        /// <summary>
        /// 令牌过期时间（如果适用）
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// 是否需要刷新令牌
        /// </summary>
        public bool RequiresRefresh { get; set; }

        /// <summary>
        /// 创建成功的认证结果
        /// </summary>
        /// <param name="authContext">认证上下文</param>
        /// <param name="expiresAt">过期时间</param>
        /// <returns>成功的认证结果</returns>
        public static GitAuthResult Success(GitAuthContext authContext, DateTime? expiresAt = null)
        {
            return new GitAuthResult
            {
                IsSuccess = true,
                AuthContext = authContext,
                ExpiresAt = expiresAt
            };
        }

        /// <summary>
        /// 创建失败的认证结果
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        /// <param name="requiresRefresh">是否需要刷新</param>
        /// <returns>失败的认证结果</returns>
        public static GitAuthResult Failure(string errorMessage, bool requiresRefresh = false)
        {
            return new GitAuthResult
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                RequiresRefresh = requiresRefresh
            };
        }
    }

    /// <summary>
    /// Git权限测试结果
    /// </summary>
    public class GitPermissionResult
    {
        /// <summary>
        /// 是否有权限
        /// </summary>
        public bool HasPermission { get; set; }

        /// <summary>
        /// 实际拥有的权限
        /// </summary>
        public GitPermission ActualPermissions { get; set; }

        /// <summary>
        /// 错误消息（如果权限检查失败）
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 创建成功的权限结果
        /// </summary>
        /// <param name="actualPermissions">实际权限</param>
        /// <returns>权限结果</returns>
        public static GitPermissionResult Success(GitPermission actualPermissions)
        {
            return new GitPermissionResult
            {
                HasPermission = true,
                ActualPermissions = actualPermissions
            };
        }

        /// <summary>
        /// 创建失败的权限结果
        /// </summary>
        /// <param name="errorMessage">错误消息</param>
        /// <returns>权限结果</returns>
        public static GitPermissionResult Failure(string errorMessage)
        {
            return new GitPermissionResult
            {
                HasPermission = false,
                ErrorMessage = errorMessage
            };
        }
    }

    /// <summary>
    /// Git认证上下文
    /// </summary>
    public class GitAuthContext
    {
        /// <summary>
        /// 认证类型
        /// </summary>
        public GitAuthType AuthType { get; set; }

        /// <summary>
        /// 用户标识
        /// </summary>
        public string UserIdentifier { get; set; }

        /// <summary>
        /// 访问令牌（用于HTTPS认证）
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// SSH密钥路径（用于SSH认证）
        /// </summary>
        public string SshKeyPath { get; set; }

        /// <summary>
        /// 认证数据（加密存储的额外信息）
        /// </summary>
        public string AuthData { get; set; }

        /// <summary>
        /// 认证范围/权限
        /// </summary>
        public string Scope { get; set; }
    }
}