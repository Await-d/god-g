using GodApi.Domain.Models.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Content;

/// <summary>
/// 自定义路由过滤器实体配置
/// </summary>
public class CustomRouteFilterConfiguration : IEntityTypeConfiguration<CustomRouteFilter>
{
    /// <summary>
    /// 配置自定义路由过滤器实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<CustomRouteFilter> builder)
    {
        // 表名
        builder.ToTable("CustomRouteFilters");

        // 主键
        builder.HasKey(x => x.Id);

        // 索引
        builder.HasIndex(x => x.RouteId).IsUnique();

        // 属性配置
        builder.Property(x => x.RouteId).IsRequired();
        builder.Property(x => x.FileTypeFilter).HasMaxLength(500);
        builder.Property(x => x.FileNameFilter).HasMaxLength(500);
        builder.Property(x => x.TagFilter).HasMaxLength(500);
        builder.Property(x => x.MinSize);
        builder.Property(x => x.MaxSize);
        builder.Property(x => x.MinCreatedAt);
        builder.Property(x => x.MaxCreatedAt);
        builder.Property(x => x.MaxResults);
        builder.Property(x => x.OrderBy).HasMaxLength(50);
        builder.Property(x => x.IsAscending).IsRequired().HasDefaultValue(true);

        // 关系配置
        builder.HasOne(x => x.Route)
            .WithOne(x => x.Filter)
            .HasForeignKey<CustomRouteFilter>(x => x.RouteId);

        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
}