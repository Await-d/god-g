using GodApi.Domain.Models.Git;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Git;

/// <summary>
/// Git认证配置实体配置
/// </summary>
public class GitAuthConfigurationConfiguration : IEntityTypeConfiguration<GitAuthConfiguration>
{
    /// <summary>
    /// 配置Git认证配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<GitAuthConfiguration> builder)
    {
        // 表名和主键
        builder.ToTable("GitAuthConfigurations");
        builder.HasKey(gac => gac.Id);

        // 基本属性
        builder.Property(gac => gac.UserId)
            .IsRequired();

        builder.Property(gac => gac.PrimaryAuthType)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(gac => gac.FallbackAuthTypesJson)
            .IsRequired()
            .HasMaxLength(1000)
            .HasDefaultValue("[]")
            .HasComment("回退认证类型JSON数组");

        builder.Property(gac => gac.EnableAutoFallback)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(gac => gac.MaxRetryAttempts)
            .IsRequired()
            .HasDefaultValue(3);

        builder.Property(gac => gac.RetryIntervalSeconds)
            .IsRequired()
            .HasDefaultValue(2);

        builder.Property(gac => gac.DefaultRepositoryPattern)
            .HasMaxLength(500);

        builder.Property(gac => gac.EnableCredentialCaching)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(gac => gac.CredentialCacheExpiryMinutes)
            .IsRequired()
            .HasDefaultValue(30);

        builder.Property(gac => gac.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(gac => gac.Description)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(gac => gac.CreatedAt)
            .IsRequired();

        builder.Property(gac => gac.UpdatedAt);

        builder.Property(gac => gac.LastUsedAt);

        builder.Property(gac => gac.AdvancedOptionsJson)
            .HasMaxLength(2000)
            .HasComment("高级配置选项JSON");

        // 外键关系
        builder.HasOne(gac => gac.User)
            .WithMany()
            .HasForeignKey(gac => gac.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 索引
        builder.HasIndex(gac => gac.UserId)
            .HasDatabaseName("IX_GitAuthConfigurations_UserId");

        builder.HasIndex(gac => new { gac.UserId, gac.IsActive })
            .HasDatabaseName("IX_GitAuthConfigurations_UserId_IsActive");

        builder.HasIndex(gac => gac.PrimaryAuthType)
            .HasDatabaseName("IX_GitAuthConfigurations_PrimaryAuthType");

        builder.HasIndex(gac => gac.LastUsedAt)
            .HasDatabaseName("IX_GitAuthConfigurations_LastUsedAt");

        // 确保每个用户只有一个活跃的配置
        builder.HasIndex(gac => new { gac.UserId, gac.IsActive })
            .IsUnique()
            .HasFilter("IsActive = 1")
            .HasDatabaseName("UX_GitAuthConfigurations_UserId_Active");

        // 忽略不映射的属性
        builder.Ignore(gac => gac.DomainEvents);
        builder.Ignore(gac => gac.FallbackAuthTypes);
    }
}