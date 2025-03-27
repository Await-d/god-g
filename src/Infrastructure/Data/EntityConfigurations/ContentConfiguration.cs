using System;
using System.Linq;
using GodApi.Domain.Models.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations;

/// <summary>
/// 内容实体配置
/// </summary>
public class ContentConfiguration : IEntityTypeConfiguration<Content>
{
    /// <summary>
    /// 配置实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<Content> builder)
    {
        // 表名
        builder.ToTable("Contents");
        
        // 主键
        builder.HasKey(c => c.Id);
        
        // 属性配置
        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(c => c.Body)
            .IsRequired()
            .HasColumnType("nvarchar(max)");
        
        builder.Property(c => c.AuthorId)
            .IsRequired();
        
        builder.Property(c => c.Status)
            .IsRequired()
            .HasConversion<string>();
        
        builder.Property(c => c.CreatedAt)
            .IsRequired();
        
        // 标签存储为JSON
        builder.Property(c => c.Tags)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
            .HasColumnType("nvarchar(max)");
        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
        // 索引
        builder.HasIndex(c => c.Title);
        builder.HasIndex(c => c.AuthorId);
        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.PublishDate);
    }
} 