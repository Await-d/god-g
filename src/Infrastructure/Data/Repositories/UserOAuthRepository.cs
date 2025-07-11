using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories
{
    /// <summary>
    /// 用户第三方账号仓储实现
    /// </summary>
    public class UserOAuthRepository : RepositoryBase<UserOAuth>, IUserOAuthRepository
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContext">数据库上下文</param>
        public UserOAuthRepository(GodApiDbContext dbContext) : base(dbContext)
        {
        }

        /// <summary>
        /// 根据第三方提供商和账号ID查找绑定记录
        /// </summary>
        /// <param name="provider">第三方提供商</param>
        /// <param name="providerId">第三方账号ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定记录</returns>
        public async Task<UserOAuth> FindByProviderInfoAsync(string provider, string providerId, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(o => o.Provider == provider && o.ProviderId == providerId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>
        /// 根据用户ID和提供商查找绑定记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="provider">第三方提供商</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定记录</returns>
        public async Task<UserOAuth> FindByUserIdAndProviderAsync(Guid userId, string provider, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(o => o.UserId == userId && o.Provider == provider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>
        /// 获取用户的所有第三方账号绑定
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>绑定记录列表</returns>
        public async Task<List<UserOAuth>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(o => o.UserId == userId)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// 更新OAuth记录
        /// </summary>
        /// <param name="id">记录ID</param>
        /// <param name="entity">实体</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>任务</returns>
        public async Task UpdateAsync(Guid id, UserOAuth entity, CancellationToken cancellationToken = default)
        {
            var existing = await GetByIdAsync(id, cancellationToken);
            if (existing != null)
            {
                DbContext.Entry(existing).State = EntityState.Detached;
                DbContext.Entry(entity).State = EntityState.Modified;
                await DbContext.SaveChangesAsync(cancellationToken);
            }
        }

        /// <summary>
        /// 删除OAuth记录
        /// </summary>
        /// <param name="id">记录ID</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>任务</returns>
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                DbSet.Remove(entity);
                await DbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }
}