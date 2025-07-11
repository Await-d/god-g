using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations;

/// <summary>
/// 角色实体配置
/// </summary>
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    /// <summary>
    /// 配置角色实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        // 表名和主键
        builder.ToTable("Roles");
        builder.HasKey(r => r.Id);
        
        // 基本属性
        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(r => r.Description)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(r => r.IsSystem)
            .IsRequired()
            .HasDefaultValue(false);
        
        builder.Property(r => r.CreatedAt)
            .IsRequired();
        
        builder.Property(r => r.UpdatedAt);
        
        // 索引
        builder.HasIndex(r => r.Name).IsUnique();
        
        // 多对多关系：角色-权限
        builder.HasMany(r => r.Permissions)
            .WithMany()
            .UsingEntity(j => j.ToTable("RolePermissions"));
        
        // 忽略不映射的属性
        builder.Ignore(r => r.DomainEvents);
    }
} 