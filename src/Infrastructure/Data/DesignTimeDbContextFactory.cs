using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace GodApi.Infrastructure.Data
{
    /// <summary>
    /// 设计时数据库上下文工厂，用于EF Core迁移命令
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<GodApiDbContext>
    {
        public GodApiDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Server=(localdb)\\mssqllocaldb;Database=GodApiDb;Trusted_Connection=True;MultipleActiveResultSets=true";

            var optionsBuilder = new DbContextOptionsBuilder<GodApiDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new GodApiDbContext(optionsBuilder.Options, new NullLoggerFactory());
        }
    }
}