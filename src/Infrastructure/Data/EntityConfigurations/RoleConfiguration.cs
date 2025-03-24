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
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        // 表名
        builder.ToTable("Roles");
        
        // 主键
        builder.HasKey(r => r.Id);
        
        // 属性配置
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
        
        // 索引
        builder.HasIndex(r => r.Name)
            .IsUnique();
        
        // 关系
        builder.HasMany(r => r.Permissions)
            .WithMany();
    }
} 