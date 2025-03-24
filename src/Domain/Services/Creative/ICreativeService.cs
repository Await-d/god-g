using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.Creative;

/// <summary>
/// 创意领域服务接口
/// </summary>
public interface ICreativeService : IDomainService
{
    /// <summary>
    /// 创建设计项目
    /// </summary>
    /// <param name="name">项目名称</param>
    /// <param name="description">项目描述</param>
    /// <param name="ownerId">所有者ID</param>
    /// <param name="teamMembers">团队成员ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>项目ID</returns>
    Task<Guid> CreateProjectAsync(string name, string description, Guid ownerId, IEnumerable<Guid> teamMembers, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 添加设计资源
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="resourceName">资源名称</param>
    /// <param name="resourceType">资源类型</param>
    /// <param name="resourceData">资源数据</param>
    /// <param name="creatorId">创建者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>资源ID</returns>
    Task<Guid> AddResourceAsync(Guid projectId, string resourceName, string resourceType, byte[] resourceData, Guid creatorId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 创建设计版本
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="versionName">版本名称</param>
    /// <param name="resources">资源ID列表</param>
    /// <param name="creatorId">创建者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>版本ID</returns>
    Task<Guid> CreateVersionAsync(Guid projectId, string versionName, IEnumerable<Guid> resources, Guid creatorId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取项目所有版本
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>版本列表</returns>
    Task<IEnumerable<object>> GetProjectVersionsAsync(Guid projectId, CancellationToken cancellationToken = default);
} 