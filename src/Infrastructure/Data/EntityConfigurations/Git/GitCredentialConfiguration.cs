using GodApi.Domain.Models.Git;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Git;

/// <summary>
/// Git凭据实体配置
/// </summary>
public class GitCredentialConfiguration : IEntityTypeConfiguration<GitCredential>
{
    /// <summary>
    /// 配置Git凭据实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<GitCredential> builder)
    {
        // 表名和主键
        builder.ToTable("GitCredentials");
        builder.HasKey(gc => gc.Id);

        // 基本属性
        builder.Property(gc => gc.UserId)
            .IsRequired();

        builder.Property(gc => gc.RepositoryUrl)
            .HasMaxLength(500);

        builder.Property(gc => gc.AuthType)
            .IsRequired()
            .HasConversion<string>();

        // 敏感字段 - 加密存储
        builder.Property(gc => gc.EncryptedCredentialData)
            .IsRequired()
            .HasMaxLength(4000) // 足够存储加密后的大型SSH密钥或GitHub App配置
            .HasComment("加密存储的凭据数据");

        builder.Property(gc => gc.Description)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(gc => gc.ExpiresAt);

        builder.Property(gc => gc.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(gc => gc.LastUsedAt);

        builder.Property(gc => gc.CreatedAt)
            .IsRequired();

        builder.Property(gc => gc.UpdatedAt);

        builder.Property(gc => gc.UsageCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(gc => gc.Scope)
            .HasMaxLength(1000);

        // 外键关系
        builder.HasOne(gc => gc.User)
            .WithMany()
            .HasForeignKey(gc => gc.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 索引
        builder.HasIndex(gc => gc.UserId)
            .HasDatabaseName("IX_GitCredentials_UserId");

        builder.HasIndex(gc => new { gc.UserId, gc.AuthType })
            .HasDatabaseName("IX_GitCredentials_UserId_AuthType");

        builder.HasIndex(gc => new { gc.UserId, gc.RepositoryUrl })
            .HasDatabaseName("IX_GitCredentials_UserId_RepositoryUrl");

        builder.HasIndex(gc => gc.IsActive)
            .HasDatabaseName("IX_GitCredentials_IsActive");

        builder.HasIndex(gc => gc.ExpiresAt)
            .HasDatabaseName("IX_GitCredentials_ExpiresAt")
            .HasFilter("ExpiresAt IS NOT NULL");

        builder.HasIndex(gc => gc.LastUsedAt)
            .HasDatabaseName("IX_GitCredentials_LastUsedAt");

        builder.HasIndex(gc => gc.CreatedAt)
            .HasDatabaseName("IX_GitCredentials_CreatedAt");

        // 复合索引用于常见查询
        builder.HasIndex(gc => new { gc.UserId, gc.IsActive, gc.AuthType })
            .HasDatabaseName("IX_GitCredentials_UserId_IsActive_AuthType");

        // 忽略不映射的属性
        builder.Ignore(gc => gc.DomainEvents);
        builder.Ignore(gc => gc.IsExpired);
        builder.Ignore(gc => gc.IsAvailable);
        builder.Ignore(gc => gc.IsExpiringSoon);
        builder.Ignore(gc => gc.RemainingDays);
    }
}