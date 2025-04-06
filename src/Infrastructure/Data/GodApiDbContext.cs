using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Models.Auth;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Models.Route;
using GodApi.Domain.Models.Technical;

namespace GodApi.Infrastructure.Data;

/// <summary>
/// GodApi数据库上下文
/// </summary>
public class GodApiDbContext : DbContext
{
    private readonly ILoggerFactory _loggerFactory;

    /// <summary>
    /// 用户
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// 角色
    /// </summary>
    public DbSet<Role> Roles { get; set; }

    /// <summary>
    /// 权限
    /// </summary>
    public DbSet<Permission> Permissions { get; set; }

    /// <summary>
    /// 第三方认证提供商
    /// </summary>
    public DbSet<AuthProvider> AuthProviders { get; set; }

    /// <summary>
    /// 媒体文件
    /// </summary>
    public DbSet<MediaFile> MediaFiles { get; set; }

    /// <summary>
    /// 用户资源使用情况
    /// </summary>
    public DbSet<UserResourceUsage> UserResourceUsages { get; set; }

    /// <summary>
    /// 媒体分类
    /// </summary>
    public DbSet<MediaCategory> MediaCategorys { get; set; }

    /// <summary>   
    /// 媒体分类项
    /// </summary>
    public DbSet<MediaCategoryItem> MediaCategoryItems { get; set; }

    /// <summary>
    /// 内容
    /// </summary>
    public DbSet<Content> Contents { get; set; }

    /// <summary>
    /// VIP订阅
    /// </summary>
    public DbSet<VipSubscription> VipSubscriptions { get; set; }

    /// <summary>
    /// API访问日志
    /// </summary>
    public DbSet<ApiAccessLog> ApiAccessLogs { get; set; }

    /// <summary>
    /// 系统指标
    /// </summary>
    public DbSet<SystemMetric> SystemMetrics { get; set; }

    /// <summary>
    /// 自定义路由
    /// </summary>
    public DbSet<CustomRoute> CustomRoutes { get; set; }

    /// <summary>
    /// 免费路由信息
    /// </summary>
    public DbSet<FreeRouteInfo> FreeRouteInfos { get; set; }

    /// <summary>
    /// 免费路由配额
    /// </summary>
    public DbSet<FreeRouteQuota> FreeRouteQuotas { get; set; }

    /// <summary>
    /// 免费路由IP白名单
    /// </summary>
    public DbSet<FreeRouteIpWhitelist> FreeRouteIpWhitelists { get; set; }

    /// <summary>
    /// 免费路由使用记录
    /// </summary>
    public DbSet<FreeRouteUsage> FreeRouteUsages { get; set; }

    /// <summary>
    /// 路由模板
    /// </summary>
    public DbSet<RouteTemplate> RouteTemplates { get; set; }

    /// <summary>
    /// 路由审核记录
    /// </summary>
    public DbSet<RouteReview> RouteReviews { get; set; }

    /// <summary>
    /// 初始化数据库上下文
    /// </summary>
    /// <param name="options">数据库上下文选项</param>
    /// <param name="loggerFactory">日志工厂</param>
    public GodApiDbContext(DbContextOptions<GodApiDbContext> options, ILoggerFactory loggerFactory)
        : base(options)
    {
        _loggerFactory = loggerFactory;
    }

    /// <summary>
    /// 配置模型
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 检测当前使用的数据库提供程序
        var isSqlServer = Database.IsSqlServer();

        // 应用所有实体配置，但可能需要手动定义一些实体配置
        // 因为SQLite不支持SQL Server的一些特定类型
        if (!isSqlServer)
        {
            // 对于可能使用SQL Server特有类型的实体，我们在这里手动配置
            ConfigureEntitiesForSQLite(modelBuilder);
        }
        else
        {
            // 应用所有实体配置
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GodApiDbContext).Assembly);
        }

        // 应用软删除过滤器
        ApplySoftDeleteQueryFilter(modelBuilder);

        // 分析模块实体配置
        modelBuilder.Entity<ApiAccessLog>(entity =>
        {
            entity.ToTable("ApiAccessLogs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoutePath).IsRequired().HasMaxLength(255);
            entity.Property(e => e.HttpMethod).IsRequired().HasMaxLength(10);
            entity.Property(e => e.IpAddress).IsRequired().HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(50);
        });

        modelBuilder.Entity<SystemMetric>(entity =>
        {
            entity.ToTable("SystemMetrics");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Unit).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(50);

            // 创建复合索引以加快查询
            entity.HasIndex(e => new { e.Name, e.Timestamp });
            entity.HasIndex(e => e.Category);
        });
    }

    /// <summary>
    /// 为SQLite配置实体，避免使用不兼容的类型
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private void ConfigureEntitiesForSQLite(ModelBuilder modelBuilder)
    {
        // 配置内容实体
        modelBuilder.Entity<GodApi.Domain.Models.Content.Content>(entity =>
        {
            entity.ToTable("Contents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Body).IsRequired(); // 不指定类型，让EF Core自动映射为SQLite兼容类型
            entity.Property(e => e.Tags).IsRequired(); // 不指定类型，让EF Core自动映射为SQLite兼容类型

            // 创建索引
            entity.HasIndex(e => e.Title);
            entity.HasIndex(e => e.AuthorId);
            entity.HasIndex(e => e.PublishDate);
            entity.HasIndex(e => e.Status);
        });

        // 配置第三方认证提供商实体
        modelBuilder.Entity<GodApi.Domain.Models.Auth.AuthProvider>(entity =>
        {
            entity.ToTable("auth_providers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Enabled).IsRequired();
            entity.Property(e => e.ClientId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ClientSecret).IsRequired().HasMaxLength(200);
            entity.Property(e => e.RedirectUri).IsRequired().HasMaxLength(255);
            entity.Property(e => e.IconUrl).HasMaxLength(255);
            entity.Property(e => e.Color).HasMaxLength(20);
            entity.Property(e => e.Order).IsRequired();
            entity.Property(e => e.AutoRegister).IsRequired();
            entity.Property(e => e.DefaultRole).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // 将Scope列表转换为JSON字符串存储
            entity.Property(e => e.Scope)
                .HasColumnType("TEXT")
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, new System.Text.Json.JsonSerializerOptions()),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, new System.Text.Json.JsonSerializerOptions()));

            // 将Config字典转换为JSON字符串存储
            entity.Property(e => e.Config)
                .HasColumnType("TEXT")
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, new System.Text.Json.JsonSerializerOptions()),
                    v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(v, new System.Text.Json.JsonSerializerOptions()));

            // 创建唯一索引
            entity.HasIndex(e => e.Type).IsUnique();
        });

        // 配置其他使用SQL Server特有类型的实体...
    }

    /// <summary>
    /// 保存更改
    /// </summary>
    /// <returns>受影响的行数</returns>
    public override int SaveChanges()
    {
        UpdateAuditableEntities();
        return base.SaveChanges();
    }

    /// <summary>
    /// 异步保存更改
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditableEntities();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 更新可审计实体
    /// </summary>
    private void UpdateAuditableEntities()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added)
            {
                // 设置创建时间
                if (entry.Entity is IAuditableEntity auditableEntity)
                {
                    auditableEntity.CreatedAt = now;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                // 设置更新时间
                if (entry.Entity is IAuditableEntity auditableEntity)
                {
                    auditableEntity.UpdatedAt = now;
                }
            }
        }
    }

    /// <summary>
    /// 应用软删除查询过滤器
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private void ApplySoftDeleteQueryFilter(ModelBuilder modelBuilder)
    {
        // 应用软删除过滤器到所有实现ISoftDeleteEntity的实体
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDeleteEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "p");
                var property = Expression.Property(parameter, nameof(ISoftDeleteEntity.IsDeleted));
                var condition = Expression.Equal(property, Expression.Constant(false));
                var lambda = Expression.Lambda(condition, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }
    }
}