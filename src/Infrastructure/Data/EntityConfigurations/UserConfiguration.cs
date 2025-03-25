using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations;

/// <summary>
/// 用户实体配置
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <summary>
    /// 配置用户实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // 表名和主键
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        
        // 基本属性
        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(u => u.IsEmailVerified)
            .IsRequired()
            .HasDefaultValue(false);
        
        builder.Property(u => u.Status)
            .IsRequired()
            .HasDefaultValue(UserStatus.Active)
            .HasConversion<string>();
        
        builder.Property(u => u.CreatedAt)
            .IsRequired();
        
        builder.Property(u => u.UpdatedAt);
        
        builder.Property(u => u.LastLoginAt);
        
        // 索引
        builder.HasIndex(u => u.Username).IsUnique();
        builder.HasIndex(u => u.Email).IsUnique();
        
        // 多对多关系：用户-角色
        builder.HasMany(u => u.Roles)
            .WithMany()
            .UsingEntity(j => j.ToTable("UserRoles"));
        
        // 忽略不映射的属性
        builder.Ignore(u => u.DomainEvents);
    }
}
 