using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Repositories
{
    /// <summary>
    /// 用户第三方账号仓储接口
    /// </summary>
    public interface IUserOAuthRepository : IRepository<UserOAuth>
    {
        /// <summary>
        /// 根据第三方提供商和账号ID查找绑定记录
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="providerId">第三方账号ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定记录</returns>
        Task<UserOAuth> FindByProviderInfoAsync(string provider, string providerId, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据用户ID和提供商查找绑定记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">第三方提供商</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定记录</returns>
        Task<UserOAuth> FindByUserIdAndProviderAsync(Guid userId, string provider, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取用户的所有第三方账号绑定
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定记录列表</returns>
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