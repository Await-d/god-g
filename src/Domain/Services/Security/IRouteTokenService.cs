// ******************************************************************
//       /\ /|       @file       IRouteTokenService.cs
//       \ V/        @brief      Route Token Validation Service Interface
//       | "")       @author     Claude, AI Assistant  
//       /  |
//      /  \\        @Modified   2025-09-28
//    *(__\_\        @Copyright  Copyright (c) , 2025-09-28 Claude
// ******************************************************************

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Security;

/// <summary>
/// 路由令牌验证服务接口
/// </summary>
public interface IRouteTokenService : IDomainService
{
    /// <summary>
    /// 验证访问令牌
    /// </summary>
    /// <param name="token">访问令牌</param>
    /// <param name="routeId">路由ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<TokenValidationResult> ValidateTokenAsync(string token, Guid routeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成访问令牌
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="expiresIn">过期时间（秒）</param>
    /// <param name="permissions">权限列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成的令牌</returns>
    Task<string> GenerateTokenAsync(Guid routeId, Guid? userId = null, int expiresIn = 3600, 
        IEnumerable<string>? permissions = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 撤销令牌（加入黑名单）
    /// </summary>
    /// <param name="token">要撤销的令牌</param>
    /// <param name="reason">撤销原因</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作是否成功</returns>
    Task<bool> RevokeTokenAsync(string token, string reason = "User request", CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查令牌是否在黑名单中
    /// </summary>
    /// <param name="tokenId">令牌ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否在黑名单中</returns>
    Task<bool> IsTokenBlacklistedAsync(string tokenId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 清理过期的黑名单令牌
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理的数量</returns>
    Task<int> CleanupExpiredBlacklistAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// 令牌验证结果
/// </summary>
public class TokenValidationResult
{
    /// <summary>
    /// 验证是否成功
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 失败原因
    /// </summary>
    public string? FailureReason { get; set; }

    /// <summary>
    /// 令牌ID
    /// </summary>
    public string? TokenId { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid? RouteId { get; set; }

    /// <summary>
    /// 权限列表
    /// </summary>
    public IEnumerable<string> Permissions { get; set; } = new List<string>();

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 颁发时间
    /// </summary>
    public DateTime? IssuedAt { get; set; }

    /// <summary>
    /// 创建成功结果
    /// </summary>
    public static TokenValidationResult Success(string tokenId, Guid? userId = null, Guid? routeId = null, 
        IEnumerable<string>? permissions = null, DateTime? expiresAt = null, DateTime? issuedAt = null)
    {
        return new TokenValidationResult
        {
            IsValid = true,
            TokenId = tokenId,
            UserId = userId,
            RouteId = routeId,
            Permissions = permissions ?? new List<string>(),
            ExpiresAt = expiresAt,
            IssuedAt = issuedAt
        };
    }

    /// <summary>
    /// 创建失败结果
    /// </summary>
    public static TokenValidationResult Failure(string reason)
    {
        return new TokenValidationResult
        {
            IsValid = false,
            FailureReason = reason
        };
    }
}