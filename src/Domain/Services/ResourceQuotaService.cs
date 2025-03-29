using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Repositories;

namespace GodApi.Domain.Services;

/// <summary>
/// 资源配额服务实现
/// </summary>
public class ResourceQuotaService : DomainServiceBase, IResourceQuotaService
{
    private readonly IUserResourceUsageRepository _userResourceUsageRepository;
    private readonly Access.IResourceQuotaService _accessResourceQuotaService;

    /// <summary>
    /// 构造函数
    /// </summary>
    public ResourceQuotaService(
        IUserResourceUsageRepository userResourceUsageRepository,
        Access.IResourceQuotaService accessResourceQuotaService,
        IDomainEventService domainEventService) : base(domainEventService)
    {
        _userResourceUsageRepository = userResourceUsageRepository;
        _accessResourceQuotaService = accessResourceQuotaService;
    }

    /// <inheritdoc/>
    public async Task<UserResourceUsage> GetUserResourceUsageAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _accessResourceQuotaService.GetUserResourceUsageAsync(userId);
    }

    /// <inheritdoc/>
    public async Task<UserResourceUsage> EnsureUserResourceUsageExistsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _accessResourceQuotaService.EnsureUserResourceUsageExistsAsync(userId);
    }

    /// <inheritdoc/>
    public async Task<bool> HasSufficientCustomRouteQuotaAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _accessResourceQuotaService.HasSufficientCustomRouteQuotaAsync(userId);
    }

    /// <inheritdoc/>
    public async Task<bool> HasSufficientMediaStorageQuotaAsync(Guid userId, long sizeInMB, CancellationToken cancellationToken = default)
    {
        return await _accessResourceQuotaService.HasSufficientMediaStorageQuotaAsync(userId, sizeInMB);
    }

    /// <inheritdoc/>
    public async Task ConsumeCustomRouteQuotaAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _accessResourceQuotaService.ConsumeCustomRouteQuotaAsync(userId);
    }

    /// <inheritdoc/>
    public async Task ConsumeMediaStorageQuotaAsync(Guid userId, long sizeInMB, CancellationToken cancellationToken = default)
    {
        await _accessResourceQuotaService.ConsumeMediaStorageQuotaAsync(userId, sizeInMB);
    }

    /// <inheritdoc/>
    public async Task ReleaseCustomRouteQuotaAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _accessResourceQuotaService.ReleaseCustomRouteQuotaAsync(userId);
    }

    /// <inheritdoc/>
    public async Task ReleaseMediaStorageQuotaAsync(Guid userId, long sizeInMB, CancellationToken cancellationToken = default)
    {
        await _accessResourceQuotaService.ReleaseMediaStorageQuotaAsync(userId, sizeInMB);
    }

    /// <inheritdoc/>
    public async Task<QuotaInformation> GetQuotaInformationAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _accessResourceQuotaService.GetQuotaInformationAsync(userId);
    }

    /// <inheritdoc/>
    public async Task RecalculateUsageAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _accessResourceQuotaService.RecalculateCustomRouteUsageAsync(userId);
        await _accessResourceQuotaService.RecalculateMediaStorageUsageAsync(userId);
    }

    /// <inheritdoc/>
    public async Task ProcessQuotaWarningsAsync(CancellationToken cancellationToken = default)
    {
        await _accessResourceQuotaService.ProcessQuotaWarningsAsync();
    }
}