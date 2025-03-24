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
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        // 表名
        builder.ToTable("Permissions");
        
        // 主键
        builder.HasKey(p => p.Id);
        
        // 属性配置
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
        
        // 索引
        builder.HasIndex(p => p.Name)
            .IsUnique();
        
        builder.HasIndex(p => new { p.ResourceType, p.ActionType })
            .IsUnique();
    }
} 