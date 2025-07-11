using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Auth;
using GodApi.Domain.Repositories;

namespace GodApi.Domain.Repositories.Auth
{
    /// <summary>
    /// 第三方认证提供商仓储接口
    /// </summary>
    public interface IAuthProviderRepository : IRepository<AuthProvider>
    {
        /// <summary>
        /// 获取所有认证提供商
        /// </summary>
        /// <returns>认证提供商列表</returns>
        Task<List<AuthProvider>> GetAllAsync();

        /// <summary>
        /// 根据类型获取认证提供商
        /// </summary>
        /// <param name="type">认证类型</param>
        /// <returns>认证提供商</returns>
        Task<AuthProvider> GetByTypeAsync(string type);

        /// <summary>
        /// 获取所有启用的认证提供商
        /// </summary>
        /// <returns>启用的认证提供商列表</returns>
        Task<List<AuthProvider>> GetEnabledAsync();

        /// <summary>
        /// 检查认证类型是否存在
        /// </summary>
        /// <param name="type">认证类型</param>
        /// <returns>是否存在</returns>
        Task<bool> ExistsByTypeAsync(string type);
    }
}