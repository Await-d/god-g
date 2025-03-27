using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.Persistence.Configurations;

/// <summary>
/// 自定义路由配置
/// </summary>
public class CustomRouteConfiguration : IEntityTypeConfiguration<CustomRoute>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<CustomRoute> builder)
    {
        builder.ToTable("CustomRoutes");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .ValueGeneratedNever();
            
        builder.Property(e => e.UserId)
            .IsRequired();
            
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Path)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Target)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(e => e.Description)
            .HasMaxLength(500);
            
        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired();
            
        // 创建复合索引
        builder.HasIndex(e => new { e.UserId, e.Path })
            .IsUnique();
        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
} 