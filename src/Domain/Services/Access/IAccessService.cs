using System;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Access;

/// <summary>
/// 访问控制领域服务接口
/// </summary>
public interface IAccessService : IDomainService
{
    /// <summary>
    /// 验证用户访问权限
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="resourceId">资源ID</param>
    /// <param name="permissionType">权限类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否有权限</returns>
    Task<bool> ValidateAccessAsync(Guid userId, Guid resourceId, string permissionType, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 授予用户访问权限
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="resourceId">资源ID</param>
    /// <param name="permissionType">权限类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task GrantAccessAsync(Guid userId, Guid resourceId, string permissionType, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 撤销用户访问权限
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="resourceId">资源ID</param>
    /// <param name="permissionType">权限类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RevokeAccessAsync(Guid userId, Guid resourceId, string permissionType, CancellationToken cancellationToken = default);
} 