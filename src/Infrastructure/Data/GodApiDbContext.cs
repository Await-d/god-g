using System.Linq.Expressions;
using System.Reflection;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Models.Content;
using GodApi.Domain.Models.Technical;
using GodApi.Infrastructure.Data.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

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
    /// 内容
    /// </summary>
    public DbSet<Content> Contents { get; set; }
    
    /// <summary>
    /// VIP订阅
    /// </summary>
    public DbSet<VipSubscription> VipSubscriptions { get; set; }
    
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
        
        // 应用所有实体配置
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        // 应用软删除过滤器
        ApplySoftDeleteQueryFilter(modelBuilder);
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