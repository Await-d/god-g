using GodApi.Domain.Events.Access;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// 资源配额服务实现
    /// </summary>
    public class ResourceQuotaService : DomainServiceBase, IResourceQuotaService
    {
        private readonly IUserResourceUsageRepository _resourceUsageRepository;
        private readonly IVipSubscriptionRepository _vipSubscriptionRepository;
        private readonly ICustomRouteRepository _customRouteRepository;
        private readonly IMediaFileRepository _mediaFileRepository;
        private readonly ILogger<ResourceQuotaService> _logger;
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// 创建资源配额服务实例
        /// </summary>
        public ResourceQuotaService(
            IUserResourceUsageRepository resourceUsageRepository,
            IVipSubscriptionRepository vipSubscriptionRepository,
            ICustomRouteRepository customRouteRepository,
            IMediaFileRepository mediaFileRepository,
            IDomainEventService domainEventService,
            ILogger<ResourceQuotaService> logger,
            IUserRepository userRepository)
            : base(domainEventService)
        {
            _resourceUsageRepository = resourceUsageRepository ?? throw new ArgumentNullException(nameof(resourceUsageRepository));
            _vipSubscriptionRepository = vipSubscriptionRepository ?? throw new ArgumentNullException(nameof(vipSubscriptionRepository));
            _customRouteRepository = customRouteRepository ?? throw new ArgumentNullException(nameof(customRouteRepository));
            _mediaFileRepository = mediaFileRepository ?? throw new ArgumentNullException(nameof(mediaFileRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        /// <inheritdoc />
        public async Task<UserResourceUsage> GetUserResourceUsageAsync(Guid userId)
        {
            try
            {
                return await _resourceUsageRepository.GetByUserIdAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户资源使用情况失败。用户ID: {UserId}", userId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<UserResourceUsage> EnsureUserResourceUsageExistsAsync(Guid userId)
        {
            try
            {
                var usage = await _resourceUsageRepository.GetByUserIdAsync(userId);
                if (usage == null)
                {
                    var newUsage = new UserResourceUsage(userId);
                    usage = await _resourceUsageRepository.AddAsync(newUsage);
                }
                return usage;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "确保用户资源使用情况记录存在失败。用户ID: {UserId}", userId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> HasSufficientCustomRouteQuotaAsync(Guid userId, int requiredCount = 1)
        {
            try
            {
                var quotaInfo = await GetQuotaInformationAsync(userId);
                return quotaInfo.CustomRouteUsed + requiredCount <= quotaInfo.CustomRouteQuota;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查用户自定义路由配额失败。用户ID: {UserId}, 所需数量: {RequiredCount}", userId, requiredCount);
                return false;
            }
        }

        /// <inheritdoc />
        public async Task<bool> HasSufficientMediaStorageQuotaAsync(Guid userId, long requiredSizeInMB)
        {
            try
            {
                var quotaInfo = await GetQuotaInformationAsync(userId);
                return quotaInfo.MediaStorageUsed + requiredSizeInMB <= quotaInfo.MediaStorageQuota;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查用户媒体存储配额失败。用户ID: {UserId}, 所需大小: {RequiredSize}MB", userId, requiredSizeInMB);
                return false;
            }
        }

        /// <inheritdoc />
        public async Task<(bool IsSuccessful, int RemainingQuota)> ConsumeCustomRouteQuotaAsync(Guid userId, int count = 1)
        {
            try
            {
                if (!await HasSufficientCustomRouteQuotaAsync(userId, count))
                {
                    var quotaInfo = await GetQuotaInformationAsync(userId);
                    return (false, quotaInfo.RemainingCustomRoutes);
                }

                var usage = await EnsureUserResourceUsageExistsAsync(userId);
                usage = await _resourceUsageRepository.IncrementCustomRouteCountAsync(userId, count);

                var quotaInformation = await GetQuotaInformationAsync(userId);

                // 检查是否接近配额限制
                if (quotaInformation.CustomRouteUsagePercentage >= 80)
                {
                    // 发布接近配额限制事件
                    PublishDomainEvent(new CustomRouteQuotaNearLimitEvent(
                        userId,
                        quotaInformation.CustomRouteUsed,
                        quotaInformation.CustomRouteQuota));
                }

                // 检查是否已达到配额限制
                if (quotaInformation.CustomRouteUsagePercentage >= 100)
                {
                    // 发布配额已用尽事件
                    PublishDomainEvent(new CustomRouteQuotaExceededEvent(
                        userId,
                        quotaInformation.CustomRouteUsed,
                        quotaInformation.CustomRouteQuota));
                }

                return (true, quotaInformation.RemainingCustomRoutes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "消耗自定义路由配额失败。用户ID: {UserId}, 数量: {Count}", userId, count);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<(bool IsSuccessful, long RemainingQuota)> ConsumeMediaStorageQuotaAsync(Guid userId, long sizeInMB)
        {
            try
            {
                if (!await HasSufficientMediaStorageQuotaAsync(userId, sizeInMB))
                {
                    var quotaInfo = await GetQuotaInformationAsync(userId);
                    return (false, quotaInfo.RemainingMediaStorage);
                }

                var usage = await EnsureUserResourceUsageExistsAsync(userId);
                usage = await _resourceUsageRepository.IncrementMediaStorageUsageAsync(userId, sizeInMB);

                var quotaInformation = await GetQuotaInformationAsync(userId);

                // 检查是否接近配额限制
                if (quotaInformation.MediaStorageUsagePercentage >= 80)
                {
                    // 发布接近配额限制事件
                    PublishDomainEvent(new MediaStorageQuotaNearLimitEvent(
                        userId,
                        quotaInformation.MediaStorageUsed,
                        quotaInformation.MediaStorageQuota));
                }

                // 检查是否已达到配额限制
                if (quotaInformation.MediaStorageUsagePercentage >= 100)
                {
                    // 发布配额已用尽事件
                    PublishDomainEvent(new MediaStorageQuotaExceededEvent(
                        userId,
                        quotaInformation.MediaStorageUsed,
                        quotaInformation.MediaStorageQuota));
                }

                return (true, quotaInformation.RemainingMediaStorage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "消耗媒体存储配额失败。用户ID: {UserId}, 大小: {Size}MB", userId, sizeInMB);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<(bool IsSuccessful, int RemainingQuota)> ReleaseCustomRouteQuotaAsync(Guid userId, int count = 1)
        {
            try
            {
                var usage = await EnsureUserResourceUsageExistsAsync(userId);
                usage = await _resourceUsageRepository.DecrementCustomRouteCountAsync(userId, count);

                var quotaInformation = await GetQuotaInformationAsync(userId);
                return (true, quotaInformation.RemainingCustomRoutes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "释放自定义路由配额失败。用户ID: {UserId}, 数量: {Count}", userId, count);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<(bool IsSuccessful, long RemainingQuota)> ReleaseMediaStorageQuotaAsync(Guid userId, long sizeInMB)
        {
            try
            {
                var usage = await EnsureUserResourceUsageExistsAsync(userId);
                usage = await _resourceUsageRepository.DecrementMediaStorageUsageAsync(userId, sizeInMB);

                var quotaInformation = await GetQuotaInformationAsync(userId);
                return (true, quotaInformation.RemainingMediaStorage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "释放媒体存储配额失败。用户ID: {UserId}, 大小: {Size}MB", userId, sizeInMB);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<QuotaInformation> GetQuotaInformationAsync(Guid userId)
        {
            try
            {
                var usage = await EnsureUserResourceUsageExistsAsync(userId);
                var subscription = await _vipSubscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);
                var user = await _userRepository.GetByIdAsync(userId);

                var result = new QuotaInformation
                {
                    CustomRouteUsed = usage.CustomRouteUsed,
                    MediaStorageUsed = usage.MediaStorageUsed
                };

                // 如果是管理员，设置无限配额
                if (user != null && user.Roles.Any(r => r.Name == "admin"))
                {
                    result.CustomRouteQuota = int.MaxValue;
                    result.MediaStorageQuota = long.MaxValue;
                    return result;
                }

                // 根据订阅级别设置配额
                if (subscription != null && subscription.IsValid())
                {
                    result.CustomRouteQuota = subscription.CustomRouteLimit;
                    result.MediaStorageQuota = subscription.MediaStorageLimit;
                }
                else
                {
                    // 免费用户的默认配额
                    result.CustomRouteQuota = 3;
                    result.MediaStorageQuota = 50; // 50MB
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户配额信息失败。用户ID: {UserId}", userId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<int> RecalculateCustomRouteUsageAsync(Guid userId)
        {
            try
            {
                var routes = await _customRouteRepository.GetByUserIdAsync(userId);
                var count = routes.Count();

                var usage = await EnsureUserResourceUsageExistsAsync(userId);
                usage = await _resourceUsageRepository.SetCustomRouteCountAsync(userId, count);

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重新计算用户自定义路由使用量失败。用户ID: {UserId}", userId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<long> RecalculateMediaStorageUsageAsync(Guid userId)
        {
            try
            {
                var files = await _mediaFileRepository.GetByUserIdAsync(userId);
                var size = files.Sum(f => f.SizeInMB);

                var usage = await EnsureUserResourceUsageExistsAsync(userId);
                usage = await _resourceUsageRepository.SetMediaStorageUsageAsync(userId, size);

                return size;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重新计算用户媒体存储使用量失败。用户ID: {UserId}", userId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<IEnumerable<(Guid UserId, string QuotaType, double UsagePercentage)>> GetUsersNearQuotaLimitAsync(double thresholdPercentage = 80)
        {
            try
            {
                var result = new List<(Guid UserId, string QuotaType, double UsagePercentage)>();

                var customRouteNearLimit = await _resourceUsageRepository.GetUsersNearCustomRouteQuotaAsync(thresholdPercentage);
                foreach (var (usage, quota) in customRouteNearLimit)
                {
                    if (quota > 0)
                    {
                        var percentage = (double)usage.CustomRouteUsed / quota * 100;
                        result.Add((usage.UserId, "CustomRoute", Math.Round(percentage, 2)));
                    }
                }

                var mediaStorageNearLimit = await _resourceUsageRepository.GetUsersNearMediaStorageQuotaAsync(thresholdPercentage);
                foreach (var (usage, quota) in mediaStorageNearLimit)
                {
                    if (quota > 0)
                    {
                        var percentage = (double)usage.MediaStorageUsed / quota * 100;
                        result.Add((usage.UserId, "MediaStorage", Math.Round(percentage, 2)));
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取接近配额限制的用户失败。阈值: {Threshold}%", thresholdPercentage);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<int> ProcessQuotaWarningsAsync(double thresholdPercentage = 80)
        {
            try
            {
                var usersNearLimit = await GetUsersNearQuotaLimitAsync(thresholdPercentage);
                int notificationsCount = 0;

                foreach (var (userId, quotaType, usagePercentage) in usersNearLimit)
                {
                    try
                    {
                        var usage = await _resourceUsageRepository.GetByUserIdAsync(userId);

                        // 检查上次警告时间，避免频繁警告
                        if (usage.LastWarningDate == null || (DateTime.UtcNow - usage.LastWarningDate.Value).TotalDays >= 1)
                        {
                            if (quotaType == "CustomRoute")
                            {
                                var quotaInfo = await GetQuotaInformationAsync(userId);

                                // 发布接近配额限制事件
                                PublishDomainEvent(new CustomRouteQuotaNearLimitEvent(
                                    userId,
                                    quotaInfo.CustomRouteUsed,
                                    quotaInfo.CustomRouteQuota));

                                if (usagePercentage >= 100)
                                {
                                    // 发布配额已用尽事件
                                    PublishDomainEvent(new CustomRouteQuotaExceededEvent(
                                        userId,
                                        quotaInfo.CustomRouteUsed,
                                        quotaInfo.CustomRouteQuota));
                                }
                            }
                            else if (quotaType == "MediaStorage")
                            {
                                var quotaInfo = await GetQuotaInformationAsync(userId);

                                // 发布接近配额限制事件
                                PublishDomainEvent(new MediaStorageQuotaNearLimitEvent(
                                    userId,
                                    quotaInfo.MediaStorageUsed,
                                    quotaInfo.MediaStorageQuota));

                                if (usagePercentage >= 100)
                                {
                                    // 发布配额已用尽事件
                                    PublishDomainEvent(new MediaStorageQuotaExceededEvent(
                                        userId,
                                        quotaInfo.MediaStorageUsed,
                                        quotaInfo.MediaStorageQuota));
                                }
                            }

                            usage.UpdateLastWarningDate();
                            await _resourceUsageRepository.UpdateAsync(usage);
                            notificationsCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "处理用户配额警告失败。用户ID: {UserId}, 配额类型: {QuotaType}", userId, quotaType);
                    }
                }

                return notificationsCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理配额警告失败。阈值: {Threshold}%", thresholdPercentage);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> CheckAndUpgradeQuotasAsync(Guid userId)
        {
            try
            {
                // 确保资源使用情况记录存在
                await EnsureUserResourceUsageExistsAsync(userId);

                // 这里不需要特别的逻辑，因为配额是在GetQuotaInformationAsync中根据订阅动态计算的
                // 只需要确保资源使用记录存在，并返回成功
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查并升级用户配额失败。用户ID: {UserId}", userId);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<long> GetMediaStorageQuotaAsync(Guid userId)
        {
            try
            {
                var quotaInfo = await GetQuotaInformationAsync(userId);
                return quotaInfo.MediaStorageQuota;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户媒体存储配额失败。用户ID: {UserId}", userId);
                throw;
            }
        }
    }
}