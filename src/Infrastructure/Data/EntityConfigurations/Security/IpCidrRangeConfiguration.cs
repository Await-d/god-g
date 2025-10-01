using GodApi.Domain.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Security;

/// <summary>
/// IP CIDR网段范围实体配置 - 优化网段匹配性能
/// </summary>
public class IpCidrRangeConfiguration : IEntityTypeConfiguration<IpCidrRange>
{
    /// <summary>
    /// 配置IP CIDR网段范围实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<IpCidrRange> builder)
    {
        // 表名和主键
        builder.ToTable("IpCidrRanges");
        builder.HasKey(x => x.Id);

        // 基本属性配置
        builder.Property(x => x.CidrNotation)
            .IsRequired()
            .HasMaxLength(50) // 例如: 192.168.1.0/24 或 2001:db8::/32
            .HasComment("CIDR网段表示法");

        builder.Property(x => x.ControlType)
            .IsRequired()
            .HasConversion<int>()
            .HasComment("访问控制类型：0=白名单，1=黑名单");

        builder.Property(x => x.Description)
            .HasMaxLength(255)
            .IsRequired(false)
            .HasComment("网段描述");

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
            .HasComment("更新时间");

        // 性能优化索引 - 针对CIDR网段匹配场景
        // 1. 唯一索引：CIDR表示法（防重复）
        builder.HasIndex(x => x.CidrNotation)
            .IsUnique()
            .HasDatabaseName("IX_IpCidrRanges_CidrNotation");

        // 2. 启用状态索引（用于快速过滤有效范围）
        builder.HasIndex(x => x.IsEnabled)
            .HasDatabaseName("IX_IpCidrRanges_IsEnabled")
            .HasFilter("[IsEnabled] = 1");

        // 3. 控制类型索引（用于分类查询）
        builder.HasIndex(x => x.ControlType)
            .HasDatabaseName("IX_IpCidrRanges_ControlType");

        // 4. 过期时间索引（用于清理过期记录）
        builder.HasIndex(x => x.ExpiresAt)
            .HasDatabaseName("IX_IpCidrRanges_ExpiresAt")
            .HasFilter("[ExpiresAt] IS NOT NULL");

        // 5. 复合索引：控制类型 + 启用状态 + 过期时间（最常用查询）
        builder.HasIndex(x => new { x.ControlType, x.IsEnabled, x.ExpiresAt })
            .HasDatabaseName("IX_IpCidrRanges_TypeEnabledExpiry")
            .HasFilter("[IsEnabled] = 1");

        // 6. 复合索引：启用状态 + 控制类型（快速筛选有效范围）
        builder.HasIndex(x => new { x.IsEnabled, x.ControlType })
            .HasDatabaseName("IX_IpCidrRanges_EnabledType")
            .HasFilter("[IsEnabled] = 1");

        // 7. 创建时间索引（用于时间范围查询）
        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("IX_IpCidrRanges_CreatedAt");

        // 8. 创建者索引（用于管理员查询）
        builder.HasIndex(x => x.CreatedById)
            .HasDatabaseName("IX_IpCidrRanges_CreatedById")
            .HasFilter("[CreatedById] IS NOT NULL");

        // 忽略不映射的属性
        builder.Ignore(x => x.DomainEvents);

        // 数据验证约束
        builder.HasCheckConstraint("CK_IpCidrRanges_ControlType", "[ControlType] IN (0, 1)");
        
        // CIDR格式验证约束（基本格式检查）
        builder.HasCheckConstraint("CK_IpCidrRanges_CidrFormat", "[CidrNotation] LIKE '%/%'");
    }
}