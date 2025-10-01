using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GodApi.Domain.Models.License;

namespace GodApi.Infrastructure.Data.EntityConfigurations.License;

/// <summary>
/// 激活记录实体配置
/// 定义激活记录实体的数据库映射配置
/// </summary>
public class ActivationRecordConfiguration : IEntityTypeConfiguration<ActivationRecord>
{
    public void Configure(EntityTypeBuilder<ActivationRecord> builder)
    {
        // 表名和主键
        builder.ToTable("ActivationRecords", "License");
        builder.HasKey(ar => ar.Id);

        // 基本属性配置
        builder.Property(ar => ar.Id)
            .ValueGeneratedOnAdd()
            .HasComment("激活记录唯一标识");

        builder.Property(ar => ar.ActivationCodeId)
            .IsRequired()
            .HasComment("关联的激活码ID");

        builder.Property(ar => ar.UserId)
            .IsRequired()
            .HasComment("激活用户ID");

        builder.Property(ar => ar.DeviceFingerprint)
            .IsRequired()
            .HasMaxLength(200)
            .HasComment("设备指纹");

        builder.Property(ar => ar.IpAddress)
            .IsRequired()
            .HasMaxLength(45) // 支持IPv6
            .HasComment("激活时的IP地址");

        builder.Property(ar => ar.UserAgent)
            .HasMaxLength(1000)
            .HasComment("用户代理信息");

        builder.Property(ar => ar.ActivatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasComment("激活时间");

        builder.Property(ar => ar.ExpiresAt)
            .HasComment("记录过期时间（用于临时激活）");

        builder.Property(ar => ar.IsValid)
            .IsRequired()
            .HasDefaultValue(true)
            .HasComment("记录是否有效");

        builder.Property(ar => ar.ValidationErrors)
            .HasMaxLength(500)
            .HasComment("验证错误信息");

        builder.Property(ar => ar.GeoLocation)
            .HasMaxLength(200)
            .HasComment("地理位置信息");

        builder.Property(ar => ar.OperatingSystem)
            .HasMaxLength(200)
            .HasComment("操作系统信息");

        builder.Property(ar => ar.BrowserInfo)
            .HasMaxLength(200)
            .HasComment("浏览器信息");

        builder.Property(ar => ar.LastValidatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasComment("最后验证时间");

        // 索引配置
        builder.HasIndex(ar => ar.ActivationCodeId)
            .HasDatabaseName("IX_ActivationRecords_ActivationCodeId");

        builder.HasIndex(ar => ar.UserId)
            .HasDatabaseName("IX_ActivationRecords_UserId");

        builder.HasIndex(ar => ar.DeviceFingerprint)
            .HasDatabaseName("IX_ActivationRecords_DeviceFingerprint");

        builder.HasIndex(ar => ar.IpAddress)
            .HasDatabaseName("IX_ActivationRecords_IpAddress");

        builder.HasIndex(ar => ar.ActivatedAt)
            .HasDatabaseName("IX_ActivationRecords_ActivatedAt");

        builder.HasIndex(ar => ar.IsValid)
            .HasDatabaseName("IX_ActivationRecords_IsValid");

        builder.HasIndex(ar => ar.ExpiresAt)
            .HasDatabaseName("IX_ActivationRecords_ExpiresAt");

        builder.HasIndex(ar => new { ar.UserId, ar.DeviceFingerprint })
            .HasDatabaseName("IX_ActivationRecords_UserId_DeviceFingerprint");

        builder.HasIndex(ar => new { ar.ActivationCodeId, ar.UserId })
            .HasDatabaseName("IX_ActivationRecords_ActivationCodeId_UserId");

        builder.HasIndex(ar => new { ar.IsValid, ar.ActivatedAt })
            .HasDatabaseName("IX_ActivationRecords_IsValid_ActivatedAt");

        // 外键关系配置
        builder.HasOne<ActivationCode>()
            .WithMany()
            .HasForeignKey(ar => ar.ActivationCodeId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_ActivationRecords_ActivationCodes");

        // 配置私有构造函数以支持EF Core
        builder.Property<DateTime>("_activatedAt")
            .HasColumnName("ActivatedAt");

        builder.Property<DateTime>("_lastValidatedAt")
            .HasColumnName("LastValidatedAt");
    }
}