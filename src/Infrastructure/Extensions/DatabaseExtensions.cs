using GodApi.Infrastructure.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace GodApi.Infrastructure.Extensions;

/// <summary>
/// 数据库相关扩展方法
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// 初始化数据库
    /// </summary>
    /// <param name="app">应用程序构建器</param>
    /// <returns>应用程序构建器</returns>
    public static IApplicationBuilder InitializeDatabase(this IApplicationBuilder app)
    {
        using (var scope = app.ApplicationServices.CreateScope())
        {
            var services = scope.ServiceProvider;
            try
            {
                var dbContext = services.GetRequiredService<GodApiDbContext>();

                // 使用EnsureCreated代替Migrate，避免迁移错误
                dbContext.Database.EnsureCreated();

                // 初始化基础数据（如果需要的话）
                SeedData(dbContext, services);

                var logger = services.GetRequiredService<ILogger<GodApiDbContext>>();
                logger.LogInformation("已成功创建数据库");
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<GodApiDbContext>>();
                logger.LogError(ex, "初始化数据库时发生错误");

                // 在开发环境下，可以尝试创建数据库而不执行迁移
                // 这对于SQLite特别有用，因为它可以直接创建数据库文件
                try
                {
                    var dbContext = services.GetRequiredService<GodApiDbContext>();
                    dbContext.Database.EnsureCreated();

                    logger.LogInformation("已成功创建数据库，但未应用迁移");
                }
                catch (Exception ensureCreatedException)
                {
                    logger.LogError(ensureCreatedException, "尝试创建数据库时发生错误");
                }
            }
        }

        return app;
    }

    /// <summary>
    /// 初始化种子数据
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="services">服务提供器</param>
    private static void SeedData(GodApiDbContext dbContext, IServiceProvider services)
    {
        // 在这里添加初始化基础数据的代码
        // 例如添加默认角色、权限等
        
        try
        {
            SeedDefaultAdminUser(dbContext, services);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<GodApiDbContext>>();
            logger.LogError(ex, "初始化种子数据时发生错误");
        }
    }
    
    /// <summary>
    /// 创建默认管理员用户
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="services">服务提供器</param>
    private static void SeedDefaultAdminUser(GodApiDbContext dbContext, IServiceProvider services)
    {
        // 检查是否已存在管理员用户
        if (dbContext.Users.Any(u => u.Username == "admin"))
        {
            return; // 已存在，跳过
        }

        // 生成密码哈希 - 使用一个简单的方法
        string adminPassword = "admin123";
        string passwordHash = HashPassword(adminPassword);

        // 创建管理员角色
        var adminRole = new GodApi.Domain.Models.Access.Role("admin", "系统管理员", true);
        dbContext.Roles.Add(adminRole);

        // 创建管理员用户
        var adminUser = new GodApi.Domain.Models.Access.User(
            "admin",
            "admin@example.com", 
            passwordHash,
            new[] { adminRole }
        );
        
        dbContext.Users.Add(adminUser);
        dbContext.SaveChanges();

        var logger = services.GetRequiredService<ILogger<GodApiDbContext>>();
        logger.LogInformation("已创建默认管理员用户: admin / admin123");
    }
    
    /// <summary>
    /// 简单的密码哈希方法（用于种子数据）
    /// </summary>
    /// <param name="password">密码</param>
    /// <returns>密码哈希</returns>
    private static string HashPassword(string password)
    {
        // 使用固定的盐值进行简单哈希（仅用于种子数据）
        byte[] salt = Convert.FromBase64String("c2VlZGRhdGE="); // "seeddata" base64
        
        string hashed = Convert.ToBase64String(Microsoft.AspNetCore.Cryptography.KeyDerivation.KeyDerivation.Pbkdf2(
            password: password,
            salt: salt,
            prf: Microsoft.AspNetCore.Cryptography.KeyDerivation.KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 256 / 8));

        return $"PBKDF2:10000:{Convert.ToBase64String(salt)}:{hashed}";
    }
}