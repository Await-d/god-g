using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.Persistence.Configurations;

/// <summary>
/// 用户资源使用情况配置
/// </summary>
public class UserResourceUsageConfiguration : IEntityTypeConfiguration<UserResourceUsage>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<UserResourceUsage> builder)
    {
        builder.ToTable("UserResourceUsages");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .ValueGeneratedNever();
            
        builder.Property(e => e.UserId)
            .IsRequired();
            
        builder.Property(e => e.CustomRouteUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(e => e.MediaStorageUsed)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(e => e.LastChecked)
            .IsRequired();
            
        builder.Property(e => e.LastWarningDate)
            .IsRequired(false);
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired();
            
        // 为用户ID创建索引
        builder.HasIndex(e => e.UserId)
            .IsUnique();
        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
} 