using GodApi.Domain.Models.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.Persistence.Configurations;

/// <summary>
/// 媒体分类项配置
/// </summary>
public class MediaCategoryItemConfiguration : IEntityTypeConfiguration<MediaCategoryItem>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<MediaCategoryItem> builder)
    {
        builder.ToTable("MediaCategoryItems");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedNever();

        builder.Property(e => e.MediaItemId)
            .IsRequired();

        builder.Property(e => e.CategoryId)
            .IsRequired();

        builder.Property(e => e.SortOrder)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        // 创建关系
        builder.HasOne(e => e.MediaItem)
            .WithMany(e => e.Categories)
            .HasForeignKey(e => e.MediaItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Category)
            .WithMany(e => e.MediaItems)
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        // 创建唯一索引，确保媒体项在每个分类中只出现一次
        builder.HasIndex(e => new { e.MediaItemId, e.CategoryId }).IsUnique();

        // 创建索引
        builder.HasIndex(e => e.MediaItemId);
        builder.HasIndex(e => e.CategoryId);

        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
}