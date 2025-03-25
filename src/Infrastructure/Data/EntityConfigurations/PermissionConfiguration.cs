using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations;

/// <summary>
/// 权限实体配置
/// </summary>
public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    /// <summary>
    /// 配置权限实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        // 表名和主键
        builder.ToTable("Permissions");
        builder.HasKey(p => p.Id);
        
        // 基本属性
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(p => p.ResourceType)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(p => p.ActionType)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(p => p.CreatedAt)
            .IsRequired();
        
        builder.Property(p => p.UpdatedAt);
        
        // 索引
        builder.HasIndex(p => p.Name).IsUnique();
        builder.HasIndex(p => new { p.ResourceType, p.ActionType });
        
        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
} 