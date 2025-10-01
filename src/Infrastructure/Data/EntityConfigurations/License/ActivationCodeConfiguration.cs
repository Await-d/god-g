using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GodApi.Domain.Models.License;

namespace GodApi.Infrastructure.Data.EntityConfigurations.License;

/// <summary>
/// 激活码实体配置
/// 定义激活码实体的数据库映射配置
/// </summary>
public class ActivationCodeConfiguration : IEntityTypeConfiguration<ActivationCode>
{
    public void Configure(EntityTypeBuilder<ActivationCode> builder)
    {
        // 表名和主键
        builder.ToTable("ActivationCodes", "License");
        builder.HasKey(ac => ac.Id);

        // 基本属性配置
        builder.Property(ac => ac.Id)
            .ValueGeneratedOnAdd()
            .HasComment("激活码唯一标识");

        builder.Property(ac => ac.CodeValue)
            .IsRequired()
            .HasMaxLength(100)
            .HasComment("激活码字符串值");

        builder.Property(ac => ac.CodeType)
            .IsRequired()
            .HasConversion<int>()
            .HasComment("激活码类型");

        builder.Property(ac => ac.BenefitType)
            .HasConversion<int?>()
            .HasComment("关联的VIP权益类型");

        builder.Property(ac => ac.UsageLimit)
            .IsRequired()
            .HasDefaultValue(1)
            .HasComment("最大使用次数限制");

        builder.Property(ac => ac.CurrentUsage)
            .IsRequired()
            .HasDefaultValue(0)
            .HasComment("当前已使用次数");

        builder.Property(ac => ac.ExpiresAt)
            .HasComment("过期时间");

        builder.Property(ac => ac.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasComment("是否启用状态");

        builder.Property(ac => ac.CreatedBy)
            .IsRequired()
            .HasComment("创建者用户ID");

        builder.Property(ac => ac.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasComment("创建时间");

        builder.Property(ac => ac.UpdatedAt)
            .HasComment("更新时间");

        builder.Property(ac => ac.Signature)
            .HasMaxLength(512)
            .HasComment("加密签名");

        builder.Property(ac => ac.Metadata)
            .HasMaxLength(2000)
            .HasComment("扩展元数据（JSON格式）");

        builder.Property(ac => ac.BatchId)
            .HasMaxLength(50)
            .HasComment("批次ID（用于批量管理）");

        builder.Property(ac => ac.Notes)
            .HasMaxLength(500)
            .HasComment("备注信息");

        // 索引配置
        builder.HasIndex(ac => ac.CodeValue)
            .IsUnique()
            .HasDatabaseName("IX_ActivationCodes_CodeValue");

        builder.HasIndex(ac => ac.CodeType)
            .HasDatabaseName("IX_ActivationCodes_CodeType");

        builder.HasIndex(ac => ac.CreatedBy)
            .HasDatabaseName("IX_ActivationCodes_CreatedBy");

        builder.HasIndex(ac => ac.BatchId)
            .HasDatabaseName("IX_ActivationCodes_BatchId");

        builder.HasIndex(ac => ac.IsActive)
            .HasDatabaseName("IX_ActivationCodes_IsActive");

        builder.HasIndex(ac => ac.ExpiresAt)
            .HasDatabaseName("IX_ActivationCodes_ExpiresAt");

        builder.HasIndex(ac => ac.CreatedAt)
            .HasDatabaseName("IX_ActivationCodes_CreatedAt");

        builder.HasIndex(ac => new { ac.CodeType, ac.IsActive })
            .HasDatabaseName("IX_ActivationCodes_CodeType_IsActive");

        builder.HasIndex(ac => new { ac.IsActive, ac.ExpiresAt })
            .HasDatabaseName("IX_ActivationCodes_IsActive_ExpiresAt");

        // 激活记录关系配置
        builder.HasMany<ActivationRecord>()
            .WithOne()
            .HasForeignKey(ar => ar.ActivationCodeId)
            .OnDelete(DeleteBehavior.Cascade);

        // 配置只读属性映射（通过私有字段支持）
        builder.Navigation(ac => ac.ActivationRecords).EnableLazyLoading(false);
    }
}