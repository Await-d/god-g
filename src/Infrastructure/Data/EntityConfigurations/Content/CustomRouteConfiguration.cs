using GodApi.Domain.Models.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Content;

/// <summary>
/// 自定义路由实体配置
/// </summary>
public class CustomRouteConfiguration : IEntityTypeConfiguration<CustomRoute>
{
    /// <summary>
    /// 配置自定义路由实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<CustomRoute> builder)
    {
        // 表名
        builder.ToTable("CustomRoutes");

        // 主键
        builder.HasKey(x => x.Id);

        // 索引
        builder.HasIndex(x => x.Path).IsUnique();
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.CategoryId);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.IsFreeRoute);
        builder.HasIndex(x => x.AccessControl);

        // 属性配置
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Path).IsRequired().HasMaxLength(200);
        builder.Property(x => x.ResponseType).IsRequired().HasConversion<int>();
        builder.Property(x => x.TargetType).IsRequired().HasConversion<int>();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.AccessControl).IsRequired().HasConversion<int>();
        builder.Property(x => x.CategoryId);
        builder.Property(x => x.TargetUrl).HasMaxLength(500);
        builder.Property(x => x.ResponseTemplate).HasMaxLength(4000);
        builder.Property(x => x.IsRandom).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.CacheSeconds).IsRequired().HasDefaultValue(0);
        builder.Property(x => x.AccessPassword).HasMaxLength(100);
        builder.Property(x => x.AccessLimit).IsRequired().HasDefaultValue(0);
        builder.Property(x => x.AccessCount).IsRequired().HasDefaultValue(0);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.IsFreeRoute).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt);

        // 关系配置
        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Filter)
            .WithOne(x => x.Route)
            .HasForeignKey<CustomRouteFilter>(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ResponseStrategy)
            .WithOne(x => x.Route)
            .HasForeignKey<CustomRouteResponseStrategy>(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Parameters)
            .WithOne(x => x.Route)
            .HasForeignKey(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.FreeRouteQuota)
            .WithOne(x => x.Route)
            .HasForeignKey<FreeRouteQuota>(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
}