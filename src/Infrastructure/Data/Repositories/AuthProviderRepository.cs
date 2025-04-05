// // ******************************************************************
// //       /\ /|       @file       AuthProviderRepository.cs
// //       \ V/        @brief      await29
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-04-05 17:04
// //    *(__\_\        @Copyright  Copyright (c) , 2025-04-05 17:04 Await
// // ******************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GodApi.Domain.Models.Auth;
using GodApi.Domain.Repositories.Auth;
using Microsoft.EntityFrameworkCore;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 认证提供程序仓储实现
/// </summary>
public class AuthProviderRepository : Repository<AuthProvider>, IAuthProviderRepository
{
    private readonly GodApiDbContext _dbContext;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    public AuthProviderRepository(GodApiDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// 获取所有认证提供程序
    /// </summary>
    /// <returns>认证提供程序列表</returns>
    public async Task<List<AuthProvider>> GetAllAsync()
    {
        return await _dbContext.AuthProviders
            .OrderBy(p => p.Order)
            .ToListAsync();
    }

    /// <summary>
    /// 根据类型获取认证提供程序
    /// </summary>
    /// <param name="type">提供程序类型</param>
    /// <returns>认证提供程序</returns>
    public async Task<AuthProvider> GetByTypeAsync(string type)
    {
        return await _dbContext.AuthProviders
            .FirstOrDefaultAsync(p => p.Type == type);
    }

    /// <summary>
    /// 获取所有启用的认证提供程序
    /// </summary>
    /// <returns>启用的认证提供程序列表</returns>
    public async Task<List<AuthProvider>> GetEnabledAsync()
    {
        return await _dbContext.AuthProviders
            .Where(p => p.Enabled)
            .OrderBy(p => p.Order)
            .ToListAsync();
    }

    /// <summary>
    /// 检查指定类型的认证提供程序是否存在
    /// </summary>
    /// <param name="type">提供程序类型</param>
    /// <returns>是否存在</returns>
    public async Task<bool> ExistsByTypeAsync(string type)
    {
        return await _dbContext.AuthProviders
            .AnyAsync(p => p.Type == type);
    }
}