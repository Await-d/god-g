using GodApi.Domain.Models.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Content;

/// <summary>
/// 自定义路由参数实体配置
/// </summary>
public class CustomRouteParameterConfiguration : IEntityTypeConfiguration<CustomRouteParameter>
{
    /// <summary>
    /// 配置自定义路由参数实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<CustomRouteParameter> builder)
    {
        // 表名
        builder.ToTable("CustomRouteParameters");

        // 主键
        builder.HasKey(x => x.Id);

        // 索引
        builder.HasIndex(x => x.RouteId);
        builder.HasIndex(x => new { x.RouteId, x.Name }).IsUnique();

        // 属性配置
        builder.Property(x => x.RouteId).IsRequired();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Type).IsRequired().HasConversion<int>();
        builder.Property(x => x.DefaultValue).HasMaxLength(1000);
        builder.Property(x => x.IsRequired).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.ValidationRule).HasMaxLength(500);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.SortOrder).IsRequired().HasDefaultValue(0);

        // 关系配置
        builder.HasOne(x => x.Route)
            .WithMany(x => x.Parameters)
            .HasForeignKey(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
}