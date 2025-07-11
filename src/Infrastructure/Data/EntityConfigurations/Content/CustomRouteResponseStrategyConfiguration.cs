using GodApi.Domain.Models.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Content;

/// <summary>
/// 自定义路由响应策略实体配置
/// </summary>
public class CustomRouteResponseStrategyConfiguration : IEntityTypeConfiguration<CustomRouteResponseStrategy>
{
    /// <summary>
    /// 配置自定义路由响应策略实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<CustomRouteResponseStrategy> builder)
    {
        // 表名
        builder.ToTable("CustomRouteResponseStrategies");

        // 主键
        builder.HasKey(x => x.Id);

        // 索引
        builder.HasIndex(x => x.RouteId).IsUnique();
        builder.HasIndex(x => x.SelectionStrategy);

        // 属性配置
        builder.Property(x => x.RouteId).IsRequired();
        builder.Property(x => x.SelectionStrategy).IsRequired().HasConversion<int>();
        builder.Property(x => x.EnsureDistinct).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.UseWeightedRandom).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.WeightField).HasMaxLength(50);
        builder.Property(x => x.RotationIntervalSeconds).IsRequired().HasDefaultValue(300);
        builder.Property(x => x.CacheDurationSeconds).IsRequired().HasDefaultValue(0);
        builder.Property(x => x.CacheKey).HasMaxLength(100);
        builder.Property(x => x.SupportPagination).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.DefaultPageSize).IsRequired().HasDefaultValue(10);
        builder.Property(x => x.UsePopularityBased).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.PopularityField).HasMaxLength(50);
        builder.Property(x => x.TimeSpecificRules).HasMaxLength(4000);
        builder.Property(x => x.UseSeasonalRules).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.SeasonalRulesConfig).HasMaxLength(4000);
        builder.Property(x => x.SessionSticky).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.UserSticky).IsRequired().HasDefaultValue(false);

        // 关系配置
        builder.HasOne(x => x.Route)
            .WithOne(x => x.ResponseStrategy)
            .HasForeignKey<CustomRouteResponseStrategy>(x => x.RouteId);

        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
    }
}