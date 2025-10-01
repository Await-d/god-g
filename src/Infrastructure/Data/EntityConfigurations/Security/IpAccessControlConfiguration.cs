using GodApi.Domain.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Security;

/// <summary>
/// IP访问控制实体配置 - 优化IP查询性能
/// </summary>
public class IpAccessControlConfiguration : IEntityTypeConfiguration<IpAccessControl>
{
    /// <summary>
    /// 配置IP访问控制实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<IpAccessControl> builder)
    {
        // 表名和主键
        builder.ToTable("IpAccessControls");
        builder.HasKey(x => x.Id);

        // 基本属性配置
        builder.Property(x => x.IpAddress)
            .IsRequired()
            .HasMaxLength(45) // 支持IPv6地址
            .HasComment("IP地址");

        builder.Property(x => x.ControlType)
            .IsRequired()
            .HasConversion<int>()
            .HasComment("访问控制类型：0=白名单，1=黑名单");

        builder.Property(x => x.Description)
            .HasMaxLength(255)
            .IsRequired(false)
            .HasComment("描述/原因");

        builder.Property(x => x.IsEnabled)
            .IsRequired()
            .HasDefaultValue(true)
            .HasComment("是否启用");

        builder.Property(x => x.ExpiresAt)
            .IsRequired(false)
            .HasComment("过期时间");

        builder.Property(x => x.CreatedById)
            .IsRequired(false)
            .HasComment("创建者ID");

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasComment("创建时间");

        builder.Property(x => x.LastUpdatedAt)
            .IsRequired()
            .HasComment("最后更新时间");

        // 性能优化索引 - 针对IP查询场景
        // 1. 唯一复合索引：IP地址 + 控制类型（防重复且优化查询）
        builder.HasIndex(x => new { x.IpAddress, x.ControlType })
            .IsUnique()
            .HasDatabaseName("IX_IpAccessControls_IpAddress_ControlType");

        // 2. 启用状态索引（用于快速过滤）
        builder.HasIndex(x => x.IsEnabled)
            .HasDatabaseName("IX_IpAccessControls_IsEnabled")
            .HasFilter("[IsEnabled] = 1");

        // 3. 控制类型索引（用于分类查询）
        builder.HasIndex(x => x.ControlType)
            .HasDatabaseName("IX_IpAccessControls_ControlType");

        // 4. 过期时间索引（用于清理过期记录）
        builder.HasIndex(x => x.ExpiresAt)
            .HasDatabaseName("IX_IpAccessControls_ExpiresAt")
            .HasFilter("[ExpiresAt] IS NOT NULL");

        // 5. 复合索引：控制类型 + 启用状态 + 过期时间（最常用查询）
        builder.HasIndex(x => new { x.ControlType, x.IsEnabled, x.ExpiresAt })
            .HasDatabaseName("IX_IpAccessControls_TypeEnabledExpiry")
            .HasFilter("[IsEnabled] = 1");

        // 6. IP地址索引（单独IP查询）
        builder.HasIndex(x => x.IpAddress)
            .HasDatabaseName("IX_IpAccessControls_IpAddress");

        // 7. 创建时间索引（用于时间范围查询）
        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("IX_IpAccessControls_CreatedAt");

        // 8. 创建者索引（用于管理员查询）
        builder.HasIndex(x => x.CreatedById)
            .HasDatabaseName("IX_IpAccessControls_CreatedById")
            .HasFilter("[CreatedById] IS NOT NULL");

        // 忽略不映射的属性
        builder.Ignore(x => x.DomainEvents);

        // 数据验证约束
        builder.HasCheckConstraint("CK_IpAccessControls_ControlType", "[ControlType] IN (0, 1)");
    }
}