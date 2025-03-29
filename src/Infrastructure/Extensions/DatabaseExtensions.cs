using GodApi.Infrastructure.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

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
                // SeedData(dbContext);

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
    private static void SeedData(GodApiDbContext dbContext)
    {
        // 在这里添加初始化基础数据的代码
        // 例如添加默认角色、权限等

        // 保存更改
        dbContext.SaveChanges();
    }
}