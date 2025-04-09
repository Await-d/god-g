using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.Persistence.Configurations;

/// <summary>
/// 媒体文件配置
/// </summary>
public class MediaFileConfiguration : IEntityTypeConfiguration<MediaFile>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<MediaFile> builder)
    {
        builder.ToTable("MediaFiles");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedNever();

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.Property(e => e.FileName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(e => e.FileType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.SizeInMB)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(500);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        // 配置与MediaCategory的外键关系
        builder.HasOne(e => e.Category)
            .WithMany(c => c.Files)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.SetNull); // 当分类被删除时，设置文件的CategoryId为null

        // 创建文件路径索引
        builder.HasIndex(e => e.FilePath);

        // 创建用户ID和文件名的复合索引
        builder.HasIndex(e => new { e.UserId, e.FileName });

        // 创建分类ID索引
        builder.HasIndex(e => e.CategoryId);

        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
}