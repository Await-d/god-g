using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories
{
    /// <summary>
    /// 用户OAuth仓储接口
    /// </summary>
    public interface IUserOAuthRepository : IRepository<UserOAuth>
    {
        /// <summary>
        /// 根据提供商信息查找用户OAuth记录
        /// </summary>
        /// <param name="provider">提供商</param>
        /// <param name="providerId">提供商ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户OAuth记录</returns>
        Task<UserOAuth> FindByProviderInfoAsync(string provider, string providerId, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据用户ID和提供商查找用户OAuth记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">提供商</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户OAuth记录</returns>
        Task<UserOAuth> FindByUserIdAndProviderAsync(Guid userId, string provider, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据用户ID获取所有OAuth记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户OAuth记录列表</returns>
        Task<List<UserOAuth>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新OAuth记录
        /// </summary>
        /// <param name="id">记录ID</param>
        /// <param name="entity">实体</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>任务</returns>
        Task UpdateAsync(Guid id, UserOAuth entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// 删除OAuth记录
        /// </summary>
        /// <param name="id">记录ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>任务</returns>
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}